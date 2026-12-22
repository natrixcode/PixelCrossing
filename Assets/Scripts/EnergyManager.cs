using UnityEngine;

public class EnergyManager : MonoBehaviour
{
    public const int MaxEnergy = 10;

    [SerializeField] private int currentEnergy;
    public int CurrentEnergy => currentEnergy;

    [SerializeField] private MatchTimer matchTimer;
    private float regenProgress;

    private void Awake()
{
    if (matchTimer == null)
        matchTimer = GetComponent<MatchTimer>();

    currentEnergy = 5;
}

    private void Update()
    {
        float remaining = matchTimer.TimeRemaining;

        if (currentEnergy >= MaxEnergy || remaining <= 0f)
        {
            regenProgress = 0f;
            return;
        }

        float secondsPerEnergy = remaining > 60f ? 2f : 1f;

        regenProgress += Time.deltaTime / secondsPerEnergy;

        int gained = Mathf.FloorToInt(regenProgress);

        if (gained > 0)
        {
            currentEnergy = Mathf.Min(
                currentEnergy + gained, MaxEnergy
            );

            regenProgress -= gained;

            if (currentEnergy == MaxEnergy)
                regenProgress = 0f;
        }
    }

    public bool TrySpendEnergy(int cost)
    {
        if (cost < 0 || currentEnergy < cost ||
            matchTimer.TimeRemaining <= 0f)
            return false;

        currentEnergy -= cost;
        return true;
    }
}