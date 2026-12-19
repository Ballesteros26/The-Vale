using UnityEngine.Bindings;

namespace UnityEngine.XR.WSA;

[NativeHeader("Modules/VR/HoloLens/PerceptionRemoting.h")]
internal enum EmulationMode
{
	None = 0,
	RemoteDevice = 1,
	Simulated = 2
}
