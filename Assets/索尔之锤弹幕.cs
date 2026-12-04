using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 索尔之锤弹幕 : MonoBehaviour
{
    public float life;//生命周期
    public float moveSpeed;
    public float rotateSpeed;
    public bool isRight;
    private Vector3 startP;
    private Vector3 target;
    //test
    //[Header("测试")]
    //public float change=10f;
    //public float beginExp = 0;
    //public float endExp ;
    //public float currExp;
    //public float currVale;
    //public float currNum, orgNum;
    void Start()
    {
        startP = transform.position;
        target = GameObject.FindGameObjectWithTag("Player").transform.position;
        ///////////////
        //change = 360F;
        //beginExp = 0f;//初始值
        //endExp = Mathf.Log(change);//终值
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    public void Movement()
    {
        //currVale += Time.deltaTime;
        //if (currVale>=1)
        //{
        //    currVale = 0;
        //}
        //currExp = Mathf.Lerp(beginExp, endExp, currVale);//3s
        //Debug.Log((int)Mathf.Exp(currExp)); 
        transform.position += (target - startP).normalized * moveSpeed * Time.deltaTime;
        if (isRight)
            transform.eulerAngles += new Vector3(0, 0, 1) * rotateSpeed*Time.deltaTime ;
        //transform.eulerAngles = new Vector3(0, 0, (int)Mathf.Exp(currExp));
        else
            transform.eulerAngles += new Vector3(0, 0, -1) * rotateSpeed*Time.deltaTime;
        //transform.eulerAngles = new Vector3(0, 0, -(int)Mathf.Exp(currExp));
    }
}
