using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuUI : MonoBehaviour
{

    public GameObject CreditsPanel;
    public GameObject StartPanel;
    public GameObject GamePanel;
    public int HardGameIndex = 2;
    public int EasyGameIndex = 1;
    public int GodGameIndex = 3;

    public void Quit()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        StartPanel.SetActive(false);
        GamePanel.SetActive(true);
    }

    public void Credit()
    {
        StartPanel.SetActive(false);
        CreditsPanel.SetActive(true);
    }
    public void Back()
    {
        StartPanel.SetActive(true);
        CreditsPanel.SetActive(false);
    }
    
    public void HardGame()
    {
        SceneManager.LoadScene(HardGameIndex);
    }
    public void EasyGame()
    {
        SceneManager.LoadScene(EasyGameIndex);
    }

    public void GodGame()
    {
        SceneManager.LoadScene(GodGameIndex);
    }

}
