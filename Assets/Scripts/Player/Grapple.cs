using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grapple : MonoBehaviour
{
    public bool isCanGo = true;
    //是否正在抓取途中
    public bool isGo;
    public bool isGoForward;
    //public float minDis;
    //钩爪的最远距离
    //public float maxDis;
    //public float goSpeed;
    //public float backSpeed;
    //public float forceMagnitude = 500f; // 力的大小
    public float power;
    public GameObject childGrapple;
    public Player player;
    Rigidbody rb;

    public Transform tail;

    public GameObject catchObj;
    // Start is called before the first frame update
    void Start()
    {
        power = GameManager.Instance.gameData.抓钩弹射道具的力度;
        //minDis= GameManager.Instance.gameData.钩爪距离猫咪多远停下;
        // maxDis = GameManager.Instance.gameData.最大钩爪距离;
        //goSpeed=

    }
    private void OnEnable()
    {
        power = GameManager.Instance.gameData.抓钩弹射道具的力度;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.gameStop == true||isCanGo==false)
            return;// *player.transform.localScale.x
        Vector3 scale = new(Vector2.Distance(player.transform.position, childGrapple.transform.position) * 0.379f/ player.transform.localScale.x, tail.localScale.y, tail.localScale.z);
        tail.localScale = scale;




        if (isGo == false)
        {
            //旋转跟随
            Look();
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                //手中有道具
                if (catchObj != null)
                {
                    MoveObject(power);
                    Debug.Log("发射道具！");
                    catchObj = null;
                }
                //手中没有道具
                else
                {
                    isGo = true;
                    isGoForward = true;
                    //执行抓取功能

                }
            }
        }
        else
        {
            GoCatch();
        }

        if(catchObj != null)
            catchObj.transform.position=childGrapple.transform.position;
    }

    private void Look()
    {
        // 获取鼠标在屏幕上的位置
        Vector3 mousePosition = Input.mousePosition;

        // 将屏幕坐标转换为世界坐标
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        // 计算物体应朝向的方向
        Vector2 direction = (worldPosition - (Vector2)transform.position).normalized;

        // 使物体朝向该方向，对于2D游戏，我们通常旋转的是物体的角度
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    private Vector2 GetRotate()
    {
        // 获取鼠标在屏幕上的位置
        Vector3 mousePosition = Input.mousePosition;

        // 将屏幕坐标转换为世界坐标
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        // 计算物体应朝向的方向
        Vector2 direction = (worldPosition - (Vector2)transform.position).normalized;
        return direction;
    }
    public void GoCatch()
    {
        //正在向前移动
        if (isGoForward == true)
        {
            //Vector3.Distance(this.transform.position,childGrapple.transform.position)
            if (childGrapple.transform.localPosition.x>=GameManager.Instance.gameData.最大钩爪距离)
            {
                isGoForward = false;
            }
            else
            {
                //向前
                Vector3 go = new(GameManager.Instance.gameData.抓钩发射速度 * Time.deltaTime, 0, 0);
                childGrapple.transform.localPosition += go;

            }
        }
        //正在返回并且没有返回到位置
        else if (isGoForward == false
            && Vector3.Distance(childGrapple.transform.position, this.transform.position) > GameManager.Instance.gameData.钩爪距离猫咪多远停下)
        {
            //返回
            Vector3 go = new(-GameManager.Instance.gameData.抓钩回收速度 * Time.deltaTime,0, 0);
            childGrapple.transform.localPosition += go;
            if (Vector3.Distance(childGrapple.transform.position, this.transform.position) <= GameManager.Instance.gameData.钩爪距离猫咪多远停下)
            {
                //已抓回目标
                

                isGo = false;
                //吃掉了----------------------------------------------
                if(catchObj!=null)
                {
                    if (player.Eat(catchObj.GetComponent<Prop>().id))
                    {
                        Debug.Log("Eat");
                        GameObject.Find("PropManager").GetComponentInParent<PropManager>().count--;
                        Destroy(catchObj);
                        power *= GameManager.Instance.gameData.每升级一次力度增加倍率;
                        catchObj = null;
                    }

                }

                Debug.Log(GameManager.Instance.player+"抓取返回");
            }
        }
    }

    public void MoveObject(float direction)
    {
        Debug.Log("施加力发射");
        Vector2 movement =GetRotate() * direction;

        AudioManager.PlayAudio(this.gameObject, "Cat_Throw");
        catchObj.GetComponent<Rigidbody2D>().AddForce(movement);
    }
    public void OnCatch(Collider2D collision)
    {
        Debug.Log("接触物体");
        if(collision.tag== "Barrier")
        {
            if (catchObj != null)
                catchObj = null;
            isGoForward = false;
        }
        //当前没有抓到物体并且接触到的物体是道具
        if (catchObj == null && collision.transform.gameObject.tag == "Prop")
        {
            catchObj = collision.gameObject;
            isGoForward = false;
            AudioManager.PlayAudio(this.gameObject, "Cat_Grab");
            //if()道具积分与角色积分相同
            //player.Eat();
            //Destroy(catchObj);
            //else

        }
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //    Debug.Log("接触物体");
        ////当前没有抓到物体并且接触到的物体是道具
        //if (catchObj == null && collision.transform.gameObject.tag == "Prop")
        //{
        //    catchObj = collision.gameObject;
        //    //if()道具积分与角色积分相同
        //    //player.Eat();
        //    //Destroy(catchObj);
        //    //else

        //}
    }
    public void LaunchObj()
    {
        if (catchObj != null)
        {
            // 计算目标方向的单位向量
            Vector2 direction = (catchObj.transform.position -this.transform.position).normalized;

            // 应用力
            catchObj.GetComponent<Rigidbody2D>().AddForce(direction * GameManager.Instance.gameData.抓钩弹射道具的力度, ForceMode2D.Impulse);
        }
    }
}
