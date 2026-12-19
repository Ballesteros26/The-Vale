using Unity;

namespace System.EnterpriseServices;

public sealed class SecurityIdentity
{
	public string AccountName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	public AuthenticationOption AuthenticationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public int AuthenticationService
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	public ImpersonationLevelOption ImpersonationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	internal SecurityIdentity()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
