using System.Runtime.InteropServices;
using Unity;

namespace System.Drawing.Imaging;

[StructLayout(LayoutKind.Sequential)]
public sealed class MetafileHeader
{
	public Rectangle Bounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public float DpiX
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public float DpiY
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int EmfPlusHeaderSize
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int LogicalDpiX
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int LogicalDpiY
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int MetafileSize
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public MetafileType Type
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int Version
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public MetaHeader WmfHeader
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal MetafileHeader()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	public bool IsDisplay()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsEmf()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsEmfOrEmfPlus()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsEmfPlus()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsEmfPlusDual()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsEmfPlusOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsWmf()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	public bool IsWmfPlaceable()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}
}
