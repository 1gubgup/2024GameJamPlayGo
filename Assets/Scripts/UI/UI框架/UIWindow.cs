using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Common;

/// <summary>
/// 所有UI窗口的基类
/// </summary>
public class UIWindow : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private Dictionary<string, UIEventListener> UIEventDic;
    
    // Start is called before the first frame update
    void Awake()
    {
        UIEventDic= new Dictionary<string, UIEventListener>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    /// <summary>
    /// 设置窗口可见性
    /// </summary>
    /// <param name="state"></param>
    /// <param name="delay"></param>
    public void SetVisible(bool state,float delay = 0)
    {
        StartCoroutine(SetVisibleDelay(state, delay));
    }
    /// <summary>
    /// UI显示出来的时候调用
    /// </summary>
    public virtual void UIShow()
    {
        //Debug.Log(this.name + "显示");
    }
    private IEnumerator SetVisibleDelay(bool state, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (state)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1;
            UIShow();
        }
        else
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0;
        }
    }

    public UIEventListener GetUIEventListener(string name)
    {
        if (UIEventDic.ContainsKey(name))
        {
            return UIEventDic[name];
        }
        Transform tf= transform.FindChildByName(name);
        UIEventListener thisUIEventListener=UIEventListener.GetListener(tf)!;

        UIEventDic.Add(name, thisUIEventListener);

        return thisUIEventListener; 
    }
}
