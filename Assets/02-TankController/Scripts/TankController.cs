using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TankController : MonoBehaviour
{
	private AM_02Tank _mActionMap; //input
	private Rigidbody _mRb;
	
	[SerializeField] private float mTankSpeed;
	private float _mAccel;
	public List<DriveWheel> mDriveWheels;

	private CameraOrbit _mCameraOrbit;
	
	[SerializeField] private Track mRightTrack;
	[SerializeField] private Track mLeftTrack;
	
	
	private void Awake()
	{
		_mActionMap = new AM_02Tank();
		_mRb = GetComponent<Rigidbody>();

		foreach (DriveWheel wheel in GetComponentsInChildren<DriveWheel>())
		{
			mDriveWheels.Add(wheel);
		}

		_mCameraOrbit = FindFirstObjectByType<CameraOrbit>();
	}

	#region ActionMapping
	private void OnEnable()
	{
		_mActionMap.Enable();

		_mActionMap.Default.Accelerate.performed += Handle_AcceleratePerformed;
		_mActionMap.Default.Accelerate.canceled += Handle_AccelerateCanceled;
		_mActionMap.Default.Steer.performed += Handle_SteerPerformed;
		_mActionMap.Default.Steer.canceled += Handle_SteerCanceled;
		_mActionMap.Default.Fire.performed += Handle_FirePerformed;
		_mActionMap.Default.Fire.canceled += Handle_FireCanceled;
		_mActionMap.Default.Aim.performed += Handle_AimPerformed;
		_mActionMap.Default.Zoom.performed += Handle_ZoomPerformed;
	}
	private void OnDisable()
	{
		_mActionMap.Disable();

		_mActionMap.Default.Accelerate.performed -= Handle_AcceleratePerformed;
		_mActionMap.Default.Accelerate.canceled -= Handle_AccelerateCanceled;
		_mActionMap.Default.Steer.performed -= Handle_SteerPerformed;
		_mActionMap.Default.Steer.canceled -= Handle_SteerCanceled;
		_mActionMap.Default.Fire.performed -= Handle_FirePerformed;
		_mActionMap.Default.Fire.canceled -= Handle_FireCanceled;
		_mActionMap.Default.Aim.performed -= Handle_AimPerformed;
		_mActionMap.Default.Zoom.performed -= Handle_ZoomPerformed;
	}
	#endregion

	private void Handle_AcceleratePerformed(InputAction.CallbackContext context)
	{
		_mAccel = context.ReadValue<float>();
	}

	private void Handle_AccelerateCanceled(InputAction.CallbackContext context)
	{
		_mAccel = 0.0f;
	}

	private void Handle_SteerPerformed(InputAction.CallbackContext context)
	{
	}

	private void Handle_SteerCanceled(InputAction.CallbackContext context)
	{
	}

	private void Handle_FirePerformed(InputAction.CallbackContext context)
	{
	}

	private void Handle_FireCanceled(InputAction.CallbackContext context)
	{
	}

	private void Handle_AimPerformed(InputAction.CallbackContext context)
	{
		_mCameraOrbit.OrbitTank(context.ReadValue<Vector2>());
		
	}

	private void Handle_ZoomPerformed(InputAction.CallbackContext context)
	{
	}

	private void FixedUpdate()
	{
		Vector3 tankForward = transform.forward;

		foreach (DriveWheel wheel in mDriveWheels)
		{
			wheel.AddAcceleration(_mRb, tankForward, _mAccel, mTankSpeed);
		}
	}
}