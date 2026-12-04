using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastFire : MonoBehaviour
{
    private LineRenderer lr;//激光视觉效果
    [Header("巡逻显示")]
    public Transform fireP;
    public float rotateSpeed;
    public float maxDis;
    public LayerMask layer;
    [Header("伤害")]
    public float outBloodRate;//掉血频率：一定时间内计算一次掉血
    [SerializeField]private float t;
    public float harm;
    public GameObject boomEffect;
    private void Start()
    {
        //fireP = gameObject.GetComponentInChildren<Transform>();
        lr = GetComponent<LineRenderer>();
        Physics2D.queriesStartInColliders = false;
    }
    private void Update()
    {
        SelfRotation();
        Detect();
    }

    public void SelfRotation()
    {
        transform.Rotate(0, 0, Time.deltaTime * rotateSpeed);
    }
    public void Detect()
    {
        RaycastHit2D hitInfo = Physics2D.Raycast(transform.position, transform.right,maxDis,layer);

        if (hitInfo.collider!=null)
        {
            lr.enabled = true;
            lr.SetPosition(0, fireP.position);
            lr.SetPosition(1, hitInfo.point);
            if (hitInfo.collider.gameObject.CompareTag("Player"))
            {
                Debug.DrawLine(transform.position, transform.position + transform.right * maxDis, Color.red);
                //造成伤害
                //持续伤害不显示白色渐变框，改成有时间跨度的掉血；
                t += Time.deltaTime;
                if (t>=outBloodRate)
                {
                    t = 0;
                    hitInfo.collider.gameObject.GetComponent<HealthBar>().Damaged(harm);
                    CameraController.Instance.CameraShake(0.1f);
                    //勤快点就限制下
                    Instantiate(boomEffect, hitInfo.point, Quaternion.identity);
                }
            }
            else
            {
                Debug.DrawLine(transform.position, transform.position + transform.right * maxDis, Color.green);
            }
        }
        else
        {
            lr.enabled = false;
            Debug.DrawLine(transform.position, transform.position + transform.right * maxDis, Color.green);
        }
    }
}
