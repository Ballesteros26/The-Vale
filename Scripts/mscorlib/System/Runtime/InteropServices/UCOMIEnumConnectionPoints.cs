namespace System.Runtime.InteropServices;

/// <summary>Use <see cref="T:System.Runtime.InteropServices.ComTypes.IEnumConnectionPoints" /> instead. </summary>
[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumConnectionPoints instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
[Guid("B196B285-BAB4-101A-B69C-00AA00341D07")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface UCOMIEnumConnectionPoints
{
	/// <summary>Creates another enumerator that contains the same enumeration state as the current one.</summary>
	/// <param name="ppenum">On successful return, a reference to the newly created enumerator. </param>
	void Clone(out UCOMIEnumConnectionPoints ppenum);

	/// <summary>Retrieves a specified number of items in the enumeration sequence.</summary>
	/// <returns>S_OK if the <paramref name="pceltFetched" /> parameter equals the <paramref name="celt" /> parameter; otherwise, S_FALSE.</returns>
	/// <param name="celt">The number of IConnectionPoint references to return in <paramref name="rgelt" />. </param>
	/// <param name="rgelt">On successful return, a reference to the enumerated connections. </param>
	/// <param name="pceltFetched">On successful return, a reference to the actual number of connections enumerated in <paramref name="rgelt" />. </param>
	int Next(int celt, [Out][MarshalAs(UnmanagedType.LPArray, ArraySubType = (UnmanagedType)102)] UCOMIConnectionPoint[] rgelt, out int pceltFetched);

	/// <summary>Resets the enumeration sequence to the beginning.</summary>
	/// <returns>An HRESULT with the value S_OK.</returns>
	int Reset();

	/// <summary>Skips over a specified number of items in the enumeration sequence.</summary>
	/// <returns>S_OK if the number of elements skipped equals the <paramref name="celt" /> parameter; otherwise, S_FALSE.</returns>
	/// <param name="celt">The number of elements to skip in the enumeration. </param>
	int Skip(int celt);
}
