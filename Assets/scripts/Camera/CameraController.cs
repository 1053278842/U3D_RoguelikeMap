using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;
    public float speed;
    public Transform target;
    //抖动
    public bool isShake;
    [SerializeField]
    private float shakeAmount;
    [SerializeField]
    private Vector3 shakeActive;

    private void Awake()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void FixedUpdate()
    {
        Shaking();
        if (!isShake)
        {
            if (target != null)
            {
                transform.position = Vector3.Lerp(transform.position,
                    new Vector3(target.position.x, target.position.y, transform.position.z),
                    speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, target.position) < 0.01f)
                {
                    transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);

                }
            }
        }
    }

    private void Shaking()
    {
        if (shakeAmount > 0)
        {
            isShake = true;
            shakeActive = new Vector3(target.position.x, target.position.y, 0)+
                new Vector3(Random.Range(-shakeAmount, shakeAmount), Random.Range(-shakeAmount, shakeAmount), transform.position.z);
        }
        else
        {
            shakeActive = Vector3.zero;
            shakeActive.z = transform.position.z;
        }
        if (isShake)
        {
            transform.position = shakeActive;
            shakeAmount -= Time.deltaTime;
            if (shakeAmount<0)
            {
                isShake = false;
            }
        }
    }

    public void ChangeTarget(Transform t)
    {
        target = t;
    }
    //抖动
    public void CameraShake(float ShakeAmount)
    {
        shakeAmount = ShakeAmount;
    }
}
