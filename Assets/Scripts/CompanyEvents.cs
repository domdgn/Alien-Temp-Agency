using System;
using UnityEngine;
using UnityEngine.InputSystem;

public static class CompanyEvents
{
    public static Action<PlayerInput> OnFireEmployee;
    public static Action OnHireEmployee;
    public static Action<bool> HireMenuEvent;

    public static Action<PlayerInput> PlayerFired;

    public static Action UIOpenedEvent;
    public static Action UIClosedEvent;

    public static Action OnBankrupt;
    public static Action BothEmployeesFired;
    public static Action GameLose;

    public static Action<Transform> OnPropBroken;

    public static Action<int, int> UpdatedStapleCount;
    public static Action<int> StaplesCollected;
}