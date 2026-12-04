using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Room : MonoBehaviour
{
    public GameObject doorUp, doorRight, doorDown, doorLeft;
    public bool hasUp, hasRight, hasDown, hasLeft;
    public int stepToStart;
    public Text text;
    public int doorNumber;
    private void Start()
    {
        //只需要更改door类中的bool变量即可设置门的方位
        doorUp.SetActive(hasUp);
        doorRight.SetActive(hasRight);
        doorDown.SetActive(hasDown);
        doorLeft.SetActive(hasLeft);
    }

    public void UpdateRoom(float xOffset,float yOffset)
    {
        stepToStart = (int)(Mathf.Abs(transform.position.x / xOffset) + Mathf.Abs(transform.position.y / yOffset));
        text.text = stepToStart.ToString();
        //门的数量
        if (hasUp)
        {
            doorNumber++;
        }
        if (hasRight)
        {
            doorNumber++;
        }
        if (hasDown)
        {
            doorNumber++;
        }
        if (hasLeft)
        {
            doorNumber++;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CameraController.Instance.ChangeTarget(transform);
        }
    }
}
