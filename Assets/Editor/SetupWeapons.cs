using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>把 WeaponSwitcher 挂到玩家上，接好 5 种武器。</summary>
public static class SetupWeapons
{
    [MenuItem("Tools/Setup Weapon Switcher")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        var player = Object.FindObjectOfType<PlayerController>();
        if (player == null)
        {
            Debug.LogError("SetupWeapons: 场景里找不到 PlayerController");
            EditorApplication.Exit(1);
            return;
        }

        Transform t = player.transform;
        GameObject axe = t.Find("weapon_axe") != null ? t.Find("weapon_axe").gameObject : null;
        GameObject knife = t.Find("HandKnifePoint") != null ? t.Find("HandKnifePoint").gameObject : null;
        GameObject wand = t.Find("Wand") != null ? t.Find("Wand").gameObject : null;
        GameObject barrage = t.Find("弹幕") != null ? t.Find("弹幕").gameObject : null;
        Transform gunP = t.Find("GunP");

        GameObject ray = null;
        if (gunP != null)
        {
            foreach (Transform c in gunP)
            {
                if (c.GetComponent<Weapon_RayGun>() != null) ray = c.gameObject;
            }
            if (ray == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/RayGun.prefab");
                if (prefab != null)
                {
                    ray = (GameObject)PrefabUtility.InstantiatePrefab(prefab, gunP);
                    ray.name = "RayGun";
                }
            }
        }

        var sw = player.GetComponent<WeaponSwitcher>();
        if (sw == null) sw = player.gameObject.AddComponent<WeaponSwitcher>();
        sw.weapons = new[] { axe, knife, wand, ray, barrage };
        sw.names = new[] { "飞斧", "手刀", "宝石法杖", "激光枪", "弹幕" };

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("SetupWeapons: done, weapons=" + sw.weapons.Length);
    }
}