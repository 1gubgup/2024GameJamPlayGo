using AI.FSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{


    public class GameEndState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.GameEnd;
        }
        public override void EnterState(FSMBase fSMBase)
        {
            base.EnterState(fSMBase);
        }
        public override void ActionState(FSMBase fSMBase)
        {
            base.ActionState(fSMBase);
        }

        public override void ExitState(FSMBase fSMBase)
        {

            base.ExitState(fSMBase);
            //πÿ±’Ω· ¯UI

        }
    }
}

