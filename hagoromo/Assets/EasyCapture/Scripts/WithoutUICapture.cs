using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

namespace EasyCapture
{
    public class WithoutUICapture : MonoBehaviour
    {
        [SerializeField]
        private Camera mainCamera;
        private string folderPath;
        void Start()
        {
            folderPath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures), "EasyCapture");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R)) CaptureScreen();
        }

        public void CaptureScreen()
        {
            RenderTexture renderTexture = new RenderTexture(Screen.width, Screen.height, 24);
            mainCamera.targetTexture = renderTexture;

            Texture2D screenShot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            mainCamera.Render();
            RenderTexture.active = renderTexture;

            screenShot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            screenShot.Apply();

            mainCamera.targetTexture = null;
            RenderTexture.active = null;
            Destroy(renderTexture);

            byte[] bytes = screenShot.EncodeToPNG();
            string filePath = Path.Combine(folderPath, $"Screenshot_{System.DateTime.Now:yyyy-mm-dd_HH-mm-ss}.png");
            File.WriteAllBytes(filePath, bytes);

            Debug.Log($"Saved screenshots complete: {filePath}");
        }
    }
}