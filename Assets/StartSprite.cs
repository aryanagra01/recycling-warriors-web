using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class StartSprite : MonoBehaviour
{

    private float timeBetweenSpawn;
    public float startTimeBetweenSpawn;
    public float decreaseTime;
    public float minTime = 0.65f;

    public Sprite[] gameSprite;
    int previousSprite;

    private void Update()
    {
        if (timeBetweenSpawn <= 0)
        {
            int rand = Random.Range(0, gameSprite.Length);
            while (rand == previousSprite)
            {
                rand = Random.Range(0, gameSprite.Length);
            }
            gameObject.GetComponent<SpriteRenderer>().sprite = gameSprite[rand];
            previousSprite = rand;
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
