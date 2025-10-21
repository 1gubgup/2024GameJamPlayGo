using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AI.FSM;

namespace AI.FSM
{
    public abstract class FSMState
    {
        public FSMStateID StateID { get; set; }
        public FSMState()
        {
            map = new();
            Triggers = new(); 
            Init();
        }
        //需求实现类必须初始化状态类，为编号赋值
        public abstract void Init();

        //映射表
        private Dictionary<FSMTriggerID, FSMStateID> map;

        //条件列表
        private List<FSMTrigger> Triggers;


        public void AddMap(FSMTriggerID triggerID, FSMStateID stateID)
        {
            //添加映射
            map.Add(triggerID, stateID);
            //创建条件对象
            CreatTrigger(triggerID);
        }

        private void CreatTrigger(FSMTriggerID triggerID)
        {
            string typeName = "AI.FSM." + triggerID + "Trigger";
            Type type = Type.GetType(typeName);
            FSMTrigger trigger = Activator.CreateInstance(type) as FSMTrigger;
            Triggers.Add(trigger);
        }

        public virtual void EnterState(FSMBase fSMBase) { }
        public virtual void ActionState(FSMBase fSMBase) { //Debug.Log(StateID);
                                                           }
        public virtual void ExitState(FSMBase fSMBase) { }

        public void Reason(FSMBase fsm)
        {
            //发现条件满足
            for (int i = 0; i < Triggers.Count; i++)
            {
                //从映射表中获取输出状态
                if (Triggers[i].HandleTrigger(fsm))
                {
                    //切换状态
                    FSMStateID stateID = map[Triggers[i].triggerID];
                    fsm.ChangeActiveState(stateID);
                    return;
                }

            }
        }
    }

}


