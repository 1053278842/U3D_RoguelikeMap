using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipParentPoint : MonoBehaviour
{
    //Tip:该组件和healthBar类似，处理不同武器的翻转效果
    [Header("跟随节点")]
    public Transform target;
    [Header("法线点")]
    public Transform normalP;
    [Header("特殊优化")]
    public bool isCanFlip=true;
    public bool isGun;
    public bool isHasAnim;//有动画需要翻转动画即scal的x值

    void Update()
    {
        if (isCanFlip)
        {
            Flip();
            Follow();
        }
    }
    //改变武器位置
    public void Follow()
    {
        transform.position = target.position;
    }
    public void ChangeWeaponPoint(float dir)
    {
        Vector3 newP=target.localPosition;
        newP.x = dir * Mathf.Abs(newP.x);
        target.localPosition = newP;
    }
    //翻转武器原点坐标
    public void Flip()
    {
        Vector2 mouseP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 selfP = normalP.position;
        Vector3 newScale = transform.localScale;
        if (selfP.x > mouseP.x)//鼠标在人物左边
        {
            if (!isGun)
                newScale.x = -Mathf.Abs(newScale.x);
            else
                newScale.y = -Mathf.Abs(newScale.y);
            ChangeWeaponPoint(-1);
            if (isHasAnim)
            {
                newScale.x = Mathf.Abs(newScale.x);
            }
        }
        else
        {
            if (!isGun)
                newScale.x = Mathf.Abs(newScale.x);
            else
                newScale.y = Mathf.Abs(newScale.y);
            ChangeWeaponPoint(1);
            if (isHasAnim)
            {
                newScale.x = Mathf.Abs(newScale.x);
            }
        }
        transform.localScale = newScale;
    }
}
