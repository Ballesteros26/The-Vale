using UnityEngine.Bindings;

namespace UnityEngine.XR.WSA;

[NativeHeader("Modules/VR/HoloLens/HolographicEmulation/HolographicEmulationManager.h")]
internal enum PlaymodeInputType
{
	LeftHand = 0,
	RightHand = 1,
	LeftController = 2,
	RightController = 3
}
