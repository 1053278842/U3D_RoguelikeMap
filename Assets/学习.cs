using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 学习 : MonoBehaviour
{
    public GameObject bullet;
    public Transform target;
    public Transform shotpoint;
    public float shotSpeed;
    void Start()
    {
        shotpoint = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            GenerateShotOne();
        }
    }

    private void GenerateShotOne()
    {
        float angle = 360f / 10;
        for (int i = 0; i < 10; i++)
        {
            // 实例化一个子弹，并且保存
            GameObject shot = Instantiate(bullet, transform.position, target.rotation);
            //
            shot.AddComponent<Rigidbody2D>().velocity = (target.position - transform.position).normalized * shotSpeed;
            // 设置重力指数为0
            shot.GetComponent<Rigidbody2D>().gravityScale = 0;

            float x = Mathf.Sin((angle * i) * (Mathf.PI / 180f));
            float y = Mathf.Cos((angle * i) * (Mathf.PI / 180f));
            shot.transform.localPosition = new Vector2(shotpoint.position.x + x * 2, shotpoint.position.y + y * 2);
            shot.transform.localEulerAngles = new Vector3(0, 0, Mathf.Abs(angle * i - 360));
        }
    }
}
