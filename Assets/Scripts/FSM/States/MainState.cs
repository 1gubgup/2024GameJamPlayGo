using AI.FSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainState : FSMState
{
    public override void Init()
    {
        StateID = FSMStateID.Main;
    }

    public override void EnterState(FSMBase fSMBase)
    {
        base.EnterState(fSMBase);
        if (SceneManager.GetActiveScene().name != "Main")
        {
            GameManager.Instance.ChangeScene("Main");

        }
        //GameManager.Instance.isBackMain = 0;
    }
    public override void ActionState(FSMBase fSMBase)
    {
        base.ActionState(fSMBase);
    }

    public override void ExitState(FSMBase fSMBase)
    {
        base.ExitState(fSMBase);
        GameManager.Instance.ChangeScene("GameScene");
        GameManager.Instance.gameStart =true;
        //关闭主界面？
    }
}
