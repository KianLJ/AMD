using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

public class RaycastSuspensionTest : MonoBehaviour
{
    [SerializeField] private float mSpringLength = 1f;
    [SerializeField] private float mWheelRadius = .3f;
    [SerializeField] private float compressPercent;
    [SerializeField] private Rigidbody mRigidbody;
    
    [SerializeField] private float mSuspensionDamping;
    [SerializeField] private float mSuspensionStiffness;
    
    private Transform _mWheel;

    private void Awake()
    {
        _mWheel = transform.GetChild(0);
        mRigidbody = transform.parent.parent.GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        var pos = transform.position;
        var dir = -transform.up;

        var hasHit = Physics.Raycast(pos, dir, out var hitInfo, mSpringLength);
        
        var dist = (!hasHit) ? mSpringLength : hitInfo.distance;

        _mWheel.position = pos + dir * (dist - mWheelRadius);

        var percentOfSpringLen = Mathf.Clamp01(dist / mSpringLength);

        compressPercent = 1 - percentOfSpringLen;

        float displacementInUnits = compressPercent * mSpringLength;
        
        Vector3 vel = mRigidbody.GetPointVelocity(_mWheel.transform.position);

        float suspensionVel = Vector3.Dot(-_mWheel.transform.up, vel);

        float x = displacementInUnits;

        float k = mSuspensionStiffness;
        float dampingForce = mSuspensionDamping * suspensionVel;

        float force = (-k * x) - dampingForce;
        
        Vector3 suspensionForce = -_mWheel.transform.up * force;
        
        mRigidbody.AddForceAtPosition(suspensionForce, _mWheel.transform.position, ForceMode.Acceleration);
    }
    
    private void OnDrawGizmos()
    {
        //Specifically for our silly big & small cube spring example
        Vector3 start = transform.position;
        Vector3 end = transform.GetChild(0).position;
        
        if (compressPercent > 0)
        {
            Debug.DrawLine(start, end, Color.red);
            Debug.DrawLine(end, start + -transform.up * mSpringLength, Color.gray);
            
            Handles.Label(end, $"Compression %: {Mathf.Round(compressPercent * 100)}");
        }
        else
        {
            Debug.DrawLine(start, end, Color.gray);
        }
    }
}
