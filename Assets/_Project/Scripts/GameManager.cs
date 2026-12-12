using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private InputSystem_Actions InputSystem_Actions;
    [SerializeField] private GameObject PilotPlayer;
    [SerializeField] private GameObject MechPlayer;
    // Track the current wave count
    private int waveCount = 0;
    private int wavesCompleted = 0;
    private bool isGamePlaying = false;
    // UI text elements
    [SerializeField] private TextMeshProUGUI waveCountText;
    [SerializeField] private TextMeshProUGUI EnemyCountText;    
    [SerializeField] private TextMeshProUGUI winText;
    [SerializeField] private TextMeshProUGUI wavesCompleteText;
    [SerializeField] private TextMeshProUGUI menuText;
    [SerializeField] private TextMeshProUGUI quitText;
    // UI buttons
    [SerializeField] private Button startButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button leaveMechButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button confirmQuitButton;
    [SerializeField] private Button cancelQuitButton;
    // Reference to the SpawnManager script
    [SerializeField] private SpawnManager spawnManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            // Hide the wave count text and game over UI elements in the menu scene
            waveCountText.gameObject.SetActive(false);
            winText.gameObject.SetActive(false);
            wavesCompleteText.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(false);
            menuButton.gameObject.SetActive(false);
            confirmQuitButton.gameObject.SetActive(false);
            cancelQuitButton.gameObject.SetActive(false);
            leaveMechButton.gameObject.SetActive(false);
            quitText.gameObject.SetActive(false);
            menuText.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
            startButton.gameObject.SetActive(true);
        }
        else
        {
            waveCountText.gameObject.SetActive(true);
            StartGame();
        }
    }
    //public void GameStart()
    //{        
                            
    //}

    public void UpdateEnemyCount(int enemycount)
    {
        EnemyCountText.text = "Enemies Remaining: " + enemycount;
    }

    public void UpdateWaveCount()
    {
        wavesCompleted = waveCount;
        if (wavesCompleted < 10) 
        {
        wavesCompleteText.text = "Waves Completed: 00" + wavesCompleted;
        } else if (wavesCompleted < 100) 
        {
            wavesCompleteText.text = "Waves Completed: 0" + wavesCompleted;
        }
        else
        {
            wavesCompleteText.text = "Waves Completed: " + wavesCompleted;
        }
        waveCount++;
        waveCountText.text = "Wave: " + waveCount;
    }

    public void GameOver()
    {
        if (isGamePlaying)
        {
            isGamePlaying = false;

            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(enemy);
            }
            // set the game state to not playing and show the Game Over UI elements
            spawnManager.SetGamePlaying(false);
            waveCountText.gameObject.SetActive(false);
            winText.gameObject.SetActive(true);
            wavesCompleteText.gameObject.SetActive(true);
            leaveMechButton.gameObject.SetActive(true);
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
        else
        {
            MechPlayer.SetActive(true);
            // set the game state to playing and reset the wave count
            isGamePlaying = true;
            spawnManager.SetGamePlaying(true);
            waveCount = 0;
            // Update the wave count text
            waveCountText.text = "Wave: " + waveCount;
            EnemyCountText.text = "Enemies Remaining: " + spawnManager.GetEnemyCount();
            // Hide Menu and Game Over UI elements
            wavesCompleteText.gameObject.SetActive(false);
            winText.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(false);
            startButton.gameObject.SetActive(false);
            quitButton.gameObject.SetActive(false);
            menuButton.gameObject.SetActive(false);
            confirmQuitButton.gameObject.SetActive(false);
            leaveMechButton.gameObject.SetActive(false);
            cancelQuitButton.gameObject.SetActive(false);
            menuText.gameObject.SetActive(false);
        }       
    }

    //public void LeaveMech(){}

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

    public void RestartGame() //need to rework to allow two player characters (The Mech & the 'Mech Pilot')
    {
       // MechPlayer.SetActive(true);
       // MechPlayer.transform.position =  spawnManager.GetMechSpawnPoint().position;
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitMech()
    {
        // Return controll to the player character and destroy the mech
        MechPlayer.SetActive(false);
        Debug.Log("Leaving Mech");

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
        
}
