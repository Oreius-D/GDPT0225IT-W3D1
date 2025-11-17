using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 0; i < 10; i++)
        {
            stampaTabellina(i + 1);
            Debug.Log("------------------------------------------------------------------");
        }
    }

    private void stampaTabellina(int v)
    {
        for (int i = 0; i < 10; i++)
        {
            Debug.Log(v + " * " + (i + 1) + " = " + (v * (i + 1)));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
