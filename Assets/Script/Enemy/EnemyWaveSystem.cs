using System.Collections;
using UnityEngine;

public class EnemyWaveSystem : MonoBehaviour
{
    public static EnemyWaveSystem Instance;
    public GameObject enemyParent;
    public Wave[] waves;
    private int currentWave = 0;
    public int enemiesAlive = 0;
    BoxCollider2D spawnArea;
    private bool isSpawming;
    
    [System.Serializable]
    public class Wave
    {
        public GameObject[] enemiePrefabs;
        public int enemyCount;
        public float spawnDelay = 1f;
        public float waveDelay = 1f;
    }

    void Start()
    {
        Instance = this;
        spawnArea = GetComponent<BoxCollider2D>();
        StartCoroutine(StartWave());
    }
    IEnumerator StartWave()
    {
        Wave wave= waves[currentWave];

        yield return new WaitForSeconds(wave.waveDelay);
        isSpawming=true;
        enemiesAlive = 0;
        UIManager.Instance.UpdateEnemyCount(enemiesAlive);
        for (int i = 0; i < wave.enemyCount; i++)
        {
            int randomIndex = Random.Range(0, wave.enemiePrefabs.Length);
            SpawnEnemy(wave.enemiePrefabs[randomIndex]);
            yield return new WaitForSeconds(wave.spawnDelay);
        }
        isSpawming=false;
        TryAdvanceWave();
    }
    void SpawnEnemy(GameObject enemies)
    {
        
        Bounds spawnBounds = spawnArea.bounds;
        Vector3 spawnPos = new Vector2(Random.Range(spawnBounds.min.x,spawnBounds.max.x),Random.Range(spawnBounds.min.y,spawnBounds.max.y));
        Instantiate(enemies, spawnPos, Quaternion.identity,enemyParent.transform);
        enemiesAlive++;
        UIManager.Instance.UpdateEnemyCount(enemiesAlive);
    }    

    public void KillEnemy()
    {
        if(enemiesAlive <= 0) return;
        enemiesAlive--;
        UIManager.Instance.UpdateEnemyKilledCount();
        UIManager.Instance.UpdateEnemyCount(enemiesAlive);
        TryAdvanceWave();
    }
    private void TryAdvanceWave()
    {
        if(isSpawming || enemiesAlive>0) return;
        currentWave++;
        if(currentWave < waves.Length)
        {
            StartCoroutine(StartWave());
        }    
        else
        {
            Debug.Log("Waves Completed");
            UIManager.Instance.ShowResultScreen(true);
        }
    }        
}