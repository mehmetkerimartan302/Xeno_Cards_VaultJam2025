using UnityEngine;
using System.Collections;

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance;
    
    [Header("Combat Settings")]
    public float attackDelay = 0.5f;
    public float clashDistance = 1.5f;
    public float clashSpeed = 1.5f;
    public float shakeDuration = 0.4f;
    public float shakeIntensity = 0.08f;

    void Awake()
    {
        Instance = this;
    }

    public void ResolveCombat()
    {
        StartCoroutine(CombatSequence());
    }

    IEnumerator CombatSequence()
    {
        var playerCells = BoardManager.Instance.GetPlayerCells();
        var enemyCells = BoardManager.Instance.GetEnemyCells();

        foreach (var cell in enemyCells)
        {
            if (cell.HasCharacter())
                CellVisualManager.Instance.RevealCard(cell);
        }
        
        CameraRig.Instance?.FocusCombat();
        yield return new WaitForSeconds(0.6f);
        yield return StartCoroutine(ConsolidateAllStats(playerCells, enemyCells));
        
        int playerSlotWins = 0;
        int enemySlotWins = 0;
        int totalPlayerDamage = 0;
        int totalEnemyDamage = 0;
        
        for (int col = 0; col < 3; col++)
        {
            BoardCell playerCell = playerCells[col];
            BoardCell enemyCell = enemyCells[col];
            
            if (playerCell.HasCharacter() && enemyCell.HasCharacter())
            {
                Transform playerCard = GetCardVisual(playerCell);
                Transform enemyCard = GetCardVisual(enemyCell);
                
                CameraRig.Instance?.FocusLane(col);
                yield return new WaitForSeconds(0.25f);

                int playerDamage = playerCell.GetAttackPower(out bool playerCrit);
                int enemyDamage = enemyCell.GetAttackPower(out bool enemyCrit);

                totalPlayerDamage += playerDamage;
                totalEnemyDamage += enemyDamage;

                bool playerFirst = playerCell.placedCharacter.HasFirstStrike && !enemyCell.placedCharacter.HasFirstStrike;
                bool enemyFirst = enemyCell.placedCharacter.HasFirstStrike && !playerCell.placedCharacter.HasFirstStrike;

                if (playerCrit) ShowCombatText(enemyCell, "CRIT!", GameStyle.AttackColor);
                if (enemyCrit) ShowCombatText(playerCell, "CRIT!", GameStyle.AttackColor);
                if (playerCrit || enemyCrit) StartCoroutine(HitStop(0.15f));

                bool bothVisible = playerCard != null && enemyCard != null;
                bool resolvedByLunges = false;

                if ((playerFirst || enemyFirst) && bothVisible)
                {
                    // First strike plays out as two separate attacks: the striker lunges alone,
                    // and the target only answers if it survived the hit.
                    BoardCell striker = playerFirst ? playerCell : enemyCell;
                    BoardCell target = playerFirst ? enemyCell : playerCell;
                    Transform strikerCard = playerFirst ? playerCard : enemyCard;
                    Transform targetCard = playerFirst ? enemyCard : playerCard;
                    int strikerDamage = playerFirst ? playerDamage : enemyDamage;
                    int targetDamage = playerFirst ? enemyDamage : playerDamage;

                    ShowCombatText(striker, "FIRST STRIKE!", GameStyle.Accent);
                    yield return StartCoroutine(LungeAnimation(strikerCard, targetCard, () => target.TakeDamage(strikerDamage)));

                    if (target.HasCharacter())
                    {
                        yield return new WaitForSeconds(0.15f);
                        yield return StartCoroutine(LungeAnimation(targetCard, strikerCard, () => striker.TakeDamage(targetDamage)));
                    }
                    resolvedByLunges = true;
                }
                else
                {
                    if (bothVisible)
                        yield return StartCoroutine(ClashAnimation(playerCard, enemyCard));

                    if (playerFirst)
                    {
                        enemyCell.TakeDamage(playerDamage);
                        if (enemyCell.HasCharacter())
                            playerCell.TakeDamage(enemyDamage);
                    }
                    else if (enemyFirst)
                    {
                        playerCell.TakeDamage(enemyDamage);
                        if (playerCell.HasCharacter())
                            enemyCell.TakeDamage(playerDamage);
                    }
                    else
                    {
                        enemyCell.TakeDamage(playerDamage);
                        playerCell.TakeDamage(enemyDamage);
                    }
                }

                bool playerDied = playerCell.currentHealth <= 0;
                bool enemyDied = enemyCell.currentHealth <= 0;
                
                if (enemyDied && !playerDied)
                    playerSlotWins++;
                else if (playerDied && !enemyDied)
                    enemySlotWins++;
                
                if (bothVisible)
                {
                    // In first-strike lanes the knockback of each lunge already showed who got hit.
                    if (!resolvedByLunges && (enemyDamage > playerDamage || playerDied))
                        StartCoroutine(ShakeAnimation(playerCard));
                    if (!resolvedByLunges && (playerDamage > enemyDamage || enemyDied))
                        StartCoroutine(ShakeAnimation(enemyCard));
                    if (!resolvedByLunges && enemyDamage == playerDamage && !playerDied && !enemyDied)
                    {
                        StartCoroutine(ShakeAnimation(playerCard));
                        StartCoroutine(ShakeAnimation(enemyCard));
                    }
                    
                    yield return new WaitForSeconds(shakeDuration);
                    
                    if (playerDied && playerCard != null)
                        StartCoroutine(DestroyCardAnimation(playerCard));
                    if (enemyDied && enemyCard != null)
                        StartCoroutine(DestroyCardAnimation(enemyCard));
                    
                    if (playerDied || enemyDied)
                        yield return new WaitForSeconds(0.6f);
                }
                
                yield return new WaitForSeconds(attackDelay);
            }
            else if (playerCell.HasCharacter() && !enemyCell.HasCharacter())
            {
                playerSlotWins++;
                totalPlayerDamage += playerCell.GetAttackPower();
            }
            else if (!playerCell.HasCharacter() && enemyCell.HasCharacter())
            {
                enemySlotWins++;
                totalEnemyDamage += enemyCell.GetAttackPower();
            }
        }
        
        DetermineRoundWinner(playerSlotWins, enemySlotWins, totalPlayerDamage, totalEnemyDamage);
        CameraRig.Instance?.ReturnHome();

        yield return new WaitForSeconds(0.5f);
        GameManager.Instance.OnCombatEnd();
    }
    
    void SpawnShatterBurst(Vector3 position)
    {
        Fx.Sparks(position, 36, 1.2f, 3f, 0.06f, 0.16f, GameStyle.Accent, GameStyle.SpellFrame, 0.5f, 0.4f, 0.8f, false);
        Fx.Glow(position, GameStyle.SpellFrame, 0.9f);
    }

    // Neon impact: streaking sparks, a soft glow, an expanding energy ring and a flash of light.
    void SpawnImpact(Vector3 position)
    {
        Fx.Sparks(position, 55, 4f, 9f, 0.05f, 0.1f, GameStyle.Accent, new Color(0.3f, 0.6f, 1f), 0.6f, 0.18f, 0.45f, true);
        Fx.Glow(position, new Color(0.35f, 0.85f, 1f), 1.4f);
        Fx.Ring(position, new Color(0.4f, 0.95f, 1f), 2.4f);
        StartCoroutine(ImpactFlash(position));
    }

    IEnumerator ImpactFlash(Vector3 position)
    {
        GameObject lightObj = new GameObject("ImpactFlash");
        lightObj.transform.position = position;
        Light flash = lightObj.AddComponent<Light>();
        flash.type = LightType.Point;
        flash.color = new Color(0.3f, 0.85f, 1f);
        flash.range = 5f;
        flash.shadows = LightShadows.None;

        float duration = 0.3f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            flash.intensity = Mathf.Lerp(12f, 0f, t / duration);
            yield return null;
        }
        Destroy(lightObj);
    }

    void ShowCombatText(BoardCell cell, string message, Color color)
    {
        CellVisualManager.Instance?.SpawnTextPopup(cell.transform.position + Vector3.up * 0.6f, message, color);
    }

    IEnumerator HitStop(float duration)
    {
        float previousScale = Time.timeScale;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        if (Time.timeScale == 0.05f)
            Time.timeScale = previousScale;
    }

    void DetermineRoundWinner(int playerWins, int enemyWins, int playerDamage, int enemyDamage)
    {
        int playerScoreBefore = GameManager.Instance.playerScore;
        int enemyScoreBefore = GameManager.Instance.enemyScore;

        if (playerWins > enemyWins)
            GameManager.Instance.playerScore += 1;
        else if (enemyWins > playerWins)
            GameManager.Instance.enemyScore += 1;
        else
        {
            if (playerDamage > enemyDamage)
                GameManager.Instance.playerScore += 1;
            else if (enemyDamage > playerDamage)
                GameManager.Instance.enemyScore += 1;
            else
                GameManager.Instance.TriggerOvertime();
        }
        
        // Short verdict band so every round has a clear result moment.
        if (GameManager.Instance.playerScore > playerScoreBefore)
            StageBanner.Show("ROUND WON", $"YOU {GameManager.Instance.playerScore}  :  {GameManager.Instance.enemyScore} ALIEN", GameStyle.Accent, 0.9f);
        else if (GameManager.Instance.enemyScore > enemyScoreBefore)
            StageBanner.Show("ROUND LOST", $"YOU {GameManager.Instance.playerScore}  :  {GameManager.Instance.enemyScore} ALIEN", GameStyle.Danger, 0.9f);
        else
            StageBanner.Show("DRAW", "REPLAYING THE ROUND", GameStyle.TextLight, 0.9f);
    }

    Transform GetCardVisual(BoardCell cell)
    {
        foreach (Transform child in cell.transform)
        {
            if (child.name.StartsWith("Card_"))
                return child;
        }
        return null;
    }
    
    IEnumerator ConsolidateAllStats(BoardCell[] playerCells, BoardCell[] enemyCells)
    {
        var allCells = new System.Collections.Generic.List<BoardCell>();
        allCells.AddRange(playerCells);
        allCells.AddRange(enemyCells);
        
        foreach (var cell in allCells)
        {
            if (!cell.HasCharacter()) continue;
            
            foreach (Transform child in cell.transform)
            {
                if (child.name.StartsWith("StatsCanvas_"))
                {
                    var display = child.GetComponent<CardStatsDisplay>();
                    if (display != null)
                        StartCoroutine(display.ConsolidateStats());
                }
            }
        }
        
        yield return new WaitForSeconds(1.2f);
    }

    BoardCell FindOppositeCell(BoardCell cell)
    {
        if (BoardManager.Instance == null) return null;
        int oppositeRow = cell.isPlayerSide ? 1 : 0;
        return BoardManager.Instance.GetCell(oppositeRow, cell.column);
    }

    // One continuous motion: rise and pull back, dash into each other mid-air, then glide home.
    // The idle float scripts are paused so they don't fight the animation frame by frame.
    IEnumerator ClashAnimation(Transform card1, Transform card2)
    {
        SetIdleFloat(card1, false);
        SetIdleFloat(card2, false);

        Vector3 card1Start = card1.position;
        Vector3 card2Start = card2.position;
        Quaternion card1StartRot = card1.rotation;
        Quaternion card2StartRot = card2.rotation;
        Vector3 card1Scale = card1.localScale;
        Vector3 card2Scale = card2.localScale;
        Quaternion flatRotation = Quaternion.Euler(90, 0, 0);

        Vector3 direction = (card2Start - card1Start).normalized;
        float distance = Vector3.Distance(card1Start, card2Start);
        float lift = 0.45f;

        Vector3 card1Back = card1Start - direction * 0.45f + Vector3.up * lift;
        Vector3 card2Back = card2Start + direction * 0.45f + Vector3.up * lift;
        float strikeDist = distance / 2f + 0.15f;
        Vector3 card1Hit = card1Start + direction * strikeDist + Vector3.up * lift;
        Vector3 card2Hit = card2Start - direction * strikeDist + Vector3.up * lift;

        GameManager.Instance?.PlaySFX(ProceduralSfx.Whoosh);
        
        // Wind-up: ease out, so the cards decelerate into the top of the arc.
        yield return Animate(0.38f, t =>
        {
            float e = 1f - Mathf.Pow(1f - t, 3f);
            Pose(card1, Vector3.Lerp(card1Start, card1Back, e), Quaternion.Slerp(card1StartRot, flatRotation, e), card1Scale * (1f + 0.18f * e));
            Pose(card2, Vector3.Lerp(card2Start, card2Back, e), Quaternion.Slerp(card2StartRot, flatRotation, e), card2Scale * (1f + 0.18f * e));
        });

        // Strike: ease in, so they accelerate into the hit.
        yield return Animate(0.13f, t =>
        {
            float e = t * t;
            Pose(card1, Vector3.Lerp(card1Back, card1Hit, e), flatRotation, card1Scale * 1.18f);
            Pose(card2, Vector3.Lerp(card2Back, card2Hit, e), flatRotation, card2Scale * 1.18f);
        });

        // Use where the cards actually are at the moment of contact, pulled toward the camera
        // so the burst draws in front of the overlapping card faces instead of behind them.
        Vector3 contact = (card1.position + card2.position) * 0.5f;
        if (Camera.main != null)
            contact += (Camera.main.transform.position - contact).normalized * 0.35f;
        SpawnImpact(contact);
        GameManager.Instance?.PlaySFX(ProceduralSfx.Impact);
        StartCoroutine(ShakeCamera(0.3f, 0.12f));

        // Recoil: glide back down and turn upright in the same move.
        yield return Animate(0.45f, t =>
        {
            float e = 1f - Mathf.Pow(1f - t, 3f);
            Pose(card1, Vector3.Lerp(card1Hit, card1Start, e), Quaternion.Slerp(flatRotation, card1StartRot, e), Vector3.Lerp(card1Scale * 1.18f, card1Scale, e));
            Pose(card2, Vector3.Lerp(card2Hit, card2Start, e), Quaternion.Slerp(flatRotation, card2StartRot, e), Vector3.Lerp(card2Scale * 1.18f, card2Scale, e));
        });

        SetIdleFloat(card1, true);
        SetIdleFloat(card2, true);
    }

    // A single attacker leaps at a still target; the target is knocked back on contact and settles again.
    IEnumerator LungeAnimation(Transform attacker, Transform target, System.Action onHit)
    {
        SetIdleFloat(attacker, false);
        SetIdleFloat(target, false);

        Vector3 attackerStart = attacker.position;
        Vector3 targetStart = target.position;
        Quaternion attackerRot = attacker.rotation;
        Quaternion targetRot = target.rotation;
        Vector3 attackerScale = attacker.localScale;
        Quaternion flatRotation = Quaternion.Euler(90, 0, 0);

        Vector3 direction = (targetStart - attackerStart).normalized;
        float lift = 0.45f;
        Vector3 attackerBack = attackerStart - direction * 0.5f + Vector3.up * lift;
        Vector3 attackerHit = targetStart - direction * 0.35f + Vector3.up * lift * 0.5f;

        GameManager.Instance?.PlaySFX(ProceduralSfx.Whoosh);

        yield return Animate(0.32f, t =>
        {
            float e = 1f - Mathf.Pow(1f - t, 3f);
            Pose(attacker, Vector3.Lerp(attackerStart, attackerBack, e), Quaternion.Slerp(attackerRot, flatRotation, e), attackerScale * (1f + 0.2f * e));
        });

        yield return Animate(0.11f, t =>
        {
            Pose(attacker, Vector3.Lerp(attackerBack, attackerHit, t * t), flatRotation, attackerScale * 1.2f);
        });

        Vector3 contact = (attacker.position + target.position) * 0.5f;
        if (Camera.main != null)
            contact += (Camera.main.transform.position - contact).normalized * 0.35f;
        SpawnImpact(contact);
        GameManager.Instance?.PlaySFX(ProceduralSfx.Impact);
        StartCoroutine(ShakeCamera(0.3f, 0.12f));
        onHit?.Invoke();

        // Target gets shoved away and tipped back, then springs home while the attacker glides back.
        Vector3 knockOffset = direction * 0.45f + Vector3.up * 0.12f;
        Vector3 tiltAxis = Vector3.Cross(Vector3.up, direction);
        Vector3 attackerHitPos = attacker.position;
        yield return Animate(0.45f, t =>
        {
            float e = 1f - Mathf.Pow(1f - t, 3f);
            Pose(attacker, Vector3.Lerp(attackerHitPos, attackerStart, e), Quaternion.Slerp(flatRotation, attackerRot, e), Vector3.Lerp(attackerScale * 1.2f, attackerScale, e));

            float bump = Mathf.Sin(Mathf.Clamp01(t * 1.15f) * Mathf.PI);
            if (target != null)
            {
                target.SetPositionAndRotation(targetStart + knockOffset * bump,
                    Quaternion.AngleAxis(25f * bump, tiltAxis) * targetRot);
            }
        });

        if (target != null) target.SetPositionAndRotation(targetStart, targetRot);
        SetIdleFloat(attacker, true);
        SetIdleFloat(target, true);
    }

    IEnumerator Animate(float duration, System.Action<float> step)
    {
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            step(elapsed / duration);
            yield return null;
        }
        step(1f);
    }

    static void Pose(Transform card, Vector3 position, Quaternion rotation, Vector3 scale)
    {
        if (card == null) return;
        card.SetPositionAndRotation(position, rotation);
        card.localScale = scale;
    }

    static void SetIdleFloat(Transform card, bool enabled)
    {
        if (card == null) return;
        var floater = card.GetComponent<FloatingObject>();
        if (floater != null) floater.enabled = enabled;
    }

    IEnumerator ShakeCamera(float duration, float magnitude)
    {
        CameraRig.Instance?.Shake(duration, magnitude);
        yield break;
    }

    IEnumerator ShakeAnimation(Transform card)
    {
        if (card == null) yield break;
        
        if (GameManager.Instance != null)
            GameManager.Instance.PlaySFX(GameManager.Instance.collisionSfx);
            
        Vector3 originalPos = card.position;
        float elapsed = 0f;
        
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float x = originalPos.x + Random.Range(-shakeIntensity, shakeIntensity);
            float z = originalPos.z + Random.Range(-shakeIntensity, shakeIntensity);
            card.position = new Vector3(x, originalPos.y, z);
            yield return null;
        }
        
        card.position = originalPos;
    }

    IEnumerator DestroyCardAnimation(Transform card)
    {
        if (card == null) yield break;
        
        Vector3 originalScale = card.localScale;
        Quaternion originalRot = card.rotation;
        Quaternion flatRot = Quaternion.Euler(90, 0, 0);
        float duration = 0.5f;
        float elapsed = 0f;
        
        foreach (Transform child in card)
        {
            if (child.name.StartsWith("StatsCanvas_"))
                child.gameObject.SetActive(false);
        }
        
        SpawnShatterBurst(card.position);
        SetIdleFloat(card, false);

        SpriteRenderer spriteRenderer = card.GetComponentInChildren<SpriteRenderer>();
        Color originalColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        
        Vector3 originalPos = card.position;
        Vector3 targetPos = originalPos + Vector3.down * 0.5f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easeT = 1f - Mathf.Pow(1f - t, 3f);
            
            if (card != null)
            {
                card.localScale = Vector3.Lerp(originalScale, Vector3.zero, easeT);
                card.rotation = Quaternion.Slerp(originalRot, flatRot, easeT);
                card.position = Vector3.Lerp(originalPos, targetPos, easeT);
            }
            
            if (spriteRenderer != null)
            {
                Color newColor = originalColor;
                newColor.a = 1f - easeT;
                spriteRenderer.color = newColor;
            }
            
            yield return null;
        }
        
        if (card != null)
            Destroy(card.gameObject);
    }

    public void ApplySpell(SpellCard spell, BoardCell targetCell)
    {
        if (spell == null || targetCell == null) return;
        
        switch (spell.spellType)
        {
            case SpellType.Damage:
                if (targetCell.HasCharacter() && !targetCell.isPlayerSide)
                    DealSpellDamage(targetCell, spell.power);
                break;

            case SpellType.Heal:
                if (targetCell.HasCharacter() && targetCell.isPlayerSide)
                {
                    targetCell.currentHealth += spell.power;
                    Transform card = GetCardVisual(targetCell);
                    if (card != null)
                        StartCoroutine(BuffAnimation(card));
                }
                break;
                
            case SpellType.Buff:
                if (targetCell.HasCharacter() && targetCell.isPlayerSide)
                    targetCell.spellBonusDamage += spell.power;
                break;
                
            case SpellType.SoulSiphon:
                if (targetCell.HasCharacter() && targetCell.isPlayerSide)
                {
                    BoardCell enemyCell = FindOppositeCell(targetCell);
                    
                    if (enemyCell != null && enemyCell.HasCharacter())
                    {
                        enemyCell.spellBonusDamage -= spell.power;
                        targetCell.spellBonusDamage += spell.power;
                        
                        Transform playerCard = GetCardVisual(targetCell);
                        Transform enemyCardVisual = GetCardVisual(enemyCell);
                        
                        if (playerCard != null)
                            StartCoroutine(BuffAnimation(playerCard));
                        if (enemyCardVisual != null)
                            StartCoroutine(ShakeAnimation(enemyCardVisual));
                    }
                    else
                    {
                        targetCell.spellBonusDamage += spell.power;
                    }
                }
                break;
        }
    }

    public void DealSpellDamage(BoardCell targetCell, int damage)
    {
        if (targetCell == null || !targetCell.HasCharacter()) return;

        Transform card = GetCardVisual(targetCell);
        targetCell.TakeDamage(damage);

        if (targetCell.HasCharacter())
        {
            if (card != null)
                StartCoroutine(ShakeAnimation(card));
            return;
        }

        foreach (Transform child in targetCell.transform)
        {
            if (child.name.StartsWith("StatsCanvas_"))
                child.gameObject.SetActive(false);
        }

        if (card != null)
            StartCoroutine(DestroyCardAnimation(card));
    }

    IEnumerator BuffAnimation(Transform card)
    {
        if (card == null) yield break;
        
        if (GameManager.Instance != null)
            GameManager.Instance.PlaySFX(GameManager.Instance.augmentSfx);
            
        Vector3 originalScale = card.localScale;
        float duration = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = 1f + 0.2f * Mathf.Sin(t * Mathf.PI);
            card.localScale = originalScale * scale;
            yield return null;
        }
        
        card.localScale = originalScale;
    }
}

