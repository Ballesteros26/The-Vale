using Unity;

namespace System.Configuration;

/// <summary>Provides a method for reading values of a particular type from the configuration.</summary>
/// <filterpriority>2</filterpriority>
public class AppSettingsReader
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.AppSettingsReader" /> class.</summary>
	public AppSettingsReader()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the value for a specified key from the <see cref="P:System.Configuration.ConfigurationSettings.AppSettings" /> property and returns an object of the specified type containing the value from the configuration.</summary>
	/// <returns>The value of the specified key.</returns>
	/// <param name="key">The key for which to get the value.</param>
	/// <param name="type">The type of the object to return.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="key" /> is null.- or -<paramref name="type" /> is null.</exception>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="key" /> does not exist in the &lt;appSettings&gt; configuration section.- or -The value in the &lt;appSettings&gt; configuration section for <paramref name="key" /> is not of type <paramref name="type" />.</exception>
	/// <filterpriority>2</filterpriority>
	public object GetValue(string key, Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
