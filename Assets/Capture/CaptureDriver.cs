using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>
/// 录制用：带 -capture 参数启动时，每隔 interval 秒截一帧到 exe 旁的 frames/ 目录，截完退出。
/// 正常启动不受影响。
/// </summary>
public class CaptureDriver : MonoBehaviour
{
    public float startDelay = 2.5f;
    public float interval = 0.12f;
    public int frames = 40;

    IEnumerator Start()
    {
        bool capture = false;
        foreach (string arg in System.Environment.GetCommandLineArgs())
        {
            if (arg == "-capture") capture = true;
        }
        if (!capture) yield break;

        GameObject demo = GameObject.Find("player");
        Vector3 demoStart = demo != null ? demo.transform.position : Vector3.zero;
        string dir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "frames");
        Directory.CreateDirectory(dir);

        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < frames; i++)
        {
            if (demo != null)
            {
                float a = i * 0.22f;
                demo.transform.position = demoStart + new Vector3(Mathf.Sin(a) * 1.6f, Mathf.Cos(a) * 1.0f, 0f);
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, string.Format("f{0:D2}.png", i)));
            yield return new WaitForSeconds(interval);
        }

        yield return new WaitForSeconds(0.6f);
        Application.Quit();
    }
}