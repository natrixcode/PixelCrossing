using UnityEngine;

[RequireComponent(typeof(CardSystem), typeof(EnergyManager))]
public class EnemyAI : MonoBehaviour
{
    [System.Serializable]
    private class Lane
    {
        public Transform spawnPoint;
        public Transform northBridgePoint;
        public Transform southBridgePoint;
        public Health blueTower;
        public Health redTower;
    }

    [Header("Match")]
    [SerializeField] private MatchTimer matchTimer;
    [SerializeField] private SpellArea spellArea;
    [SerializeField] private Health blueCastle;
    [SerializeField] private Health redCastle;

    [Header("Lanes")]
    [SerializeField] private Lane leftLane = new Lane();
    [SerializeField] private Lane rightLane = new Lane();

    [Header("AI settings")]
    [SerializeField, Min(0.5f)] private float decisionInterval = 2.5f;
    [SerializeField, Min(0.1f)] private float defendRadius = 4f;

    private CardSystem cards;
    private EnergyManager energy;
    private Health[] blueBuildings;
    private float nextDecisionTime;

    private void Start()
    {
        cards = GetComponent<CardSystem>();
        energy = GetComponent<EnergyManager>();

        if (matchTimer == null || spellArea == null ||
            blueCastle == null || redCastle == null ||
            !LaneReady(leftLane) || !LaneReady(rightLane))
        {
            Debug.LogError(
                "EnemyAI: заповни Match, Left Lane і Right Lane в Inspector.",
                this
            );
            enabled = false;
            return;
        }

        blueBuildings = new[]
        {
            leftLane.blueTower,
            rightLane.blueTower,
            blueCastle
        };

        nextDecisionTime = Time.time + decisionInterval;
    }

    private bool LaneReady(Lane lane)
    {
        return lane != null &&
               lane.spawnPoint != null &&
               lane.northBridgePoint != null &&
               lane.southBridgePoint != null &&
               lane.blueTower != null &&
               lane.redTower != null;
    }

    private void Update()
    {
        if (matchTimer.TimeRemaining <= 0f ||
            blueCastle.IsDestroyed || redCastle.IsDestroyed)
            return;

        if (Time.time < nextDecisionTime)
            return;

        nextDecisionTime = Time.time + decisionInterval;
        PlayOneCard();
    }

    private void PlayOneCard()
    {
        int bestSlot = -1;
        float bestScore = 0f;
        Vector3 bestPoint = default;

        for (int slot = 0; slot < 4; slot++)
        {
            CardData card = cards.GetCard(slot);

            if (card == null || card.energyCost > energy.CurrentEnergy)
                continue;

            Vector3 point = default;
            float score;

            if (card.isSpell)
            {
                score = FindSpellTarget(card, out point);
            }
            else
            {
                if (card.prefab == null ||
                    !card.prefab.TryGetComponent<UnitTeam>(out _) ||
                    !card.prefab.TryGetComponent<WarriorMovement>(out _))
                    continue;

                score = Random.Range(1f, 3f);
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestSlot = slot;
                bestPoint = point;
            }
        }

        if (bestSlot < 0 || !cards.SelectCard(bestSlot))
            return;

        CardData chosen = cards.SelectedCard;

        // Цей метод один раз списує енергію та прокручує колоду ШІ.
        if (!cards.TryUseSelectedCard())
            return;

        if (chosen.isSpell)
        {
            spellArea.Cast(chosen, bestPoint, BattleTeam.Enemy, blueBuildings);
            return;
        }

        SpawnUnit(chosen, ChooseLane());
    }

    private void SpawnUnit(CardData card, Lane lane)
    {
        GameObject unit = Instantiate(
            card.prefab, lane.spawnPoint.position, Quaternion.identity
        );

ArenaAudio.Instance?.Play(ArenaCue.Summon);
        unit.GetComponent<UnitTeam>().SetTeam(BattleTeam.Enemy);

        unit.GetComponent<WarriorMovement>().SetRoute(
            lane.northBridgePoint,
            lane.southBridgePoint,
            lane.blueTower,
            blueCastle
        );

        AddEnemyMark(unit);
    }

