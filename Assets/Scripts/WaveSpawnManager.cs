using UnityEngine;


public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waves;
    public WaveController waveController;

    private int currentwave;

    void Start()
    {
        currentwave = 0;
        waveController.changeWave(waves[0]);    
    }

    void Update()
    {
        if (waveController.Iscompleted())
        {
            currentwave++;
            waveController.changeWave(waves[currentwave]);

        }
            
    }
}