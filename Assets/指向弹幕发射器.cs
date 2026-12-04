using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class 指向弹幕发射器 : MonoBehaviour
{
    public GameObject hammerBullets;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Mathf.Repeat(Time.time, 1f));
        if (Input.GetKeyDown(KeyCode.G))
        {
            索尔之锤弹幕 obj= Instantiate(hammerBullets, transform.position, Quaternion.identity).GetComponent<索尔之锤弹幕>();
            obj.isRight = Random.Range(0F,1F) < 0.5f ? true : false;
        }
    }
}
