using Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoSingleton<GameManager>
{
    /// <summary>
    /// 游戏剩余时间
    /// </summary>
    public int gameTimeRemain;
    public int round;
    public int needCount;
    
    public GameObject roundObj;
    public GameObject playerObj;
    public GameData gameData;
    public Player player;
    //internal bool isBackMain;
    internal bool gameStart;
    public bool isWait;
    public bool isGameEnd;
    public GameObject backGround;
    public GameObject myCollider;

    public AudioSource gameAudio;
    public bool gameStop=false;
    void Start()
    {
        
        PlayGameAudio();
        gameAudio = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
        gameData = Resources.Load<GameData>("GameData");
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(gameStop)
            {
                gameStop=false;
                UIManager.Instance.GetWindow<ExitWindow>().SetVisible(false);
            }
            else
            {
                gameStop=true;
                UIManager.Instance.GetWindow<ExitWindow>().SetVisible(true);

            }
        }
    }
    public void FirstStart()
    {
        //backGround = Resources.Load<GameObject>("Prefabs/背景图1");
        if(round == 0)
        {
            playerObj = Instantiate(Resources.Load<GameObject>("Prefabs/Player"));
            playerObj.transform.position = Vector3.zero;
            player=playerObj.GetComponent<Player>();
            //if(myCollider==null)
            //{
            //   // myCollider= Instantiate(Resources.Load<GameObject>("Prefabs/Collider"));

            //}
        }
        StartCoroutine(GameStart());
    }
    public void ResetGame()
    {
        gameStop=false;
        Destroy(playerObj);
        Destroy(roundObj);
        playerObj = null;
        player = null;
        roundObj = null;
        round = 0;
        FirstStart();
    }
    public IEnumerator GameLose()
    {
        //动画等显示效果
        Debug.Log("失败");
        yield return new WaitForSeconds(2f);
        UIManager.Instance.GetWindow<LoseWindow>().SetVisible(true);
        //显示UI;
    }
    public IEnumerator GameWin()
    {
        //动画等显示效果
        Debug.Log("胜利");
        yield return new WaitForSeconds(2f);
        UIManager.Instance.GetWindow<WinWindow>().SetVisible(true);
        //显示UI;
        //胜利窗口

    }
    IEnumerator GameStart()
    {
        gameAudio.clip = Resources.Load<AudioClip>("Audio/正式场景");
        gameAudio.Play();
        //gameTimeRemain = gameData.一局的游戏时长;
        round = 1; //round++;
        
        CreateRound(round);
        //if (round == 1)
        //    needCount = GameManager.Instance.gameData.第一关需求分数;
        //else if(round==2)
        //{
        //    needCount = GameManager.Instance.gameData.第二关需求分数;
        //}
        //else if(round==3)
        //{
        //    needCount = GameManager.Instance.gameData.第三关需求分数;
        //}
        //yield return new WaitForSeconds(1);

        //while (gameTimeRemain > 0&&isGameEnd==false)
        //{
            yield return new WaitForSeconds(1);
        //    gameTimeRemain--;
        //}
        //时间到 结算
        //if(player.count>=needCount)
        //{
        //    StartCoroutine(GameWin());
        //}
        //else
        //{
        //    StartCoroutine(GameLose());
        //}


    }

    private void CreateRound(int round)
    {
        if (roundObj != null)
        {
            Destroy(roundObj);
        }
        roundObj = Instantiate(Resources.Load<GameObject>("Prefabs/关卡" + round));
    }

    internal void ChangeScene(string v)
    {
        
    }

    //返回主界面
    public void GameToMain()
    {
        Destroy(playerObj);
        Destroy(roundObj);
        playerObj = null;
        player = null;
        roundObj = null;
        round = 0;
        UIManager.Instance.GetWindow<EndWindow>().SetVisible(false);
        UIManager.Instance.GetWindow<DataWindow>().SetVisible(false);
        UIManager.Instance.GetWindow<UIMainWindow>().SetVisible(true);
    }

    //再来一局
    public void GameAgain()
    {
        Destroy(playerObj);
        Destroy(roundObj);
        playerObj = null;
        player = null;
        roundObj = null;
        round = 0;
        UIManager.Instance.GetWindow<EndWindow>().SetVisible(false);
        UIManager.Instance.GetWindow<DataWindow>().SetVisible(false);
        UIManager.Instance.GetWindow<ReadyWindow>().SetVisible(true);
    }

    public IEnumerator PlayGameAudio()
    {
        while(true)
        {
            //播放音乐
            AudioManager.PlayAudio(this.gameObject, "BGM_Menu");
            yield return new WaitForSeconds(82f);

        }
    }
}