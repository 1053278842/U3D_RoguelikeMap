using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingGun : MonoBehaviour
{
    //补充子弹是先进先出的队列模式
    Queue<Transform> fbq = new Queue<Transform>();//决定填充顺寻
    [Header("预制体")]
    public GameObject prefab;//看不见的公转点（子弹跟随的父级）
    public GameObject gemPrefab;
    public List<Transform> bullets = new List<Transform>();//暂时用于检索发出时距离最近的子弹
    List<Transform> prefabs = new List<Transform>();
    [Header("最大子弹环绕/储备")]
    [Range(0,12)]public int num;
    [Header("属性")]
    public float maxDis;//距离公转点的位置
    public Transform target;//公转点
    public float rotationSpeed;//公转速度
    public float fillCD;//填充时间
    private float t;//↑
    [Header("已经存在的子弹数量")]
    public int existBulletNum;
    [Header("攻击动画")]
    private Animator anim;

    #region 武器特性
    //特性：宝石飞弹：
    //0、本脚本实现的是飞弹的轨迹（不可见
    //1、数量为0~6
    //2、宝石子弹从武器的fir点诞生(作为一种子弹预制体)，
    //   并向本脚本对应的点飞去(movetoworld)，相差距离小时，跟随移动；
    //     (实例化宝石子弹后，给定宝石子弹的跟踪节点target)；
    //2.5、攻击模式后，断开跟随移动。
    //3、攻击方式为消耗飞弹，一定时间内补充子弹(实例化)。
    #endregion
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        //通过改变欧拉角改变物体的方向，此时给定一个 方向*距离 来确定位置
        for (int i = 0; i < num; i++)
        {
            float eulerA = 360 / num * i;
            GameObject newP = Instantiate(prefab, target.position, Quaternion.identity);
            newP.transform.eulerAngles = new Vector3(0, 0, eulerA);
            newP.transform.position += newP.transform.right * maxDis;
            newP.transform.SetParent(transform);//fillBullet()方法中相同，因为脚本物体需要翻转，父物体为脚本物体的父物体！
            prefabs.Add(newP.transform);
            fbq.Enqueue(newP.transform);//添加到队列，起初填充子弹按照默认顺寻
        }
        t = 0;
    }

    void Update()
    {
        //ShowRadiusDis();
        //生成宝石-根据CD
        t += Time.deltaTime;
        if (t >= fillCD && existBulletNum < num)
        {
            FillBullet();
        }
        if (Input.GetMouseButtonDown(0) && bullets.Count != 0)
        {
            Fire();
           
        }
        if (Input.GetMouseButtonDown(1)&& bullets.Count != 0)
        {
            RightFire();
            anim.SetTrigger("Attack");
        }
        //公转节点的公转
        PrefabRotation();
    }

    private void RightFire()
    {
        CameraController.Instance.CameraShake(0.3f);
        foreach (var b in bullets)
        {
            b.GetComponent<GemBullet>().RightHitAttack(target.position);
            b.SetParent(null);//脱离父物体
            fbq.Enqueue(b.GetComponent<GemBullet>().target);
        }
        existBulletNum = 0;
        bullets.Clear();//枚举里不可修改list
    }

    private void PrefabRotation()
    {
        foreach (var obj in prefabs)
        {
            Debug.DrawLine(obj.position, obj.position + obj.right * 2);
            obj.RotateAround(target.position, Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }

    private void Fire()
    {
        //打出最近的一个元素
        float[] distances = new float[existBulletNum];
        Vector2 mouseP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        for (int i = 0; i < bullets.Count; i++)
        {
            distances[i] = Vector2.Distance(bullets[i].position, mouseP);
        }
        float min = distances[0];
        int index = 0;
        for (int i = 0; i < distances.Length; i++)
        {
            if (distances[i] < min)
            {
                index = i;
            }
        }
        //打出时从list删去
        bullets[index].GetComponent<GemBullet>().LeftHitAttack(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        existBulletNum--;
        bullets[index].SetParent(null);//脱离父物体
        fbq.Enqueue(bullets[index].GetComponent<GemBullet>().target);
        bullets.Remove(bullets[index]);
        //添加到预填充队列
    }

    private void FillBullet()
    {
        t = 0;
        existBulletNum++;
        //新建变量得到所缺失的子弹index，通过foreach更新子弹
        GameObject obj = Instantiate(gemPrefab, target.position, Quaternion.identity);
        obj.transform.SetParent(transform);
        obj.GetComponent<GemBullet>().target = fbq.Dequeue();//弹出第一个队列中的元素
        obj.GetComponent<GemBullet>().enabled = true;
        bullets.Add(obj.transform);
    }
    //实时更改最大距离的影响
    //private void ShowRadiusDis()
    //{
    //    if (Mathf.Abs(Vector2.Distance(target.position, transform.position) - maxDis) > 0.1f)
    //    {
    //        Vector3 dir = (-target.position + transform.position).normalized;
    //        transform.position = target.position + dir * maxDis;
    //    }
    //}
}
