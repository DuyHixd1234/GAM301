using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using UnityEngine.EventSystems;
using Unity.AI;

public class MobilePerformanceSettings : MonoBehaviour
{
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}