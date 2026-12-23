using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{

    AudioSource backgrounM;

    void Start()
    {
        backgrounM = gameObject.GetComponent<AudioSource>();
        backgrounM.Play();
    }

    
}
