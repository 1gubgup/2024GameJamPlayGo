using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AI.FSM;

namespace AI.FSM
{
    public abstract class FSMTrigger
    {
        public FSMTriggerID triggerID { get; set; }

        public FSMTrigger() { Init(); }

        public abstract void Init();

        public abstract bool HandleTrigger(FSMBase fSMBase);
    }
}