using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    public enum FSMTriggerID
    {
        /// <summary>
        /// 游戏开始
        /// </summary>
        GameStart,
        /// <summary>
        /// 退出
        /// </summary>
        Exit,
        /// <summary>
        /// 游戏结束
        /// </summary>
        GameEnd,
        /// <summary>
        /// 是否再来一局
        /// </summary>
        Again,
    }
}