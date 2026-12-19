using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Represents the Token returned by the metadata to represent a type.</summary>
[Serializable]
[ComVisible(true)]
public struct TypeToken
{
	/// <summary>The default TypeToken with <see cref="P:System.Reflection.Emit.TypeToken.Token" /> value 0.</summary>
	public static readonly TypeToken Empty;

	/// <summary>Retrieves the metadata token for this class.</summary>
	/// <returns>Read-only. Retrieves the metadata token of this type.</returns>
	public int Token
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.TypeToken" />.</summary>
	/// <returns>true if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, false.</returns>
	/// <param name="obj">The <see cref="T:System.Reflection.Emit.TypeToken" /> to compare to the current instance.</param>
	public bool Equals(TypeToken obj)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.TypeToken" /> structures are equal.</summary>
	/// <returns>true if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, false.</returns>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.TypeToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.TypeToken" /> to compare to <paramref name="a" />.</param>
	public static bool operator ==(TypeToken a, TypeToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.TypeToken" /> structures are not equal.</summary>
	/// <returns>true if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, false.</returns>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.TypeToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.TypeToken" /> to compare to <paramref name="a" />.</param>
	public static bool operator !=(TypeToken a, TypeToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}
}
