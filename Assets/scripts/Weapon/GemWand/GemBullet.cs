using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GemBullet : MonoBehaviour
{
    public Transform target;
    public float moveSpeed;
    public float toTargetDis;
    [Header("攻击形态")]
    public bool isIdle=true;
    public float speed_attack;
    public float flyDis;
    private Vector3 targetP;//移动点
    //视觉效果
    public Gradient attackColor;
    public GameObject effectBoom;
    private TrailRenderer tr;
    [Header("伤害")]
    public int floatHarmValue;
    public float attackValue;
    #region 子弹特性
    /*
     * 精准度较低
     * 填充速度快
     * 偏向右键攻击的散射效果
         */
    #endregion
    void Start()
    {
        toTargetDis= Vector2.Distance(target.position, transform.position);
        tr = gameObject.GetComponentInChildren<TrailRenderer>();
    }
    void Update()
    {
        if (isIdle)
        {
            //idle
            #region BUG
            //bug: 先移动target.再移动宝石，距离是先判断，即在target已经移动完成后计算宝石。所以存在distance永远也不为0的情况。
            //改变距离作为判断依据，或者加上阈值。
            //再或者改变dis距离的顺序 ←使用本方法解决！
            #endregion
            if (toTargetDis < 0.01f)
            {
                transform.position = target.position;
            }
            else
            {
                transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * moveSpeed);
                toTargetDis = Vector2.Distance(target.position, transform.position);
            }
        }
        else
        {
            //攻击模式
            transform.position = Vector2.MoveTowards(transform.position, targetP, Time.deltaTime * speed_attack);
            if (Vector2.Distance(transform.position, targetP) < 0.1f)
            {
                Destroy(gameObject);
                Instantiate(effectBoom, transform.position, Quaternion.identity);
            }
        }
    }
    //更改状态以及确定移动目标
    public void LeftHitAttack(Vector3 p)
    {
        if (tr != null)
        {
            tr.colorGradient = attackColor;
        }
        isIdle = false;
        Vector2 dir = (p - transform.position).normalized;
        targetP =new Vector2(transform.position.x,transform.position.y) + dir * flyDis;//切记得了向量后需要家上自身坐标才能作为目标点
        //Instantiate(effectBoom, targetP, Quaternion.identity);
    }
    public void RightHitAttack(Vector3 origin)
    {
        if (tr!=null)
        {
            tr.colorGradient = attackColor;
        }
        isIdle = false;
        Vector2 dir = (target.position - origin).normalized;
        targetP = new Vector2(transform.position.x, transform.position.y) + dir * flyDis*100;//切记得了向量后需要家上自身坐标才能作为目标点
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ( other.CompareTag("Wall"))
        {
            if (!isIdle)
            {
                Destroy(gameObject);
                Instantiate(effectBoom,transform.position,Quaternion.identity);
            }
        }
        if (other.CompareTag("Enemy"))
        {
            if (!isIdle)
            {
                Destroy(gameObject);
                Instantiate(effectBoom, transform.position, Quaternion.identity);
                //浮动伤害以及显示UI
                int injuredValue = (int)(Random.Range(-floatHarmValue, floatHarmValue+1) + attackValue);//rang(int)时是左闭右开；float时为闭区间
                other.GetComponent<HealthBar>().Damaged(injuredValue);
                other.GetComponent<Injured>().HurtShader(injuredValue);
            }
        }
    }
}
