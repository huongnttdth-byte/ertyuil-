using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace VelocityRush.Editor {
    public static class VelocityCIBuild {
        public static void Android() {
            try {
                VelocitySetup.BuildAndroid();
                var apk = "build/Android/VelocityRush-mobile-alpha.apk";
                if (!File.Exists(apk) || new FileInfo(apk).Length == 0)
                    throw new InvalidOperationException("APK missing after build: " + apk);
                Debug.Log("CI APK: " + Path.GetFullPath(apk));
            } catch (Exception error) {
                Debug.LogException(error);
                EditorApplication.Exit(1);
                throw;
            }
        }
    }
}
