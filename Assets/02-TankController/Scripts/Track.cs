using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Track : MonoBehaviour
{
    [SerializeField] private List<SuspensionArm> mSuspensionArms;

    public float TractionPercent { get; private set; }

    private void Awake()
    {
        mSuspensionArms = GetComponentsInChildren<SuspensionArm>().ToList();
    }

    private void Update()
    {
        var tractionCounter = mSuspensionArms.Sum(arm => arm.IsGrounded ? 1 : 0);

        TractionPercent = tractionCounter <= 0 ? 0.0f : Mathf.Clamp01(tractionCounter / (float)mSuspensionArms.Count);
    }
}
