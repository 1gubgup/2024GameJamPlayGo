using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DescriptionWindow : UIWindow
{
    void Start()
    {
        UIEventListener.GetListener(
        transform.FindChildByName("Back")).GetComponent<UIEventListener>().PointClick += OnBackButtonClick;
    }

    private void OnBackButtonClick(PointerEventData eventData)
    {
        AudioManager.PlayAudio(this.gameObject, "Click_Others");
        this.SetVisible(false);
    }
}
