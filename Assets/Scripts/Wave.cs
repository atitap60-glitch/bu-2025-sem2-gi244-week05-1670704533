using System;
using UnityEngine;

[Serializable]
public class Wave
{
    public GameObject[] enemyprefabs;
    public int gamecount;
    public float spawmInterval = 1f;
    public float waveIntercal = 5f;
}
