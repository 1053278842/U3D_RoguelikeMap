using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Pumpkin : MonoBehaviour
{
    [Header("巡逻")]
    public float speed;
    public Transform p1;
    public Transform p2;
    public  Vector2 point1;
    public Vector2 point2;
    public float patrolDis;
    [SerializeField] private Vector2 targetPoint;
    private Animator anim;
    private Transform player;
    [Header("攻击")]
    public GameObject bullet;
    public Transform fireP;
    void Awake()
    {
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        InitializationPoint();
        targetPoint = point2;
    }

    private void InitializationPoint()
    {
        //transform.DetachChildren();
        fireP.SetParent(gameObject.transform);
        point1 = p1.position;
        point2 = p2.position;
        Destroy(p1.gameObject);
        Destroy(p2.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position ,player.position)>patrolDis)
        {
            Patrol();
        }
        else
        {
            anim.SetBool("isAttack", true);
        }
    }
    public void Fire()
    {
        Instantiate(bullet, fireP.position, Quaternion.identity);
    }
    private void Patrol()
    {
        anim.SetBool("isAttack", false);
        transform.position = Vector2.MoveTowards(transform.position, targetPoint, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, point1) < 0.01f)
        {
            targetPoint = point2;
            transform.localScale = new Vector3(-1 * transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        if (Vector2.Distance(transform.position, point2) < 0.01f)
        {
            targetPoint = point1;
            transform.localScale = new Vector3(-1 * transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, patrolDis);
    }
}

