using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon_RayGun1 : MonoBehaviour
{
    [Header("自转")]
    public Transform fireP;
    public Transform AimP;
    [Header("跟随")]
    public Transform PlayerP;//用于跟随的原点，也用于翻转确定鼠标在人物的左右侧
    [Header("翻转")]
    public Transform offsetParentPoint;//位置偏离点
    private Vector3 offsetParentPointSaved;//不跟随父子关系的偏离点
    [Header("视觉")]
    public float rayMaxDis;
    public LayerMask layer;
    public float offsetShake;
    public GameObject smallBoomEffect;
    private LineRenderer lr;
    //激光的视觉表达：内黄外红，有自发光。起点反射点终点有球形表示，激光随机抖动
    [Header("攻击属性")]
    public float outBloodRate;//掉血频率：一定时间内计算一次掉血
    [SerializeField] private float t;//配合掉血频率的时间段
    public float harm;
    public GameObject boomEffect;
    public int reflectionTimes;//反射次数默认为0
    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        offsetParentPointSaved = offsetParentPoint.localPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        Follow();//跟随父级坐标
        SelfRotation();//根据鼠标位置自旋
        FlipParentPoint();//翻转父级坐标
    }
    private void LateUpdate()
    {
        Attack();
    }

    private void Attack()
    {
        if (Input.GetMouseButton(0))
        {
            //Tip:实现射线的抖动(所有点+随机偏移量)
            Vector3 offsetP = new Vector3(Random.Range(0, offsetShake),Random.Range(0, offsetShake/1.5f), 0);
            //Tip:元气骑士：接触点hitInfo.point生成爆炸
            //使用射线检测，射线检测碰撞点为终点
            //本身没有碰撞箱，不用担心碰撞到自身的问题
            Vector3 dir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - fireP.position;
            RaycastHit2D hitInfo = Physics2D.Raycast(fireP.position, dir,rayMaxDis,layer);
            //不可穿透层：墙壁，敌人，障碍物，门
            if (hitInfo.collider!=null)
            {
                lr.enabled = true;
                lr.positionCount = 2 + reflectionTimes;//反射建立在已有的两个点基础上
                lr.SetPosition(0, fireP.position+ offsetP);
                lr.SetPosition(1, hitInfo.point+ new Vector2(offsetP.x, offsetP.y));
                Debug.DrawLine(fireP.position, hitInfo.point, Color.red);//显示
                RayHurtBlock(hitInfo, "Enemy", harm, 0.05f, outBloodRate);
                Instantiate(smallBoomEffect, hitInfo.point + new Vector2(offsetP.x, offsetP.y), Quaternion.identity);
                for (int i = 0; i < reflectionTimes; i++)
                {
                    //反射角
                    RaycastHit2D lateHitInfo = hitInfo;//该变量仅用于debug画线
                    dir = Vector3.Reflect(hitInfo.point, hitInfo.normal);
                    hitInfo= Physics2D.Raycast(hitInfo.point, dir, rayMaxDis, layer);
                    //显示
                    lr.SetPosition(i+2, hitInfo.point+new Vector2(offsetP.x, offsetP.y));
                    Debug.DrawLine(lateHitInfo.point, hitInfo.point);
                    //掉血以及视觉效果和抖动衰减
                    //tip:伤害衰减也不错，伤害*衰减率(reflectTimes);
                    RayHurtBlock(hitInfo, "Enemy", harm, 0.05f/(i+2),outBloodRate);
                    Instantiate(smallBoomEffect, hitInfo.point + new Vector2(offsetP.x, offsetP.y), Quaternion.identity);
                }
            }
            //注意！
            //这里默认一定会碰撞到物体！没有写激光未发生碰撞的情况
        }
        else if (Input.GetMouseButtonUp(0))
        {
            t = 0;
            lr.enabled = false;
        }
    }
    public void RayHurtBlock(RaycastHit2D hitInfo, string tag,float harm,float shakeValue,float outBloodRate)
    {
        
        //该封装函数功能：
        //判定hitInfo是否碰撞到tag对应的对象，该对象outBloodRate一端的时间里会受到harm的伤害，同时屏幕的抖动幅度为shakeValue
        if (hitInfo.collider.gameObject.CompareTag(tag))
        {
            
            t += Time.deltaTime;
            if (t >= outBloodRate)
            {
                t = 0;
                hitInfo.collider.gameObject.GetComponent<HealthBar>().Damaged(harm);
                CameraController.Instance.CameraShake(shakeValue);
                //Instantiate(boomEffect, hitInfo.point, Quaternion.identity);
            }
        }
    }

    private void Follow()
    {
        transform.position = PlayerP.position + offsetParentPointSaved;
    }

    private void SelfRotation()
    {
        //BUG-鼠标靠近fir点时会不断改变自身坐标导致抽搐
        //解决：原因是fie点确定旋转方向，自身旋转中心根据dir改变坐标，改变后fir的位置也会改变，发生重复运算
        //方法1：fir改为自身旋转中心及transform.缺点：枪械 旋转的中心应该是手柄处，不是枪口处，会造成瞄准偏移的问题。
        //方法2：将fir点改为瞄准点aim，aim平移靠近到旋转中心即可，即使鼠标靠近aim时发生的偏折也很小，无法肉眼标识。
        Vector2 dir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - AimP.position;//方向
        float rotZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;//Atan2通过正切返回弧度，Rad2Deg将弧度转化为角度;
        transform.rotation = Quaternion.Euler(0, 0, rotZ);
        //transform.right = dir.normalized;

    }
    //改变武器位置
    public void ChangeWeaponPoint(float dir)
    {
        offsetParentPointSaved.x = dir * Mathf.Abs(offsetParentPointSaved.x);
    }
    //翻转武器原点坐标
    public void FlipParentPoint()
    {
        Vector2 mouseP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 selfP = PlayerP.position;
        if (selfP.x > mouseP.x)//鼠标在人物左边
        {
            transform.localScale = new Vector3(1, -1, 1);
            ChangeWeaponPoint(-1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
            ChangeWeaponPoint(1);
        }
    }
}
