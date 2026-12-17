using System;
using PlasticPipe.PlasticProtocol.Messages.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

public class CameraOrbit : MonoBehaviour
{
    private Vector3 _mCamAngles;
    
    [SerializeField] private float mMinXAngleDeg = 10;
    [SerializeField] private float mMaxXAngleDeg = 60;
    [SerializeField] private float mSensitivity = 1f;
    [SerializeField] private Transform mSpringArm;
    [SerializeField] private Transform mCamera;
    
    public Vector3 CamFwd { get => mCamera.forward; private set => mCamera.forward = value; }

    private void Awake()
    {
        LockCursor();
    }

    public void OrbitTank(Vector2 context)
    {
        Vector2 deltaPos = new Vector2(context.x * mSensitivity, context.y * mSensitivity);
		
        //Flip Y Delta
        deltaPos.y *= -1;
		
        _mCamAngles.x = Mathf.Clamp(_mCamAngles.x + deltaPos.y, mMinXAngleDeg, mMaxXAngleDeg);
        _mCamAngles.y = Mathf.Repeat(_mCamAngles.y + deltaPos.x, 360f);
		
        mSpringArm.rotation = Quaternion.Euler(_mCamAngles);
        CamFwd = mCamera.forward;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(mCamera.position, CamFwd * 100f);
    }
        
}
