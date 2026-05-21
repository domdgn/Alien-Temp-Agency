using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    public GameObject defaultHighlighted;
    public string startGameSceneName = "OfficeScene";

    private void OnEnable()
    {
        StartCoroutine(WaitFrame());
        defaultHighlighted.GetComponent<Selectable>()?.Select();
        StartCoroutine(WaitFrame());
        if(EventSystem.current.currentSelectedGameObject == null)
        {
            defaultHighlighted.GetComponent<Selectable>()?.Select(); // some weird race bug, presumably unity 6 funkiness
        }
    }

    //private void Update()
    //{
    //    Debug.Log(EventSystem.current.currentSelectedGameObject);
    //}

    IEnumerator WaitFrame()
    {
        yield return null;
    }

    public void StartGame()
    {
        SceneTransitionManager.Instance.LoadScene(startGameSceneName);
    }
    public void OptionsBtn()
    {
        Debug.LogWarning("NO OPTIONS MENU IMPLEMENTED YET");
    }
    public void CreditsBtn()
    {
        Debug.LogWarning("NO CREDITS MENU IMPLEMENTED YET");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
