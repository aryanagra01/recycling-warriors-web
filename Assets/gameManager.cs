using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gameManager : MonoBehaviour
{
    public int score = 0;
    public Text scoreDisplay;
    public int health = 3;
    public GameObject gameOverMenu;
    public GameObject Player;
    public Text healthDisplay;

    public GameObject pauseMenuUI;
    public static bool GameIsPaused = false;
    void Update()
    {
        scoreDisplay.text = "Score: " + score.ToString();
        healthDisplay.text = " HP: " + health.ToString();
        if (health <= 0)
        {
            gameOverMenu.SetActive(true);
            Destroy(Player);
        }


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PauseMenu.GameIsPaused == true)
            {
               pauseMenuUI.GetComponent<PauseMenu>().Resume();
            }
            else
            {
                pauseMenuUI.GetComponent<PauseMenu>().PauseGame();
            }
        }

    }

    public void IncreaseScore()
    {
        score++;
    }
}


