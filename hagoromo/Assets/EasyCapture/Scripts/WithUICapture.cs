using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

namespace EasyCapture
{
    public class WithUICapture : MonoBehaviour
    {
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
            int width = Screen.width;
            int height = Screen.height;

            StartCoroutine(CaptureScreenshotCoroutine(width, height));
        }

        private System.Collections.IEnumerator CaptureScreenshotCoroutine(int width, int height)
        {
            yield return new WaitForEndOfFrame();

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string screenshotFileName = $"Screenshot_{timestamp}.png";
            string filePath = Path.Combine(folderPath, screenshotFileName);

            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);

            screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            screenshot.Apply();

            File.WriteAllBytes(filePath, screenshot.EncodeToPNG());

            Debug.Log($"Saved screenshots complete: {filePath}");
        }
    }
}
