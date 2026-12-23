using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColourBins : MonoBehaviour
{
    public GameObject effect;
    Animator canAnim;
    GameObject gamemanager;
    GameObject mainCam;
    public float speed = 10f;
    GameObject player;
    int binNumber;
    public int damage = 1;
    public GameObject badEffect;

    void Start()
    {
        gamemanager = GameObject.FindGameObjectWithTag("GameManager");
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        canAnim = mainCam.GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");

        if(gameObject.tag == "plastic")
        {
            binNumber = 0;
        }
        if (gameObject.tag == "can")
        {
            binNumber = 1;
        }
        if (gameObject.tag == "paper")
        {
            binNumber = 2;
        }
    }
    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D colInfo)
    {
        int objectType = player.GetComponent<PlayerMovement>().previousSprite;
        if (objectType == binNumber)  
        {
            Instantiate(effect, transform.position, Quaternion.identity);
            canAnim.SetTrigger("shake");
            gamemanager.GetComponent<gameManager>().IncreaseScore();
            player.GetComponent<PlayerMovement>().ChangeSprite();
            Destroy(gameObject);      
        } else
        {
            Instantiate(badEffect, transform.position, Quaternion.identity);
            canAnim.SetTrigger("shake");
            gamemanager.GetComponent<gameManager>().health -= damage;
            Destroy(gameObject);
      
        }
    }
}