    private Lane ChooseLane()
    {
        int leftThreat = CountThreats(leftLane);
        int rightThreat = CountThreats(rightLane);

        if (leftThreat > rightThreat)
            return leftLane;

        if (rightThreat > leftThreat)
            return rightLane;

        return Random.value < 0.5f ? leftLane : rightLane;
    }

    private int CountThreats(Lane lane)
    {
        Vector2 centre = lane.redTower.IsDestroyed
            ? lane.northBridgePoint.position
            : lane.redTower.transform.position;

        int threats = 0;

        foreach (UnitTeam unit in UnitTeam.ActiveUnits)
        {
            if (unit.Team == BattleTeam.Player &&
                Vector2.Distance(unit.transform.position, centre) <= defendRadius)
                threats++;
        }

        return threats;
    }

    private float FindSpellTarget(CardData card, out Vector3 bestPoint)
    {
        bestPoint = default;
        float bestScore = 0f;
        bool healing = spellArea.IsHealingCard(card);

        if (!healing && !spellArea.IsFireballCard(card))
            return 0f;

        foreach (UnitTeam unit in UnitTeam.ActiveUnits)
        {
            bool ally = unit.Team == BattleTeam.Enemy;

            if (ally == healing)
                CheckSpellPoint(unit.transform.position, healing,
                    ref bestScore, ref bestPoint);
        }

        if (!healing)
        {
            foreach (Health building in blueBuildings)
            {
                if (!building.IsDestroyed)
                    CheckSpellPoint(building.transform.position, false,
                        ref bestScore, ref bestPoint);
            }
        }

        return bestScore;
    }

    private void CheckSpellPoint(Vector3 point, bool healing,
        ref float bestScore, ref Vector3 bestPoint)
    {
        float score = 0f;

        foreach (UnitTeam unit in UnitTeam.ActiveUnits)
        {
            bool ally = unit.Team == BattleTeam.Enemy;

            if (ally != healing ||
                Vector2.Distance(unit.transform.position, point) > spellArea.Radius)
                continue;

            if (healing)
            {
                Health hp = unit.UnitHealth;
                float missingFraction = 1f - (float)hp.CurrentHealth / hp.MaxHealth;
                score += 4f * missingFraction;
            }
            else
            {
                score += 1.7f;
            }
        }

        if (!healing)
        {
            foreach (Health building in blueBuildings)
            {
                if (!building.IsDestroyed &&
                    Vector2.Distance(building.transform.position, point) <= spellArea.Radius)
                    score += 1.3f;
            }
        }

        if (score > bestScore)
        {
            bestScore = score;
            bestPoint = point;
        }
    }

    // Червоний ромб дає змогу розрізнити команди з однаковими спрайтами.
    private static Sprite markerSprite;

    private static void AddEnemyMark(GameObject unit)
    {
        SpriteRenderer body = unit.GetComponentInChildren<SpriteRenderer>();
        if (body == null)
            return;

        if (markerSprite == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            markerSprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                texture.width
            );
        }

        GameObject mark = new GameObject("EnemyMark");
        mark.transform.position = body.bounds.center +
            Vector3.up * (body.bounds.extents.y + 0.12f);
        mark.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
        mark.transform.localScale = Vector3.one * 0.15f;
        mark.transform.SetParent(unit.transform, true);

        SpriteRenderer renderer = mark.AddComponent<SpriteRenderer>();
        renderer.sprite = markerSprite;
        renderer.color = new Color32(235, 50, 55, 255);
        renderer.sortingLayerID = body.sortingLayerID;
        renderer.sortingOrder = body.sortingOrder + 1;
    }
}