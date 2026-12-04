using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BezierWay : MonoBehaviour
{
    public static BezierWay Instance;
    public float speed;
    public bool isShowLine;
    public float stepNum;
    public List<Transform> cps = new List<Transform>();//控制点的集合
    List<Vector3> bp = new List<Vector3>();//bezier点集合
    private float time;
    private void Awake()
    {
        if (Instance==null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        time = Time.time;
    }

    void Update()
    {
        CreateBezierCurve();
    }

    public List<Vector3> GetBezierCurve()
    {
        List<Vector3> p = new List<Vector3>();//bezier点集合
        for (int i = 0; i <= stepNum; i++)
        {
            float t = i / stepNum;
            p.Add(CalculateBezierCurve(t, cps));
        }
        return p;
    }

    private void CreateBezierCurve()
    {
        bp.Clear();
        //求出步长值step所影响的t，由t的0-1增长所确定的贝塞尔曲线点的集合
        for (int i = 0; i <= stepNum; i++)
        {
            float t = i / stepNum;
            bp.Add(CalculateBezierCurve(t, cps));
        }
        //显示
        for (int i = 1; i < bp.Count; i++)
        {
            Debug.DrawLine(bp[i - 1], bp[i], Color.red);
        }

    }

    public Vector3 CalculateBezierCurve(float t, List<Vector3> p)
    {
        //判断本层级是否计算完毕；
        if (p.Count == 1)
        {
            return p[0];//输出最终的点，即贝塞尔点
        }
        //求出两个点之间的插值
        //v3 p=(1-t)*p0+t*p1
        List<Vector3> ps = new List<Vector3>();//新的集合用于存储本次层级的差值集合
        for (int i = 0; i < p.Count - 1; i++)
        {
            if (isShowLine)
            {
                Debug.DrawLine(p[i], p[i + 1], Color.cyan);
            }
            Vector3 newP = (1 - t) * p[i] + t * p[i + 1];
            ps.Add(newP);
        }
        return CalculateBezierCurve(t, ps);
    }
    //n次迭代求
    public Vector3 CalculateBezierCurve(float t, List<Transform> cp)
    {
        //当控制点不足两个（lerp类型），直接返回该点。
        if (cp.Count == 1)
        {
            return cp[0].position;
        }
        //将所有的控制点转化为V3属性，在带入n阶求点
        List<Vector3> newP = new List<Vector3>();
        for (int i = 0; i < cp.Count; i++)
        {
            newP.Add(cp[i].position);
        }
        return CalculateBezierCurve(t, newP);
    }
    //计算曲线长度
    public float SumBezierCurve(Vector3 startP, List<Vector3> bps)
    {
        float sum = 0f;
        //int index = 0;
        float minValue = bps[0].magnitude;
        int minIndex = 0;
        for (int i = 1; i < bps.Count; i++)
        {
            if (Vector2.Distance(startP, bps[i]) <= minValue)
            {
                minIndex = i;
                minValue = Vector2.Distance(startP, bps[i]);
            }
        }
        for (int i = minIndex; i < bps.Count - 1; i++)
        {
            sum += Vector2.Distance(bps[i], bps[i + 1]);
        }
        return sum;
    }
    public float SumBezierCurve(List<Vector3> bps)
    {
        float sum = 0f;
        for (int i = 0; i < bps.Count - 1; i++)
        {
            sum += Vector2.Distance(bps[i], bps[i + 1]);
        }
        return sum;
    }
}
