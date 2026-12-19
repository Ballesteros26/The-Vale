using System.Security.Permissions;
using Unity;

namespace System.Media;

/// <summary>Retrieves sounds associated with a set of Windows operating system sound-event types. This class cannot be inherited.</summary>
/// <filterpriority>2</filterpriority>
[HostProtection(SecurityAction.LinkDemand, UI = true)]
public sealed class SystemSounds
{
	/// <summary>Gets the sound associated with the Asterisk program event in the current Windows sound scheme.</summary>
	/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the Asterisk program event in the current Windows sound scheme.</returns>
	public static SystemSound Asterisk
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the sound associated with the Beep program event in the current Windows sound scheme.</summary>
	/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the Beep program event in the current Windows sound scheme.</returns>
	public static SystemSound Beep
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the sound associated with the Exclamation program event in the current Windows sound scheme.</summary>
	/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the Exclamation program event in the current Windows sound scheme.</returns>
	public static SystemSound Exclamation
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the sound associated with the Hand program event in the current Windows sound scheme.</summary>
	/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the Hand program event in the current Windows sound scheme.</returns>
	public static SystemSound Hand
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the sound associated with the Question program event in the current Windows sound scheme.</summary>
	/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the Question program event in the current Windows sound scheme.</returns>
	public static SystemSound Question
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal SystemSounds()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
