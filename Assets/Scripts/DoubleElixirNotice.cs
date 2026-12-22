using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DoubleElixirNotice : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text noticeText;
    [SerializeField] private RectTransform energyBar;

    private const float NoticeDuration = 5f;
    private const float FadeDuration = 1f;
    private const float PulseDuration = NoticeDuration - FadeDuration;

    private CanvasGroup frame;
    private Color noticeColor;
    private string previousText;
    private float elapsed;
    private bool hasPlayed;
    private bool playing;

    private void Awake()
    {
        if (timerText == null || noticeText == null || energyBar == null)
        {
            Debug.LogWarning(
                "DoubleElixirNotice: признач Timer Text, Notice Text та Energy Bar.",
                this
            );
            enabled = false;
            return;
        }

        noticeColor = noticeText.color;
        noticeText.enabled = false;
        frame = CreateFrame();
    }

    private void LateUpdate()
    {
        if (!hasPlayed)
        {
            string currentText = timerText.text;

            if (currentText != previousText)
            {
                previousText = currentText;

                if (TryReadSeconds(currentText, out int seconds) &&
                    seconds > 0 && seconds <= 60)
                {
                    hasPlayed = true;
                    playing = true;
                    elapsed = 0f;
                    noticeText.enabled = true;
                }
            }
        }

        if (!playing)
            return;

        elapsed += Time.deltaTime;

        if (elapsed >= NoticeDuration)
        {
            playing = false;
            frame.alpha = 0f;
            noticeText.enabled = false;
            noticeText.color = noticeColor;
            return;
        }

        // Перші 4 секунди напис повністю видимий, останню секунду згасає.
        float fade = Mathf.InverseLerp(
            NoticeDuration - FadeDuration, NoticeDuration, elapsed
        );

        Color color = noticeColor;
        color.a *= 1f - fade;
        noticeText.color = color;

        // Два плавні підсвічування рамки за перші 4 секунди.
        float pulseProgress = Mathf.Clamp01(elapsed / PulseDuration);
        float wave = Mathf.Sin(2f * Mathf.PI * pulseProgress);
        frame.alpha = elapsed < PulseDuration ? wave * wave : 0f;
    }

    private static bool TryReadSeconds(string text, out int seconds)
    {
        seconds = 0;

        if (string.IsNullOrEmpty(text))
            return false;

        int colon = text.IndexOf(':');
        if (colon <= 0 || colon == text.Length - 1)
            return false;

        if (!int.TryParse(text.Substring(0, colon), out int minutes) ||
            !int.TryParse(text.Substring(colon + 1), out int remainder) ||
            minutes < 0 || remainder < 0 || remainder >= 60)
            return false;

        seconds = minutes * 60 + remainder;
        return true;
    }

    private CanvasGroup CreateFrame()
    {
        GameObject frameObject = new GameObject(
            "Double Elixir Frame",
            typeof(RectTransform),
            typeof(CanvasGroup),
            typeof(LayoutElement)
        );

        RectTransform rect = (RectTransform)frameObject.transform;
        rect.SetParent(energyBar, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        frameObject.GetComponent<LayoutElement>().ignoreLayout = true;

        CanvasGroup group = frameObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        AddEdge(rect, "Top", new Vector2(0, 1), Vector2.one,
            new Vector2(0, -1), Vector2.zero);

        AddEdge(rect, "Bottom", Vector2.zero, new Vector2(1, 0),
            Vector2.zero, new Vector2(0, 1));

        AddEdge(rect, "Left", Vector2.zero, new Vector2(0, 1),
            Vector2.zero, new Vector2(1, 0));

        AddEdge(rect, "Right", new Vector2(1, 0), Vector2.one,
            new Vector2(-1, 0), Vector2.zero);

        return group;
    }

    private static void AddEdge(
        RectTransform parent,
        string edgeName,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        GameObject edge = new GameObject(
            edgeName, typeof(RectTransform), typeof(Image)
        );

        RectTransform rect = (RectTransform)edge.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        Image image = edge.GetComponent<Image>();
        image.color = new Color32(224, 151, 255, 255);
        image.raycastTarget = false;
    }
}