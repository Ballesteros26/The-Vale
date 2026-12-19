using System.Configuration.Internal;
using System.Security.Permissions;
using System.Xml;
using Unity;

namespace System.Configuration;

/// <summary>Wraps the corresponding <see cref="T:System.Xml.XmlDocument" /> type and also carries the necessary information for reporting file-name and line numbers. </summary>
/// <filterpriority>2</filterpriority>
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class ConfigXmlDocument : XmlDocument, IConfigErrorInfo
{
	/// <summary>Gets the configuration file name.</summary>
	/// <returns>The configuration file name.</returns>
	/// <filterpriority>2</filterpriority>
	public string Filename
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the current node line number.</summary>
	/// <returns>The line number for the current node.</returns>
	/// <filterpriority>2</filterpriority>
	public int LineNumber
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Gets the configuration file name.</summary>
	/// <returns>The file name.</returns>
	string IConfigErrorInfo.Filename
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration line number.</summary>
	/// <returns>The line number.</returns>
	int IConfigErrorInfo.LineNumber
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigXmlDocument" /> class. </summary>
	public ConfigXmlDocument()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Loads a single configuration element.</summary>
	/// <param name="filename">The name of the file.</param>
	/// <param name="sourceReader">The source for the reader.</param>
	/// <filterpriority>2</filterpriority>
	public void LoadSingleElement(string filename, XmlTextReader sourceReader)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
