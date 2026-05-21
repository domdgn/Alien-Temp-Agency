using UnityEngine;

public class PropPolishMgr : MonoBehaviour
{
    public static PropPolishMgr Instance;
    public DamagePopUp damagePopupPrefab;
    public DamagePopUp killPopUpPrefab;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else 
        { 
            Destroy(gameObject); 
        }
    }
}
