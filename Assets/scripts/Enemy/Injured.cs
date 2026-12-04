using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Injured : MonoBehaviour
{
    //功能：受伤闪烁动画，受伤闪烁时间，判定是否已经受到攻击
    //      产生伤害数字
    public SpriteRenderer sr;
    public float hurtLength;
    private float hurtCount;
    public bool isDamaged;//是否已经受伤
    [Header("伤害UI")]public GameObject dn;//
    //public float disEnemyUI;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hurtCount>0)
        {
            hurtCount -= Time.deltaTime;
        }
        else
        {
            sr.material.SetFloat("_FlashAmount", 0);
            isDamaged = false;
        }
    }
    public void HurtShader(int harm)//开启计时器
    {
        hurtCount = hurtLength;
        sr.material.SetFloat("_FlashAmount", 1);
        Vector3 point = transform.position;
        point.y += 0.8f;//高度补偿
        GameObject damageUI = Instantiate(dn, point, Quaternion.identity);//生成一次伤害UI
        damageUI.GetComponentInChildren<DamageNum>().HurtNum(harm);
    }
}
