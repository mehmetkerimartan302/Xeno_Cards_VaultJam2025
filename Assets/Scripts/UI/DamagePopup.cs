using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    private TextMeshPro textMesh;
    private Color textColor;
    private float disappearTimer;
    private float moveYSpeed = 2f;

    void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshPro>();
        if (textMesh != null) textMesh.text = "";
    }

    private Vector3 baseScale;
    private float age;

    public void Setup(int damageAmount)
    {
        // Bigger hits get a bigger number so heavy blows read at a glance.
        float sizeBoost = 0.7f + Mathf.Clamp01(damageAmount / 10f) * 0.3f;
        Setup("-" + damageAmount, GameStyle.Danger, sizeBoost);
    }

    public void Setup(string message, Color color, float sizeBoost = 1f)
    {
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshPro>();

        textMesh.text = message;
        textMesh.fontStyle = TMPro.FontStyles.Bold;
        textMesh.outlineColor = Color.black;
        textMesh.outlineWidth = 0.2f;

        textColor = color;
        textMesh.color = textColor;
        textMesh.faceColor = textColor;

        disappearTimer = 1f;

        moveYSpeed = 2f;
        transform.localPosition += new Vector3(Random.Range(-0.2f, 0.2f), 0, 0);

        baseScale = transform.localScale * sizeBoost;
        transform.localScale = baseScale * 1.3f;
        age = 0f;
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        if (baseScale != Vector3.zero)
            transform.localScale = Vector3.Lerp(baseScale * 1.3f, baseScale, Mathf.Clamp01(age / 0.15f));

        transform.position += new Vector3(0, moveYSpeed * Time.deltaTime, 0);

        disappearTimer -= Time.deltaTime;
        if (disappearTimer < 0)
        {
            float disappearSpeed = 3f;
            textColor.a -= disappearSpeed * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}

