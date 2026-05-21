using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FireHireManager : MonoBehaviour
{
    [Header("References")]
    public PlayerInputManager playerInputManager;
    public HireMenuScript hireMenuScript;

    public Transform spawnPoint;

    [Header("Current Employees")]
    [SerializeField] private List<PlayerInput> currentEmployees = new List<PlayerInput>();

    [Header("Fired Employees")]
    [SerializeField] private FiredData firedEmployee;

    public CoopUIManager uiMgr;

    int maxEmployees = 2;

    private void OnEnable()
    {
        CompanyEvents.OnFireEmployee += FireEmployee;
        CompanyEvents.HireMenuEvent += HireMenuInteraction;
    }

    private void OnDisable()
    {
        CompanyEvents.OnFireEmployee -= FireEmployee;
        CompanyEvents.HireMenuEvent -= HireMenuInteraction;
    }

    public void HireMenuInteraction(bool hired)
    {
        if (firedEmployee == null) return;

        if (hired)
        {
            StartCoroutine(RehireFiredEmployee());
        }
    }

    public IEnumerator RehireFiredEmployee()
    {
        playerInputManager.EnableJoining();

        FiredData record = firedEmployee;

        yield return null;

        string pname = record.applicatioName;
        string pdesc = record.applicatioDescription;

        firedEmployee = null;
        record.devices.Clear();

        var newPlayer = PlayerInput.Instantiate(playerInputManager.playerPrefab, pairWithDevices: record.devices.ToArray());

        StartCoroutine(TeleportPlayerCoroutine(newPlayer));

        var newPlayerData = newPlayer.GetComponent<PlayerData>();
        newPlayerData.playerID = record.playerID;
        newPlayerData.lastDevices = record.devices;
        newPlayerData.playerName = pname;
        newPlayerData.playerDescription = pdesc;

        currentEmployees.Add(newPlayer);

        newPlayer.GetComponent<WriteUpScript>()?.ResetWriteUps();
        uiMgr.AssignPlayerAsUITarget(newPlayer);

        Debug.Log($"Rehired player {newPlayerData.playerID} with {record.devices.Count} devices.");

        playerInputManager.DisableJoining();
    }

    public void FireEmployee(PlayerInput fire)
    {
        if (fire == null) return;

        var data = fire.GetComponent<PlayerData>();
        if (data == null) return;

        var record = new FiredData();
        record.playerID = data.playerID;
        record.devices = data.lastDevices;
        record.applicatioName = data.GenerateRandomName();
        record.applicatioDescription = data.RandomBio();

        firedEmployee = record;

        if (currentEmployees.Contains(fire)) { currentEmployees.Remove(fire); }

        CompanyEvents.PlayerFired?.Invoke(fire);

        if (currentEmployees.Count <= 0)
        {
            CompanyEvents.BothEmployeesFired?.Invoke();
        }

        var grab = fire.GetComponent<PlayerGrab>();
        if (grab != null)
        {
            grab.DropHeldObj();
        }

        Destroy(fire.gameObject);

        Debug.Log($"Fired player {record.playerID}, saved {record.devices.Count} devices.");
    }

    public void HireEmployee(PlayerInput playerInput)
    {
        int nextID = GetNextPlayerID();
        PlayerData data = playerInput.GetComponent<PlayerData>();
        data.playerID = nextID;

        data.playerName = data.GenerateRandomName();
        data.playerDescription = data.RandomBio();

        WriteUpScript wuSc = playerInput.gameObject.GetComponent<WriteUpScript>();
        wuSc.ResetWriteUps();

        currentEmployees.Add(playerInput);
        playerInput.gameObject.SetActive(true);
        Debug.Log($"Hired {playerInput.name} with Player ID {data.playerID}.");
        uiMgr.AssignPlayerAsUITarget(playerInput);

        CompanyEvents.OnHireEmployee?.Invoke();

        if (currentEmployees.Count >= maxEmployees)
        {
            playerInputManager.DisableJoining();
            Debug.Log("Max employees reached. Joining disabled.");
        }
    }

    private int GetNextPlayerID()
    {
        bool id0Taken = false;

        foreach (var p in currentEmployees)
        {
            var data = p.GetComponent<PlayerData>();
            if (data == null) continue;

            if (data.playerID == 0) id0Taken = true;
        }

        return id0Taken ? 1 : 0;
    }

    public List<PlayerInput> returnEmployees()
    {
        if (currentEmployees.Count > 0)
        {
            return currentEmployees;
        }
        return null;
    }
    public FiredData ReturnFiredEmployee()
    {
        return firedEmployee;
    }

    private IEnumerator TeleportPlayerCoroutine(PlayerInput player)
    {
        var offgasScript = player.GetComponent<OffgasScript>();
        offgasScript.enabled = false;

        var simpleMpve = player.GetComponent<SimpleMove>();
        simpleMpve.movementEnabled = false;
        simpleMpve.enabled = false;

        var rb = player.GetComponent<Rigidbody>();
        rb.isKinematic = true;

        player.transform.position = spawnPoint.position;

        yield return null;

        offgasScript.enabled = true;
        simpleMpve.enabled = true;
        simpleMpve.movementEnabled = true;
        rb.isKinematic = false;
    }
}

[System.Serializable]
public class FiredData
{
    public List<InputDevice> devices = new List<InputDevice>();
    public int playerID;

    public string applicatioName;
    public string applicatioDescription;
}

