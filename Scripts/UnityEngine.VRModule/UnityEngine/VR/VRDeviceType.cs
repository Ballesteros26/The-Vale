using System;
using System.ComponentModel;

namespace UnityEngine.VR;

[Obsolete("VRDeviceType is deprecated. Use XRSettings.supportedDevices instead.", true)]
public enum VRDeviceType
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Enum member VRDeviceType.Morpheus has been deprecated. Use VRDeviceType.PlayStationVR instead (UnityUpgradable) -> PlayStationVR", true)]
	Morpheus = -1,
	None = 0,
	Stereo = 1,
	Split = 2,
	Oculus = 3,
	PlayStationVR = 4,
	Unknown = 5
}
