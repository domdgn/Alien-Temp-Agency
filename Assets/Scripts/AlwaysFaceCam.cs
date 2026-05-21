using UnityEngine;

public class AlwaysFaceCam : MonoBehaviour
{
    public Vector3 rotationOffset;
    public bool andRotate = false;
    public Vector3 rotateAxis = Vector3.up;
    public float rotateSpeed = 20f;

    private Vector3 dirToCam = new Vector3();

    void Update()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (cam.orthographic)
        {
            dirToCam = -cam.transform.forward;
        }
        else
        {
            dirToCam = (cam.transform.position - transform.position).normalized;
        }

        transform.rotation = Quaternion.LookRotation(dirToCam, cam.transform.up);
        transform.rotation *= Quaternion.Euler(rotationOffset);

        if (andRotate)
        {
            transform.Rotate(rotateAxis * rotateSpeed * Time.deltaTime, Space.Self);
        }
    }
}
