using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataWindow : UIWindow
{
    public TMP_Text currentScoreText;
    public TMP_Text targetScoreText;
    public TMP_Text roundText;
    public Image hunger;
    public TMP_Text hungerText;
    public GameObject obj;

    public TMP_Text countDownText;
    private float totalTime;
    private int roundNumber;


    void Update()
    {
        if (GameManager.Instance.player != null)
        {
            currentScoreText.text = (GameManager.Instance.player.count).ToString();
            hungerText.text = ((int)GameManager.Instance.player.hunger).ToString();
            OnHungerChange(hunger, GameManager.Instance.player.hunger / GameManager.Instance.player.饥饿度上限);

            obj.transform.localPosition = new Vector3(0, -80 * GameManager.Instance.player.transform.localScale.y,0);
        }


        //return;
        //if (this.GetComponent<CanvasGroup>().alpha == 0)
        //{
        //    return;
        //}
        //totalTime = GameManager.Instance.gameTimeRemain;
        ////更新UI显示的倒计时时间
        //countDownText.text = totalTime.ToString() + " s";

        //roundNumber = GameManager.Instance.round;
        //roundText.text = "第 " + roundNumber + " 关";

        ////更新分数显示
        //currentScoreText.text = (GameManager.Instance.player.count).ToString();

        ////获取目标分数数据
        //targetScoreText.text = (GameManager.Instance.needCount).ToString();

    }

    public void OnHungerChange(Image image, float percentage)
    {
        image.fillAmount = percentage;
    }
}
