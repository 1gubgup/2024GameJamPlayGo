using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReadyWindow : UIWindow
{
    public TMP_Text countDownText;
    public float startTime = 3f; // 倒计时的总时间

    public Image countdownImage; // 引用UI中的Image组件
    public Sprite[] numberSprites; // 数字图片数组

    public Animator anim;

    void Start()
    {
        
    }

    public override void UIShow()
    {
        base.UIShow();
        anim.Play("倒计时");
        StartCountdown();
    }

    void Update()
    {

    }

    void StartCountdown()
    {
        StartCoroutine(StartGame());
    }
   
    
    public IEnumerator StartGame()
    {
        //等待一秒
        yield return new WaitForSeconds(1f);
        //播放音乐
        AudioManager.PlayAudio(this.gameObject, "Game_Countdown");
        //等待一秒
        yield return new WaitForSeconds(1f);
        //播放音乐
        AudioManager.PlayAudio(this.gameObject, "Game_Countdown");
        //等待一秒
        yield return new WaitForSeconds(1f);
        //播放音乐
        AudioManager.PlayAudio(this.gameObject, "Game_Countdown");


        //yield return new WaitForSeconds(3f);
        this.SetVisible(false);

        AudioManager.PlayAudio(this.gameObject, "Game_Start");
        GameManager.Instance.FirstStart();
        UIManager.Instance.GetWindow<DataWindow>().SetVisible(true);
    }
    
}
