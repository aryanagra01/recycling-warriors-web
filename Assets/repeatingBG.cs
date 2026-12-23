using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class repeatingBG : MonoBehaviour
{

    public float speed;
    public float endX;
    public float startX;

    
    void start()
    {
        startX = gameObject.GetComponent<SpriteRenderer>().bounds.size.x;
        endX = -startX;
    }

    void Update(){
        transform.Translate(Vector2.left * speed * Time.deltaTime);

    if(gameObject.transform.position.x < endX)
        {
            gameObject.transform.position = new Vector3(startX, 0f, 0f);
        }
    }

}
