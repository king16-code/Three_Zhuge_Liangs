using UnityEngine;
using UnityEngine.UI;

namespace ThunderStar
{
    public partial class GameManager
    {
        private static readonly Color UiWhite = new Color(0.92f, 0.96f, 1f, 1f);
        private static readonly Color Cyan = new Color(0.40f, 0.88f, 1f, 1f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.46f, 1f);
        private static readonly Color Coral = new Color(1f, 0.44f, 0.34f, 1f);
        private static readonly Color Slate = new Color(0.48f, 0.62f, 0.82f, 1f);

        private Canvas canvas;
        private Font uiFont;
        private Font cjkFont;
        private CanvasGroup titleGroup;
        private CanvasGroup hudGroup;
        private CanvasGroup pauseGroup;
        private CanvasGroup resultGroup;
        private RectTransform titleShipRect;
        private Text scoreText;
        private Text bestText;
        private Text stageText;
        private Text weaponText;
        private Text shieldText;
        private Text comboText;
        private Text toastText;
        private Text titleBlink;
        private Text resultTitle;
        private Text resultSub;
        private Text resultStats;
        private Text resultPrompt;
        private Text bossLabel;
        private Image progressFill;
        private Image bossFill;
        private Image[] lifeIcons;
        private GameObject bossBarRoot;
        private GameObject warningRoot;
        private Text warningMain;
        private Text warningSub;
        private float toastTimer;
        private float toastDuration;
        private Color toastColor = Color.white;

        private RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = sizeDelta;
            rt.localScale = Vector3.one;
            return rt;
        }

