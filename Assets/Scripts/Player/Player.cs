using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    //public Animator animator;
    public int Level=1;
    public float hunger;
    public float 饥饿度上限=10;
    public float 升级倍率=1.3f;
    public float 缩放倍率 = 1.08f;
    public float 饥饿度减少=1f;
    public int count = 2;
    public Animator anim;
    public float time;
    public float waitTime=1f;
    public Grapple grapple;

    void Start()
    {
        //anim = GetComponent<Animator>();
        hunger = 饥饿度上限;
        time = Time.time;
    }

    void Update()
    {
        if (GameManager.Instance.gameStop) return;
        //每隔一段时间
        if (Time.time > time + waitTime)
        {
            //时间更新
            //Debug.Log(Time.time);
            time = Time.time;
            //饥饿度减少
            hunger -= 饥饿度减少;
            //饥饿度降至零的话
            if (hunger <= 0)
            {
                hunger=0;
                //等级大于1的话
                if (Level > 1)
                {
                    Debug.Log("降级");
                    //恢复满饥饿度
                    饥饿度上限 /= 升级倍率;
                    hunger = 饥饿度上限;
                    Level--;
                    count= count / 2;
                    //缩小尺寸
                    this.transform.localScale = this.transform.localScale / 缩放倍率;

                }
            }
        }
    }
    public void EatAudio()
    {
        AudioManager.PlayAudio(this.gameObject, "Cat_Eat");
    }
    public bool Eat(int count)
    {
        //如果吃的东西匹配
        if (this.count == count)
        {
            Debug.Log("升级");
            this.count *= 2;
            //吃的动画
            anim.Play("catEat");
            //升级
            Level++;
            //饥饿度上限增加
            饥饿度上限 *=升级倍率;
            hunger = 饥饿度上限;
            //体型变大
            this.transform.localScale *= 缩放倍率;

            //if (this. count == GameManager.Instance.needCount)
            //{
            //    GameManager.Instance.StartCoroutine(GameManager.Instance.GameWin());
            //}
            return true;
        }
        else
        {
            //yue
            anim.Play("catVomit");

            return false;
        }
    }

    public void NotEat()
    {
        grapple.catchObj.SetActive(false);
        grapple.isCanGo = false;
    }
    public void Vomint()
    {
        grapple.catchObj.SetActive(true);
        grapple.isCanGo = true;
    }
}
