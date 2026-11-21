using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManager : MonoBehaviour
{
 

 



    public static GameManager Instance { get; private set; }
    public List<CatScritpableObject> Cats = new();
    public List<CatScritpableObject> CurrentCats = new();


    private int currentcountcats = 0;
    public int currentDay = 0;
    public int maxcountcats = 5;

    public static Action nextday;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDisable()
    {
        nextday -= NextDaySetup;
    }
    private void OnEnable()
    {
        nextday += NextDaySetup;
    }
    private void Start()
    {
        nextday!.Invoke();
    }
    public void CountingCats()
    {
        if(currentcountcats <= maxcountcats)
        {

            nextday!.Invoke();
        }

    }
    

    private void NextDaySetup()
    {
        currentDay++;
        CurrentCats.Clear();

        if (Cats == null || Cats.Count == 0)
        {
            Debug.LogWarning("Lista Cats jest pusta.");
            return;
        }

        //int ileWylosowac = Mathf.Min(maxcountcats, Cats.Count);

        for (int i = 0; i < maxcountcats; i++)
        {
            int indeks = UnityEngine.Random.Range(0, Cats.Count);
            CurrentCats.Add(Cats[indeks]);
            Debug.Log(CurrentCats[i].name);
        }
    }


}
