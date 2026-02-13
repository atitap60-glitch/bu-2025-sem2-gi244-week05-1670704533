using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Transform[] spawnPoint;

    public Wave wave;
    private int spawnEnemy = 0;
    private float nextSpawnTime = 0;

    public void changeWave(Wave wave)
    {
        this.wave = wave;
        spawnEnemy = 0;
        nextSpawnTime = Time.time;
    }   
    public bool Iscompleted()
    {
        return spawnEnemy >= wave.gamecount;
    }
    void Update()
    {
        float time = Time.time;
        if (spawnEnemy < wave.gamecount && time > nextSpawnTime) 
        {
            spawn();
            spawnEnemy++;
            nextSpawnTime = time + nextSpawnTime;
        }
    }
    void spawn()
    { 
        int enemyIndex = Random.Range(0, wave.enemyprefabs.Length);
        int pointIndex = Random.Range(0, spawnPoint.Length);
        
        var prefab = wave.enemyprefabs[enemyIndex];
        var point = spawnPoint[pointIndex];

        Instantiate(
            prefab,
            point.position,
            Quaternion.Euler(0, 180, 0)
        );
            
    }
}
