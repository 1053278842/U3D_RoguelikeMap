using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class WeaponAxe : MonoBehaviour
{
    [Header("自转")]
    [SerializeField] private float rotateSpeed;
    public float throwRotateSpeed;
    public bool isRotating;
    [Header("投掷")]
    //public float t;
    //private float throwTime;
    public float attackValue;
    public int floatHarmValue;
    [SerializeField]
    private Vector3 targetPoint;
    public bool isClick;
    public float flySpeed;
    public bool isDamaged=true;
    [Header("召回")]
    public float backTime;
    public bool isCanBack;//可以召回/状态
    public bool isBacked;//判定条件
    public GameObject WeaponPoint;
    public float startTime;
    public float backRotateSpeed;
    [Space]
    public float xOffset;
    public float yOffset;
    //粒子
    private GameObject trail;
    //测试

    void Start()
    {
        startTime = Time.time;
        WeaponPoint = transform.parent.gameObject;//获得初始点
        trail = transform.GetChild(0).gameObject;
        trail.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        SelfRotation();
        //投掷
        if (Input.GetMouseButtonDown(0) && !isCanBack&&!isClick)
        {
            ChangeTargetPoint();
            //锁定目标
            //targetPoint = BezierWay.Instance.cps[transform.GetComponent<BezierWay>().cps.Count - 1].position;
            //throwTime = Time.time;
        }
        if (isClick)
        {
            ThrowWeapon();
        }
        StopRotation();
        //召回
        if (isCanBack&&Input.GetMouseButtonDown(0)&&!isBacked)
        {
            isBacked = true;
            startTime = Time.time;
        }
        //归位
        if (isBacked)
        {
            BackWeapon();
        }
    }
    //落地→返回手中
    public void BackWeapon()
    {
        isDamaged = false;
        isRotating = true;
        //transform.position = Vector2.MoveTowards(transform.position, WeaponPoint.transform.position, flySpeed * Time.deltaTime*5);
        //transform.position=Vector3.Slerp()
        ShowLine(false);
        if (Vector2.Distance(transform.position,WeaponPoint.transform.position)<0.01f)//判定是否归位
        {
            //归位后不计算碰撞伤害
            isDamaged = true; ;
            isRotating = false;
            isBacked = false;
            isCanBack = false;
            transform.SetParent(WeaponPoint.transform);
            trail.SetActive(false);
            transform.rotation = new Quaternion(0, 0, 0, 0);
            //相机抖动
            CameraController.Instance.CameraShake(0.13f);
            //开启翻转父节点坐标
            GetComponent<FlipParentPoint>().isCanFlip = true;
        }
    }
    public void StopRotation()//落地
    {
        if (Vector2.Distance(transform.position, targetPoint) < 0.01f)
        //if (t >= 1.01f)
        {
            //
            //t = 0;
            //
            isRotating = false;
            isClick = false;
            //此时再次点击可以召回
            isCanBack = true;
            isDamaged = true;
            //显示回归曲线
            ShowLine(true);
        }
    }
    public void ChangeTargetPoint()
    {
        //可造成伤害
        isDamaged = false;
        //脱离父关系
        WeaponPoint.transform.DetachChildren();

        isRotating = true;
        isClick = true;
        targetPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        targetPoint.z = 0;
    }
    public void ThrowWeapon()
    {
        //关闭根据鼠标位置旋转父节点的功能
        GetComponent<FlipParentPoint>().isCanFlip = false;
        rotateSpeed = throwRotateSpeed;
        transform.position = Vector2.MoveTowards(transform.position, targetPoint, flySpeed * Time.deltaTime);
        //贝塞尔曲线运动

        // t = (Time.time - throwTime) / BezierWay.Instance.SumBezierCurve(BezierWay.Instance.GetBezierCurve()) * BezierWay.Instance.speed;

        //Debug.Log(t);
        //transform.position = BezierWay.Instance.CalculateBezierCurve(t, BezierWay.Instance.cps);//获得曲线
        trail.SetActive(true);

    }
    public void SelfRotation()
    {
        if (isRotating)
        {
            transform.Rotate(0, 0, Time.deltaTime * rotateSpeed);
        }
        else
        {
            transform.Rotate(0, 0, 0);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (isDamaged==false)
            {
                CameraController.Instance.CameraShake(0.5f);
                //浮动伤害以及显示UI
                int injuredValue = (int)(UnityEngine.Random.Range(-floatHarmValue, floatHarmValue+1) + attackValue);//rang(int)时是左闭右开；float时为闭区间
                other.GetComponent<HealthBar>().Damaged(injuredValue);
                other.GetComponent<Injured>().HurtShader(injuredValue);
            }
        }
        //※※※※攻击消除子弹※※※※※※※
        //if (other.CompareTag("Bullet"))
        //{
        //    if (!isDamaged)
        //    {
        //        other.GetComponent<JackBoom>().DestroyBullet();
        //    }
        //}
        //※※※※※※※※※※※※※※※※※
    }
    //显示回归曲线
    public void ShowLine(bool isShow)
    {
        Vector3 center = (targetPoint + WeaponPoint.transform.position) * 0.5f;
        center -= new Vector3(xOffset, yOffset,0);
        Vector3 vecB = WeaponPoint.transform.position - center;
        Vector3 vecA = targetPoint - center;
        //
        Vector3 beforePoint=WeaponPoint.transform.position;
        for (int i = 0; i < 20; i++)
        {
            Vector3 drawP = Vector3.Slerp(vecA, vecB, 0.05f * i);
            drawP += center;
            if (i == 0)
            {
                Debug.DrawLine(center, drawP, Color.yellow);
            }
            else if (i == 19)
            {
                Debug.DrawLine(center, drawP, Color.blue);
            }
            else
            {
                Debug.DrawLine(center, drawP, Color.green);
            }
            Debug.DrawLine(beforePoint, drawP, Color.red);
            beforePoint = drawP;
        }
        Vector3 beforeThisPoint = transform.position;
        if (!isShow)
        {
            Debug.Log(Vector2.Distance(targetPoint,WeaponPoint.transform.position));
            transform.position = Vector3.Slerp(vecA, vecB, (Time.time - startTime) / 1* 1/Vector2.Distance(targetPoint, WeaponPoint.transform.position)*backTime);
            transform.position += center;
            rotateSpeed = backRotateSpeed;
            Debug.DrawLine(Vector3.zero, transform.position, Color.cyan);
        }
    }
}
