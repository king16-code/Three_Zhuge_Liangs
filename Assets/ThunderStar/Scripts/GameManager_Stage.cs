using System.Collections;
using UnityEngine;

namespace ThunderStar
{
    public partial class GameManager
    {
        private IEnumerator StageRoutine()
        {
            yield return new WaitForSeconds(0.55f);
            if (State != GameState.Playing) yield break;

            // Wave 1 — arrowhead scouts, then a fast flanking sweep.
            WaveIndex = 1;
            float[] arrow = { 0f, -2.4f, 2.4f, -4.8f, 4.8f };
            for (int i = 0; i < arrow.Length; i++)
            {
                SpawnEnemy(EnemyKind.Scout, arrow[i], 7.45f + Mathf.Abs(arrow[i]) * 0.085f, 0f);
                yield return new WaitForSeconds(0.11f);
            }
            yield return new WaitForSeconds(1.05f);
            float[] sweep = { -5.8f, 5.8f, -4.2f, 4.2f };
            for (int i = 0; i < sweep.Length; i++)
            {
                SpawnEnemy(EnemyKind.Scout, sweep[i], 7.5f, 0f);
                yield return new WaitForSeconds(0.18f);
            }
            yield return new WaitForSeconds(1.95f);
            if (State != GameState.Playing) yield break;

            // Wave 2 — three striders hold formation and fire aimed fans.
            WaveIndex = 2;
            SetStageLabel("SECTOR 01 // ASTEROID VEIL");
            SpawnEnemy(EnemyKind.Striker, -3.9f, 7.5f, 2.95f);
            yield return new WaitForSeconds(0.15f);
            SpawnEnemy(EnemyKind.Striker, 0f, 7.5f, 3.9f);
            yield return new WaitForSeconds(0.15f);
            SpawnEnemy(EnemyKind.Striker, 3.9f, 7.5f, 2.95f);
            yield return new WaitForSeconds(2.75f);
            if (State != GameState.Playing) yield break;

            // Wave 3 — pincer scouts with a striker pair behind them.
            WaveIndex = 3;
            float[] pincer = { -5.2f, -1.8f, 1.8f, 5.2f };
            for (int i = 0; i < pincer.Length; i++)
            {
                SpawnEnemy(EnemyKind.Scout, pincer[i], 7.4f + (i % 2) * 0.28f, 0f);
                yield return new WaitForSeconds(0.16f);
            }
            SpawnEnemy(EnemyKind.Striker, -2.8f, 7.6f, 3.45f);
            yield return new WaitForSeconds(0.18f);
            SpawnEnemy(EnemyKind.Striker, 2.8f, 7.6f, 3.45f);
            yield return new WaitForSeconds(2.65f);
            if (State != GameState.Playing) yield break;

            // Wave 4 — twin heavy cruisers with a light escort.
            WaveIndex = 4;
            SetStageLabel("SECTOR 01 // BROKEN BELT");
            SpawnEnemy(EnemyKind.Tank, -3.0f, 7.5f, 3.18f);
            yield return new WaitForSeconds(0.25f);
            SpawnEnemy(EnemyKind.Tank, 3.0f, 7.5f, 3.18f);
            yield return new WaitForSeconds(0.8f);
            SpawnEnemy(EnemyKind.Scout, -5.7f, 7.5f, 0f);
            yield return new WaitForSeconds(0.14f);
            SpawnEnemy(EnemyKind.Scout, 5.7f, 7.5f, 0f);
            yield return new WaitForSeconds(4.25f);
            if (State != GameState.Playing) yield break;

            // Wave 5 — first saucer elite, escorts keep the player moving.
            WaveIndex = 5;
            SpawnEnemy(EnemyKind.Elite, -0.3f, 7.65f, 4.10f);
            yield return new WaitForSeconds(0.7f);
            float[] escort = { -5.6f, -4.2f, 5.6f, 4.2f };
            for (int i = 0; i < escort.Length; i++)
            {
                SpawnEnemy(EnemyKind.Scout, escort[i], 7.5f, 0f);
                yield return new WaitForSeconds(0.17f);
            }
            yield return new WaitForSeconds(4.35f);
            if (State != GameState.Playing) yield break;

            // Wave 6 — four strikers on a rolling stair formation.
            WaveIndex = 6;
            SetStageLabel("SECTOR 01 // STORM GATE");
            float[] stairs = { -4.9f, -1.65f, 1.65f, 4.9f };
            float[] heights = { 2.72f, 3.72f, 2.72f, 3.72f };
            for (int i = 0; i < stairs.Length; i++)
            {
                SpawnEnemy(EnemyKind.Striker, stairs[i], 7.5f, heights[i]);
                yield return new WaitForSeconds(0.18f);
            }
            yield return new WaitForSeconds(3.1f);
            if (State != GameState.Playing) yield break;

            // Wave 7 — heavy pincer supported by a second saucer.
            WaveIndex = 7;
            SpawnEnemy(EnemyKind.Tank, -3.35f, 7.5f, 3.05f);
            yield return new WaitForSeconds(0.45f);
            SpawnEnemy(EnemyKind.Tank, 3.35f, 7.5f, 3.05f);
            yield return new WaitForSeconds(0.5f);
            SpawnEnemy(EnemyKind.Elite, 0f, 7.6f, 4.25f);
            yield return new WaitForSeconds(4.2f);
            if (State != GameState.Playing) yield break;

            // Wave 8 — the final swarm before the OMEGA signal.
            WaveIndex = 8;
            SetStageLabel("SECTOR 01 // OMEGA APPROACH");
            float[] swarm = { -5.6f, -3.6f, 3.6f, 5.6f, -1.2f, 1.2f };
            for (int i = 0; i < swarm.Length; i++)
            {
                SpawnEnemy(EnemyKind.Scout, swarm[i], 7.5f + (i % 2) * 0.22f, 0f);
                yield return new WaitForSeconds(0.13f);
            }
            SpawnEnemy(EnemyKind.Striker, -2.2f, 7.5f, 3.15f);
            yield return new WaitForSeconds(0.16f);
            SpawnEnemy(EnemyKind.Striker, 2.2f, 7.5f, 3.15f);
            yield return new WaitForSeconds(3.25f);
            if (State != GameState.Playing) yield break;

            yield return new WaitForSeconds(1.9f);
            if (State != GameState.Playing) yield break;

            // The huge energy signature warning.
            SetStageLabel("WARNING // OMEGA SIGNAL");
            ShowToast("侦测到超大型能量反应", 2.8f, new Color(1f, 0.41f, 0.32f, 1f));
            SetWarningVisible(true);
            float warningTime = 0f;
            float beepTimer = 0f;
            while (warningTime < 3.1f)
            {
                float dt = Time.deltaTime;
                warningTime += dt;
                beepTimer -= dt;
                SetWarningPulse(warningTime);
                if (beepTimer <= 0f)
                {
                    beepTimer = 0.72f;
                    if (Audio != null) Audio.PlayZap();
                }
                yield return null;
            }
            SetWarningVisible(false);
            if (State == GameState.Playing) SpawnBoss();
            stageRoutine = null;
        }

