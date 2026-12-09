using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpelerManager : MonoBehaviour
{
    public static SpelerManager Instance;
    public int currentPlayers = 0;
    public List<PlayerInput> Players = new List<PlayerInput>();
    int totalPlayers;

    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void OnPlayerJoined(PlayerInput player)
    {
        currentPlayers++;
        totalPlayers = currentPlayers;
        Players.Add(player);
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
