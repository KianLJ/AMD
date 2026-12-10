using System;
using PlasticPipe.PlasticProtocol.Messages.Serialization;
using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    private TankController _followTarget;
    
    private Vector3 _mCamAngles;
    
    
    [SerializeField] private float mMinXAngleDeg = 10;
    [SerializeField] private float mMaxXAngleDeg = 60;
    [SerializeField] private Transform mSpringArm;
    [SerializeField] private Transform mCamera;

    private void Awake()
    {
        LockCursor();
        _followTarget = FindFirstObjectByType<TankController>();
    }

    public void OrbitTank(Vector2 context)
    {
        Vector2 deltaPos = context;
		
        //Flip Y Delta
        deltaPos.y *= -1;
		
        _mCamAngles.x = Mathf.Clamp(_mCamAngles.x + deltaPos.y, mMinXAngleDeg, mMaxXAngleDeg);
        _mCamAngles.y = Mathf.Repeat(_mCamAngles.y + deltaPos.x, 360f);
		
        mSpringArm.rotation = Quaternion.Euler(_mCamAngles);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
