using ProjectDawn.SplitScreen;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoopUIManager : MonoBehaviour
{
    [SerializeField] GameObject player1UIRoot;
    [SerializeField] GameObject player2UIRoot;
    [SerializeField] GameObject mainCamera;

    [SerializeField] GameObject playerCam1;
    [SerializeField] GameObject playerCam2;

    private GameObject targetCam;

    private void OnEnable()
    {
        CompanyEvents.PlayerFired += UnassignPlayerAsUITarget;
    }

    private void OnDisable()
    {
        CompanyEvents.PlayerFired -= UnassignPlayerAsUITarget;
    }

    public void AssignPlayerAsUITarget(PlayerInput playerInput)
    {
        GameObject player = playerInput.gameObject;
        PlayerData playerData = player.GetComponent<PlayerData>();
        GameObject targetUIRoot = (playerData.playerID == 0) ? player1UIRoot : player2UIRoot;
        Assign(player, targetUIRoot);

        switch(playerData.playerID)
        {
            case 0: targetCam = playerCam1;
                break;
            case 1: targetCam = playerCam2;
                break;
            default: targetCam = playerCam1;
                break;
        }

        var split = mainCamera.GetComponent<SplitScreenEffect>();
        var cam = targetCam.GetComponent<Camera>();

        bool alreadyAdded = false;
        for (int i = 0; i < split.Screens.Count; i++)
        {
            if (split.Screens[i].Target == player.transform)
            {
                alreadyAdded = true;
                break;
            }
        }

        if (!alreadyAdded)
        {
            split.AddScreen(cam, player.transform);
        }

        Assign(player, mainCamera);
    }

    public void UnassignPlayerAsUITarget(PlayerInput playerInput)
    {
        GameObject player = playerInput.gameObject;
        PlayerData playerData = player.GetComponent<PlayerData>();
        //GameObject targetUIRoot = (playerData.playerID == 0) ? player1UIRoot : player2UIRoot;
        //Unassign(player, targetUIRoot);

        switch (playerData.playerID)
        {
            case 0:
                targetCam = playerCam1;
                break;
            case 1:
                targetCam = playerCam2;
                break;
            default:
                targetCam = playerCam1;
                break;
        }

        var a = mainCamera.GetComponent<SplitScreenEffect>();
        for (int i = 0; i < a.Screens.Count; i++)
        {
            if (a.Screens[i].Target == player.transform)
            {
                a.Screens.RemoveAt(i);
                break;
            }
        }
    }

    void Unassign(GameObject player, GameObject uiRoot)
    {
        if (uiRoot == null || player == null) return;

        uiRoot.SetActive(false);

        var uiComponents = uiRoot.GetComponentsInChildren<IPlayerUI>(true);
        foreach (var ui in uiComponents)
        {
            ui.SetTarget(null);
        }
    }

    void Assign(GameObject player, GameObject uiRoot)
    {
        if (uiRoot == null || player == null) return;

        uiRoot.SetActive(true);

        var uiComponents = uiRoot.GetComponentsInChildren<IPlayerUI>(true);
        foreach (var ui in uiComponents)
        {
            ui.SetTarget(player);
        }
    }
    void Unassign(GameObject uiRoot)
    {
        if (uiRoot == null) return;
        uiRoot.SetActive(false);
    }
}