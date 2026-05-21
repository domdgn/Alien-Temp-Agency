using System.Collections;
using TMPro;
using UnityEngine;

public class NameTagDisplay : MonoBehaviour
{
    public TextMeshProUGUI nametag, tagname;
    private PlayerData playerData;

    private void Awake()
    {
        playerData = GetComponentInParent<PlayerData>();
        StartCoroutine(WaitFrame());
    }

    IEnumerator WaitFrame()
    {
        yield return null;
        if (playerData != null && !string.IsNullOrEmpty(playerData.playerName))
        {
            string firstName = playerData.playerName.Split(' ')[0];
            string secondName = playerData.playerName.Split(' ')[1];
            string secondInitial = secondName.Length > 0 ? secondName[0].ToString() + "." : "";
            nametag.text = firstName + " " + secondInitial;
            tagname.text = firstName + " " + secondInitial;
        }
    }
}
