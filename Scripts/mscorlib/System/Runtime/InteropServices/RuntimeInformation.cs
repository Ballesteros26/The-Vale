using System.IO;
using Mono;

namespace System.Runtime.InteropServices;

public static class RuntimeInformation
{
	public static string FrameworkDescription => "Mono " + Mono.Runtime.GetDisplayName();

	public static string OSDescription => Environment.OSVersion.VersionString;

	public static Architecture OSArchitecture
	{
		get
		{
			if (!Environment.Is64BitOperatingSystem)
			{
				return Architecture.X86;
			}
			return Architecture.X64;
		}
	}

	public static Architecture ProcessArchitecture
	{
		get
		{
			if (!Environment.Is64BitProcess)
			{
				return Architecture.X86;
			}
			return Architecture.X64;
		}
	}

	public static bool IsOSPlatform(OSPlatform osPlatform)
	{
		switch (Environment.OSVersion.Platform)
		{
		case PlatformID.Win32NT:
			return osPlatform == OSPlatform.Windows;
		case PlatformID.Unix:
			if (File.Exists("/usr/lib/libc.dylib"))
			{
				return osPlatform == OSPlatform.OSX;
			}
			return osPlatform == OSPlatform.Linux;
		default:
			return false;
		}
	}
}
