using UnityEngine;

public interface IGrabbable
{
    void OnGrab(Transform player);
    void OnDrop();
    void OnPrimary();
    void OnSecondary();
    Quaternion GetOffsetRotation();
    Vector3 GetOffsetPosition();
    void OnHighlight();
    void OnUnHighlight();
}
