using UnityEngine;

/// <summary>
/// 武器输入包装：正常模式走真实鼠标；录制模式（-capture）自动开火并瞄准敌人。
/// </summary>
public static class DemoInput
{
    public static bool AutoFire;
    public static Transform AimTarget;
    private static float lastDown = -10f;

    public static bool Fire
    {
        get { return AutoFire || Input.GetMouseButton(0); }
    }

    public static bool FireDown
    {
        get
        {
            if (!AutoFire) return Input.GetMouseButtonDown(0);
            if (Time.time - lastDown > 0.7f)
            {
                lastDown = Time.time;
                return true;
            }
            return false;
        }
    }

    public static bool FireUp
    {
        get { return !AutoFire && Input.GetMouseButtonUp(0); }
    }

    public static Vector3 MouseWorld(Camera cam)
    {
        if (AutoFire && AimTarget != null) return AimTarget.position;
        return cam.ScreenToWorldPoint(Input.mousePosition);
    }
}