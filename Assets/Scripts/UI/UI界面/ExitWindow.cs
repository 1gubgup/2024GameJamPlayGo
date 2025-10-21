using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;
using UnityEngine.EventSystems;
using Common;

public class ExitWindow : UIWindow
{
    void Start()
    {
        UIEventListener.GetListener(
        transform.FindChildByName("Back")).GetComponent<UIEventListener>().PointClick += OnBackButtonClick;
        UIEventListener.GetListener(
        transform.FindChildByName("NewGame")).GetComponent<UIEventListener>().PointClick += OnNewGameButtonClick;
        UIEventListener.GetListener(
        transform.FindChildByName("Exit")).GetComponent<UIEventListener>().PointClick += OnExitButtonClick;
    }

    void Update()
    {

    }

    private void OnBackButtonClick(PointerEventData eventData)
    {
        GameManager.Instance.gameStop=false;
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        this.SetVisible(false);
    }
    private void OnNewGameButtonClick(PointerEventData eventData)
    {
        this.SetVisible(false);
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        //GameManager.Instance.GameToMain();
        GameManager.Instance.ResetGame();
    }
    private void OnExitButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        Application.Quit();
    }
}
