using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class IsometricCameraController : MonoBehaviour
{
    private List<GameObject> players = new List<GameObject>();

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float zoomSpeed = 3f;
    [SerializeField] private float minSize = 5f;
    [SerializeField] private float maxSize = 15f;

    public Vector3 offset = new Vector3(0, 161.9f, 0);

    private Camera cam;

    void Awake()
    {
        StartCoroutine(WaitRoutine());
        cam = GetComponent<Camera>();
    }

    void OnEnable()
    {
        //Debug.Log($"{name} enabled by {new System.Diagnostics.StackTrace()}");
    }


    IEnumerator WaitRoutine()
    {
        yield return null;
    }

    public void AddTarget(PlayerInput player)
    {
        if (player == null) return;
        GameObject go = player.gameObject;
        if (!players.Contains(go))
            players.Add(go);
    }

    public void RemoveTarget(PlayerInput player)
    {
        if (player == null) return;
        GameObject go = player.gameObject;
        players.Remove(go);
    }

    void Update()
    {
        if (players.Count == 0) return;

        // Get center of players
        Vector3 center = Vector3.zero;
        foreach (GameObject p in players)
        {
            if (p != null) center += p.transform.position;
        }
        center /= players.Count;

        // Move to center + offset
        Vector3 target = center + offset;
        transform.position = Vector3.Lerp(transform.position, target, moveSpeed * Time.deltaTime);

        // Zoom based on distance between players
        float distance = 0f;
        if (players.Count > 1)
        {
            distance = Vector3.Distance(players[0].transform.position, players[1].transform.position);
        }

        float targetSize = Mathf.Lerp(minSize, maxSize, distance / 20f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, zoomSpeed * Time.deltaTime);
    }
}