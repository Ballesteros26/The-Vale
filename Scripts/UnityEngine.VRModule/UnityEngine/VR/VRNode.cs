using System;

namespace UnityEngine.VR;

[Obsolete("VRNode has been moved and renamed.  Use UnityEngine.XR.XRNode instead (UnityUpgradable) -> UnityEngine.XR.XRNode", true)]
public enum VRNode
{
	LeftEye = 0,
	RightEye = 1,
	CenterEye = 2,
	Head = 3,
	LeftHand = 4,
	RightHand = 5,
	GameController = 6,
	TrackingReference = 7,
	HardwareTracker = 8
}
