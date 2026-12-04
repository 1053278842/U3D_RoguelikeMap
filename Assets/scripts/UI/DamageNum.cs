using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageNum : MonoBehaviour
{
    public Text text;
    public float upSpeed;
    public float life;
    private GameObject parent;

    void Start()
    {
        parent = transform.parent.gameObject;
        Destroy(parent, life);
        Destroy(gameObject, life);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, Time.deltaTime * upSpeed, 0);
    }
    public void HurtNum(int num)
    {
        text.text = num.ToString();
    }
}
