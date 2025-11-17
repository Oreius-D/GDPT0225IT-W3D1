using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class Esercizio2 : MonoBehaviour
{

    [SerializeField] int number1;
    [SerializeField] int number2;
    [SerializeField] int number3;


    // Start is called before the first frame update
    void Start()
    {

        if (IsEven(number1))
            Debug.Log(number1 + " e' pari");
        else
            Debug.Log(number1 + " e' dispari");

        if(IsMultipleOf(number2, number3))
            Debug.Log(number3 + " e' multiplo di " + number2);
        else
            Debug.Log(number3 + " NON e' multiplo di " + number2);
    }

    bool IsEven(int number)
    {
        if (number % 2 == 0)
            return true;
        else
            return false;
    }

    bool IsMultipleOf(int baseNumber, int multiple)
    {
        if (multiple % baseNumber == 0)
            return true;
        else
            return false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
