using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private Transform[] enemySpawnPoints;

    private bool isGamePlaying = false;
    private int enemyCount;    
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform playerSpawnPoint;

    [SerializeField] private GameObject powerupPrefab;
    [SerializeField] private Transform[] powerupSpawnPoints;
      
    public int GetEnemyCount()
    {
        return enemyCount;
    }

    public Transform GetMechSpawnPoint()
    {
        return playerSpawnPoint;
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            int randomIndex = Random.Range(0, enemyPrefab.Length);
            Instantiate(enemyPrefab[randomIndex], enemySpawnPoints[Random.Range(0, enemySpawnPoints.Length)].position, enemyPrefab[randomIndex].transform.rotation);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isGamePlaying)
        {
            enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
            //Debug.Log("Enemy Count: " + enemyCount);
            if (enemyCount == 0)
            {
                gameManager.UpdateWaveCount();
                SpawnEnemyWave(gameManager.GetWaveCount());
                Instantiate(powerupPrefab, powerupSpawnPoints[Random.Range(0, powerupSpawnPoints.Length)].position + new Vector3(0, .5f, 0), powerupPrefab.transform.rotation);
            }
            else 
            {
                gameManager.UpdateEnemyCount(enemyCount);
            }
        }
        
    }

    public void SetGamePlaying(bool isPlaying)
    {
        isGamePlaying = isPlaying;
    }
}
