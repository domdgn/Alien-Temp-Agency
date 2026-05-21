using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerData : MonoBehaviour
{
    public int playerID = 0;
    public List<InputDevice> lastDevices = new List<InputDevice>();

    public string playerName;
    public string playerDescription;

    [SerializeField] NamesData namesData;

    public string GenerateRandomName()
    {
        if (namesData.firstNames.Count == 0 || namesData.lastNames.Count == 0) return "UNNAMED ALIEN";

        string first = namesData.firstNames[Random.Range(0, namesData.firstNames.Count)];
        string last = namesData.lastNames[Random.Range(0, namesData.lastNames.Count)];
        return $"{first} {last}";
    }

    public string RandomBio()
    {
        string bio = namesData.aboutParagraphs[Random.Range(0, namesData.aboutParagraphs.Count)];
        return bio;
    }
}