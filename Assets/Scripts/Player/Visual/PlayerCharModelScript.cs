using System.Collections;
using UnityEngine;

public class PlayerCharModelScript : MonoBehaviour
{
    private PlayerData playerData;
    [SerializeField] GameObject lindaModel;
    [SerializeField] GameObject kevinModel;
    
    [SerializeField] GameObject nameTag;
    [SerializeField] GameObject idTag;

    [SerializeField] Transform kevinIDPos;

    private void Awake()
    {
        playerData = GetComponent<PlayerData>();
        SetModel();
    }

    private void SetModel()
    {
        if (playerData.playerID == 0)
        {
            lindaModel.SetActive(true);
            kevinModel.SetActive(false);
        }
        else
        {
            lindaModel.SetActive(false);
            kevinModel.SetActive(true);

            idTag.transform.position = kevinIDPos.position;
        }
    }

    public Animator GetAnimator()
    {
        if (playerData.playerID == 0)
        {
            return lindaModel.GetComponent<Animator>();
        }
        else
        {
            return kevinModel.GetComponent<Animator>();
        }
    }
}
