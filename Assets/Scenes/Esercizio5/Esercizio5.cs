using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio5 : MonoBehaviour
{
    [SerializeField] int dimensione;
    [SerializeField] int minimo;
    [SerializeField] int massimo;
    [SerializeField] int plusDimensione;
    [SerializeField] int minusDimensione;


    // Start is called before the first frame update
    void Start()
    {
        int[] arrayBase = GeneraArray(dimensione, minimo, massimo);
        StampaArray(arrayBase);
        int[] arrayResult = CambiaDimensioneArray(arrayBase, plusDimensione);
        StampaArray(arrayResult);
        arrayResult = CambiaDimensioneArray(arrayBase, minusDimensione);
        StampaArray(arrayResult);
        arrayResult = CambiaDimensioneArray(arrayBase, dimensione);
        StampaArray(arrayResult);
    }

    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];

        for (int i = 0; i < dimensione; i++)
        {
            array[i] = UnityEngine.Random.Range(minimo, massimo + 1);
        }

        return array;
    }

    int[] CambiaDimensioneArray(int[] array, int dimensione)
    {
        int[] nuovo = new int[dimensione];

        // Copia la parte che ci sta
        int limite = Mathf.Min(array.Length, dimensione);

        for (int i = 0; i < limite; i++)
        {
            nuovo[i] = array[i];
        }

        return nuovo;
    }

    void StampaArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
