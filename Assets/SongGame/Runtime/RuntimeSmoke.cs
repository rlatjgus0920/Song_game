using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace SongGame
{
    public sealed class RuntimeSmoke : MonoBehaviour
    {
        [Serializable]
        private sealed class Result
        {
            public bool passed;
            public bool wallBlockedMovement;
            public bool retreatWorked;
            public float rightWallX;
            public float afterRetreatX;
            public string unityVersion;
            public string graphicsDevice;
        }

        private IEnumerator Start()
        {
            string[] args = Environment.GetCommandLineArgs();
            int reportIndex = Array.IndexOf(args, "-setupSmokeReport");
            if (reportIndex < 0 || reportIndex + 1 >= args.Length) yield break;
            string reportPath = Path.GetFullPath(args[reportIndex + 1]);
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            var player = FindFirstObjectByType<PlayerMotor>();
            var body = player.GetComponent<Rigidbody2D>();
            player.SetAutomatedInput(Vector2.zero);
            yield return new WaitForSeconds(0.3f);
            player.SetAutomatedInput(Vector2.right);
            yield return new WaitForSeconds(3.1f);
            player.SetAutomatedInput(Vector2.zero);
            yield return new WaitForFixedUpdate();
            float rightX = body.position.x;
            bool wallBlocked = rightX > 6.8f && rightX < 7.2f && Mathf.Abs(body.position.y) < 0.05f;
            player.SetAutomatedInput(Vector2.left);
            yield return new WaitForSeconds(1f);
            player.SetAutomatedInput(Vector2.zero);
            yield return new WaitForFixedUpdate();
            bool retreatWorked = body.position.x < rightX - 3.5f && body.position.x > -7.2f;
            string screenshotPath = Path.Combine(Path.GetDirectoryName(reportPath), "playground-preview.png");
            ScreenCapture.CaptureScreenshot(screenshotPath);
            yield return new WaitForSeconds(0.7f);
            var result = new Result
            {
                passed = wallBlocked && retreatWorked,
                wallBlockedMovement = wallBlocked,
                retreatWorked = retreatWorked,
                rightWallX = rightX,
                afterRetreatX = body.position.x,
                unityVersion = Application.unityVersion,
                graphicsDevice = SystemInfo.graphicsDeviceName
            };
            File.WriteAllText(reportPath, JsonUtility.ToJson(result, true));
            Debug.Log("SONGGAME_RUNTIME_SMOKE " + JsonUtility.ToJson(result));
            Application.Quit(result.passed ? 0 : 1);
        }
    }
}
