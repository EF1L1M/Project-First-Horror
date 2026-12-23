#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using HorrorFramework.Core;

namespace HorrorFramework.EditorTools
{
    public static class StoreMediaCaptureTool
    {
        [MenuItem("Tools/Horror Game/Store Media: Capture High-Res Screenshot (Game View)", priority = 28)]
        public static void CaptureStoreScreenshot()
        {
            string saved = ScreenshotCaptureHotkey.CaptureNow(superSize: 1);
            if (!string.IsNullOrEmpty(saved))
            {
                EditorUtility.DisplayDialog(
                    "Store Media Screenshot Queued",
                    $"Screenshot resolusi penuh akan disimpan ke:\n{saved}\n\n" +
                    "Tips: Jalankan Play Mode dan tekan [F12] di momen terbaik tiap Jilid untuk menangkap gambar gameplay nyata.",
                    "OK");
            }
        }
    }
}
#endif
