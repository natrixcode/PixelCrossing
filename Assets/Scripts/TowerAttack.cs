using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    [Header("Team")]
    [SerializeField] private BattleTeam team;

    [Header("Attack")]
    [SerializeField, Min(0.1f)] private float attackRange = 3f;
    [SerializeField, Min(1)] private int damage = 80;
    [SerializeField, Min(0.1f)] private float attackInterval = 1.2f;

    [Header("Projectile")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private TowerProjectile projectilePrefab;

    private float nextShotTime;

    private void Start()
    {
        if (firePoint == null || projectilePrefab == null)
        {
            Debug.LogError(
                $"{name}: заповни Fire Point і Projectile Prefab у TowerAttack.",
                this
            );
            enabled = false;
        }
    }

    private void Update()
    {
        if (Time.time < nextShotTime)
            return;

        UnitTeam target = FindNearestEnemy();

        if (target == null)
            return;

        TowerProjectile projectile = Instantiate(
            projectilePrefab, firePoint.position, Quaternion.identity
        );

        projectile.Launch(target.UnitHealth, damage);
        nextShotTime = Time.time + attackInterval;
    }

    private UnitTeam FindNearestEnemy()
    {
        UnitTeam nearest = null;
        float nearestDistanceSquared = attackRange * attackRange;
        Vector2 towerPosition = transform.position;

        foreach (UnitTeam unit in UnitTeam.ActiveUnits)
        {
            if (unit.Team == team || unit.UnitHealth.IsDestroyed)
                continue;

            Vector2 offset = (Vector2)unit.transform.position - towerPosition;
            float distanceSquared = offset.sqrMagnitude;

            if (distanceSquared <= nearestDistanceSquared)
            {
                nearest = unit;
                nearestDistanceSquared = distanceSquared;
            }
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}