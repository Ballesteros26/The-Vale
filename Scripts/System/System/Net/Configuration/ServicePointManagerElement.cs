using System.Configuration;
using System.Net.Security;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents the default settings used to create connections to a remote computer. This class cannot be inherited.</summary>
public sealed class ServicePointManagerElement : ConfigurationElement
{
	/// <summary>Gets or sets a Boolean value that controls checking host name information in an X509 certificate.</summary>
	/// <returns>true to specify host name checking; otherwise, false. </returns>
	public bool CheckCertificateName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a Boolean value that indicates whether the certificate is checked against the certificate authority revocation list.</summary>
	/// <returns>true if the certificate revocation list is checked; otherwise, false.The default value is false.</returns>
	public bool CheckCertificateRevocationList
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the amount of time after which address information is refreshed.</summary>
	/// <returns>A <see cref="T:System.TimeSpan" /> that specifies when addresses are resolved using DNS.</returns>
	public int DnsRefreshTimeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a Boolean value that controls using different IP addresses on connections to the same server.</summary>
	/// <returns>true to enable DNS round-robin behavior; otherwise, false.</returns>
	public bool EnableDnsRoundRobin
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the <see cref="T:System.Net.Security.EncryptionPolicy" /> to use.</summary>
	/// <returns>The encryption policy to use for a <see cref="T:System.Net.ServicePointManager" /> instance.</returns>
	public EncryptionPolicy EncryptionPolicy
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a Boolean value that determines whether 100-Continue behavior is used.</summary>
	/// <returns>true to expect 100-Continue responses for POST requests; otherwise, false. The default value is true.</returns>
	public bool Expect100Continue
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a Boolean value that determines whether the Nagle algorithm is used.</summary>
	/// <returns>true to use the Nagle algorithm; otherwise, false. The default value is true.</returns>
	public bool UseNagleAlgorithm
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ServicePointManagerElement" /> class. </summary>
	public ServicePointManagerElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void PostDeserialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
