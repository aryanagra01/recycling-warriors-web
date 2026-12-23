using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
public int damage = 1;
public float speed = 10;

public GameObject effect;
 Animator canAnim;
 GameObject mainCam;
  GameObject gameManager;

void Start(){
    mainCam = GameObject.FindGameObjectWithTag("MainCamera");
    canAnim = mainCam.GetComponent<Animator>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager");
}

void Update(){
    transform.Translate(Vector2.left * speed * Time.deltaTime );
}

    void OnTriggerEnter2D(Collider2D colinfo){
        if(colinfo.CompareTag("Player")){
            Instantiate(effect, transform.position, Quaternion.identity);
            canAnim.SetTrigger("shake");
            gameManager.GetComponent<gameManager>().health -= damage;
            Destroy(gameObject);
        }
    }
}
