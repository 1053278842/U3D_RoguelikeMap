using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 弹幕子弹 : MonoBehaviour
{
    public float speed;
    public float life;
    public bool isStatic;
    // Start is called before the first frame update
    //transform.up即为子弹方向
    void Start()
    {
        Destroy(gameObject, life);
    }

    // Update is called once per frame
    void Update()
    {
        #region BUG
        //transform.Translate(transform.up*Time.deltaTime*speed);
        //使用translate会偏移坐标轴
        #endregion
        if (!isStatic)
        {
            transform.position += transform.up*Time.deltaTime*speed;
            Debug.DrawLine(transform.position, transform.position+transform.up, Color.blue);
        }
    }
    public IEnumerator ChangeMoveDir(float starttime,float angle)
    {
        bool isRotate = true;
        float t = 0;
        while (true)
        {
            t += Time.deltaTime;
            if (t>=starttime&& isRotate)
            {
                isRotate = false;
                //持续改变子弹的方向
                StartCoroutine(BulletRotate(angle));
            }
            yield return null;
        }
    }
    public IEnumerator BulletRotate(float angle)
    {
        while (true)
        {
            Vector3 dir = transform.up;
            Quaternion tempQuate = Quaternion.AngleAxis(angle, Vector3.forward);
            dir = tempQuate * dir;
            //dir是一个向量，指向应旋转到的轴向
            //轴向转角度
            float jd = Vector3.SignedAngle(Vector3.up, dir, Vector3.forward);
            //角度转四元素赋值物体
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, jd));
            yield return new WaitForSeconds(0.2f);
        }
    }
    public IEnumerator BulletSinRotate()
    {
        float t = 0;
        float angleY=0;
        Vector3 rotation= transform.localEulerAngles;
        while (true)
        {
            Vector3 dir = transform.up;
            t += Time.deltaTime;//1s=360°    t是x坐标
            #region 关于用cos不用sin的BUG
            //使用sin时轨迹为cos，反之
            //初步推测是因为直接取曲线y轴坐标改变子弹方向所导致的
            #endregion
            angleY = Mathf.Cos(t*10)/4;//长扁形的曲线
            Debug.Log(angleY*Mathf.Rad2Deg);
            transform.localEulerAngles = rotation + new Vector3(0, 0, Mathf.Rad2Deg * angleY);//还是这个好用

            #region
            //Quaternion tempRotate = Quaternion.AngleAxis( Mathf.Rad2Deg * angleY, Vector3.forward);
            //dir = tempRotate * dir;
            //float jd = Mathf.Atan2(dir.x , dir.y);
            //transform.rotation = Quaternion.Euler(new Vector3(0, 0, jd * Mathf.Rad2Deg));
            //float jd = Vector3.SignedAngle(Vector3.up, dir, Vector3.forward);
            //transform.rotation = Quaternion.Euler(new Vector3(0, 0, Mathf.Rad2Deg * angleY));
            #endregion
            yield return 0.2f;
            //使用下面这个时多次发射该弹幕会产生螺旋线DNA螺旋
            //yield return new WaitForSeconds(0.1f);
        }
    }
}
