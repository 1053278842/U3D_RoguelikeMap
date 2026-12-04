using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HKAnim : MonoBehaviour
{
    public float harm;
    public float floatHarmValue;
    private GameObject player;
    public float beatbackDis;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TurnOff()
    {
        transform.gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            //攻击可能对同一敌人触发两次
            GameObject enemy = other.gameObject;
            if (!enemy.GetComponent<Injured>().isDamaged)//还未受伤
            {
                enemy.GetComponent<Injured>().isDamaged = true;
                int injuredValue = (int)(Random.Range(-floatHarmValue, floatHarmValue) + harm);//确定伤害值

                enemy.GetComponent<HealthBar>().Damaged(injuredValue);
                enemy.GetComponent<Injured>().HurtShader(injuredValue);//闪烁

                Vector3 dir = enemy.transform.position - player.transform.position;//击退方向
                enemy.transform.position += dir.normalized * beatbackDis;//击退
            }
        }
        else if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
        }
    }
}
