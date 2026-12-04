using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandKnife : MonoBehaviour
{
    //使用父物体自旋不用创建旋转中心，方便
    public GameObject hk;//main obj
    //计时
    public float attackLength;
    private float attackCount;

    private bool canAttack;
    void Start()
    {
        hk.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (attackCount>0)
        {
            attackCount -= Time.deltaTime;
            canAttack = false;
        }
        else//计时完毕
        {
            canAttack = true;
        }
        if (Input.GetMouseButtonDown(0))
        {
            if (canAttack)
            {
                Attack();//便于攻击间隔
                SelfRotation();//攻击改变手刀的方向
            }
        }
    }

    private void TurnOnAnim()
    {
        hk.gameObject.SetActive(true);
    }

    private void SelfRotation()
    {
        Vector2 dir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        transform.right = dir.normalized;//dir一定是v2;
    }
    public void Attack()
    {
        attackCount = attackLength;
        TurnOnAnim();
    }
}
