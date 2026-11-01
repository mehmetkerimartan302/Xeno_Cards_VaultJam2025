using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Full-width announcement band ("STAGE 2", "ROUND WON") that sweeps in over the board and fades out.
public class StageBanner : MonoBehaviour
{
    public static Coroutine Show(string title, string subtitle, Color color, float holdSeconds)
    {
        Canvas canvas = GameStyle.MainCanvas();
        if (canvas == null) return null;

        GameObject root = new GameObject("StageBanner");
        root.transform.SetParent(canvas.transform, false);
        root.transform.SetAsLastSibling();
        StageBanner banner = root.AddComponent<StageBanner>();
        return banner.StartCoroutine(banner.Play(title, subtitle, color, holdSeconds));
    }

    IEnumerator Play(string title, string subtitle, Color color, float holdSeconds)
    {
        RectTransform rootRt = gameObject.AddComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(0, 0.5f);
        rootRt.anchorMax = new Vector2(1, 0.5f);
        rootRt.sizeDelta = new Vector2(0, 220);
        CanvasGroup group = gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.alpha = 0f;

        Image band = gameObject.AddComponent<Image>();
        band.color = new Color(0.02f, 0.04f, 0.07f, 0.9f);
        band.raycastTarget = false;

        CreateLine(color, 1);
        CreateLine(color, 0);

        TMPro.TextMeshProUGUI titleText = CreateText("Title", title, GameStyle.TitleFont, 120, color, 30f);
        titleText.characterSpacing = 18;
        CreateText("Subtitle", subtitle, GameStyle.UIFont, 30, GameStyle.TextLight, -62f).characterSpacing = 6;

        // Sweep in: the band opens vertically while the title tightens its letter spacing.
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
        {
            float e = 1f - Mathf.Pow(1f - t, 3f);
            group.alpha = e;
            rootRt.localScale = new Vector3(1f, Mathf.Lerp(0.2f, 1f, e), 1f);
            titleText.characterSpacing = Mathf.Lerp(60f, 18f, e);
            yield return null;
        }
        group.alpha = 1f;
        rootRt.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(holdSeconds);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.3f)
        {
            group.alpha = 1f - t;
            rootRt.localScale = new Vector3(1f + 0.05f * t, 1f - 0.4f * t, 1f);
            yield return null;
        }
        Destroy(gameObject);
    }

    void CreateLine(Color color, float anchorY)
    {
        GameObject line = new GameObject("Line");
        line.transform.SetParent(transform, false);
        RectTransform rt = line.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, anchorY);
        rt.anchorMax = new Vector2(1, anchorY);
        rt.pivot = new Vector2(0.5f, anchorY);
        rt.sizeDelta = new Vector2(0, 4);
        Image img = line.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    TMPro.TextMeshProUGUI CreateText(string name, string value, TMPro.TMP_FontAsset font, float size, Color color, float y)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0.5f);
        rt.anchorMax = new Vector2(1, 0.5f);
        rt.anchoredPosition = new Vector2(0, y);
        rt.sizeDelta = new Vector2(0, size * 1.2f);

        TMPro.TextMeshProUGUI text = obj.AddComponent<TMPro.TextMeshProUGUI>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }
}
