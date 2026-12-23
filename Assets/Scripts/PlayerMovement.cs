using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public Transform player;
    public Vector2 newPos;
    public float YMovement = 3f;
    public float speed = 100f;
    private bool playerMoving = false;
    public float mapHeight = 3f;

    public int health = 3;
    public GameObject effect;
    public Animator canAnim;
    public float waitTime = 1f;
    public float slowdownTime = 0.6f;

    public Sprite[] playerSprite;
    public int previousSprite;
    

    void Update() {
       
        
      player.position = Vector2.MoveTowards(player.position, newPos, speed * Time.deltaTime);
        

       if(Input.GetAxisRaw("Vertical") == 1 && transform.position.y < mapHeight){
           if(playerMoving == false){
            canAnim.SetTrigger("shake");

            Instantiate(effect, transform.position, Quaternion.identity);
            newPos = new Vector2(player.position.x, player.position.y + YMovement);
            playerMoving = true;
           }

       } else if(Input.GetAxisRaw("Vertical") == -1 && transform.position.y > -mapHeight ){
           if(playerMoving == false){
            canAnim.SetTrigger("shake");
            Instantiate(effect, transform.position, Quaternion.identity);
            newPos = new Vector2(player.position.x, player.position.y - YMovement);
                playerMoving = true;
           }
       } else {
           newPos = player.position;
           player.position = newPos;
           playerMoving = false;
       }
       
    }
    public void ChangeSprite()
    {
        int rand = Random.Range(0, playerSprite.Length);
        while (rand == previousSprite)
        {
            rand = Random.Range(0, playerSprite.Length);
        }
       
            gameObject.GetComponent<SpriteRenderer>().sprite = playerSprite[rand];
            previousSprite = rand;
    }
}
