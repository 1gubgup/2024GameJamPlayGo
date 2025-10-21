using AI.FSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    public class WaitGameStartState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.WaitGameStart;
        }
        public override void EnterState(FSMBase fSMBase)
        {
            base.EnterState(fSMBase);
            //执行倒计时
            //游戏开始true

        }
        public override void ActionState(FSMBase fSMBase)
        {
            base.ActionState(fSMBase);
            //玩家确认的特效
            //动画，cg等播放

        }

        public override void ExitState(FSMBase fSMBase)
        {
            base.ExitState(fSMBase);
            //关闭UI
        }
    }
}
