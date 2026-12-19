using System.Security.Permissions;
using Unity;

namespace System.Media;

/// <summary>Represents a system sound type.</summary>
/// <filterpriority>2</filterpriority>
/// <completionlist cref="T:System.Media.SystemSounds" />
[HostProtection(SecurityAction.LinkDemand, UI = true)]
public class SystemSound
{
	internal SystemSound()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Plays the system sound type.</summary>
	public void Play()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
