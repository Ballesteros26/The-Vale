namespace Unity.Profiling.LowLevel;

internal enum MarkerEventDataType : byte
{
	None = 0,
	InstanceId = 1,
	Int32 = 2,
	UInt32 = 3,
	Int64 = 4,
	UInt64 = 5,
	Float = 6,
	Double = 7,
	String = 8,
	String16 = 9,
	Vec3 = 10,
	Blob8 = 11
}
