using UnityEngine.Bindings;

namespace UnityEngine.XR.WSA;

[NativeHeader("Modules/VR/HoloLens/HolographicEmulation/HolographicEmulationManager.h")]
internal enum SimulatedControllerPress
{
	PressButton = 0,
	ReleaseButton = 1,
	Grip = 2,
	TouchPadPress = 3,
	Select = 4,
	TouchPadTouch = 5,
	ThumbStick = 6
}
