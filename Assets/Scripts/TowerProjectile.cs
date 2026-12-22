using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [SerializeField] private bool isCannonball;
    [SerializeField, Min(0.1f)] private float speed = 8f;

    private Health target;
    private int damage;

    public void Launch(Health newTarget, int hitDamage)
    {
        target = newTarget;
        damage = hitDamage;
        ArenaAudio.Instance?.Play(isCannonball ? ArenaCue.Cannon : ArenaCue.Arrow);
    }

    private void Update()
    {
        if (target == null || !target.isActiveAndEnabled || target.IsDestroyed)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 position = transform.position;
        Vector2 destination = target.transform.position;
        Vector2 direction = destination - position;
        float step = speed * Time.deltaTime;

        if (direction.sqrMagnitude <= step * step)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Vector2 nextPosition = Vector2.MoveTowards(position, destination, step);
        transform.position = new Vector3(
            nextPosition.x, nextPosition.y, transform.position.z
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}