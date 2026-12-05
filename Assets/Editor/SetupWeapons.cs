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
        GameObject FindDeep(string name)
        {
            foreach (var tr in t.GetComponentsInChildren<Transform>(true))
            {
                if (tr.name == name) return tr.gameObject;
            }
            return null;
        }
        GameObject axe = FindDeep("weapon_axe");
        GameObject knife = FindDeep("HandKnifePoint");
        GameObject wand = FindDeep("Wand");
        GameObject barrage = FindDeep("弹幕");
        Transform gunP = FindDeep("GunP") != null ? FindDeep("GunP").transform : null;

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