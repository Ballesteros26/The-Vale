using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.U2D;

[StaticAccessor("GetSpriteAtlasManager()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlasManager.h")]
public class SpriteAtlasManager
{
	public static event Action<string, Action<SpriteAtlas>> atlasRequested = null;

	public static event Action<SpriteAtlas> atlasRegistered = null;

	[RequiredByNativeCode]
	private static bool RequestAtlas(string tag)
	{
		if (atlasRequested != null)
		{
			atlasRequested(tag, Register);
			return true;
		}
		return false;
	}

	[RequiredByNativeCode]
	private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas)
	{
		atlasRegistered?.Invoke(spriteAtlas);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void Register(SpriteAtlas spriteAtlas);
}
