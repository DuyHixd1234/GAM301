using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Unity.Cinemachine;

namespace StarterAssets
{
    public partial class StarterAssetsDeployMenu : ScriptableObject
    {
        // ------------- CONSTANTS -------------

        public const string MenuRoot = "Tools/Starter Assets";

        private const string ThirdPersonPrefabPath = "/ThirdPersonController/Prefabs/";
        private const string MainCameraPrefabName = "MainCamera";
        private const string PlayerArmaturePrefabName = "PlayerArmature";
        private const string PlayerCapsulePrefabName = "PlayerCapsule";
        private const string CinemachineVirtualCameraName = "PlayerFollowCamera";

        private const string PlayerTag = "Player";
        private const string MainCameraTag = "MainCamera";
        private const string CinemachineTargetTag = "CinemachineTarget";

        private static GameObject _cinemachineVirtualCamera;


        // ----------- PATH RESOLUTION -----------

        private static string StarterAssetsPath => PathToThisFile;

        public static string StarterAssetsInstallPath
        {
            get
            {
                string path = PathToThisFile;
                int idx = path.LastIndexOf("StarterAssets", StringComparison.Ordinal);
                if (idx <= 0)
                    return path;
                return path.Substring(0, idx);
            }
        }

        private static string PathToThisFile
        {
            get
            {
                var dummy = CreateInstance<StarterAssetsDeployMenu>();
                string path = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(dummy));
                DestroyImmediate(dummy);

                const string suffix = "/Editor/StarterAssetsDeployMenu.cs";
                int idx = path.LastIndexOf(suffix, StringComparison.Ordinal);

                if (idx < 0)
                {
                    Debug.LogWarning($"StarterAssets: unexpected path '{path}'");
                    return path;
                }

                return path.Substring(0, idx);
            }
        }


        // -------------------------------------------------------------
        // 📦 REINSTALL PACKAGES
        // -------------------------------------------------------------
        [MenuItem(MenuRoot + "/Reinstall Dependencies", false)]
        static void ResetPackageChecker()
        {
            ScriptingDefineUtils.RemoveScriptingDefine(PackageChecker.PackageCheckerScriptingDefine);
        }


#if STARTER_ASSETS_PACKAGES_CHECKED

        // -------------------------------------------------------------
        // 🎮 RESET ARMATURE
        // -------------------------------------------------------------
        [MenuItem(MenuRoot + "/Reset Third Person Controller Armature", false)]
        static void ResetThirdPersonControllerArmature()
        {
            ThirdPersonController[] controllers =
                UnityEngine.Object.FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);

            ThirdPersonController player = controllers
                .FirstOrDefault(c => c.GetComponent<Animator>() && c.CompareTag(PlayerTag));

            GameObject playerGO;

            if (player == null)
            {
                playerGO = HandleInstantiatingPrefab(
                    StarterAssetsPath + ThirdPersonPrefabPath,
                    PlayerArmaturePrefabName
                );
            }
            else
            {
                playerGO = player.gameObject;
            }

            CheckCameras(ThirdPersonPrefabPath, playerGO.transform);
        }



        // -------------------------------------------------------------
        // 🧱 RESET CAPSULE
        // -------------------------------------------------------------
        [MenuItem(MenuRoot + "/Reset Third Person Controller Capsule", false)]
        static void ResetThirdPersonControllerCapsule()
        {
            ThirdPersonController[] controllers =
                UnityEngine.Object.FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);

            ThirdPersonController player = controllers
                .FirstOrDefault(c => !c.GetComponent<Animator>() && c.CompareTag(PlayerTag));

            GameObject playerGO;

            if (player == null)
            {
                playerGO = HandleInstantiatingPrefab(
                    StarterAssetsPath + ThirdPersonPrefabPath,
                    PlayerCapsulePrefabName
                );
            }
            else
            {
                playerGO = player.gameObject;
            }

            CheckCameras(ThirdPersonPrefabPath, playerGO.transform);
        }



        // -------------------------------------------------------------
        // 🎥 CHECK CAMERAS
        // -------------------------------------------------------------
        private static void CheckCameras(string prefabPath, Transform targetParent)
        {
            CheckMainCamera(prefabPath);

            GameObject vcam = GameObject.Find(CinemachineVirtualCameraName);

            if (!vcam)
            {
                vcam = HandleInstantiatingPrefab(
                    StarterAssetsPath + prefabPath,
                    CinemachineVirtualCameraName
                );
            }

            _cinemachineVirtualCamera = vcam;

            GameObject[] targets = GameObject.FindGameObjectsWithTag(CinemachineTargetTag);
            GameObject target = targets.FirstOrDefault(t => t.transform.IsChildOf(targetParent));

            if (target == null)
            {
                target = new GameObject("PlayerCameraRoot");
                target.transform.SetParent(targetParent);
                target.transform.localPosition = new Vector3(0f, 1.375f, 0f);
                target.tag = CinemachineTargetTag;
                Undo.RegisterCreatedObjectUndo(target, "Create CM Target");
            }

            CheckVirtualCameraFollowReference(target, _cinemachineVirtualCamera);
        }



        // -------------------------------------------------------------
        // 📸 MAIN CAMERA
        // -------------------------------------------------------------
        private static void CheckMainCamera(string prefabPath)
        {
            GameObject[] mainCameras = GameObject.FindGameObjectsWithTag(MainCameraTag);

            if (mainCameras.Length == 0)
            {
                HandleInstantiatingPrefab(
                    StarterAssetsPath + prefabPath,
                    MainCameraPrefabName
                );
                return;
            }

            if (!mainCameras[0].TryGetComponent(out CinemachineBrain _))
                mainCameras[0].AddComponent<CinemachineBrain>();
        }



        // -------------------------------------------------------------
        // 🎯 SET FOLLOW TARGET
        // -------------------------------------------------------------
        private static void CheckVirtualCameraFollowReference(GameObject target,
            GameObject vcamGO)
        {
            if (vcamGO == null)
            {
                Debug.LogError("StarterAssets: vCam null");
                return;
            }

            var cam = vcamGO.GetComponent<CinemachineCamera>();
            if (cam == null)
            {
                Debug.LogError("StarterAssets: missing CinemachineCamera component");
                return;
            }

            var so = new SerializedObject(cam);
            var prop = so.FindProperty("m_Follow");
            prop.objectReferenceValue = target.transform;
            so.ApplyModifiedProperties();
        }



        // -------------------------------------------------------------
        // 🧩 INSTANTIATE PREFAB (SAFE)
        // -------------------------------------------------------------
        private static GameObject HandleInstantiatingPrefab(string path, string prefabName)
        {
            string assetPath = $"{path}{prefabName}.prefab";

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (!prefab)
            {
                Debug.LogError($"StarterAssets: prefab missing at: {assetPath}");
                return null;
            }

            var instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (!instance)
            {
                Debug.LogError("StarterAssets: instantiate failed");
                return null;
            }

            Undo.RegisterCreatedObjectUndo(instance, "Instantiate Starter Asset Prefab");

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localEulerAngles = Vector3.zero;
            instance.transform.localScale = Vector3.one;

            return instance;
        }

#endif
    }
}
