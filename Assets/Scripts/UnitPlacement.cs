using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider2D))]
public class UnitPlacement : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private CardSystem cardSystem;

    [Header("Left lane")]
    [SerializeField] private Transform leftBridgeEntry;
    [SerializeField] private Transform leftBridgeExit;
    [SerializeField] private Health enemyLeftTower;

    [Header("Right lane")]
    [SerializeField] private Transform rightBridgeEntry;
    [SerializeField] private Transform rightBridgeExit;
    [SerializeField] private Health enemyRightTower;

    [Header("Main target")]
    [SerializeField] private Health enemyCastle;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        CardData card = cardSystem.SelectedCard;

        if (card == null || card.isSpell)
            return;

        if (card.prefab == null)
        {
            Debug.LogWarning($"У карти {card.cardName} порожнє поле Prefab.");
            return;
        }

        Vector3 spawnPosition = eventData.pointerPressRaycast.worldPosition;
        spawnPosition.z = 0f;

        bool needsRoute = card.prefab.TryGetComponent<WarriorMovement>(out _);

        if (needsRoute && !RouteIsConfigured())
        {
            Debug.LogWarning("Заповни точки мостів і ворожі споруди в UnitPlacement.");
            return;
        }

        if (!cardSystem.TryUseSelectedCard())
            return;

        GameObject unit = Instantiate(card.prefab, spawnPosition, Quaternion.identity);
        ArenaAudio.Instance?.Play(ArenaCue.Summon);

        if (unit.TryGetComponent<WarriorMovement>(out var warrior))
        {
            float middleX = (leftBridgeEntry.position.x + rightBridgeEntry.position.x) / 2f;

            if (spawnPosition.x < middleX)
                warrior.SetRoute(leftBridgeEntry, leftBridgeExit, enemyLeftTower, enemyCastle);
            else
                warrior.SetRoute(rightBridgeEntry, rightBridgeExit, enemyRightTower, enemyCastle);
        }
    }

    private bool RouteIsConfigured()
    {
        return leftBridgeEntry != null && leftBridgeExit != null
            && rightBridgeEntry != null && rightBridgeExit != null
            && enemyLeftTower != null && enemyRightTower != null
            && enemyCastle != null;
    }
}