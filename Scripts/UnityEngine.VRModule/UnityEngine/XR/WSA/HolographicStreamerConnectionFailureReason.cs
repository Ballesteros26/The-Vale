using UnityEngine.Bindings;

namespace UnityEngine.XR.WSA;

[NativeHeader("Modules/VR/HoloLens/PerceptionRemoting.h")]
public enum HolographicStreamerConnectionFailureReason
{
	None = 0,
	Unknown = 1,
	Unreachable = 2,
	HandshakeFailed = 3,
	ProtocolVersionMismatch = 4,
	ConnectionLost = 5
}
