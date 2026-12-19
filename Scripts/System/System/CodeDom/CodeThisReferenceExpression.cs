using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a reference to the current local class instance.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeThisReferenceExpression : CodeExpression
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeThisReferenceExpression" /> class. </summary>
	public CodeThisReferenceExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
