using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class CardZoomManager : MonoBehaviour
{
    public static CardZoomManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject zoomPanel;
    public Image cardImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI statsText;

    [Header("Animation Settings")]
    public float animationDuration = 0.25f;

    private int openFrame;
    private Coroutine currentAnimation;
    private CanvasGroup canvasGroup;
    private RectTransform panelRect;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (zoomPanel != null)
        {
            canvasGroup = zoomPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = zoomPanel.AddComponent<CanvasGroup>();

            panelRect = zoomPanel.GetComponent<RectTransform>();
            
            SetupLayout();
        }

        HideCardInstant();
    }
    
    private void SetupLayout()
    {
        if (zoomPanel == null) return;
        
        if (panelRect != null)
        {
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(600, 850);
            panelRect.anchoredPosition = Vector2.zero;
        }
        
        Image bgImage = zoomPanel.GetComponent<Image>();
        if (bgImage == null)
        {
            bgImage = zoomPanel.AddComponent<Image>();
        }
        bgImage.color = new Color(GameStyle.PanelColor.r, GameStyle.PanelColor.g, GameStyle.PanelColor.b, 0.97f);
        GameStyle.StylePanel(zoomPanel, 3f);

        GameStyle.ApplyFontToChildren(zoomPanel);
        if (nameText != null) nameText.color = GameStyle.Accent;
        if (descriptionText != null) descriptionText.color = GameStyle.TextLight;

        if (nameText != null)
        {
            RectTransform rt = nameText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -20);
            rt.sizeDelta = new Vector2(-40, 60);
            nameText.alignment = TMPro.TextAlignmentOptions.Center;
            nameText.fontSize = 42;
        }
        
        if (cardImage != null)
        {
            RectTransform rt = cardImage.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, 50);
            rt.sizeDelta = new Vector2(480, 550);
        }
        
        if (descriptionText != null)
        {
            RectTransform rt = descriptionText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, 70);
            rt.sizeDelta = new Vector2(-40, 70);
            descriptionText.alignment = TMPro.TextAlignmentOptions.Center;
            descriptionText.fontSize = 24;
        }
        
        if (statsText != null)
        {
            RectTransform rt = statsText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, 20);
            rt.sizeDelta = new Vector2(-40, 55);
            statsText.alignment = TMPro.TextAlignmentOptions.Center;
            statsText.fontSize = 32;
        }
    }

    private void Update()
    {
        if (zoomPanel != null && zoomPanel.activeSelf)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.frameCount > openFrame)
            {
                HideCard();
            }
        }
    }

    public void ShowCard(CardData data)
    {
        if (data == null) return;

        openFrame = Time.frameCount;

        if (nameText != null)
        {
            if (data is CharacterCard charCard)
                nameText.text = $"{data.cardName} - {GameStyle.ClassName(charCard.characterClass)}";
            else if (data is BiomeCard biomeCard)
                nameText.text = GameStyle.BiomeName(biomeCard.biomeType).ToUpper();
            else if (data is SpellCard)
                nameText.text = $"{data.cardName} - SPELL";
            else
                nameText.text = data.cardType.ToString().ToUpper();
        }

        if (descriptionText != null)
        {
            // Card assets carry the rules text, so the zoom panel shows exactly what the card says.
            descriptionText.text = GameStyle.BoldPlus(data.description);
        }

        if (cardImage != null)
        {
            if (data.cardArt != null)
            {
                cardImage.gameObject.SetActive(true);
                cardImage.sprite = data.cardArt;
                cardImage.preserveAspect = true;
            }
            else
            {
                cardImage.gameObject.SetActive(false);
            }
        }

        if (statsText != null)
        {
            if (data is CharacterCard charCard)
            {
                statsText.text = $"HP: {charCard.maxHealth}  |  ATK: {charCard.attack}  |  DEF: {charCard.defense}";
            }
            else if (data is BiomeCard)
            {
                statsText.text = "";
            }
            else if (data is SpellCard)
            {
                statsText.text = "";
            }
            else
            {
                statsText.text = "";
            }
        }

        if (currentAnimation != null) StopCoroutine(currentAnimation);
        currentAnimation = StartCoroutine(AnimatePanel(true));
    }

    public void HideCard()
    {
        if (currentAnimation != null) StopCoroutine(currentAnimation);
        currentAnimation = StartCoroutine(AnimatePanel(false));
    }

    private void HideCardInstant()
    {
        if (zoomPanel != null)
        {
            zoomPanel.SetActive(false);
            if (panelRect != null) panelRect.localScale = Vector3.zero;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }
    }

    private IEnumerator AnimatePanel(bool open)
    {
        if (zoomPanel == null) yield break;

        if (open)
        {
            zoomPanel.SetActive(true);
            if (panelRect != null) panelRect.localScale = Vector3.zero;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        float elapsed = 0f;
        Vector3 startScale = open ? Vector3.zero : Vector3.one;
        Vector3 endScale = open ? Vector3.one : Vector3.zero;
        float startAlpha = open ? 0f : 1f;
        float endAlpha = open ? 1f : 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;

            float easeT = open ? (1 - Mathf.Pow(1 - t, 3)) : (t * t * t);

            if (panelRect != null)
                panelRect.localScale = Vector3.Lerp(startScale, endScale, easeT);

            if (canvasGroup != null)
                canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, easeT);

            yield return null;
        }

        if (panelRect != null) panelRect.localScale = endScale;
        if (canvasGroup != null) canvasGroup.alpha = endAlpha;

        if (!open)
            zoomPanel.SetActive(false);
    }
}


