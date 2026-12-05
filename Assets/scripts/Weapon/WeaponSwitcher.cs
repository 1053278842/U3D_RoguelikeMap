using System.Collections;
using UnityEngine;

/// <summary>
/// 武器切换：1 飞斧 / 2 手刀 / 3 宝石法杖 / 4 激光枪 / 5 弹幕，Q/E 循环。
/// 录制模式（-capture）下自动轮换并开火。
/// </summary>
public class WeaponSwitcher : MonoBehaviour
{
    public GameObject[] weapons;
    public string[] names;
    public int index;
    public float demoInterval = 1.8f;

    private bool demo;
    private float demoTimer;

    void Start()
    {
        foreach (string arg in System.Environment.GetCommandLineArgs())
        {
            if (arg == "-capture") demo = true;
        }
        if (demo)
        {
            DemoInput.AutoFire = true;
            StartCoroutine(FindTargetLoop());
        }
        Select(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Select(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Select(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) Select(4);
        if (Input.GetKeyDown(KeyCode.Tab)) Select((index + 1) % weapons.Length);

        if (demo)
        {
            demoTimer += Time.deltaTime;
            if (demoTimer > demoInterval)
            {
                demoTimer = 0;
                Select((index + 1) % weapons.Length);
            }
        }
    }

    public void Select(int i)
    {
        if (weapons == null || weapons.Length == 0) return;
        index = Mathf.Clamp(i, 0, weapons.Length - 1);
        for (int k = 0; k < weapons.Length; k++)
        {
            if (weapons[k] != null) weapons[k].SetActive(k == index);
        }
    }

    IEnumerator FindTargetLoop()
    {
        while (true)
        {
            var enemies = FindObjectsOfType<Enemy_Pumpkin>();
            if (enemies != null && enemies.Length > 0)
            {
                DemoInput.AimTarget = enemies[Random.Range(0, enemies.Length)].transform;
            }
            yield return new WaitForSeconds(2f);
        }
    }

    void OnGUI()
    {
        if (names == null || names.Length == 0) return;
        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(16, 12, 400, 40), "当前武器：" + names[index], style);
        var small = new GUIStyle(GUI.skin.label);
        small.fontSize = 14;
        small.normal.textColor = new Color(1, 1, 1, 0.8f);
        GUI.Label(new Rect(16, 40, 620, 24), "1 飞斧   2 手刀   3 宝石法杖   4 激光枪   5 弹幕   Tab 切换", small);
    }
}