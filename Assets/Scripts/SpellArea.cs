using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(UnityEngine.UI.Image))]
public class SpellArea : MonoBehaviour, ICanvasRaycastFilter, IPointerClickHandler
{
    [SerializeField] private CardSystem cardSystem;
    [SerializeField] private Camera arenaCamera;
    [SerializeField] private SpriteRenderer arenaMap;

    [SerializeField] private CardData fireball;
    [SerializeField] private CardData heal;

    [SerializeField] private Sprite fireballMarker;
    [SerializeField] private Sprite healMarker;

    [SerializeField, Min(0.1f)] private float radius = 1.5f;
    [SerializeField, Min(1)] private int fireballDamage = 240;
    [SerializeField, Min(1)] private int healAmount = 180;

    [SerializeField] private Health[] enemyBuildings = new Health[3];

    public float Radius => radius;

    public bool IsHealingCard(CardData card)
    {
        return card != null && card == heal;
    }

    public bool IsFireballCard(CardData card)
    {
        return card != null && card == fireball;
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (cardSystem == null || arenaCamera == null || arenaMap == null)
            return false;

        CardData selected = cardSystem.SelectedCard;
        return selected != null && selected.isSpell &&
               (selected == fireball || selected == heal) &&
               TryGetArenaPoint(screenPoint, out _);
    }

    private bool TryGetArenaPoint(Vector2 screenPoint, out Vector3 point)
    {
        Ray ray = arenaCamera.ScreenPointToRay(screenPoint);
        Plane plane = new Plane(Vector3.forward, arenaMap.bounds.center);
        point = default;

        if (!plane.Raycast(ray, out float distance))
            return false;

        point = ray.GetPoint(distance);
        Bounds bounds = arenaMap.bounds;

        return point.x >= bounds.min.x && point.x <= bounds.max.x &&
               point.y >= bounds.min.y && point.y <= bounds.max.y;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left ||
            !IsRaycastLocationValid(eventData.position, eventData.pressEventCamera))
            return;

        TryGetArenaPoint(eventData.position, out Vector3 point);
        CardData selected = cardSystem.SelectedCard;

        if (!cardSystem.TryUseSelectedCard())
            return;

        Cast(selected, point, BattleTeam.Player, enemyBuildings);
    }

    public void Cast(
        CardData selected,
        Vector3 point,
        BattleTeam caster,
        Health[] opposingBuildings)
    {
        bool healing = IsHealingCard(selected);

        if (!healing && !IsFireballCard(selected))
            return;

        ArenaAudio.Instance?.Play(healing ? ArenaCue.Heal : ArenaCue.Fireball);

        // Знищений юніт одразу зникає зі списку, тому перебираємо з кінця.
        var units = UnitTeam.ActiveUnits;
        for (int i = units.Count - 1; i >= 0; i--)
        {
            UnitTeam unit = units[i];
            bool isAlly = unit.Team == caster;

            if (isAlly != healing)
                continue;

            Vector2 offset = unit.transform.position - point;
            if (offset.sqrMagnitude > radius * radius)
                continue;

            if (healing)
                unit.UnitHealth.Heal(healAmount);
            else
                unit.UnitHealth.TakeDamage(fireballDamage);
        }

        if (!healing && opposingBuildings != null)
        {
            foreach (Health building in opposingBuildings)
            {
                if (building == null || !building.isActiveAndEnabled || building.IsDestroyed)
                    continue;

                Vector2 offset = building.transform.position - point;
                if (offset.sqrMagnitude <= radius * radius)
                    building.TakeDamage(fireballDamage);
            }
        }

        Sprite markerSprite = healing ? healMarker : fireballMarker;
        if (markerSprite != null)
            ShowCastMarker(markerSprite, point);
    }

    private void ShowCastMarker(Sprite icon, Vector3 point)
    {
        GameObject marker = new GameObject("SpellMarker");
        marker.transform.position = point;

        SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
        renderer.sprite = icon;
        renderer.sortingLayerID = arenaMap.sortingLayerID;
        renderer.sortingOrder = 32000;

        float size = Mathf.Max(icon.bounds.size.x, icon.bounds.size.y);
        marker.transform.localScale = Vector3.one * (radius / size);

        Destroy(marker, 0.35f);
    }
}