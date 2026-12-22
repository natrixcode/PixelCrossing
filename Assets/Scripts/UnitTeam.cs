using System.Collections.Generic;
using UnityEngine;

public enum BattleTeam
{
    Player,
    Enemy
}

[RequireComponent(typeof(Health))]
public class UnitTeam : MonoBehaviour
{
    [SerializeField] private BattleTeam team = BattleTeam.Player;
    [SerializeField] private bool isAirUnit;
    public bool IsAirUnit => isAirUnit;

    private static readonly List<UnitTeam> activeUnits = new List<UnitTeam>();

    public static IReadOnlyList<UnitTeam> ActiveUnits => activeUnits;
    public BattleTeam Team => team;
    public Health UnitHealth { get; private set; }

    private void Awake()
    {
        UnitHealth = GetComponent<Health>();
    }

    private void OnEnable()
    {
        activeUnits.Add(this);
    }

    private void OnDisable()
    {
        activeUnits.Remove(this);
    }
    public void SetTeam(BattleTeam newTeam)
    {
    team = newTeam;
    }
}