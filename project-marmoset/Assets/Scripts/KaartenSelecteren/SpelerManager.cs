using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpelerManager : MonoBehaviour
{
    public static SpelerManager Instance { get; private set; }

    SpelerPunten spelerPunten;
    [System.Serializable]
    public struct SpelerPunten
    {
        public int HuidigePunten;
        public int TotalePunten;
    }
    private List<SpelerPunten> Punten = new List<SpelerPunten>();


    public int currentPlayers = 0;
    public List<PlayerInput> Players = new List<PlayerInput>();
    public int totalPlayers;




    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void GiveOrTakePoints(int points, int spelerID) //get spelerID from player, either from interact() or from Players[i].playerindex using a for loop
    {
        Debug.Log($"Point Stuff! {points}");
        Debug.Log($"Do points stuff to {spelerID}");

        //maak var SpelerPunten, add points aan huidige punten
        var varPunten = Punten[spelerID];
        varPunten.HuidigePunten += points;
        Punten[spelerID] = varPunten;
    }

    public void AddToTotalPoints()
    {
        for (int i = 0; i < Players.Count; i++)
        {
            //voeg voor elke speler huidigepunten toe aan totalepunten, leeg hierna huidigepunten
            var varPunten = Punten[i];
            varPunten.TotalePunten += varPunten.HuidigePunten;
            varPunten.HuidigePunten = 0;
            Punten[i] = varPunten;
            Debug.Log($"totale punten van speler{i} {Punten[i].TotalePunten}");
        }
    }

    void OnPlayerJoined(PlayerInput player)
    {
        currentPlayers++;
        totalPlayers = currentPlayers;
        Players.Add(player);
        var varPunt = new SpelerPunten();
        Punten.Add(varPunt);
        Debug.Log($"Player ID: {player.playerIndex}");
        Debug.Log($"Players in game: {currentPlayers}");
    }

    void OnPlayerLeft(PlayerInput player)
    {
        currentPlayers--;

        for (int i = 0; i < totalPlayers; i++)
        {
            if (player == Players[i])
            {
                Debug.Log($"Player: {Players[i].playerIndex} Left");
            }
        }
    }
}
