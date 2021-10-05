using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

namespace RPG2D
{
    public class CameraFollowTarget : MonoBehaviour
    {
        private CinemachineVirtualCamera virtualCamera;

        private void Awake()
        {
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
        }

        private void Start()
        {
            virtualCamera.Follow = FindObjectOfType<PlayerPersistence>().transform;
        }
    }
}