using UnityEngine;

[RequireComponent(typeof(Health), typeof(SpriteRenderer))]
public class HealthBar : MonoBehaviour
{
    [Header("Команда для споруд")]
    [SerializeField] private BattleTeam buildingTeam = BattleTeam.Player;

    [Header("Кольори HP")]
    [SerializeField] private Color playerColor = new Color32(102, 228, 89, 255);
    [SerializeField] private Color enemyColor = new Color32(232, 75, 75, 255);

    private static Sprite barSprite;

    private Health health;
    private UnitTeam unitTeam;
    private SpriteRenderer fill;
    private float fullWidth;
    private int lastHealth = -1;
    private BattleTeam lastTeam;

    private BattleTeam CurrentTeam =>
        unitTeam != null ? unitTeam.Team : buildingTeam;

    private void Start()
    {
        health = GetComponent<Health>();
        unitTeam = GetComponent<UnitTeam>();
        SpriteRenderer body = GetComponent<SpriteRenderer>();

        if (barSprite == null)
        {
            // Лівий край смужки залишається на місці при втраті HP.
            barSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1),
                new Vector2(0f, 0.5f),
                1f
            );
        }

        Bounds bounds = body.sprite.bounds;
        fullWidth = bounds.size.x * 0.8f;

        float height = fullWidth * 0.09f;
        float border = height * 0.18f;

        Vector3 leftEdge = new Vector3(
            bounds.center.x - fullWidth * 0.5f,
            bounds.max.y + height,
            0f
        );

        CreateStrip(
            "Bar Background",
            new Color32(34, 38, 49, 255),
            leftEdge - Vector3.right * border,
            new Vector3(fullWidth + 2f * border, height + 2f * border, 1f),
            body.sortingLayerID,
            body.sortingOrder + 1
        );

        fill = CreateStrip(
            "Bar Fill",
            Color.white,
            leftEdge,
            new Vector3(fullWidth, height, 1f),
            body.sortingLayerID,
            body.sortingOrder + 2
        );

        Refresh();
    }

    private SpriteRenderer CreateStrip(
        string objectName,
        Color color,
        Vector3 position,
        Vector3 scale,
        int sortingLayer,
        int sortingOrder)
    {
        GameObject strip = new GameObject(objectName);
        strip.transform.SetParent(transform, false);
        strip.transform.localPosition = position;
        strip.transform.localScale = scale;

        SpriteRenderer renderer = strip.AddComponent<SpriteRenderer>();
        renderer.sprite = barSprite;
        renderer.color = color;
        renderer.sortingLayerID = sortingLayer;
        renderer.sortingOrder = sortingOrder;

        return renderer;
    }

    private void LateUpdate()
    {
        if (health.CurrentHealth != lastHealth || CurrentTeam != lastTeam)
            Refresh();
    }

    private void Refresh()
    {
        lastHealth = health.CurrentHealth;
        lastTeam = CurrentTeam;

        fill.color = lastTeam == BattleTeam.Enemy ? enemyColor : playerColor;

        Vector3 scale = fill.transform.localScale;
        scale.x = fullWidth * lastHealth / health.MaxHealth;
        fill.transform.localScale = scale;
    }
}