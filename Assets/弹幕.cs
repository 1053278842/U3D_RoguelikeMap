using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 弹幕 : MonoBehaviour
{
    #region 波形弹幕
    //一个方向的弹幕不断发射，在此期间发射中心画圆，此时弹幕组成的轨迹就像是波形【有待实验
    #endregion
    public GameObject bullect;

    void Start()
    {
       
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            StartCoroutine(FireShotGun());//当前位置为中心发射3射弹幕
        }
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            StartCoroutine(FireRound(10,transform.position,true));//当前物体为中心的10波圆形弹幕
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            StartCoroutine(FireRoundGroup());//秘籍@八方巡
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(FireTurbine(transform.position));//秘籍@八方巡
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(FireBallBullet());//磁暴穹
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            StartCoroutine(FireWaveBullet(transform.right, 15));
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            StartCoroutine(FireWaveMoveBullet(new Vector3(-1,0,0), 15));
        }
    }
    public GameObject CreatBullect(Vector3 dir,Vector3 center)
    {
        //dir是一个向量，指向应旋转到的轴向
        GameObject obj= Instantiate(bullect, center, Quaternion.Euler(dir));
        //轴向转角度
        float jd = Vector3.SignedAngle(transform.up, dir, Vector3.forward);
        //角度转四元素赋值物体
        obj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, jd));
        return obj;
    }
    public GameObject CreatBullect(Vector3 dir)//跟随自身为中心点
    {
        GameObject obj = Instantiate(bullect, transform.position, Quaternion.Euler(dir));
        float jd = Vector3.SignedAngle(transform.up, dir, Vector3.forward);
        obj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, jd));
        return obj;
    }
    IEnumerator FireShotGun()
    {
        Vector3 bulletDir = transform.up;//上
        Quaternion leftRota = Quaternion.AngleAxis(-30, Vector3.forward);
        Quaternion rightRota = Quaternion.AngleAxis(30, Vector3.forward);

        for (int i = 0; i < 10; i++)//发射次数
        //while(true)
        {
            for (int l = 0; l < 3; l++)//每次发射的子弹
            {
                switch (l)
                {
                    case 0:
                        CreatBullect(bulletDir);
                        break;
                    case 1:
                        bulletDir = leftRota*bulletDir;
                        CreatBullect(bulletDir);
                        break;
                    case 2:
                        bulletDir = (rightRota *  rightRota)* bulletDir;
                        CreatBullect(bulletDir);
                        bulletDir = leftRota * bulletDir;
                        break;
                }
            }
            yield return new WaitForSeconds(0.5f);
        }
    }//三发霰弹齐射

    IEnumerator FireRound(int waveNum,Vector3 centerPoint,bool isFollow)//生成波数以及位置
    {
        Debug.Log("生成圆形弹幕！");
        Vector3 bullectDir = transform.up;//基础的方向是当前物体的前方
        Quaternion rotateQuate = Quaternion.AngleAxis(10, Vector3.forward);//rotateQuate是z轴旋转10度后的四元素类型变量[作为每次旋转的偏移量]
        for (int i = 0; i < waveNum; i++)
        {
            for (int l = 0; l < 36; l++)//36*10=360,覆盖360°的子弹方向
            {
                if (!isFollow)
                {
                    CreatBullect(bullectDir,centerPoint);
                }
                else
                {
                    CreatBullect(bullectDir);
                }
                bullectDir = rotateQuate * bullectDir;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator FireRoundGroup()//八方自爆类弹幕
    {
        Vector3 bullectDir = transform.up;
        Quaternion rotateQuate = Quaternion.AngleAxis(45, Vector3.forward);
        List<GameObject> bullects = new List<GameObject>();
        //生成八方子弹，一秒后八方子弹自爆，自爆的效果是圆形弹幕，改变自爆的位置即可

        for (int i = 0; i < 8; i++)
        {
            var obj=CreatBullect(bullectDir);
            bullectDir = rotateQuate * bullectDir;
            bullects.Add(obj);
        }
        yield return new WaitForSeconds(1f);
        foreach (var bullect in bullects)
        {
            bullect.GetComponent<弹幕子弹>().speed = 0;
            StartCoroutine(FireRound(3, bullect.transform.position, false));
        }
    }

    IEnumerator FireTurbine(Vector3 center)//涡轮弹幕
    {
        Vector3 bullectDir = transform.up;
        Quaternion rotateQuate = Quaternion.AngleAxis(20, Vector3.forward);
        float radius = 0.1f;//初始半径
        float distance = 0.5f;//半径增值
        for (int i = 0; i < 18; i++)//范围
        {
            //确定涡轮点
            Vector3 fireP = center + bullectDir * radius;
            //根据涡轮中心产生环形弹幕
            var obj = CreatBullect(bullectDir,fireP);
            //涡轮点弹幕特征：不移动，太小较大
            obj.GetComponent<弹幕子弹>().speed = 0;
            obj.GetComponent<弹幕子弹>().life = 0.5f;
            obj.transform.localScale *= 2;
            StartCoroutine(BoomDelay(obj.transform.position,0.5f));
            //短暂延迟后确定下一个涡轮点
            yield return new WaitForSeconds(0.1f);
            bullectDir = rotateQuate * bullectDir;
            radius += distance;
        }
    }

    IEnumerator BoomDelay(Vector3 center,float s)//延迟爆炸
    {
        yield return new WaitForSeconds(s);
        StartCoroutine(FireRound(1, center, false));
    }

    IEnumerator FireBallBullet()
    {
        #region 球形特性
        //球形弹幕的特征是，一定时间过后，所有的子弹会改变自身的方向（角度均相同）；
        //但依旧是一个球形，角度打到一定程度后，自身的方向会达到后方，如此反复
        #endregion
        Vector3 bulletDir = transform.up;
        Quaternion rotateQuate = Quaternion.AngleAxis(10, Vector3.forward);
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 36; j++)
            {
                GameObject tempBullet = CreatBullect(bulletDir);
                bulletDir = rotateQuate * bulletDir;
                StartCoroutine(tempBullet.GetComponent<弹幕子弹>().ChangeMoveDir(0.4f, 15));//持续改变子弹自身的方向
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
    /////波形弹幕
    ///
    IEnumerator FireWaveBullet(Vector3 dir,int number)
    {
        Debug.Log("波形弹幕！");
        //360一周 temp=360/number
        float tempAngle = 360*2 / number;
        for (int i = 0; i < number; i++)
        {
            float x = Mathf.PI / 180 * i * tempAngle;
            float y = Mathf.Sin(x);
            Vector3 center = new Vector3(x, y, 0);
            GameObject tempBullet=CreatBullect(dir, transform.position+center*0.2f);
        }
        yield return new WaitForSeconds(0.1f);
    }
    IEnumerator FireWaveMoveBullet(Vector3 dir, int number)
    {
        for (int i = 0; i < number; i++)
        {
            GameObject tempBullet = CreatBullect(dir, transform.position);
            //tempBullet.GetComponent<弹幕子弹>().life *= 2;
            tempBullet.GetComponent<弹幕子弹>().speed*=2.5f;
            StartCoroutine(tempBullet.GetComponent<弹幕子弹>().BulletSinRotate());
            yield return new WaitForSeconds(0.03f);
        }
    }
}
