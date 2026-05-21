using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class HireMenuScript : MonoBehaviour
{
    [SerializeField] FireHireManager mgr;
    [SerializeField] GameObject content;
    [SerializeField] GameObject noApplicationsText;

    [SerializeField] TextMeshProUGUI charName, body;

    [SerializeField] GameObject cancelBtnApps;
    [SerializeField] GameObject cancelBtnNoApps;

    private FiredData data;

    private void Start()
    {
        gameObject.SetActive(false);
    }
    private void Awake()
    {
        if (mgr == null)
        {
            mgr = FindFirstObjectByType<FireHireManager>();
        }
    }
    private void OnEnable()
    {
        //Time.timeScale = 0f;
        CompanyEvents.UIOpenedEvent?.Invoke();
        data = mgr.ReturnFiredEmployee();
        SetupMenu();
    }

    private void SetupMenu()
    {
        if (data == null || data.applicatioName == "")
        {
            content.SetActive(false);
            cancelBtnNoApps.SetActive(true);
            EventSystem.current.SetSelectedGameObject(cancelBtnNoApps);
            noApplicationsText.SetActive(true);
        }
        else
        {
            content.SetActive(true);
            noApplicationsText.SetActive(false);
            cancelBtnNoApps.SetActive(false);
            EventSystem.current.SetSelectedGameObject(cancelBtnApps);
            charName.text = data.applicatioName;
            body.text = data.applicatioDescription;
        }
    }
    private void OnDisable()
    {
        CompanyEvents.UIClosedEvent?.Invoke();
        //Time.timeScale = 1f;
    }

    public void OnHireBtnPressed()
    {
        CompanyEvents.HireMenuEvent?.Invoke(true);
        gameObject.SetActive(false);
    }

    public void OnRejectBtnPressed()
    {
        CompanyEvents.HireMenuEvent?.Invoke(false);
        gameObject.SetActive(false);
    }
}