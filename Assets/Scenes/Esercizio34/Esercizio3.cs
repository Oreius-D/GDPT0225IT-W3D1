using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio3 : MonoBehaviour
{
    [SerializeField] int dimensione;
    [SerializeField] int minimo;
    [SerializeField] int massimo;


    // Start is called before the first frame update
    void Start()
    {
        int[] array = GeneraArray(dimensione, minimo, massimo);
        StampaArray(array);
        int min = TrovaMinimo(array);
        Debug.Log("Il minimo e': " + min);
        int max = TrovaMassimo(array);
        Debug.Log("Il massimo e': " +max);

        TrovaMinimi2(array);
        TrovaMassimi2(array);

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

    void StampaArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
    }

    int TrovaMinimo(int[] array)
    {
        int minimo = array[0];

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < minimo)
                minimo = array[i];
        }

        return minimo;
    }

    int TrovaMassimo(int[] array)
    {
        int massimo = array[0];

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > massimo)
                massimo = array[i];
        }

        return massimo;
    }

    void TrovaMinimi2(int[] array)
    {
        int min1 = int.MaxValue;
        int min2 = int.MaxValue;

        foreach (int n in array)
        {
            // --- MINIMI ---
            if (n < min1)
            {
                min2 = min1;  // il vecchio min1 diventa min2
                min1 = n;     // nuovo minimo assoluto
            }
            else if (n < min2)
            {
                min2 = n;     // nuovo secondo minimo
            }
        }

        Debug.Log("Il primo minimo e': " + min1);
        Debug.Log("Il secondo minimo e': " + min2);
    }

    void TrovaMassimi2(int[] array)
    {
        int max1 = int.MinValue;
        int max2 = int.MinValue;

        foreach (int n in array)
        {
            // --- MINIMI ---
            if (n > max1)
            {
                max2 = max1;  // il vecchio min1 diventa min2
                max1 = n;     // nuovo minimo assoluto
            }
            else if (n > max2)
            {
                max2 = n;     // nuovo secondo minimo
            }
        }

        Debug.Log("Il primo massimo e': " + max1);
        Debug.Log("Il secondo massimo e': " + max2);

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
