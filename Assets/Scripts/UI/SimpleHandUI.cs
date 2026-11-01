using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SimpleHandUI : MonoBehaviour
{
    public static SimpleHandUI Instance;
    
    [Header("Prefab")]
    public GameObject cardPrefab;
    
    [Header("Layout")]
    public Transform cardContainer;
    public float cardWidth = 180f;
    public float cardHeight = 262f;
    public float spacing = 25f;
    
    private List<DraggableCard> currentCards = new List<DraggableCard>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onPhaseChanged.AddListener(OnPhaseChanged);
        
        Invoke(nameof(DelayedRefresh), 0.5f);
    }

    void DelayedRefresh()
    {
        RefreshHand();
    }

    public void RefreshHand()
    {
        if (GameManager.Instance != null)
            OnPhaseChanged(GameManager.Instance.currentPhase);
    }

    void OnPhaseChanged(GamePhase phase)
    {
        if (DeckManager.Instance == null) return;
        
        List<CardData> cardsToShow = new List<CardData>();
        
        switch (phase)
        {
            case GamePhase.PlacingBiomes:
                foreach (var b in DeckManager.Instance.playerBiomes)
                    cardsToShow.Add(b);
                break;
                
            case GamePhase.PlacingCharacters:
                foreach (var c in DeckManager.Instance.playerCharacters)
                    cardsToShow.Add(c);
                break;
                
            case GamePhase.CastingSpells:
                foreach (var s in DeckManager.Instance.playerSpells)
                    cardsToShow.Add(s);
                break;
        }
        
        UpdateHandDisplay(cardsToShow);
    }

    void UpdateHandDisplay(List<CardData> newHandData)
    {
        if (cardContainer == null) return;

        for (int i = currentCards.Count - 1; i >= 0; i--)
        {
            if (currentCards[i] == null || !newHandData.Contains(currentCards[i].cardData))
            {
                if (currentCards[i] != null) Destroy(currentCards[i].gameObject);
                currentCards.RemoveAt(i);
            }
        }

        foreach (var data in newHandData)
        {
            bool exists = false;
            foreach (var existing in currentCards)
            {
                if (existing != null && existing.cardData == data)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                GameObject cardObj = cardPrefab != null ? Instantiate(cardPrefab, cardContainer) : CreateSimpleCard();
                cardObj.transform.SetParent(cardContainer);
                cardObj.transform.localScale = Vector3.one;
                
                DraggableCard draggable = cardObj.GetComponent<DraggableCard>();
                if (draggable == null) draggable = cardObj.AddComponent<DraggableCard>();
                
                draggable.Setup(data);
                currentCards.Add(draggable);
                
                RectTransform rt = cardObj.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(cardWidth, cardHeight);
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -250f);
            }
        }

        float totalWidth = currentCards.Count * cardWidth + (currentCards.Count - 1) * spacing;
        float startX = -totalWidth / 2 + cardWidth / 2;

        for (int i = 0; i < currentCards.Count; i++)
        {
            if (currentCards[i] == null) continue;
            
            RectTransform rt = currentCards[i].GetComponent<RectTransform>();
            Vector2 targetPos = new Vector2(startX + i * (cardWidth + spacing), 0);
            
            StopCoroutine("AnimateCardToPos");
            StartCoroutine(AnimateCardToPos(rt, targetPos));
        }
    }

    System.Collections.IEnumerator AnimateCardToPos(RectTransform rt, Vector2 targetPos)
    {
        if (rt == null) yield break;
        
        Vector2 startPos = rt.anchoredPosition;
        float duration = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            if (rt == null) yield break;
            
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easeT = 1f - Mathf.Pow(1f - t, 3f);
            
            rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, easeT);
            
            if (startPos.y < -100f)
                rt.localScale = Vector3.Lerp(Vector3.one * 0.5f, Vector3.one, easeT);
            
            yield return null;
        }
        
        if (rt != null)
        {
            rt.anchoredPosition = targetPos;
            rt.localScale = Vector3.one;
        }
    }

    GameObject CreateSimpleCard()
    {
        GameObject card = new GameObject("Card");

        Image img = card.AddComponent<Image>();
        img.color = Color.white;

        Outline frame = card.AddComponent<Outline>();
        frame.effectDistance = new Vector2(3, -3);
        
        // A darker copy offset downward reads as the card's edge, so hand cards look like thick tiles.
        Shadow edge = card.AddComponent<Shadow>();
        edge.effectDistance = new Vector2(0, -9);

        // One stat strip across the empty bottom of the card art, instead of badges over the illustration.
        GameObject bar = new GameObject("StatBar");
        bar.transform.SetParent(card.transform, false);
        RectTransform barRt = bar.AddComponent<RectTransform>();
        barRt.anchorMin = new Vector2(0, 0);
        barRt.anchorMax = new Vector2(1, 0);
        barRt.pivot = new Vector2(0.5f, 0);
        barRt.sizeDelta = new Vector2(-16, 40);
        barRt.anchoredPosition = new Vector2(0, 10);

        Image barBg = bar.AddComponent<Image>();
        barBg.color = new Color(0.03f, 0.05f, 0.08f, 0.96f);
        barBg.raycastTarget = false;
        GameStyle.StylePanel(bar, 2f);

        CreateBarText(bar.transform, "AtkText", TMPro.TextAlignmentOptions.Left, GameStyle.AttackColor);
        CreateBarText(bar.transform, "HpText", TMPro.TextAlignmentOptions.Right, GameStyle.HealthColor);

        return card;
    }

    void CreateBarText(Transform bar, string textName, TMPro.TextAlignmentOptions alignment, Color color)
    {
        GameObject textObj = new GameObject(textName);
        textObj.transform.SetParent(bar, false);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = new Vector2(-16, 0);

        TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.font = GameStyle.UIFont;
        text.fontSize = 26;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        text.raycastTarget = false;
    }

    void ClearHand()
    {
        foreach (var card in currentCards)
        {
            if (card != null)
                Destroy(card.gameObject);
        }
        currentCards.Clear();
    }

    public void RemoveCard(DraggableCard card)
    {
        currentCards.Remove(card);
    }
}

