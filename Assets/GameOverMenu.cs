using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{

public Text scoreText;
public GameObject gameManager;

void Start(){
        gameManager = GameObject.FindGameObjectWithTag("GameManager");
    scoreText.text = "Score: " + gameManager.GetComponent<gameManager>().score.ToString();
}

public void Restart(){
    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

public void Menu(){
        SceneManager.LoadScene(0);
}
public void Quit(){
    Application.Quit();
}

}
