using Common;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// <summary>
/// 
/// </summary>
public class UIMainWindow : UIWindow
{
    void Start()
    {
        this.SetVisible(true);
        UIEventListener.GetListener(
        transform.FindChildByName("Start")).GetComponent<UIEventListener>().PointClick += OnGameStartButtonClick;
        UIEventListener.GetListener(
        transform.FindChildByName("Description")).GetComponent<UIEventListener>().PointClick += OnDescriptionButtonClick;
        UIEventListener.GetListener(
        transform.FindChildByName("Exit")).GetComponent<UIEventListener>().PointClick += OnEndGameButtonClick;
        UIEventListener.GetListener(
        transform.FindChildByName("Settings")).GetComponent<UIEventListener>().PointClick += OnSettingsButtonClick;
    }
    private void OnGameStartButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Start");
        UIManager.Instance.GetWindow<ReadyWindow>().SetVisible(true);
        this.SetVisible(false);
    }
    private void OnDescriptionButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        UIManager.Instance.GetWindow<DescriptionWindow>().SetVisible(true);
    }
    private void OnEndGameButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        Application.Quit();
    }
    private void OnSettingsButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
    }
}
