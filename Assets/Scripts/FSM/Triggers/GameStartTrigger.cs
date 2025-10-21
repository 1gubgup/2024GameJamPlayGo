using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AI.FSM;
namespace AI.FSM
{
    public class GameStartTrigger : FSMTrigger
    {
        public override void Init()
        {
            triggerID = FSMTriggerID.GameStart;
        }
        public override bool HandleTrigger(FSMBase fSMBase)
        {
            if (GameManager.Instance.gameStart)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}