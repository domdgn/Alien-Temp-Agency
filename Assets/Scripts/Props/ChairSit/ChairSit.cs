using System;
using System.Collections.Generic;
using UnityEngine;

public class ChairSit : MonoBehaviour
{
    public List<SitSlot> sitSlots = new List<SitSlot>();
}

[Serializable]
public class SitSlot
{
    public Transform sitPos;
    public bool taken;
}
