using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("血条")]
    public Transform bloodBar;
    public Image effectHp;
    public Image bloodHp;
    public float hp;
    [Header("消逝速度")]
    public float effectSpeed;
    [SerializeField] private float maxHp;

    void Awake()
    {
        maxHp = hp;
    }

    // Update is called once per frame
    void Update()
    {
        //翻转
        //Filp();
        HealthBarAnim();
    }

    private void HealthBarAnim()
    {
        //fillAmount可以填充/减少图片。设置为horizontal后即为向左消减,取值范围是0~1
        bloodHp.fillAmount = hp / maxHp;
        if (effectHp.fillAmount > bloodHp.fillAmount)//细节效果
        {
            effectHp.fillAmount -= effectSpeed * Time.deltaTime;
        }
        else
        {
            effectHp.fillAmount = bloodHp.fillAmount;
        }
    }

    //private void Filp()
    //{
    //    if (transform.CompareTag("Player"))//提高运行效率和视觉效果
    //    {
    //        float size = GetComponent<PlayerController>().movement.x;
    //        if(size!=0)
    //        {
    //            bloodBar.localScale = new Vector3(size, 1, 1);
    //        }
    //    }
    //    else
    //    {
    //        //transform.position =new Vector3( target.position.x,target.position.y+1.4f,target.position.z);
    //        //Enemy有解除父子关系的特性，故不用翻转，只需要跟随
    //        bloodBar.localScale = new Vector3(transform.localScale.x, 1, 1);
    //    }
    //}
    public void Damaged(float h)
    {
        hp -= h;
    }
}
