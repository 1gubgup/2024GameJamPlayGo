using AI.FSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    public class InTheGameState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.InTheGame;
        }
        public override void EnterState(FSMBase fSMBase)
        {
            base.EnterState(fSMBase);

        }
        public override void ActionState(FSMBase fSMBase)
        {
            base.ActionState(fSMBase);
            //道具循环管理

        }

        public override void ExitState(FSMBase fSMBase)
        {
            base.ExitState(fSMBase);
            

        }



    }
}
