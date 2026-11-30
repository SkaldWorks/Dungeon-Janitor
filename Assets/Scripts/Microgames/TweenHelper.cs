using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform), typeof(Image))]
public class TweenHelper : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Hover Animation")]
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float hoverSpeed = 10f;
    [SerializeField] private Color hoverColor = new Color(0.85f, 0.85f, 0.85f, 1f);
    [SerializeField] private float colorSpeed = 10f;

    private RectTransform rectTransform;
    private Image image;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private Color originalColor;
    private Color targetColor;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        originalScale = rectTransform.localScale;
        targetScale = originalScale;

        originalColor = image.color;
        targetColor = originalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * hoverScale;
        targetColor = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
        targetColor = originalColor;
    }

    private void Update()
    {
        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            Time.deltaTime * hoverSpeed
        );

        image.color = Color.Lerp(
            image.color,
            targetColor,
            Time.deltaTime * colorSpeed
        );
    }
}