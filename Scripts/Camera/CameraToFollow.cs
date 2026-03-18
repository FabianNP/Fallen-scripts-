//using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraToFollow : MonoBehaviour
{
    private Transform objectToFollow;
    private CinemachineStateDrivenCamera virtualCamera;
    private CinemachineCamera vcamA;

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineStateDrivenCamera>();
        if (virtualCamera != null)
        {
            Debug.Log(virtualCamera.ChildCameras[0]);
            vcamA = virtualCamera.ChildCameras[0].GetComponent<CinemachineCamera>();
            //Debug.Log(vcamA.Target.TrackingTarget );
        }
        else
        {
            Debug.LogError("No se encontr� el componente CinemachineStateDrivenCamera en este objeto.");
        }

    }

    void Start()
    {

       

    }

    public void SetObjectTransform(Transform transform)
    {
        objectToFollow = transform;
        Debug.Log(vcamA);

        if (vcamA != null)
        {
            vcamA.Target.TrackingTarget = objectToFollow.transform;
        }
        else
        {
            Debug.LogError("No se encontr� el componente CinemachineVirtualCamera en el primer ChildCameras de la State-Driven Camera.");
        }

    }
}
