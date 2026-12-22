using UnityEngine;

[RequireComponent(typeof(Animator))]
public class WarriorVisual : MonoBehaviour
{
    private Animator animator;
    private Vector3 lastPosition;
    private static readonly int Walking = Animator.StringToHash("Walking");
    private static readonly int AttackState = Animator.StringToHash("Base Layer.Strike");

    private void Awake() => animator = GetComponent<Animator>();
    private void OnEnable() => lastPosition = transform.position;

    private void LateUpdate()
    {
        Vector3 now = transform.position;
        animator.SetBool(Walking, (now - lastPosition).sqrMagnitude > 0.00000001f);
        lastPosition = now;
    }

    public void PlayStrike() => animator.Play(AttackState, 0, 0f);
}
