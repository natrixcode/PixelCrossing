using UnityEngine;

[RequireComponent(typeof(UnitTeam))]
public class WarriorMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 2.5f;

    [Header("Combat")]
    [SerializeField, Min(0.1f)] private float detectionRange = 4f;
    [SerializeField, Min(0.1f)] private float attackRange = 1.2f;
    [SerializeField, Min(0.1f)] private float attackInterval = 1f;
    [SerializeField, Min(1)] private int damage = 120;
    [SerializeField] private bool canAttackAir;
    [SerializeField] private bool attacksBuildingsOnly;

    [Header("Ranged attack")]
    [SerializeField] private TowerProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    private UnitTeam myTeam;
    private Transform bridgeEntry;
    private Transform bridgeExit;
    private Health laneTower;
    private Health enemyCastle;
    private float nextAttackTime;
    private bool hasRoute;

    private void Awake()
    {
        myTeam = GetComponent<UnitTeam>();
    }

    public void SetRoute(Transform entry, Transform exit, Health tower, Health castle)
    {
        bridgeEntry = entry;
        bridgeExit = exit;
        laneTower = tower;
        enemyCastle = castle;
        hasRoute = true;
    }

    private void Update()
    {
        if (hasRoute && (enemyCastle == null || enemyCastle.IsDestroyed))
            return;

        Health target = attacksBuildingsOnly ? null : FindNearestEnemyUnit();

        if (target == null)
        {
            if (!hasRoute)
                return;

            target = laneTower != null && !laneTower.IsDestroyed
                ? laneTower
                : enemyCastle;
        }

        Vector2 position = transform.position;
        Vector2 destination = target.transform.position;
        float distance = Vector2.Distance(position, destination);

        const float reachTolerance = 0.01f;

        if (distance <= attackRange + reachTolerance)
        {
            Attack(target);
            return;
        }

        bool usesBridge = hasRoute && !myTeam.IsAirUnit;

        Vector2 nextPoint = usesBridge
            ? GetNextPoint(position, destination)
            : destination;

        float step = moveSpeed * Time.deltaTime;

        // Біля цілі зупиняємося на дальності удару або пострілу.
        if (nextPoint == destination)
            step = Mathf.Min(step, distance - attackRange);

        Vector2 nextPosition = Vector2.MoveTowards(position, nextPoint, step);
        transform.position = new Vector3(nextPosition.x, nextPosition.y, transform.position.z);
    }

    private Health FindNearestEnemyUnit()
    {
        Health nearest = null;
        float bestDistance = detectionRange * detectionRange;
        Vector2 position = transform.position;

        foreach (UnitTeam unit in UnitTeam.ActiveUnits)
        {
            if (unit.Team == myTeam.Team || unit.UnitHealth.IsDestroyed)
                continue;

            if (unit.IsAirUnit && !canAttackAir)
                continue;

            Vector2 offset = (Vector2)unit.transform.position - position;
            float distanceSquared = offset.sqrMagnitude;

            if (distanceSquared < bestDistance)
            {
                bestDistance = distanceSquared;
                nearest = unit.UnitHealth;
            }
        }

        return nearest;
    }

    private Vector2 GetNextPoint(Vector2 position, Vector2 destination)
    {
        // Нижній і верхній кінець мосту визначаємо за координатою Y.
        Vector2 lower = bridgeEntry.position;
        Vector2 upper = bridgeExit.position;

        if (lower.y > upper.y)
            (lower, upper) = (upper, lower);

        // Обидві точки на одному березі — йдемо прямо.
        if ((position.y <= lower.y && destination.y <= lower.y) ||
            (position.y >= upper.y && destination.y >= upper.y))
            return destination;

        // Перш ніж зайти на міст, доходимо до його входу.
        if (position.y <= lower.y && Vector2.Distance(position, lower) > 0.001f)
            return lower;

        if (position.y >= upper.y && Vector2.Distance(position, upper) > 0.001f)
            return upper;

        // Між берегами рухаємося вздовж настилу свого мосту.
        float targetY = Mathf.Clamp(destination.y, lower.y, upper.y);
        float progress = Mathf.InverseLerp(lower.y, upper.y, targetY);
        return Vector2.Lerp(lower, upper, progress);
    }

    private void Attack(Health target)
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackInterval;
        if (TryGetComponent<WarriorVisual>(out var visual))
    visual.PlayStrike();

        if (projectilePrefab == null)
        {
            target.TakeDamage(damage);
            return;
        }

        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        TowerProjectile arrow = Instantiate(projectilePrefab, origin, Quaternion.identity);
        arrow.Launch(target, damage);
    }
}