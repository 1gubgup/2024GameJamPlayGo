using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 管理(记录/隐藏)所有的窗口，提供查找窗口的方法。
/// </summary>
public class UIManager : Common.MonoSingleton<UIManager>
{
    /// <summary>
    /// 所有的窗口
    /// </summary>
    private Dictionary<string, UIWindow> managersDic;
    public override void Init()
    {
        base.Init();
        managersDic = new Dictionary<string, UIWindow>();
        UIWindow[] uiWindowArr=FindObjectsOfType<UIWindow>();
        for (int i = 0; i < uiWindowArr.Length; i++)
        {   
            uiWindowArr[i].SetVisible(false);
            AddWindow(uiWindowArr[i]);
        }

        //GetWindow<SetNameWindow>().SetVisible(true);
    }

    /// <summary>
    /// 添加新窗口，用于动态创建的窗口
    /// </summary>
    /// <param name="window"></param>
    public void AddWindow (UIWindow window)
    {
        managersDic.Add(window.GetType().Name, window);
    }
    
    /// <summary>
    ///  根据类型查找窗口的功能
    /// </summary>
    /// <typeparam name="T">需要查找的窗口类型</typeparam>
    /// <returns></returns>
    public T GetWindow<T>() where T : UIWindow
    {
        string typeStr = typeof(T).Name;
        if (!managersDic.ContainsKey(typeStr)) return null;
        return managersDic[typeStr] as T;
    }
}
