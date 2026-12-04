using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomGenerator : MonoBehaviour
{
    //枚举变量
    public enum Direction {up,right,down,left };
    public Direction direction;
    //随机生成房间
    [Header("房间属性")]
    public int roomNumber;
    public Room roomPrefab;
    public Color startRoomColor, endRoomColor;
    [Header("位置随机")]
    public float xOffset;
    public float yOffset;
    public Transform generatorPoint;
    private Room endRoom;
    List<Room> rooms = new List<Room>();
    [Header("游戏UI")]
    public GameObject map;
    //确定最远房间
    public int maxStep;
    List<Room> lessFarRooms = new List<Room>();
    List<Room> farRooms = new List<Room>();
    List<Room> oneWayRooms = new List<Room>();
    //存放wall
    public WallType wall;
    void Start()
    {
        for (int i = 0; i < roomNumber; i++)
        {
            rooms.Add(Instantiate(roomPrefab, generatorPoint.position, Quaternion.identity));
            //改变generatorPoint的随机增长方向
            ChangePoint();
        }
        //star,end显示
        rooms[0].GetComponent<SpriteRenderer>().color = startRoomColor;

        endRoom = rooms[0];
        foreach (var room in rooms)
        {
            //开门
            SetupDoor(room);
        }
        //找出最合适的门（距离大且单门）
        FindEndRoom();
        endRoom.GetComponent<SpriteRenderer>().color = endRoomColor;
    }

    void Update()
    {
        //if (Input.anyKeyDown)
        //{
        //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        //}
        MapShow();
    }
    public void MapShow()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (map.activeSelf==false)
            {
                map.SetActive(true);
            }
            else
            {
                map.SetActive(false);
            }
        }
    }
    public void ChangePoint()
    {
        do
        {
            direction = (Direction)Random.Range(0, 4);

            switch (direction)
            {
                case Direction.up:
                    generatorPoint.position += new Vector3(0, yOffset, 0);
                    break;
                case Direction.right:
                    generatorPoint.position += new Vector3(xOffset, 0, 0);
                    break;
                case Direction.down:
                    generatorPoint.position += new Vector3(0, -yOffset, 0);
                    break;
                case Direction.left:
                    generatorPoint.position += new Vector3(-xOffset, 0, 0);
                    break;
            }
        } while (isGeneratorOverlap());
    }

    public bool isGeneratorOverlap()
    {
        foreach (var room in rooms)
        {
            if (generatorPoint.transform.position == room.transform.position)
            {
                return true;
            }
        }
        return false;
    }

    public void SetupDoor(Room rd)
    {
        //如果up有点，就设置true;
        foreach (var r in rooms)
        {
            if(rd.transform.position + new Vector3(0, yOffset, 0) == r.transform.position)
                rd.hasUp = true;
            if (rd.transform.position + new Vector3(xOffset, 0, 0) == r.transform.position)
                rd.hasRight = true;
            if (rd.transform.position + new Vector3(0, -yOffset, 0) == r.transform.position)
                rd.hasDown = true;
            if (rd.transform.position + new Vector3(-xOffset, 0, 0) == r.transform.position)
                rd.hasLeft = true;
        }
        rd.UpdateRoom(xOffset,yOffset);
        SetupWall(rd);
    }
    //根据属性创建15个不同的wall
    public void SetupWall(Room r)
    {
        switch (r.doorNumber)
        {
            case 1:
                if (r.hasUp)
                    Instantiate(wall.singleU, r.transform.position, Quaternion.identity);
                if (r.hasRight)
                    Instantiate(wall.singleR, r.transform.position, Quaternion.identity);
                if (r.hasDown)
                    Instantiate(wall.singleD, r.transform.position, Quaternion.identity);
                if (r.hasLeft)
                    Instantiate(wall.singleL, r.transform.position, Quaternion.identity);
                break;
            case 2:
                if(r.hasUp&&r.hasRight)
                    Instantiate(wall.doubleUR, r.transform.position, Quaternion.identity);
                if (r.hasUp && r.hasDown)
                    Instantiate(wall.doubleUD, r.transform.position, Quaternion.identity);
                if (r.hasUp && r.hasLeft)
                    Instantiate(wall.doubleUL, r.transform.position, Quaternion.identity);
                if (r.hasRight && r.hasDown)
                    Instantiate(wall.doubleRD, r.transform.position, Quaternion.identity);
                if (r.hasRight && r.hasLeft)
                    Instantiate(wall.doubleLR, r.transform.position, Quaternion.identity);
                if (r.hasDown && r.hasLeft)
                    Instantiate(wall.doubleDL, r.transform.position, Quaternion.identity);
                break;
            case 3:
                if(r.hasUp&&r.hasRight&&r.hasDown)
                    Instantiate(wall.tripleURD, r.transform.position, Quaternion.identity);
                if (r.hasUp && r.hasRight && r.hasLeft)
                    Instantiate(wall.tripleURL, r.transform.position, Quaternion.identity);
                if (r.hasUp && r.hasLeft && r.hasDown)
                    Instantiate(wall.tripleDLU, r.transform.position, Quaternion.identity);
                if (r.hasLeft && r.hasRight && r.hasDown)
                    Instantiate(wall.tripleRDL, r.transform.position, Quaternion.identity);
                break;
            case 4:
                Instantiate(wall.fourDoors, r.transform.position, Quaternion.identity);
                break;
        }
    }
    //三个list筛选最适合的房间
    public void FindEndRoom()
    {
        //得到最大的房间
        foreach (var r in rooms)
        {
            if (r.stepToStart>maxStep)
            {
                maxStep = r.stepToStart;
            }
        }
        //最大、稍大存入List
        foreach (var r in rooms)
        {
            if (r.stepToStart==maxStep)
            {
                farRooms.Add(r);
            }
            if (r.stepToStart == maxStep-1)
            {
                lessFarRooms.Add(r);
            }
        }
        //从中得到一个门的
        foreach (var r in farRooms)
        {
            if (r.doorNumber==1)
            {
                oneWayRooms.Add(r);
            }
        }
        foreach (var r in lessFarRooms)
        {
            if (r.doorNumber == 1)
            {
                oneWayRooms.Add(r);
            }
        }
        //先判断有单门房间
        if (oneWayRooms.Count!=0)
        {
            endRoom = oneWayRooms[Random.Range(0, oneWayRooms.Count)];
        }
        else//或者添加一个单口房间
        {
            endRoom = farRooms[Random.Range(0, oneWayRooms.Count)];
        }
    }
}
[System.Serializable]
//存放所有墙的prefab
public class WallType
{
    public GameObject singleU, singleR, singleD, singleL,
                      doubleUR, doubleUD, doubleUL, doubleRD, doubleLR, doubleDL,
                      tripleURD, tripleURL, tripleRDL, tripleDLU,
                      fourDoors;
}
