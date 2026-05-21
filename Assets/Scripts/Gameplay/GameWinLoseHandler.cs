using UnityEngine;

public class GameWinLoseHandler : MonoBehaviour
{
    private bool gameEnded = false;

    private void OnEnable()
    {
        CompanyEvents.OnBankrupt += OnGameWin;
        CompanyEvents.BothEmployeesFired += OnGameLose;
        CompanyEvents.GameLose += OnGameLose;
    }
    private void OnDisable()
    {
        CompanyEvents.OnBankrupt -= OnGameWin;
        CompanyEvents.BothEmployeesFired -= OnGameLose;
        CompanyEvents.GameLose -= OnGameLose;
    }

    public void OnGameWin()
    {
        if (gameEnded) return;
        gameEnded = true;
        SceneTransitionManager.Instance.LoadScene("GameEndWin");
    }

    public void OnGameLose()
    {
        if (gameEnded) return;
        gameEnded = true;
        SceneTransitionManager.Instance.LoadScene("GameEndLose");
    }
}