        private void SpawnBoss()
        {
            if (Boss != null) return;
            // The regular squadron retreats when the dreadnought arrives; the boss fight stays readable.
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                if (enemy != null)
                {
                    enemy.alive = false;
                    Destroy(enemy.gameObject);
                }
            }
            enemies.Clear();
            ClearEnemyShots();
            BossSpawned = true;
            WaveIndex = 10;
            GameObject go = new GameObject("OMEGA Dreadnought");
            go.transform.SetParent(runtimeRoot, false);
            Boss = go.AddComponent<BossController>();
            Boss.Init(this);
            SetStageLabel("SECTOR 01 // OMEGA CORE");
            ShowToast("OMEGA DREADNOUGHT  //  ENGAGE", 2.2f, new Color(1f, 0.50f, 0.33f, 1f));
        }

        public void OnBossDefeated(BossController boss)
        {
            if (State != GameState.Playing || VictoryPending) return;
            VictoryPending = true;
            InvulnerableTimer = 10f;
            AddScore(50000);
            ClearEnemyShots();
            if (stageRoutine != null)
            {
                StopCoroutine(stageRoutine);
                stageRoutine = null;
            }
            if (Audio != null) Audio.PlayExplosion(2.3f);
            if (boss != null) Explode(boss.transform.position, 2.6f, new Color(1f, 0.46f, 0.22f));
            Shake(0.78f, 0.6f);
            ShowToast("OMEGA DREADNOUGHT  //  DESTROYED  +50000", 2.1f, Gold);
            if (victoryRoutine != null) StopCoroutine(victoryRoutine);
            victoryRoutine = StartCoroutine(BossDestructionRoutine(boss));
        }

        private IEnumerator BossDestructionRoutine(BossController boss)
        {
            float elapsed = 0f;
            float nextBoom = 0f;
            while (elapsed < 2.0f)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                nextBoom -= dt;
                if (nextBoom <= 0f && boss != null)
                {
                    nextBoom = 0.16f;
                    Vector3 jitter = new Vector3(Random.Range(-2.8f, 2.8f), Random.Range(-1.25f, 1.25f), 0f);
                    Vector3 pos = boss.transform.position + jitter;
                    Color c = Random.value < 0.5f ? new Color(1f, 0.50f, 0.24f) : new Color(0.46f, 0.80f, 1f);
                    Explode(pos, Random.Range(0.8f, 1.55f), c);
                    if (Audio != null) Audio.PlayExplosion(0.8f);
                    Shake(0.24f, 0.14f);
                }
                yield return null;
            }
            if (boss != null)
            {
                Vector3 center = boss.transform.position;
                Explode(center, 3.4f, new Color(1f, 0.64f, 0.28f));
                Explode(center + Vector3.right * 0.8f, 2.0f, new Color(0.52f, 0.86f, 1f));
                if (Audio != null) Audio.PlayExplosion(2.4f);
                Shake(0.92f, 0.55f);
                Destroy(boss.gameObject);
                Boss = null;
            }
            VictoryPending = false;
            victoryRoutine = null;
            FinishRun(true);
        }
    }
}
