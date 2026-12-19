using UnityEngine.Scripting;

namespace UnityEngine.InputSystem.Processors;

[Preserve]
public class NormalizeVector3Processor : InputProcessor<Vector3>
{
	public override Vector3 Process(Vector3 value, InputControl control)
	{
		return value.normalized;
	}

	public override string ToString()
	{
		return "NormalizeVector3()";
	}
}
