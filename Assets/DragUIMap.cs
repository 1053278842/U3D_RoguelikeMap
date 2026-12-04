using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragUIMap : MonoBehaviour,IDragHandler
{
    private RectTransform rectTrans;
    public float tempRotation;//缩放步长
    public Camera camera;
    public void OnDrag(PointerEventData eventData)
    {
        rectTrans.anchoredPosition += eventData.delta;
        //rectTrans.localScale = Vector3.one;
    }
    private void OnEnable()
    {
        rectTrans.localScale = Vector3.one;
    }
    // Start is called before the first frame update
    void Start()
    {
        rectTrans = GetComponent<RectTransform>();
        rectTrans.localScale = Vector3.one;
    }

    // Update is called once per frame
    void Update()
    {
        //MouseScroll();
        CameraView();
    }

    private void CameraView()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            //up
            if (camera.fieldOfView > 80)
            {
                camera.fieldOfView -= 3;
            }
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            //down
            if (camera.fieldOfView <= 160)
            {
                camera.fieldOfView += 3;
            }
        }
    }

    private void MouseScroll()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            //up
            rectTrans.localScale += Vector3.one * tempRotation;
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            //down
            rectTrans.localScale -= Vector3.one * tempRotation;
        }
        //限制大小
        rectTrans.localScale = Mathf.Clamp(rectTrans.localScale.x, 0.6f, 2f) * Vector3.one;
    }
}
