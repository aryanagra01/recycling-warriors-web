using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerBin : MonoBehaviour
{
    public GameObject Bins;
    private float timeBetweenSpawn;
    public float startTimeBetweenSpawn;
    public float decreaseTime;
    public float minTime = 0.65f;

    private void Update()
    {
        if (timeBetweenSpawn <= 0)
        {
            Instantiate(Bins, transform.position, Quaternion.identity);
            timeBetweenSpawn = startTimeBetweenSpawn;
            if (startTimeBetweenSpawn > minTime)
            {
                startTimeBetweenSpawn = startTimeBetweenSpawn - decreaseTime;
            }
        }
        else
        {
            timeBetweenSpawn = timeBetweenSpawn - Time.deltaTime;
        }
    }
}
