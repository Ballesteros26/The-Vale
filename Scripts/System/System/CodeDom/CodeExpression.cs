using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a code expression. This is a base class for other code expression objects that is never instantiated.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeExpression : CodeObject
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpression" /> class. </summary>
	public CodeExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
