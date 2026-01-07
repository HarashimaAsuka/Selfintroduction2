using UnityEngine;
using System.Collections;
using System.Diagnostics;
using System.IO;

public class GameLauncher : MonoBehaviour
{
    public void LaunchGameByBounce(string gameID)
    {
        StartCoroutine(LaunchGame(gameID));
    }

    IEnumerator LaunchGame(string gameID)
    {
        string exePath = "";

#if UNITY_EDITOR
        if (gameID == "ActionGame")
        {
            exePath = @"C:\大学課題\2年\前期\プログラミング入門\ActionGame\ActionGameExe\ActionGameProject.exe";
        }
        else if (gameID == "PickUpPresent")
        {
            exePath = @"C:\Github\pickuppresent\exe_resize\PickUpPresent.exe";
        }
#else
        if (gameID == "ActionGame")
        {
            exePath = Path.Combine(Application.dataPath, "../ActionGame/ActionGameProject.exe");
        }
        else if (gameID == "PickUpPresent")
        {
            exePath = Path.Combine(Application.dataPath, "../PickUpPresent/PickUpPresent.exe");
        }
#endif

        if (File.Exists(exePath))
        {
            Process process = new Process();
            process.StartInfo.FileName = exePath;
            process.Start();

            while (!process.HasExited)
            {
                yield return null;
            }

            UnityEngine.Debug.Log("外部ゲーム終了");
        }
        else
        {
            UnityEngine.Debug.LogError("exeが見つかりません: " + exePath);
        }
    }
}




// using UnityEngine;
// using UnityEngine.UI;
// using System.Diagnostics;
// using System.IO;
// using System.Collections;

// public class GameLauncher : MonoBehaviour
// {
//     public Button game1Button;
//     public Button game2Button;

//     void Start()
//     {
//         // ボタンからの起動（今まで通り）
//         if (game1Button != null)
//         {
//             game1Button.onClick.AddListener(() =>
//                 StartCoroutine(LaunchGame("ActionGame")));
//         }

//         if (game2Button != null)
//         {
//             game2Button.onClick.AddListener(() =>
//                 StartCoroutine(LaunchGame("PickUpPresent")));
//         }
//     }

//     // ★ 追加：他スクリプトから呼ぶ用
//     public void LaunchGameByBounce()
//     {
//         StartCoroutine(LaunchGame("ActionGame"));
//         // ↑ 起動したいゲームをここで指定
//     }

//     IEnumerator LaunchGame(string relativePath)
//     {
//         string exePath = "";

// #if UNITY_EDITOR
//         if (relativePath.Contains("ActionGame"))
//         {
//             exePath = @"C:\大学課題\2年\前期\プログラミング入門\ActionGame\ActionGameExe\ActionGameProject.exe";
//         }
//         else if (relativePath.Contains("PickUpPresent"))
//         {
//             exePath = @"C:\Github\pickuppresent\exe_resize\PickUpPresent.exe";
//         }
// #else
//         if (relativePath == "ActionGame")
//         {
//             exePath = Path.Combine(Application.dataPath, "../ActionGame/ActionGameProject.exe");
//         }
//         else if (relativePath == "PickUpPresent")
//         {
//             exePath = Path.Combine(Application.dataPath, "../PickUpPresent/PickUpPresent.exe");
//         }
// #endif

//         if (File.Exists(exePath))
//         {
//             Process process = new Process();
//             process.StartInfo.FileName = exePath;
//             process.Start();

//             while (!process.HasExited)
//             {
//                 yield return null;
//             }

//             UnityEngine.Debug.Log("外部ゲームが終了。自己紹介アプリに戻りました！");
//         }
//         else
//         {
//             UnityEngine.Debug.LogError("ゲームが見つかりません: " + exePath);
//         }
//     }
// }


// // using UnityEngine;
// // using UnityEngine.UI;
// // using System.Diagnostics; // Process用
// // using System.IO;
// // using System.Collections;

// // public class GameLauncher : MonoBehaviour
// // {
// //     public Button game1Button;
// //     public Button game2Button;

// //     void Start()
// //     {
// //         // ボタンを押すとLaunchGameにパスを渡す
// //         game1Button.onClick.AddListener(() => StartCoroutine(LaunchGame("ActionGame")));
// //         game2Button.onClick.AddListener(() => StartCoroutine(LaunchGame("PickUpPresent")));
// //     }

// //     IEnumerator LaunchGame(string relativePath)
// //     {
// //         string exePath = "";

// // #if UNITY_EDITOR
// //         // エディタ用の絶対パス
// //         if(relativePath.Contains("ActionGame")){
// //             exePath = @"C:\大学課題\2年\前期\プログラミング入門\ActionGame\ActionGameExe\ActionGameProject.exe";
// //         }
// //         else if(relativePath.Contains("PickUpPresent")){
// //             exePath = exePath = @"C:\Github\pickuppresent\exe_resize\PickUpPresent.exe";
// //         }
// // #else
// //         // ビルド後は相対パス
// //         if(relativePath == "ActionGame"){
// //             exePath = Path.Combine(Application.dataPath, "../ActionGame/ActionGameProject.exe");
// //         }
// //         else if(relativePath == "PickUpPresent"){
// //             exePath = Path.Combine(Application.dataPath, "../PickUpPresent/PickUpPresent.exe");
// //         }
// // #endif

// //         if (File.Exists(exePath))
// //         {
// //             Process process = new Process();
// //             process.StartInfo.FileName = exePath;
// //             process.Start();

// //             // exeが閉じられるまでUnityは待機
// //             while (!process.HasExited)
// //             {
// //                 yield return null;
// //             }

// //             UnityEngine.Debug.Log("外部ゲームが終了。自己紹介アプリに戻りました！");
// //         }
// //         else
// //         {
// //             UnityEngine.Debug.LogError("ゲームが見つかりません: " + exePath);
// //         }
// //     }
// // }
