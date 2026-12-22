using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Match")]
    [SerializeField] private MatchTimer matchTimer;

    [Header("Player buildings")]
    [SerializeField] private Health playerCastle;
    [SerializeField] private Health playerLeftTower;
    [SerializeField] private Health playerRightTower;

    [Header("Enemy buildings")]
    [SerializeField] private Health enemyCastle;
    [SerializeField] private Health enemyLeftTower;
    [SerializeField] private Health enemyRightTower;

    [Header("Result UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text detailsText;

    private bool matchFinished;
    private bool restarting;

    private void Awake()
    {
        Time.timeScale = 1f;
        resultPanel.SetActive(false);
    }

    private void OnEnable()
    {
        playerCastle.Destroyed += OnPlayerCastleDestroyed;
        enemyCastle.Destroyed += OnEnemyCastleDestroyed;
        matchTimer.TimeExpired += OnTimeExpired;
    }

    private void OnDisable()
    {
        playerCastle.Destroyed -= OnPlayerCastleDestroyed;
        enemyCastle.Destroyed -= OnEnemyCastleDestroyed;
        matchTimer.TimeExpired -= OnTimeExpired;
    }

    private void OnPlayerCastleDestroyed()
    {
        FinishMatch("DEFEAT", "Your fortress destroyed");
    }

    private void OnEnemyCastleDestroyed()
    {
        FinishMatch("VICTORY", "Enemy fortress destroyed");
    }

    private void OnTimeExpired()
    {
        int playerScore = CountDestroyed(enemyLeftTower, enemyRightTower);
        int enemyScore = CountDestroyed(playerLeftTower, playerRightTower);

        int playerHP = playerCastle.CurrentHealth
                     + playerLeftTower.CurrentHealth
                     + playerRightTower.CurrentHealth;

        int enemyHP = enemyCastle.CurrentHealth
                    + enemyLeftTower.CurrentHealth
                    + enemyRightTower.CurrentHealth;

        // Спочатку порівнюємо знищені вежі. За рівності — HP споруд.
        int comparison = playerScore.CompareTo(enemyScore);

        if (comparison == 0)
            comparison = playerHP.CompareTo(enemyHP);

        string title = "DRAW";

        if (comparison > 0)
            title = "VICTORY";
        else if (comparison < 0)
            title = "DEFEAT";

        string details =
            $"Destroyed towers: you {playerScore} — {enemyScore} opponent\n" +
            $"Building HP: you {playerHP} — {enemyHP} opponent";

        FinishMatch(title, details);
    }

    private int CountDestroyed(Health leftTower, Health rightTower)
    {
        int count = 0;

        if (leftTower.IsDestroyed)
            count++;

        if (rightTower.IsDestroyed)
            count++;

        return count;
    }

    private void FinishMatch(string title, string details)
    {
        if (matchFinished)
            return;

        matchFinished = true;
        ArenaAudio.Instance?.Finish(title);
        matchTimer.StopTimer();
        StopBattle();

        resultText.text = title;
        detailsText.text = details;
        resultPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void StopBattle()
    {
        // Вимикаємо також компоненти на юнітах і снарядах,
        // які з’явилися вже під час матчу.
        MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(
            FindObjectsSortMode.None
        );

        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is WarriorMovement ||
                behaviour is TowerAttack ||
                behaviour is TowerProjectile ||
                behaviour is EnemyAI ||
                behaviour is UnitPlacement ||
                behaviour is SpellArea ||
                behaviour is CardSystem ||
                behaviour is EnergyManager)
            {
                behaviour.enabled = false;
            }
        }
    }

    public void RestartMatch()
    {
        if (restarting)
            return;

        Scene arena = SceneManager.GetActiveScene();

        if (arena.buildIndex < 0)
        {
            Debug.LogError(
                "Додай сцену Arena до Scene List у File → Build Profiles."
            );
            return;
        }

        restarting = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(arena.buildIndex);
    }
}