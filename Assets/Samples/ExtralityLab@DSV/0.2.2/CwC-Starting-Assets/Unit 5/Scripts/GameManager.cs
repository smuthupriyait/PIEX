// Gives us the List<T> type (a list that can grow and shrink)
using System.Collections.Generic;
using UnityEngine;

// The Game Manager controls the game: for now it just holds the list of targets it can spawn
public class GameManager : MonoBehaviour
{
    // All the target prefabs (Good 1, Good 2, Good 3, Bad 1). Assigned in the Inspector.
    public List<GameObject> targets;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
