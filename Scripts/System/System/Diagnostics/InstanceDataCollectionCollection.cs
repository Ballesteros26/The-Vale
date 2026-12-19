using System.Collections;
using Unity;

namespace System.Diagnostics;

/// <summary>Provides a strongly typed collection of <see cref="T:System.Diagnostics.InstanceDataCollection" /> objects.</summary>
/// <filterpriority>2</filterpriority>
public class InstanceDataCollectionCollection : DictionaryBase
{
	/// <summary>Gets the instance data for the specified counter.</summary>
	/// <returns>An <see cref="T:System.Diagnostics.InstanceDataCollection" /> item, by which the <see cref="T:System.Diagnostics.InstanceDataCollectionCollection" /> object is indexed.</returns>
	/// <param name="counterName">The name of the performance counter. </param>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="counterName" /> parameter is null. </exception>
	/// <filterpriority>2</filterpriority>
	public InstanceDataCollection this[string counterName]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the object and counter registry keys for the objects associated with this instance data collection.</summary>
	/// <returns>An <see cref="T:System.Collections.ICollection" /> that represents a set of object-specific registry keys.</returns>
	/// <filterpriority>2</filterpriority>
	public ICollection Keys
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the instance data values that comprise the collection of instances for the counter.</summary>
	/// <returns>An <see cref="T:System.Collections.ICollection" /> that represents the counter's instances and their associated data values.</returns>
	/// <filterpriority>2</filterpriority>
	public ICollection Values
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.InstanceDataCollectionCollection" /> class.</summary>
	[Obsolete("This constructor has been deprecated.  Please use System.Diagnostics.PerformanceCounterCategory.ReadCategory() to get an instance of this collection instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
	public InstanceDataCollectionCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines whether an instance data collection for the specified counter (identified by one of the indexed <see cref="T:System.Diagnostics.InstanceDataCollection" /> objects) exists in the collection.</summary>
	/// <returns>true if an instance data collection containing the specified counter exists in the collection; otherwise, false.</returns>
	/// <param name="counterName">The name of the performance counter. </param>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="counterName" /> parameter is null. </exception>
	/// <filterpriority>2</filterpriority>
	public bool Contains(string counterName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Copies an array of <see cref="T:System.Diagnostics.InstanceDataCollection" /> instances to the collection, at the specified index.</summary>
	/// <param name="counters">An array of <see cref="T:System.Diagnostics.InstanceDataCollection" /> instances (identified by the counters they contain) to add to the collection. </param>
	/// <param name="index">The location at which to add the new instances. </param>
	/// <filterpriority>2</filterpriority>
	public void CopyTo(InstanceDataCollection[] counters, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
