using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Match Settings")]
    public float MatchDuration = 120f;
    public int ScoreToWin = 10;
    public float RespawnTime = 3f;

    [Header("References")]
    public Transform[] SpawnPoints;
    public GameObject WeaponPickupPrefab; // For spawning weapons (optional feature)

    // Game State
    public bool GameRunning = false;
    public float TimeRemaining;
    
    // Players
    public PlayerController Player1;
    public PlayerController Player2;

    // Scores
    public int P1Score = 0;
    public int P2Score = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        TimeRemaining = MatchDuration;
        GameRunning = true;
        
        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameRunning)
        {
            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0)
            {
                EndMatch();
            }

            // Simple pause toggle
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
    }

    public void AddScore(int playerIndex, int amount)
    {
        if (!GameRunning) return;

        if (playerIndex == 1) P1Score += amount;
        else P2Score += amount;

        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (P1Score >= ScoreToWin || P2Score >= ScoreToWin)
        {
            EndMatch();
        }
    }

    private void EndMatch()
    {
        GameRunning = false;
        Debug.Log("Game Over!");
        // Logic to show win screen would go here
        // For now, just reload scene after 5 seconds
        StartCoroutine(RestartGameRoutine());
    }

    private IEnumerator RestartGameRoutine()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PlayerDied(PlayerController victim)
    {
        StartCoroutine(RespawnRoutine(victim));
    }

    private IEnumerator RespawnRoutine(PlayerController p)
    {
        p.gameObject.SetActive(false);
        yield return new WaitForSeconds(RespawnTime);
        
        Transform spawn = GetRandomSpawnPoint();
        p.TeleportTo(spawn.position, spawn.rotation);
        p.Revive();
        p.gameObject.SetActive(true);
    }

    public Transform GetRandomSpawnPoint()
    {
        if (SpawnPoints.Length == 0) return transform;
        return SpawnPoints[Random.Range(0, SpawnPoints.Length)];
    }
    
    // Toggle pause
    public void TogglePause() {
        if (Time.timeScale > 0) {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        } else {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
