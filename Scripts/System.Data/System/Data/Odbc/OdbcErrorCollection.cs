using System.Collections;
using Unity;

namespace System.Data.Odbc;

[Serializable]
public sealed class OdbcErrorCollection : ICollection, IEnumerable
{
	public int Count
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public OdbcError this[int i]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal OdbcErrorCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	public void CopyTo(Array array, int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	public void CopyTo(OdbcError[] array, int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	public IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
