using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerClickHandler
{
    private bool wasDragged;
    public CardData cardData;
    
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas canvas;
    private Vector3 startPosition;
    private Transform startParent;
    private BoardCell currentHighlightedCell;
    private GameObject bonusPreviewObj;
    
    private static readonly Color BIOME_COLOR = new Color(0.3f, 0.7f, 0.3f);
    private static readonly Color CHARACTER_COLOR = new Color(0.3f, 0.4f, 0.8f);
    private static readonly Color SPELL_COLOR = new Color(0.8f, 0.3f, 0.6f);

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        canvas = GetComponentInParent<Canvas>();
    }

    public void Setup(CardData data)
    {
        cardData = data;
        
        var image = GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            if (data.cardArt != null)
            {
                image.sprite = data.cardArt;
                image.color = Color.white;
            }
            else
            {
                if (data is BiomeCard)
                    image.color = BIOME_COLOR;
                else if (data is CharacterCard)
                    image.color = CHARACTER_COLOR;
                else if (data is SpellCard)
                    image.color = SPELL_COLOR;
            }
        }
        
        var allTexts = GetComponentsInChildren<TMPro.TextMeshProUGUI>();
        TMPro.TextMeshProUGUI atkText = null;
        TMPro.TextMeshProUGUI hpText = null;
        
        foreach (var t in allTexts)
        {
            if (t.gameObject.name == "AtkText") atkText = t;
            if (t.gameObject.name == "HpText") hpText = t;
        }
        
        var frame = GetComponent<UnityEngine.UI.Outline>();
        if (frame != null)
            frame.effectColor = GameStyle.FrameColor(data);
        
        foreach (var shadow in GetComponents<UnityEngine.UI.Shadow>())
        {
            if (shadow.GetType() != typeof(UnityEngine.UI.Shadow)) continue;
            Color edge = GameStyle.FrameColor(data) * 0.55f;
            edge.a = 1f;
            shadow.effectColor = edge;
        }
        
        Transform bar = transform.Find("StatBar");
        if (bar != null) bar.GetComponent<UnityEngine.UI.Image>().color = GameStyle.FrameColor(data);

        if (data is CharacterCard charCard)
        {
            SetBarText(atkText, $"{charCard.attack} ATK", GameStyle.AttackColor);
            SetBarText(hpText, $"{charCard.maxHealth} HP", GameStyle.HealthColor);
        }
        else if (data is SpellCard spellCard)
        {
            SetBarText(atkText, GetSpellDescription(spellCard), GameStyle.TextLight);
            if (atkText != null) atkText.alignment = TMPro.TextAlignmentOptions.Center;
            SetBarText(hpText, "", GameStyle.TextLight);
        }
        else if (data is BiomeCard biomeCard)
        {
            // One centered line: two left/right labels collided on the narrow card.
            string atk = $"<color=#{ColorUtility.ToHtmlStringRGB(biomeCard.attackBonus < 0 ? GameStyle.Danger : GameStyle.AttackColor)}>{biomeCard.attackBonus:+0;-0;0} ATK</color>";
            string def = $"<color=#{ColorUtility.ToHtmlStringRGB(biomeCard.defenseBonus < 0 ? GameStyle.Danger : GameStyle.DefenseColor)}>{biomeCard.defenseBonus:+0;-0;0} DEF</color>";
            SetBarText(atkText, atk + "   " + def, Color.white);
            if (atkText != null) { atkText.alignment = TMPro.TextAlignmentOptions.Center; atkText.fontSize = 22; }
            SetBarText(hpText, "", Color.white);
        }
    }

    void SetBarText(TMPro.TextMeshProUGUI text, string value, Color color)
    {
        if (text == null) return;
        text.text = GameStyle.BoldPlus(value);
        text.color = color;
    }
    
    string GetSpellDescription(SpellCard spell)
    {
        switch (spell.spellType)
        {
            case SpellType.Damage:
                return $"{spell.power} DMG";
            case SpellType.Heal:
                return $"+{spell.power} HP";
            case SpellType.Buff:
                return $"+{spell.power} ATK";
            case SpellType.SoulSiphon:
                return $"STEAL {spell.power} ATK";
            default:
                return spell.cardName;
        }
    }

    string GetSpellDescriptionLegacy(SpellCard spell)
    {
        switch (spell.spellType)
        {
            case SpellType.Damage:
                return $"-{spell.power} HP";
            case SpellType.Heal:
                return $"+{spell.power} HP";
            case SpellType.Buff:
                return $"+{spell.power} ATK";
            case SpellType.SoulSiphon:
                return $"STEAL {spell.power} ATK";
            default:
                return spell.cardName;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        wasDragged = false;
    }

    // A plain left click (no drag) opens the card's details, so spells can be read before casting.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || wasDragged || cardData == null) return;
        CardZoomManager.Instance?.ShowCard(cardData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        wasDragged = true;
        if (!CanDrag()) return;

        startPosition = rectTransform.anchoredPosition;
        startParent = transform.parent;
        currentHighlightedCell = null;
        
        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
        
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;

        BoardManager.Instance?.SetTargetHints(CanPlaceOnCell);
    }

    void RestoreTargetHints()
    {
        if (BoardManager.Instance == null) return;

        BoardManager.Instance.SetTargetHints(null);
        if (GameManager.Instance != null && GameManager.Instance.currentPhase == GamePhase.PlacingBiomes)
            BoardManager.Instance.HighlightPlayerCells(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!CanDrag()) return;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        UpdateHoverHighlight(eventData.position);
    }
    
    void UpdateHoverHighlight(Vector2 screenPosition)
    {
        if (Camera.main == null) return;
        
        if (currentHighlightedCell != null)
        {
            currentHighlightedCell.SetHighlight(false);
            currentHighlightedCell = null;
        }
        
        if (bonusPreviewObj != null)
        {
            Destroy(bonusPreviewObj);
            bonusPreviewObj = null;
        }
        
        BoardCell cell = FindTargetCell(screenPosition);
        if (cell != null)
        {
            cell.SetHighlight(true);
            currentHighlightedCell = cell;
            ShowBonusPreview(cell);
        }
    }
    
    // Exact raycast first; otherwise snap to the nearest valid cell on screen. Far, small targets
    // (the alien's row) are hard to hit precisely with a dragged card.
    BoardCell FindTargetCell(Vector2 screenPosition)
    {
        Camera cam = Camera.main;
        if (cam == null || BoardManager.Instance == null) return null;
        
        foreach (var hit in Physics.RaycastAll(cam.ScreenPointToRay(screenPosition), 100f))
        {
            BoardCell hitCell = hit.collider.GetComponentInParent<BoardCell>();
            if (hitCell != null && CanPlaceOnCell(hitCell))
                return hitCell;
        }
        
        BoardCell best = null;
        float bestDistance = Screen.height * 0.16f;
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                BoardCell cell = BoardManager.Instance.GetCell(row, col);
                if (cell == null || !CanPlaceOnCell(cell)) continue;
                
                Vector3 anchor = cell.transform.position;
                foreach (Transform child in cell.transform)
                {
                    if (child.name.StartsWith("Card_")) { anchor = child.position; break; }
                }
                
                Vector3 screen = cam.WorldToScreenPoint(anchor);
                if (screen.z <= 0) continue;
                float distance = Vector2.Distance(screenPosition, screen);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = cell;
                }
            }
        }
        return best;
    }
    
    void ShowBonusPreview(BoardCell cell)
    {
        CharacterCard charCard = cardData as CharacterCard;
        BiomeCard biomeCard = cardData as BiomeCard;
        SpellCard spellCard = cardData as SpellCard;
        
        string bonusText = "";
        bool shouldShow = false;

        if (charCard != null && cell.HasBiome()) 
        {
            bonusText = GetBonusText(charCard, cell.placedBiome);
            shouldShow = !string.IsNullOrEmpty(bonusText);
        }
        else if (biomeCard != null && cell.HasCharacter())
        {
            charCard = cell.placedCharacter;
            bonusText = GetBonusText(charCard, biomeCard);
            shouldShow = !string.IsNullOrEmpty(bonusText);
        }
        else if (spellCard != null && cell.HasCharacter())
        {
            bonusText = GetSpellDescriptionLegacy(spellCard);
            shouldShow = true;
        }

        if (!shouldShow || string.IsNullOrEmpty(bonusText)) return;
        
        bonusPreviewObj = new GameObject("BonusPreview");
        bonusPreviewObj.transform.SetParent(transform);
        
        RectTransform previewRect = bonusPreviewObj.AddComponent<RectTransform>();
        previewRect.anchorMin = new Vector2(0.5f, 1f);
        previewRect.anchorMax = new Vector2(0.5f, 1f);
        previewRect.pivot = new Vector2(0.5f, 0f);
        previewRect.sizeDelta = new Vector2(230, 40);
        previewRect.anchoredPosition = new Vector2(0, 50);
        
        UnityEngine.UI.Image bg = bonusPreviewObj.AddComponent<UnityEngine.UI.Image>();
        bg.color = new Color(0, 0, 0, 0.8f);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(bonusPreviewObj.transform);
        
        TMPro.TextMeshProUGUI tmp = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.font = GameStyle.UIFont;
        // Each line gets its own color: penalties red, bonuses green.
        var lines = bonusText.Split('\n');
        for (int i = 0; i < lines.Length; i++)
            lines[i] = (lines[i].StartsWith("-") ? "<color=#FF4D4D>" : "<color=#33FF66>") + lines[i] + "</color>";
        tmp.text = GameStyle.BoldPlus(string.Join("\n", lines));
        tmp.fontSize = 26;
        tmp.alignment = TMPro.TextAlignmentOptions.Center;
        tmp.fontStyle = TMPro.FontStyles.Bold;
        tmp.richText = true;
        
        tmp.color = Color.white;
        tmp.faceColor = tmp.color;
        tmp.alpha = 1.0f;
        tmp.outlineColor = Color.black;
        tmp.outlineWidth = 0.15f;
        tmp.ForceMeshUpdate();
        previewRect.sizeDelta = new Vector2(230, tmp.preferredHeight + 16);
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
    }
    
    string GetBonusText(CharacterCard charCard, BiomeCard biome)
    {
        string result = "";
        BiomeType biomeType = biome.biomeType;

        if (biome.attackBonus != 0)
            result += $"{biome.attackBonus:+#;-#} ATK";
        if (biome.defenseBonus != 0)
            result += (result.Length > 0 ? "\n" : "") + $"{biome.defenseBonus:+#;-#} DEF";

        if (biomeType == charCard.preferredBiome)
        {
            switch (charCard.characterClass)
            {
                case CharacterClass.Archer:
                    result += (result.Length > 0 ? "\n" : "") + "+3 ATK!";
                    break;
                case CharacterClass.Barbarian:
                    result += (result.Length > 0 ? "\n" : "") + "+3 HP!";
                    break;
                case CharacterClass.Assassin:
                    result += (result.Length > 0 ? "\n" : "") + "CRIT!";
                    break;
            }
        }

        if (charCard.IsWeakIn(biomeType))
            result += (result.Length > 0 ? "\n" : "") + $"-{charCard.weakBiomePenalty} ATK (WEAK)";
        
        if (charCard.HasFirstStrike)
            result += (result.Length > 0 ? "\n" : "") + "FIRST STRIKE";

        return string.IsNullOrEmpty(result) ? null : result;
    }
    
    static bool TargetsEnemy(SpellCard spell) => spell.spellType == SpellType.Damage;

    bool CanPlaceOnCell(BoardCell cell)
    {
        if (cardData is SpellCard targetSpell)
            return cell.HasCharacter() && cell.isPlayerSide != TargetsEnemy(targetSpell);

        if (!cell.isPlayerSide) return false;
        
        if (cardData is BiomeCard)
            return !cell.HasBiome();
        else if (cardData is CharacterCard)
            return cell.HasBiome() && !cell.HasCharacter();
        else if (cardData is SpellCard)
            return cell.HasCharacter();
        
        return false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentHighlightedCell != null)
        {
            currentHighlightedCell.SetHighlight(false);
            currentHighlightedCell = null;
        }
        
        if (bonusPreviewObj != null)
        {
            Destroy(bonusPreviewObj);
            bonusPreviewObj = null;
        }
        
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        if (Camera.main == null)
        {
            ReturnToHand();
            RestoreTargetHints();
            return;
        }

        BoardCell target = FindTargetCell(eventData.position);
        if (target != null && TryPlaceCard(target))
        {
            SimpleHandUI.Instance?.RemoveCard(this);
            RestoreTargetHints();
            Destroy(gameObject);
            return;
        }

        ReturnToHand();
        RestoreTargetHints();
    }
    
    void ReturnToHand()
    {
        transform.SetParent(startParent);
        rectTransform.anchoredPosition = startPosition;
    }

    bool CanDrag()
    {
        if (GameManager.Instance == null) return false;
        
        GamePhase phase = GameManager.Instance.currentPhase;
        
        if (cardData is BiomeCard && phase == GamePhase.PlacingBiomes)
            return true;
        if (cardData is CharacterCard && phase == GamePhase.PlacingCharacters)
            return true;
        if (cardData is SpellCard && phase == GamePhase.CastingSpells)
            return true;
        
        return false;
    }

    bool TryPlaceCard(BoardCell cell)
    {
        if (!CanPlaceOnCell(cell)) return false;
        
        if (cardData is BiomeCard biome)
        {
            if (!cell.HasBiome())
            {
                cell.PlaceBiome(biome);
                DeckManager.Instance?.RemoveBiomeFromHand(biome);
                GameManager.Instance?.OnBiomePlaced();
                return true;
            }
        }
        else if (cardData is CharacterCard character)
        {
            if (cell.HasBiome() && !cell.HasCharacter())
            {
                cell.PlaceCharacter(character);
                DeckManager.Instance?.RemoveCharacterFromHand(character);
                GameManager.Instance?.OnCharacterPlaced();
                return true;
            }
        }
        else if (cardData is SpellCard spell)
        {
            CombatManager.Instance?.ApplySpell(spell, cell);
            DeckManager.Instance?.RemoveSpellFromHand(spell);
            GameManager.Instance?.OnSpellCast();
            return true;
        }
        
        return false;
    }
}

