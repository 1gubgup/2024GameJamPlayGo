using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WinWindow : UIWindow
{
    private int roundNum;
    void Start()
    {
        UIEventListener.GetListener(
        transform.FindChildByName("Back")).GetComponent<UIEventListener>().PointClick += OnBackButtonClick;

        UIEventListener.GetListener(
        transform.FindChildByName("Again")).GetComponent<UIEventListener>().PointClick += OnAgainButtonClick;
    }

    public override void UIShow()
    {
        base.UIShow();
        roundNum = GameManager.Instance.round;
        if (roundNum < 3)
        {
            this.transform.FindChildByName("Back").gameObject.SetActive(false);
            this.transform.FindChildByName("Again").gameObject.SetActive(false);
            UIEventListener.GetListener(
            transform.FindChildByName("Next Level")).GetComponent<UIEventListener>().PointClick += OnNextButtonClick;
        }
        else if (roundNum == 3)
        {
            this.transform.FindChildByName("Next Level").gameObject.SetActive(false);
        }
    }

    private void OnBackButtonClick(PointerEventData eventData)
    {
        this.SetVisible(false);
        GameManager.Instance.GameToMain();
    }

    private void OnAgainButtonClick(PointerEventData eventData)
    {
        this.SetVisible(false);
        GameManager.Instance.GameAgain();
    }

    private void OnNextButtonClick(PointerEventData eventData)
    {
        this.SetVisible(false);
        UIManager.Instance.GetWindow<ReadyWindow>().SetVisible(true);
    }
}
