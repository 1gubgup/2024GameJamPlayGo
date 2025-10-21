using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AI.FSM;
using Unity.VisualScripting;

namespace AI.FSM
{
    public class FSMBase : MonoBehaviour
    {
        //状态列表
        List<FSMState> states;

        //配置状态机
        //--创建状态对象
        //--设置状态(AddMap)
        [Tooltip("默认ID")]
        public FSMStateID defaultStateID;
        public FSMStateID currentStateID;
        //当前状态
        public FSMState currentState;
        public FSMState defaultState;
        private void Start()
        {
            ConfigfigFSM();
            InitDefaultState();
        }
        
        //配置状态机
        private void ConfigfigFSM()
        {
            states = new();
            //--创建状态对象；
            //--保存状态数据

            WaitGameStartState waitGameStartState = new();
            waitGameStartState.AddMap(FSMTriggerID.GameStart, FSMStateID.InTheGame);
            states.Add(waitGameStartState);

            InTheGameState inTheGameState = new();
            inTheGameState.AddMap(FSMTriggerID.GameEnd, FSMStateID.WaitGameStart);
            states.Add(inTheGameState);

            GameEndState gameEndState = new();
            gameEndState.AddMap(FSMTriggerID.Again, FSMStateID.WaitGameStart);
            states.Add(gameEndState);

        }
        private void InitDefaultState()
        {
            defaultState = states.Find(s => s.StateID == defaultStateID);
            currentState = defaultState;
            currentState.EnterState(this);
        }
        public void Update()
        {
            //判断当前状态条件是否满足
            currentState.Reason(this);

            currentState.ActionState(this);
            //执行当前状态逻辑
            currentStateID=currentState.StateID;
        }

        //切换状态
        public void ChangeActiveState(FSMStateID stateID)
        {
            currentState.ExitState(this);
            //如果是默认状态
            //if (stateID == FSMStateID.Main)
            //{
            //    currentState = defaultState;
            //}
            //else
            //{
                currentState = states.Find(s => s.StateID == stateID);
            //}
            currentState.EnterState(this);
        }
        
    }
}
