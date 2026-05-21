using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerUIInteraction : MonoBehaviour
{
    private SimpleMove moveScript;
    public bool inUI;
    private PlayerData playerData;
    public TextMeshProUGUI pNumText;
    private void Awake()
    {
        playerData = GetComponent<PlayerData>();
        moveScript = GetComponent<SimpleMove>();

        pNumText.text = "P" + (playerData.playerID + 1).ToString();
    }

    private void OnEnable()
    {
        CompanyEvents.UIOpenedEvent += OnUIOpened;
        CompanyEvents.UIClosedEvent += OnUIClosed;
    }

    private void OnDisable()
    {
        CompanyEvents.UIOpenedEvent -= OnUIOpened;
        CompanyEvents.UIClosedEvent -= OnUIClosed;
    }

    private void OnUIOpened()
    {
        inUI = true;

        if (moveScript != null)
        {
            moveScript.movementEnabled = false;
        }
    }

    private void OnUIClosed()
    {
        inUI = false;

        if (moveScript != null)
        {
            moveScript.movementEnabled = true;
        }
    }
}
