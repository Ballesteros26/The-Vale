using System.Collections;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Data.Odbc;

public sealed class OdbcDataReader : DbDataReader
{
	public override int Depth
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public override int FieldCount
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public override bool HasRows
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public override bool IsClosed
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public override object this[string value]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	public override int RecordsAffected
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	internal OdbcDataReader()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public object get_Item(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public override bool GetBoolean(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override byte GetByte(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override char GetChar(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override string GetDataTypeName(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public DateTime GetDate(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override DateTime GetDateTime(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override decimal GetDecimal(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return 0m;
	}

	public override double GetDouble(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public override Type GetFieldType(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public override float GetFloat(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override Guid GetGuid(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override short GetInt16(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override int GetInt32(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override long GetInt64(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override string GetName(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public override int GetOrdinal(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override string GetString(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public TimeSpan GetTime(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override object GetValue(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	public override int GetValues(object[] values)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override bool IsDBNull(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override bool NextResult()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public override bool Read()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}
}
