using System.Collections;
using System.Security.Permissions;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Represents a collection of temporary files.</summary>
[Serializable]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TempFileCollection : ICollection, IEnumerable, IDisposable
{
	/// <summary>Gets the full path to the base file name, without a file name extension, on the temporary directory path, that is used to generate temporary file names for the collection.</summary>
	/// <returns>The full path to the base file name, without a file name extension, on the temporary directory path, that is used to generate temporary file names for the collection.</returns>
	/// <exception cref="T:System.Security.SecurityException">If the <see cref="P:System.CodeDom.Compiler.TempFileCollection.BasePath" /> property has not been set or is set to null, and <see cref="F:System.Security.Permissions.FileIOPermissionAccess.AllAccess" /> is not granted for the temporary directory indicated by the <see cref="P:System.CodeDom.Compiler.TempFileCollection.TempDir" /> property. </exception>
	public string BasePath
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the number of files in the collection.</summary>
	/// <returns>The number of files in the collection.</returns>
	public int Count
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Gets or sets a value indicating whether to keep the files, by default, when the <see cref="M:System.CodeDom.Compiler.TempFileCollection.Delete" /> method is called or the collection is disposed.</summary>
	/// <returns>true if the files should be kept; otherwise, false.</returns>
	public bool KeepFiles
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

	/// <summary>Gets the temporary directory to store the temporary files in.</summary>
	/// <returns>The temporary directory to store the temporary files in.</returns>
	public string TempDir
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the number of elements contained in the collection.</summary>
	/// <returns>The number of elements contained in the <see cref="T:System.Collections.ICollection" />.</returns>
	int ICollection.Count
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
	/// <returns>true if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, false.</returns>
	bool ICollection.IsSynchronized
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default;
		}
	}

	/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
	/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
	object ICollection.SyncRoot
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> class with default values.</summary>
	public TempFileCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> class using the specified temporary directory that is set to delete the temporary files after their generation and use, by default.</summary>
	/// <param name="tempDir">A path to the temporary directory to use for storing the temporary files. </param>
	public TempFileCollection(string tempDir)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> class using the specified temporary directory and specified value indicating whether to keep or delete the temporary files after their generation and use, by default.</summary>
	/// <param name="tempDir">A path to the temporary directory to use for storing the temporary files. </param>
	/// <param name="keepFiles">true if the temporary files should be kept after use; false if the temporary files should be deleted. </param>
	public TempFileCollection(string tempDir, bool keepFiles)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a file name with the specified file name extension to the collection.</summary>
	/// <returns>A file name with the specified extension that was just added to the collection.</returns>
	/// <param name="fileExtension">The file name extension for the auto-generated temporary file name to add to the collection. </param>
	public string AddExtension(string fileExtension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Adds a file name with the specified file name extension to the collection, using the specified value indicating whether the file should be deleted or retained.</summary>
	/// <returns>A file name with the specified extension that was just added to the collection.</returns>
	/// <param name="fileExtension">The file name extension for the auto-generated temporary file name to add to the collection. </param>
	/// <param name="keepFile">true if the file should be kept after use; false if the file should be deleted. </param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="fileExtension" /> is null or an empty string.</exception>
	public string AddExtension(string fileExtension, bool keepFile)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Adds the specified file to the collection, using the specified value indicating whether to keep the file after the collection is disposed or when the <see cref="M:System.CodeDom.Compiler.TempFileCollection.Delete" /> method is called.</summary>
	/// <param name="fileName">The name of the file to add to the collection. </param>
	/// <param name="keepFile">true if the file should be kept after use; false if the file should be deleted. </param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="fileName" /> is null or an empty string.-or-<paramref name="fileName" /> is a duplicate.</exception>
	public void AddFile(string fileName, bool keepFile)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies the members of the collection to the specified string, beginning at the specified index.</summary>
	/// <param name="fileNames">The array of strings to copy to. </param>
	/// <param name="start">The index of the array to begin copying to. </param>
	public void CopyTo(string[] fileNames, int start)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Deletes the temporary files within this collection that were not marked to be kept.</summary>
	public void Delete()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
	protected virtual void Dispose(bool disposing)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets an enumerator that can enumerate the members of the collection.</summary>
	/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that contains the collection's members.</returns>
	public IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Copies the elements of the collection to an array, starting at the specified index of the target array. </summary>
	/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
	/// <param name="start">The zero-based index in array at which copying begins.</param>
	void ICollection.CopyTo(Array array, int start)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns an enumerator that iterates through a collection. </summary>
	/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
	IEnumerator IEnumerable.GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. </summary>
	void IDisposable.Dispose()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
