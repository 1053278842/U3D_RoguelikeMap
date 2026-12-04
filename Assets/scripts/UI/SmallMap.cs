using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallMap : MonoBehaviour
{
    // Start is called before the first frame update
    //挂载该脚本的物体应该具有boxcollider2d，同时第一个子物体必须是小地图上的图片
    GameObject child;
    private void OnEnable()
    {
        child = gameObject.transform.GetChild(0).gameObject;//获得第一个子对象
        child.SetActive(false);
    }
    //点亮小地图
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            child.SetActive(true);
        }
    }
}
