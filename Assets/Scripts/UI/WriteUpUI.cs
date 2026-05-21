using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WriteUpUI : MonoBehaviour, IPlayerUI
{
    public List<Image> writeUpDisplays = new List<Image>();
    private WriteUpScript wuSc;

    public void SetTarget(GameObject target)
    {
        wuSc = target.GetComponent<WriteUpScript>();
        if (wuSc == null) return;

        wuSc.OnWrittenUp += ShowWriteUpImage;
        wuSc.OnResetWriteUps += ClearWriteUpUI;
    }

    void ShowWriteUpImage(int numWriteUp)
    {
        if (numWriteUp < 0)
        {
            ClearWriteUpUI();
            return;
        }
        writeUpDisplays[numWriteUp].enabled = true;
    }

    void ClearWriteUpUI()
    {
        foreach (var image in writeUpDisplays)
        {
            image.enabled = false;
        }
    }

    private void Awake()
    {
        ClearWriteUpUI();
    }
}
