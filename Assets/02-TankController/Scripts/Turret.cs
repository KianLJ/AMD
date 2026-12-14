using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private CameraOrbit mCamera;
    [SerializeField] private Transform mBarrel;

    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, FindTurretRotation(), Time.deltaTime * 2f);
        mBarrel.rotation = Quaternion.Slerp(mBarrel.rotation, FindBarrelRotation(), Time.deltaTime * 5f);
    }

    private Quaternion FindTurretRotation()
    {
        Vector3 turretPlane = transform.up;
        
        Vector3 prjVec = Vector3.ProjectOnPlane(mCamera.CamFwd, turretPlane);
        
        Quaternion lookRotation = Quaternion.LookRotation(prjVec, turretPlane);
        
        return lookRotation;
    }

    private Quaternion FindBarrelRotation()
    {
        Vector3 turretRightPlane = transform.right;
        
        Vector3 barrelPrjVec = Vector3.ProjectOnPlane(mCamera.CamFwd, turretRightPlane);

        float barrelAngle = Vector3.Angle(barrelPrjVec, transform.forward);

        Quaternion targetRot = Quaternion.AngleAxis(barrelAngle, mBarrel.right);
        
        return targetRot;
    }
}
