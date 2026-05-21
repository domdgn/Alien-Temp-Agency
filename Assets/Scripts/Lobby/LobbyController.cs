using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class LobbyController : MonoBehaviour
{
    public FireHireManager fireHire;
    public bool readyToPlay = false;

    public Transform[] spawnPoints;
    private List<PlayerInput> players = new List<PlayerInput>();

    private LobbyVisualsMgr lobbyVisualsMgr;

    private void Awake()
    {
        if (fireHire == null)
        {
            fireHire = FindFirstObjectByType<FireHireManager>();
        }

        lobbyVisualsMgr = GetComponent<LobbyVisualsMgr>();
    }

    private void OnEnable()
    {
        CompanyEvents.OnHireEmployee += CheckPlayerCount;
    }

    private void OnDisable()
    {
        CompanyEvents.OnHireEmployee -= CheckPlayerCount;
    }

    void CheckPlayerCount()
    {
        players = fireHire.returnEmployees();

        if (players.Count >= 2)
        {
            readyToPlay = true;
            lobbyVisualsMgr?.OnReadyToStart();
        }
        else
        {
            readyToPlay = false;
            lobbyVisualsMgr?.OnNotReadyToStart();
        }
    }

    public void StartGame()
    {
        if (!readyToPlay) return;

        StartCoroutine(TeleportPlayersCoroutine());
    }

    private IEnumerator TeleportPlayersCoroutine()
    {
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];

            var sitScript = player.GetComponent<PlayerSit>();
            if (sitScript != null) sitScript.ForceUnsit();

            var offgasScript = player.GetComponent<OffgasScript>();
            if (offgasScript != null) offgasScript.enabled = false;

            var simpleMpve = player.GetComponent<SimpleMove>();
            simpleMpve.movementEnabled = false;
            if (simpleMpve != null) simpleMpve.enabled = false;

            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            player.transform.position = spawnPoints[i % spawnPoints.Length].position;
        }

        yield return null;

        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];

            var offgasScript = player.GetComponent<OffgasScript>();
            if (offgasScript != null) offgasScript.enabled = true;

            var simpleMpve = player.GetComponent<SimpleMove>();
            if (simpleMpve != null) simpleMpve.enabled = true;
            simpleMpve.movementEnabled = true;

            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;
        }

        yield return null;

        lobbyVisualsMgr?.OnGameStarted();
    }

}