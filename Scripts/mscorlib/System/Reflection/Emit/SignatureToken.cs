using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Represents the Token returned by the metadata to represent a signature.</summary>
[ComVisible(true)]
public struct SignatureToken
{
	/// <summary>The default SignatureToken with <see cref="P:System.Reflection.Emit.SignatureToken.Token" /> value 0.</summary>
	public static readonly SignatureToken Empty;

	/// <summary>Retrieves the metadata token for the local variable signature for this method.</summary>
	/// <returns>Read-only. Retrieves the metadata token of this signature.</returns>
	public int Token
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.SignatureToken" />.</summary>
	/// <returns>true if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, false.</returns>
	/// <param name="obj">The <see cref="T:System.Reflection.Emit.SignatureToken" /> to compare to the current instance.</param>
	public bool Equals(SignatureToken obj)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.SignatureToken" /> structures are equal.</summary>
	/// <returns>true if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, false.</returns>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.SignatureToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.SignatureToken" /> to compare to <paramref name="a" />.</param>
	public static bool operator ==(SignatureToken a, SignatureToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.SignatureToken" /> structures are not equal.</summary>
	/// <returns>true if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, false.</returns>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.SignatureToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.SignatureToken" /> to compare to <paramref name="a" />.</param>
	public static bool operator !=(SignatureToken a, SignatureToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default;
	}
}
