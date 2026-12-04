using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    private Rigidbody2D rb;
    private Animator an;
    public Vector2 movement;
    public Transform healthBar;
    //翻转用的精灵组件
    private SpriteRenderer sr;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        an = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        SwitchAnim();
        Flip(movement.x);
    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);//rb.positon相对于transform，rb是2D的V2属性。方便+movement;
    }

    public void SwitchAnim()
    {
        an.SetFloat("Speed", movement.magnitude);
    }
    public void Flip(float size)
    {
        if (size>0)//图片素材默认向右，此时不翻转
        {
            sr.flipX = false;
        }
        else if (size<0)
        {
            sr.flipX = true;
        }
    }
}
