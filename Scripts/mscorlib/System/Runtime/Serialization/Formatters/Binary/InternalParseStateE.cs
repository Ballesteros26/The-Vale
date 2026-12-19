namespace System.Runtime.Serialization.Formatters.Binary;

[Serializable]
internal enum InternalParseStateE
{
	Initial = 0,
	Object = 1,
	Member = 2,
	MemberChild = 3
}
