using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpelerManager : MonoBehaviour
{
    public static SpelerManager Instance { get; private set; }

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
