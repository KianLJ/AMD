using UnityEngine;

public class SuspensionArm : MonoBehaviour
{
    [SerializeField] private float mSuspensionArmLength = 0.5f;
    [SerializeField] private LayerMask mSuspensionLayerMask;

    public bool IsGrounded { get; private set; }

    private float _mRaycastHitDist;

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;
        
        Gizmos.color = IsGrounded ? Color.green : Color.red;

        var endPoint = transform.position + -transform.up * _mRaycastHitDist;
        Gizmos.DrawLine(transform.position, endPoint);

        Gizmos.color = Color.black;
        Gizmos.DrawLine(endPoint, endPoint + -transform.up * (mSuspensionArmLength - _mRaycastHitDist));
    }

    private void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, mSuspensionArmLength,
                mSuspensionLayerMask))
        {
            _mRaycastHitDist = hit.distance;
            IsGrounded = true;
        }
        else
        {
            _mRaycastHitDist = 0;
            IsGrounded = false;
        }
    }
}
