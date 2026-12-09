using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private InputSystem_Actions InputSystem_Actions;
    // Track the current wave count
    private int waveCount = 0;
    private bool isGamePlaying = false;
    // UI text elements
    [SerializeField] private TextMeshProUGUI waveCountText;
    [SerializeField] private TextMeshProUGUI EnemyCountText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI winText;
    [SerializeField] private TextMeshProUGUI menuText;
    [SerializeField] private TextMeshProUGUI quitText;
    // UI buttons
    [SerializeField] private Button startButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button confirmQuitButton;
    [SerializeField] private Button cancelQuitButton;
    // Reference to the SpawnManager script
    [SerializeField] private SpawnManager spawnManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().name != "Menu")
        {
            waveCountText.gameObject.SetActive(true);
            StartGame();
        }
    }

    public void UpdateEnemyCount(int enemycount)
    {
        EnemyCountText.text = "Enemies Remaining: " + enemycount;
    }

    public void UpdateWaveCount()
    {
        waveCount++;
        waveCountText.text = "Wave: " + waveCount + "/5";
    }

    public void GameOver()
    {
        if (isGamePlaying)
        {
            isGamePlaying = false;
            // set the game state to not playing and show the Game Over UI elements
            spawnManager.SetGamePlaying(false);
            gameOverText.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
            menuButton.gameObject.SetActive(true);
        }
    }

    private void GameWin()
    {
        if (isGamePlaying)
        {
            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(enemy);
            }
            isGamePlaying = false;
            // set the game state to not playing and show the Game Over UI elements
            spawnManager.SetGamePlaying(false);
            winText.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
            menuButton.gameObject.SetActive(true);
        }
    }

    public void StartGame()
    {
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            SceneManager.LoadScene("Mech Arena Auditorium");
        }
        // set the game state to playing and reset the wave count
        isGamePlaying = true;
        spawnManager.SetGamePlaying(true);
        waveCount = 0;
        // Update the wave count text
        waveCountText.text = "Wave: " + waveCount + "/5";
        EnemyCountText.text = "Enemies Remaining: " + spawnManager.GetEnemyCount() ;
        // Hide Menu and Game Over UI elements
        gameOverText.gameObject.SetActive(false);
        winText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        startButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(false);
        confirmQuitButton.gameObject.SetActive(false);
        cancelQuitButton.gameObject.SetActive(false);
        menuText.gameObject.SetActive(false);
    }

    public void MenuLoad()
    {
        //Load Menu Scene
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        // Show the quit confirmation UI elements and hide the start and quit buttons
        startButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        confirmQuitButton.gameObject.SetActive(true);
        cancelQuitButton.gameObject.SetActive(true);
        menuText.gameObject.SetActive(false);
        quitText.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        // Reload the current scene to restart the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ConfirmQuit()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void CancelQuit()
    {
        // Hide the quit confirmation UI elements and show the start and quit buttons
        confirmQuitButton.gameObject.SetActive(false);
        cancelQuitButton.gameObject.SetActive(false);
        startButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);
        menuText.gameObject.SetActive(true);
        quitText.gameObject.SetActive(false);
    }

    public int GetWaveCount()
    {
        return waveCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (waveCount > 5)
        {
            //Trigger Win Condition
            GameWin();
        }
    }
}
