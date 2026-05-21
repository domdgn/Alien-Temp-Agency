using UnityEngine;
using UnityEngine.Events;

public class LobbyVisualsMgr : MonoBehaviour
{
    [Header("Lobby Events")]
    public UnityEvent onReadyToStartEvent;
    public UnityEvent onNotReadyToStartEvent;
    public UnityEvent onGameStartedEvent;

    public void OnReadyToStart()
    {
        onReadyToStartEvent?.Invoke();
    }

    public void OnNotReadyToStart()
    {
        onNotReadyToStartEvent?.Invoke();
    }

    public void OnGameStarted()
    {
        onGameStartedEvent?.Invoke();
    }
}
