using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


public class PropManager : MonoBehaviour
{
    public int count;

    private GameObject prop2;
    private GameObject prop4;
    private GameObject prop8;
    private GameObject prop16;
    private GameObject prop32;
    private GameObject prop64;
    private GameObject barrier;

    [Header("最小生成半径")]
    public float r;
    //[Header("最大生成半径")]
    //public float r2;

    [Header("生成2的个数")]
    public int count2;
    [Header("生成4的个数")]
    public int count4;
    [Header("生成8的个数")]
    public int count8;
    [Header("生成障碍球的个数")]
    public int countB;

    private int totalCount;

    [Header("随机生成时2的比例")]
    public float percentage2;
    [Header("随机生成时4的比例")]
    public float percentage4;
    [Header("随机生成时8的比例")]
    public float percentage8;
    [Header("随机生成时16的比例")]
    public float percentage16;


    private void Start()
    {
        prop2 = Resources.Load<GameObject>("Prefabs/Prop2");
        prop4 = Resources.Load<GameObject>("Prefabs/Prop4");
        prop8 = Resources.Load<GameObject>("Prefabs/Prop8");
        prop16 = Resources.Load<GameObject>("Prefabs/Prop16");
        prop32 = Resources.Load<GameObject>("Prefabs/Prop32");
        prop64 = Resources.Load<GameObject>("Prefabs/Prop64");
        barrier = Resources.Load<GameObject>("Prefabs/Barrier");

        totalCount = count2 + count4 + count8 + countB;

        GenerateMap(count2, count4, count8, countB, r);
    }

    private void Update()
    {
        GameObject[] m_Prop;
        m_Prop = GameObject.FindGameObjectsWithTag("Prop");
        // Debug.Log(m_Prop.Length);
        if (m_Prop.Length < totalCount)
        {
            GameObject newProp = GenerateType();
            //GenerateProp(newProp, r1, r2);
            GenerateProp(newProp, r);
        }
    }


    public void GenerateMap(int count2, int count4, int count8, int countB, float r)
    {
        for (int i = 0; i < count2; i++)
        {
            //GenerateProp(prop2, r1, r2);
            GenerateProp(prop2, r);
        }
        for (int i = 0; i < count4; i++)
        {
            //GenerateProp(prop4, r1, r2);
            GenerateProp(prop4, r);
        }
        for (int i = 0; i < count8; i++)
        {
            //GenerateProp(prop8, r1, r2);
            GenerateProp(prop8, r);
        }
        for (int i = 0; i < countB; i++)
        {
            //GenerateProp(barrier, r1, r2);
            GenerateProp(barrier, r);
        }
    }

    //public void GenerateProp(GameObject prop, float r1, float r2)  // r1 < r2
    //{

    //    float angle = Random.Range(0f, Mathf.PI * 2); // 随机角度
    //    float radius = Mathf.Sqrt(Random.Range(r1 * r1, r2 * r2)); // 随机生成均匀分布的半径

    //    float x = radius * Mathf.Cos(angle); // 转换为直角坐标
    //    float y = radius * Mathf.Sin(angle);

    //    CreateProp(prop, new Vector2(x, y), Vector2.zero);
    //}


    public void GenerateProp(GameObject prop, float r)
    {
        float x = 0;
        float y = 0;

        while (x * x + y * y < r * r)
        {
            x = Random.Range(-30, 30);
            y = Random.Range(-16, 16);
        }

        CreateProp(prop, new Vector2(x, y), Vector2.zero);
    }


    public void CreateProp(GameObject prop, Vector2 position, Vector2 velocity)
    {
        GameObject newProp = Instantiate(prop, position, Quaternion.identity);
        newProp.GetComponent<Prop>().rb.velocity = velocity;
    }


    public GameObject GenerateType()   // 随机生成
    {
        // 设置偏向于 2 的概率
        float randomValue = Random.value;

        if (randomValue < percentage2) // 概率分配给 2
        {
            return prop2;
        }
        else if (randomValue >= percentage2 && randomValue < percentage2 + percentage4) // 概率分配给 4
        {
            return prop4;
        }
        else if (randomValue >= percentage2 + percentage4 && randomValue < percentage2 + percentage4 + percentage8) // 概率分配给 8
        {
            return prop8;
        }
        else // 概率分配给 16
        {
            return prop16;
        }
    }

    private void OnDestroy()
    {
        ClearAll();
    }

    public void ClearAll()
    {
        GameObject[] m_Prop;
        m_Prop = GameObject.FindGameObjectsWithTag("Prop");
        for(int i = 0; i < m_Prop.Length; i++)
        {
            Destroy(m_Prop[i]);
        }

        //GameObject[] m_Barrier;
        //m_Barrier = GameObject.FindGameObjectsWithTag("Barrier");
        //for (int i = 0; i < m_Barrier.Length; i++)
        //{
        //    Destroy(m_Barrier[i]);
        //}
    }
}