        private RectTransform CreateStretchRect(string name, Transform parent)
        {
            RectTransform rt = CreateRect(name, parent, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private Text CreateText(string name, Transform parent, string content, Font font, int fontSize, Color color, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta, TextAnchor alignment, FontStyle style = FontStyle.Normal)
        {
            RectTransform rt = CreateRect(name, parent, anchor, pivot, anchoredPosition, sizeDelta);
            Text text = rt.gameObject.AddComponent<Text>();
            text.font = font != null ? font : uiFont;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = style;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            text.raycastTarget = false;
            text.text = content;
            return text;
        }

        private static Text AddShadow(Text text, Color color, float x, float y)
        {
            Shadow shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = new Vector2(x, y);
            shadow.useGraphicAlpha = true;
            return text;
        }

        private static Text AddOutline(Text text, Color color, float distance)
        {
            Outline outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(distance, -distance);
            outline.useGraphicAlpha = true;
            return text;
        }

        private Image CreateImage(string name, Transform parent, Color color, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta, Sprite sprite = null)
        {
            RectTransform rt = CreateRect(name, parent, anchor, pivot, anchoredPosition, sizeDelta);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Image CreateStretchImage(string name, Transform parent, Sprite sprite, Color color)
        {
            RectTransform rt = CreateStretchRect(name, parent);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private void BuildUI()
        {
            uiFont = Resources.Load<Font>("Fonts/KenvectorFuture");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cjkFont = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 36);
            if (cjkFont == null) cjkFont = uiFont;

            GameObject canvasGo = new GameObject("Thunder Star HUD", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            Image vignette = CreateStretchImage("Cinema Vignette", canvasGo.transform, ProceduralArt.Vignette, Color.white);
            vignette.transform.SetAsFirstSibling();

            BuildWarning(canvasGo.transform);
            BuildHud(canvasGo.transform);
            BuildTitle(canvasGo.transform);
            BuildPause(canvasGo.transform);
            BuildResult(canvasGo.transform);
        }

        private void BuildHud(Transform parent)
        {
            RectTransform hud = CreateStretchRect("HUD", parent);
            hudGroup = hud.gameObject.AddComponent<CanvasGroup>();
            hudGroup.alpha = 0f;
            hudGroup.interactable = false;
            hudGroup.blocksRaycasts = false;

            CreateImage("Top Bar", hud, new Color(0.022f, 0.035f, 0.10f, 0.86f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(2600f, 160f));
            CreateImage("Top Bar Accent", hud, new Color(0.32f, 0.80f, 1f, 0.62f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(2600f, 2f));
            CreateImage("Top Bar Warm Accent", hud, new Color(1f, 0.64f, 0.28f, 0.18f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -153f), new Vector2(2600f, 5f));

            Text scoreLabel = CreateText("Score Label", hud, "SCORE", uiFont, 21, Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(54f, -16f), new Vector2(260f, 26f), TextAnchor.MiddleLeft, FontStyle.Bold);
            AddShadow(scoreLabel, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);
            scoreText = CreateText("Score Value", hud, "0000000", uiFont, 48, UiWhite, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(51f, -42f), new Vector2(320f, 60f), TextAnchor.MiddleLeft, FontStyle.Bold);
            AddShadow(scoreText, new Color(0f, 0f, 0f, 0.75f), 3f, -3f);
            bestText = CreateText("High Score", hud, "BEST  0000000", uiFont, 20, Slate, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(344f, -21f), new Vector2(300f, 28f), TextAnchor.MiddleLeft);
            comboText = CreateText("Chain Combo", hud, "CHAIN x02", uiFont, 25, Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(344f, -56f), new Vector2(300f, 34f), TextAnchor.MiddleLeft, FontStyle.Bold);
            comboText.color = new Color(Gold.r, Gold.g, Gold.b, 0f);

            stageText = CreateText("Stage Label", hud, "SECTOR 01 // OUTER RIM", uiFont, 27, new Color(0.78f, 0.93f, 1f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(1000f, 40f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(stageText, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);
            CreateImage("Progress Track", hud, new Color(0.15f, 0.24f, 0.39f, 0.8f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -74f), new Vector2(430f, 8f));
            progressFill = CreateImage("Progress Fill", hud, Cyan, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -74f), new Vector2(430f, 8f), ProceduralArt.WhitePanel);
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            progressFill.fillAmount = 0f;

            Text fightersLabel = CreateText("Fighters Label", hud, "FIGHTERS", uiFont, 20, Slate, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-52f, -16f), new Vector2(260f, 28f), TextAnchor.MiddleRight);
            AddShadow(fightersLabel, new Color(0f, 0f, 0f, 0.6f), 2f, -2f);
            lifeIcons = new Image[5];
            Sprite lifeSprite = Resources.Load<Sprite>("Sprites/UI_Life");
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                Image icon = CreateImage("Life Icon " + (i + 1), hud, Color.white, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-54f - i * 48f, -46f), new Vector2(42f, 33f), lifeSprite);
                icon.preserveAspect = true;
                lifeIcons[i] = icon;
            }
            weaponText = CreateText("Weapon Status", hud, "WEAPON  LV.1", uiFont, 21, Gold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-52f, -88f), new Vector2(320f, 30f), TextAnchor.MiddleRight, FontStyle.Bold);
            shieldText = CreateText("Shield Status", hud, "SHIELD  --", uiFont, 19, Slate, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-52f, -119f), new Vector2(320f, 26f), TextAnchor.MiddleRight);
            AddShadow(weaponText, new Color(0f, 0f, 0f, 0.6f), 2f, -2f);
            AddShadow(shieldText, new Color(0f, 0f, 0f, 0.6f), 2f, -2f);

            Text hint = CreateText("Control Hint", hud, "WASD / 方向键 移动   ·   鼠标左键拖动战机   ·   自动开火   ·   ESC / P 暂停   ·   R 重启", cjkFont, 20, new Color(0.62f, 0.72f, 0.90f, 0.62f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(1500f, 32f), TextAnchor.MiddleCenter);
            AddShadow(hint, new Color(0f, 0f, 0f, 0.6f), 1.5f, -1.5f);
            toastText = CreateText("Toast Message", hud, string.Empty, cjkFont, 30, Color.white, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(1400f, 52f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(toastText, new Color(0f, 0f, 0f, 0.85f), 2f, -2f);
            toastText.color = new Color(1f, 1f, 1f, 0f);

            RectTransform bossRoot = CreateRect("Boss Bar", hud, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -172f), new Vector2(840f, 64f));
            bossBarRoot = bossRoot.gameObject;
            bossLabel = CreateText("Boss Label", bossRoot, "OMEGA DREADNOUGHT", uiFont, 22, new Color(1f, 0.82f, 0.66f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(840f, 32f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(bossLabel, new Color(0f, 0f, 0f, 0.8f), 2f, -2f);
            CreateImage("Boss Bar Border", bossRoot, new Color(0.62f, 0.24f, 0.23f, 0.70f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(856f, 24f));
            CreateImage("Boss Bar Back", bossRoot, new Color(0.12f, 0.035f, 0.075f, 0.94f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(840f, 16f));
            bossFill = CreateImage("Boss Health Fill", bossRoot, new Color(1f, 0.32f, 0.26f, 1f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(832f, 12f), ProceduralArt.WhitePanel);
            bossFill.type = Image.Type.Filled;
            bossFill.fillMethod = Image.FillMethod.Horizontal;
            bossFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            bossFill.fillAmount = 1f;
            bossBarRoot.SetActive(false);
        }

        private void BuildTitle(Transform parent)
        {
            RectTransform rt = CreateStretchRect("Title Screen", parent);
            titleGroup = rt.gameObject.AddComponent<CanvasGroup>();
            titleGroup.alpha = 1f;
            titleGroup.interactable = false;
            titleGroup.blocksRaycasts = false;
            CreateStretchImage("Title Shade", rt, null, new Color(0.006f, 0.010f, 0.035f, 0.34f));

            Text caption = CreateText("Title Caption", rt, "ARCADE SPACE SHOOTER   //   SECTOR 01", uiFont, 23, new Color(1f, 0.63f, 0.33f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(1200f, 32f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(caption, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);

            Text titleAura = CreateText("Title Aura", rt, "THUNDER STAR", uiFont, 154, new Color(0.13f, 0.46f, 1f, 0.36f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(1700f, 190f), TextAnchor.MiddleCenter, FontStyle.Bold);
            titleAura.gameObject.SetActive(true);
            Text title = CreateText("Game Title", rt, "THUNDER STAR", uiFont, 148, new Color(1f, 0.95f, 0.82f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -106f), new Vector2(1700f, 190f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddOutline(title, new Color(0.10f, 0.33f, 0.92f, 0.95f), 4f);
            AddShadow(title, new Color(1f, 0.35f, 0.15f, 0.78f), 5f, -7f);

            CreateImage("Title Rule L", rt, new Color(0.36f, 0.80f, 1f, 0.55f), new Vector2(0.5f, 1f), new Vector2(1f, 0.5f), new Vector2(-270f, -305f), new Vector2(360f, 2f));
            CreateImage("Title Rule R", rt, new Color(0.36f, 0.80f, 1f, 0.55f), new Vector2(0.5f, 1f), new Vector2(0f, 0.5f), new Vector2(270f, -305f), new Vector2(360f, 2f));
            Text subtitle = CreateText("Chinese Subtitle", rt, "雷霆战机 · 星域突围", cjkFont, 54, Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -300f), new Vector2(800f, 76f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(subtitle, new Color(0.04f, 0.05f, 0.16f, 0.95f), 3f, -4f);
            Text tagline = CreateText("Title Tagline", rt, "RISE  //  STRIKE  //  RECLAIM THE STARS", uiFont, 23, new Color(0.67f, 0.86f, 1f, 0.95f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -386f), new Vector2(1200f, 34f), TextAnchor.MiddleCenter);
            AddShadow(tagline, new Color(0f, 0f, 0f, 0.55f), 2f, -2f);

            Image halo = CreateImage("Hero Halo", rt, new Color(0.16f, 0.48f, 1f, 0.30f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(560f, 560f), ProceduralArt.Glow);
            halo.raycastTarget = false;
            Image enemyLeft = CreateImage("Background Scout", rt, new Color(1f, 0.64f, 0.50f, 0.34f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-415f, -50f), new Vector2(148f, 134f), Resources.Load<Sprite>("Sprites/Enemy_Scout"));
            enemyLeft.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -14f);
            enemyLeft.preserveAspect = true;
            Image enemyRight = CreateImage("Background Saucer", rt, new Color(1f, 0.62f, 0.54f, 0.32f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(420f, -40f), new Vector2(118f, 118f), Resources.Load<Sprite>("Sprites/Enemy_Elite"));
            enemyRight.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 12f);
            enemyRight.preserveAspect = true;
            Image ship = CreateImage("Title Hero Fighter", rt, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(340f, 258f), Resources.Load<Sprite>("Sprites/Player_Fighter"));
            ship.preserveAspect = true;
            titleShipRect = ship.rectTransform;
            Image heroFlame = CreateImage("Hero Engine Glow", rt, new Color(0.35f, 0.72f, 1f, 0.72f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -175f), new Vector2(96f, 72f), ProceduralArt.Glow);
            heroFlame.rectTransform.SetAsFirstSibling();
            ship.transform.SetAsLastSibling();

            titleBlink = CreateText("Title Call To Action", rt, "PRESS  SPACE  /  ENTER  TO  LAUNCH", uiFont, 33, Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -746f), new Vector2(1400f, 52f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(titleBlink, new Color(0f, 0f, 0f, 0.85f), 3f, -3f);
            Text prompt = CreateText("Title Prompt", rt, "按 空格 / 回车 开始任务   ·   WASD / 方向键 移动   ·   自动开火", cjkFont, 28, new Color(0.78f, 0.92f, 1f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -806f), new Vector2(1500f, 40f), TextAnchor.MiddleCenter);
            AddShadow(prompt, new Color(0f, 0f, 0f, 0.75f), 2f, -2f);
            Text aid = CreateText("Title Controls Aid", rt, "鼠标左键拖动战机   ·   ESC / P 暂停   ·   R 随时重启", cjkFont, 22, Slate, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -852f), new Vector2(1400f, 34f), TextAnchor.MiddleCenter);
            AddShadow(aid, new Color(0f, 0f, 0f, 0.65f), 2f, -2f);
            Text credit = CreateText("Title Credit", rt, "ART + SOUND: KENNEY.NL (CC0)   //   ORIGINAL SYNTH SCORE   //   BUILT FOR UNITY 6 URP", uiFont, 18, new Color(0.49f, 0.61f, 0.80f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1500f, 28f), TextAnchor.MiddleCenter);
        }

        private void BuildPause(Transform parent)
        {
            RectTransform rt = CreateStretchRect("Pause Screen", parent);
            pauseGroup = rt.gameObject.AddComponent<CanvasGroup>();
            pauseGroup.alpha = 0f;
            pauseGroup.interactable = false;
            pauseGroup.blocksRaycasts = false;
            CreateStretchImage("Pause Shade", rt, null, new Color(0.004f, 0.008f, 0.025f, 0.76f));
            CreateImage("Pause Panel", rt, new Color(0.032f, 0.060f, 0.14f, 0.94f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860f, 370f));
            CreateImage("Pause Top Line", rt, new Color(0.36f, 0.80f, 1f, 0.62f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 184f), new Vector2(860f, 3f));
            CreateImage("Pause Bottom Line", rt, new Color(0.36f, 0.80f, 1f, 0.30f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -184f), new Vector2(860f, 2f));
            Text title = CreateText("Pause Title", rt, "PAUSED", uiFont, 86, UiWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(800f, 110f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddOutline(title, new Color(0.10f, 0.35f, 0.9f, 0.9f), 3f);
            Text sub = CreateText("Pause Subtitle", rt, "战机待命", cjkFont, 38, Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(600f, 54f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(sub, new Color(0f, 0f, 0f, 0.65f), 2f, -2f);
            Text prompt = CreateText("Pause Prompt", rt, "[ ESC / P ]  继续战斗        [ R ]  重新开始", cjkFont, 27, Cyan, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -92f), new Vector2(800f, 44f), TextAnchor.MiddleCenter);
            AddShadow(prompt, new Color(0f, 0f, 0f, 0.65f), 2f, -2f);
            CreateText("Pause Audio Hint", rt, "M  音频开关", cjkFont, 22, Slate, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -138f), new Vector2(700f, 34f), TextAnchor.MiddleCenter);
        }

        private void BuildResult(Transform parent)
        {
            RectTransform rt = CreateStretchRect("Result Screen", parent);
            resultGroup = rt.gameObject.AddComponent<CanvasGroup>();
            resultGroup.alpha = 0f;
            resultGroup.interactable = false;
            resultGroup.blocksRaycasts = false;
            CreateStretchImage("Result Shade", rt, null, new Color(0.004f, 0.008f, 0.028f, 0.80f));
            CreateImage("Result Panel", rt, new Color(0.022f, 0.044f, 0.10f, 0.92f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1120f, 650f));
            CreateImage("Result Top Accent", rt, new Color(0.40f, 0.86f, 1f, 0.66f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 324f), new Vector2(1120f, 3f));
            CreateImage("Result Bottom Accent", rt, new Color(0.40f, 0.86f, 1f, 0.30f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -324f), new Vector2(1120f, 2f));
            resultTitle = CreateText("Result Title", rt, "MISSION FAILED", uiFont, 88, UiWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 208f), new Vector2(1500f, 120f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddOutline(resultTitle, new Color(0.10f, 0.32f, 0.85f, 0.9f), 3f);
            AddShadow(resultTitle, new Color(0f, 0f, 0f, 0.8f), 4f, -5f);
            resultSub = CreateText("Result Subtitle", rt, "战机坠毁 · 但星域仍在等待英雄", cjkFont, 36, Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 122f), new Vector2(1050f, 56f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(resultSub, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);
            CreateImage("Result Divider", rt, new Color(0.35f, 0.74f, 1f, 0.45f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 78f), new Vector2(760f, 2f));
            resultStats = CreateText("Result Stats", rt, string.Empty, uiFont, 30, UiWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 12f), new Vector2(1020f, 120f), TextAnchor.MiddleCenter);
            resultStats.lineSpacing = 1.35f;
            AddShadow(resultStats, new Color(0f, 0f, 0f, 0.6f), 2f, -2f);
            resultPrompt = CreateText("Result Prompt", rt, "按 ENTER / R 再次出击", cjkFont, 31, Cyan, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -112f), new Vector2(1000f, 48f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(resultPrompt, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);
            Text foot = CreateText("Result Footer", rt, "[ ENTER / R ]   RETURN TO THE FIGHT", uiFont, 21, Slate, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -180f), new Vector2(1000f, 32f), TextAnchor.MiddleCenter);
            AddShadow(foot, new Color(0f, 0f, 0f, 0.7f), 2f, -2f);
        }

        private void BuildWarning(Transform parent)
        {
            RectTransform rt = CreateRect("Boss Warning", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 34f), new Vector2(1700f, 350f));
            warningRoot = rt.gameObject;
            Image bg = rt.gameObject.AddComponent<Image>();
            bg.color = new Color(0.24f, 0.02f, 0.035f, 0.42f);
            bg.raycastTarget = false;
            CreateImage("Warning Top Rule", rt, new Color(1f, 0.28f, 0.24f, 0.85f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(1700f, 4f));
            CreateImage("Warning Bottom Rule", rt, new Color(1f, 0.28f, 0.24f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(1700f, 4f));
            warningMain = CreateText("Warning Main", rt, "WARNING", uiFont, 160, new Color(1f, 0.28f, 0.23f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 36f), new Vector2(1650f, 180f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(warningMain, new Color(0.14f, 0f, 0.04f, 0.95f), 5f, -5f);
            warningSub = CreateText("Warning Subtitle", rt, "MASSIVE ENERGY SIGNAL DETECTED   //   大型能量反应接近中", cjkFont, 30, new Color(1f, 0.72f, 0.58f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -88f), new Vector2(1650f, 56f), TextAnchor.MiddleCenter, FontStyle.Bold);
            AddShadow(warningSub, new Color(0f, 0f, 0f, 0.8f), 2f, -2f);
            warningRoot.SetActive(false);
        }

        public void SetStageLabel(string text)
        {
            if (stageText != null) stageText.text = text;
        }

        public void ShowToast(string message, float duration, Color color)
        {
            toastDuration = Mathf.Max(0.1f, duration);
            toastTimer = toastDuration;
            toastColor = color;
            if (toastText != null)
            {
                toastText.text = message;
                toastText.color = new Color(color.r, color.g, color.b, 0f);
            }
        }

        private void SetWarningVisible(bool visible)
        {
            if (warningRoot != null) warningRoot.SetActive(visible);
        }

        private void SetWarningPulse(float time)
        {
            if (warningMain == null) return;
            float alpha = 0.28f + 0.72f * Mathf.Abs(Mathf.Sin(time * 6.2f));
            warningMain.color = new Color(1f, 0.28f, 0.23f, alpha);
            warningSub.color = new Color(1f, 0.72f, 0.58f, 0.55f + 0.45f * alpha);
        }

        private void PopulateResult(bool victory)
        {
            if (resultTitle == null) return;
            resultTitle.text = victory ? "MISSION COMPLETE" : "MISSION FAILED";
            resultTitle.color = victory ? new Color(1f, 0.91f, 0.62f, 1f) : new Color(1f, 0.39f, 0.36f, 1f);
            resultSub.text = victory ? "欧米伽无畏舰已被摧毁  ·  星域重归宁静" : "战机坠毁  ·  但星域仍在等待英雄";
            resultSub.color = victory ? Gold : new Color(1f, 0.66f, 0.55f, 1f);
            resultPrompt.text = victory ? "按 ENTER / R  再次出击" : "按 ENTER / R  重新起飞";
            resultStats.text = "<color=#7FE7FF>FINAL SCORE</color>   <color=#FFD36B>" + Score.ToString("0000000") + "</color>\n<color=#AFC6E8>MAX CHAIN</color>   x" + MaxCombo.ToString("00") + "        <color=#AFC6E8>BEST RECORD</color>   " + Mathf.Max(HighScore, Score).ToString("0000000");
        }

        public void UpdateHudNow()
        {
            RefreshHudValues(0f, true);
        }

        private void RefreshHudValues(float dt, bool snap)
        {
            if (scoreText == null) return;
            scoreText.text = Score.ToString("0000000");
            bestText.text = "BEST  " + Mathf.Max(HighScore, Score).ToString("0000000");
            if (Combo > 1)
            {
                comboText.text = "CHAIN x" + Combo.ToString("00");
                comboText.color = new Color(Gold.r, Gold.g, Gold.b, 0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 10f));
            }
            else
            {
                comboText.color = new Color(Gold.r, Gold.g, Gold.b, 0f);
            }
            if (lifeIcons != null)
            {
                for (int i = 0; i < lifeIcons.Length; i++)
                {
                    if (lifeIcons[i] != null) lifeIcons[i].color = i < Lives ? Color.white : new Color(0.35f, 0.48f, 0.68f, 0.22f);
                }
            }
            weaponText.text = "WEAPON  LV." + Mathf.Clamp(WeaponLevel, 1, 5);
            weaponText.color = WeaponLevel >= 5 ? new Color(1f, 0.66f, 0.36f, 1f) : Gold;
            if (ShieldCharges > 0)
            {
                shieldText.text = "SHIELD  x" + ShieldCharges;
                shieldText.color = Cyan;
            }
            else
            {
                shieldText.text = "SHIELD  --";
                shieldText.color = Slate;
            }
            float target = BossSpawned ? 1f : Mathf.Clamp01(StageTime / 41.5f) * 0.985f;
            if (progressFill != null)
            {
                progressFill.fillAmount = snap ? target : Mathf.MoveTowards(progressFill.fillAmount, target, dt * 0.32f);
            }
            bool showBoss = Boss != null && State == GameState.Playing;
            if (bossBarRoot != null && bossBarRoot.activeSelf != showBoss) bossBarRoot.SetActive(showBoss);
            if (showBoss)
            {
                float healthTarget = Boss.HealthFraction;
                bossFill.fillAmount = snap ? healthTarget : Mathf.MoveTowards(bossFill.fillAmount, healthTarget, dt * 0.9f);
                bossLabel.text = Boss.Phase == 1 ? "OMEGA DREADNOUGHT  //  PHASE I" : Boss.Phase == 2 ? "OMEGA DREADNOUGHT  //  PHASE II" : "OMEGA DREADNOUGHT  //  FINAL PHASE";
                bossFill.color = Boss.Phase == 1 ? new Color(1f, 0.32f, 0.26f, 1f) : Boss.Phase == 2 ? new Color(1f, 0.55f, 0.22f, 1f) : new Color(1f, 0.80f, 0.27f, 1f);
            }
        }

        private void UpdateUI(float unscaledDt)
        {
            if (titleGroup != null)
            {
                titleGroup.alpha = Mathf.MoveTowards(titleGroup.alpha, State == GameState.Title ? 1f : 0f, unscaledDt * 4.5f);
                hudGroup.alpha = Mathf.MoveTowards(hudGroup.alpha, (State == GameState.Playing || State == GameState.Paused) ? 1f : 0f, unscaledDt * 7f);
                pauseGroup.alpha = Mathf.MoveTowards(pauseGroup.alpha, State == GameState.Paused ? 1f : 0f, unscaledDt * 9f);
                resultGroup.alpha = Mathf.MoveTowards(resultGroup.alpha, (State == GameState.Victory || State == GameState.GameOver) ? 1f : 0f, unscaledDt * 4.5f);
            }
            if (warningRoot != null && warningRoot.activeSelf && State != GameState.Playing) warningRoot.SetActive(false);

            if (titleShipRect != null && titleGroup.alpha > 0.001f)
            {
                float t = Time.unscaledTime;
                titleShipRect.anchoredPosition = new Vector2(0f, -30f + Mathf.Sin(t * 1.9f) * 12f);
                titleShipRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.3f) * 2.4f);
            }
            if (titleBlink != null)
            {
                float a = 0.55f + 0.45f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.3f));
                titleBlink.color = new Color(Gold.r, Gold.g, Gold.b, a);
            }

            if (toastText != null)
            {
                if (toastTimer > 0f)
                {
                    toastTimer = Mathf.Max(0f, toastTimer - unscaledDt);
                    float elapsed = toastDuration - toastTimer;
                    float a = Mathf.Clamp01(elapsed / 0.14f) * Mathf.Clamp01(toastTimer / 0.35f);
                    toastText.color = new Color(toastColor.r, toastColor.g, toastColor.b, a);
                }
                else
                {
                    toastText.color = new Color(toastColor.r, toastColor.g, toastColor.b, 0f);
                }
            }
            RefreshHudValues(unscaledDt, false);
        }
    }
}
