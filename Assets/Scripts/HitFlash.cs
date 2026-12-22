using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Material flashMaterial;
    [SerializeField, Min(0.01f)] private float duration = 0.1f;
    [SerializeField, Range(0f, 1f)] private float strength = 0.65f;

    private SpriteRenderer overlay;
    private float remainingTime;

    private void Awake()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<SpriteRenderer>();

        if (targetRenderer == null || flashMaterial == null)
        {
            Debug.LogWarning(
                $"HitFlash на {name}: перевір Target Renderer і Flash Material.",
                this
            );
            enabled = false;
            return;
        }

        GameObject flashObject = new GameObject("Hit Flash Overlay");
        flashObject.layer = targetRenderer.gameObject.layer;
        flashObject.transform.SetParent(targetRenderer.transform, false);

        overlay = flashObject.AddComponent<SpriteRenderer>();
        overlay.sharedMaterial = flashMaterial;
        overlay.enabled = false;
    }

    public void Play()
    {
        if (!isActiveAndEnabled || overlay == null)
            return;

        remainingTime = duration;
        UpdateOverlay(strength);
    }

    private void LateUpdate()
    {
        if (remainingTime <= 0f)
            return;

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);

        if (remainingTime == 0f)
        {
            overlay.enabled = false;
            return;
        }

        UpdateOverlay(strength * remainingTime / duration);
    }

    private void UpdateOverlay(float opacity)
    {
        // Беремо поточний кадр анімації та напрямок юніта.
        overlay.sprite = targetRenderer.sprite;
        overlay.flipX = targetRenderer.flipX;
        overlay.flipY = targetRenderer.flipY;
        overlay.sortingLayerID = targetRenderer.sortingLayerID;
        overlay.sortingOrder = targetRenderer.sortingOrder + 1;
        overlay.color = new Color(1f, 1f, 1f, opacity * targetRenderer.color.a);
        overlay.enabled = targetRenderer.enabled && targetRenderer.sprite != null;
    }

    private void OnDisable()
    {
        remainingTime = 0f;

        if (overlay != null)
            overlay.enabled = false;
    }
}