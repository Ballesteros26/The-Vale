using System.Collections;
using Unity;

namespace System.Diagnostics;

/// <summary>Contains a strongly typed collection of <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> objects.</summary>
/// <filterpriority>2</filterpriority>
[Serializable]
public class PerformanceCounterPermissionEntryCollection : CollectionBase
{
	/// <summary>Gets or sets the object at a specified index.</summary>
	/// <returns>The <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object that exists at the specified index.</returns>
	/// <param name="index">The zero-based index into the collection. </param>
	/// <filterpriority>2</filterpriority>
	public PerformanceCounterPermissionEntry this[int index]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	internal PerformanceCounterPermissionEntryCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a specified <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> to this collection.</summary>
	/// <returns>The zero-based index of the added <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object.</returns>
	/// <param name="value">The <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object to add. </param>
	/// <filterpriority>2</filterpriority>
	public int Add(PerformanceCounterPermissionEntry value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Appends a set of specified permission entries to this collection.</summary>
	/// <param name="value">A <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntryCollection" /> that contains the permission entries to add. </param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is null.</exception>
	/// <filterpriority>2</filterpriority>
	public void AddRange(PerformanceCounterPermissionEntryCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Appends a set of specified permission entries to this collection.</summary>
	/// <param name="value">An array of type <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> objects that contains the permission entries to add. </param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is null.</exception>
	/// <filterpriority>2</filterpriority>
	public void AddRange(PerformanceCounterPermissionEntry[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines whether this collection contains a specified <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object.</summary>
	/// <returns>true if the specified <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object belongs to this collection; otherwise, false.</returns>
	/// <param name="value">The <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> object to find. </param>
	/// <filterpriority>2</filterpriority>
	public bool Contains(PerformanceCounterPermissionEntry value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Copies the permission entries from this collection to an array, starting at a particular index of the array.</summary>
	/// <param name="array">An array of type <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> that receives this collection's permission entries. </param>
	/// <param name="index">The zero-based index at which to begin copying the permission entries. </param>
	/// <filterpriority>2</filterpriority>
	public void CopyTo(PerformanceCounterPermissionEntry[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines the index of a specified permission entry in this collection.</summary>
	/// <returns>The zero-based index of the specified permission entry, or -1 if the permission entry was not found in the collection.</returns>
	/// <param name="value">The permission entry for which to search. </param>
	/// <filterpriority>2</filterpriority>
	public int IndexOf(PerformanceCounterPermissionEntry value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default;
	}

	/// <summary>Inserts a permission entry into this collection at a specified index.</summary>
	/// <param name="index">The zero-based index of the collection at which to insert the permission entry. </param>
	/// <param name="value">The permission entry to insert into this collection. </param>
	/// <filterpriority>2</filterpriority>
	public void Insert(int index, PerformanceCounterPermissionEntry value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes a specified permission entry from this collection.</summary>
	/// <param name="value">The permission entry to remove. </param>
	/// <filterpriority>2</filterpriority>
	public void Remove(PerformanceCounterPermissionEntry value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
