using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EndWindow : UIWindow
{

    void Start()
    {
        UIEventListener.GetListener(
        transform.FindChildByName("Back")).GetComponent<UIEventListener>().PointClick += OnBackButtonClick;

        UIEventListener.GetListener(
        transform.FindChildByName("Again")).GetComponent<UIEventListener>().PointClick += OnAgainButtonClick;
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

}
