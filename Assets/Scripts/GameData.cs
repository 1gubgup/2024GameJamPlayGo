using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="GameData",menuName ="Data/GameData",order =1)]
public class GameData:ScriptableObject
{
    //public int 道具生成范围
    [Header("游戏流程管理参数")]
    public int 一局的游戏时长;

    [Space(50)]

    [Header("摄像机数据管理")]
    public float 初始摄像机视野大小;
    [Space(50)]
    [Header("关卡设计")]
    public int 第一关需求分数;
    public int 第二关需求分数;
    public int 第三关需求分数;

    [Space(50)]

    [Header("猫咪及抓钩的参数")]
    public float 抓钩发射速度;
    public float 抓钩回收速度;
    public float 抓钩弹射道具的力度;
    public float 每升级一次力度增加倍率;
    public float 最大钩爪距离;
    public float 钩爪距离猫咪多远停下;

}
