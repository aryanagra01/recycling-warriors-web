using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerBinRan : MonoBehaviour
{
    public GameObject[] Bins;
    private float timeBetweenSpawn;
    public float startTimeBetweenSpawn;
    public float decreaseTime;
    public float minTime = 0.65f;
    int previousNum = 0;

    private void Update()
    {
        if (timeBetweenSpawn <= 0)
        {
            int rand = Random.Range(0, Bins.Length);
            while(rand == previousNum)
            {
                rand = Random.Range(0, Bins.Length);
            }
            Instantiate(Bins[rand], transform.position, Quaternion.identity);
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
