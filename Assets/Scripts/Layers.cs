using UnityEngine;

public static class Layers
{
    public static readonly int HeldProps = LayerMask.NameToLayer("HeldProps");
    public static readonly int Props = LayerMask.NameToLayer("Props");
    public static readonly int Interactables = LayerMask.NameToLayer("Interactables");
    public static readonly int Players = LayerMask.NameToLayer("Players");
}