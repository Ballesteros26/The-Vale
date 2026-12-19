using System.Runtime.InteropServices;

namespace System.CodeDom;

/// <summary>Specifies how the code type reference is to be resolved.</summary>
[Serializable]
[Flags]
[ComVisible(true)]
public enum CodeTypeReferenceOptions
{
	/// <summary>Resolve the type from the type parameter.</summary>
	GenericTypeParameter = 2,
	/// <summary>Resolve the type from the root namespace.</summary>
	GlobalReference = 1
}
