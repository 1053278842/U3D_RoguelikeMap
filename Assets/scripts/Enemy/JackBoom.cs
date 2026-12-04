using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JackBoom : MonoBehaviour
{

    public bool isJack=true;
    public Transform target;
    public float speed;
    public float lifeTime;
    private float time;
    public float harm;//攻击力
    //public float boomDis;
    [Header("Boom")]
    public GameObject lifeBoom;
    public GameObject touchBoom;
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isJack)
        {
            Life();
            transform.position = Vector2.MoveTowards(transform.position,
                new Vector2(target.position.x, target.position.y + 0.6f),
                speed * Time.deltaTime);
        }
    }

    private void Life()
    {
        time += Time.deltaTime;
        if (time >= lifeTime)
        {
            Destroy(gameObject);
            Instantiate(lifeBoom, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<HealthBar>().Damaged(harm);
            CameraController.Instance.CameraShake(0.2f);
            //※细节※    爆炸时player逃离爆炸距离可以防止受伤 
            Destroy(gameObject);
            //爆炸的位置和当前位置一样，不发生改变
            Instantiate(touchBoom, transform.position, Quaternion.identity);
        }
    }
    public void DestroyBullet()//被武器击中时
    {
        Destroy(gameObject);
        Instantiate(touchBoom, transform.position, Quaternion.identity);
    }
    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, boomDis);
    //}
}
