using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BinScript : MonoBehaviour
{

    public GameObject effect;
    Animator canAnim;
    GameObject gamemanager;
    GameObject mainCam;
    public float speed = 20f;
    GameObject player;

    void Start()
    {
        gamemanager = GameObject.FindGameObjectWithTag("GameManager");
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        canAnim = mainCam.GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D colInfo)
    {
        if (colInfo.CompareTag("Player"))
        {
            Instantiate(effect, transform.position, Quaternion.identity);
            canAnim.SetTrigger("shake");
            gamemanager.GetComponent<gameManager>().IncreaseScore();
            player.GetComponent<PlayerMovement>().ChangeSprite();
            Destroy(gameObject);
        }
    }
}
