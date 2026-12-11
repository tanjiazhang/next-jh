using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public class OpenFileName
{
	public int structSize;

	public IntPtr dlgOwner = IntPtr.Zero;

	public IntPtr instance = IntPtr.Zero;

	public string filter;

	public string customFilter;

	public int maxCustFilter;

	public int filterIndex;

	public string file;

	public int maxFile;

	public string fileTitle;

	public int maxFileTitle;

	public string initialDir;

	public string title;

	public int flags;

	public short fileOffset;

	public short fileExtension;

	public string defExt;

	public IntPtr custData = IntPtr.Zero;

	public IntPtr hook = IntPtr.Zero;

	public string templateName;

	public IntPtr reservedPtr = IntPtr.Zero;

	public int reservedInt;

	public int flagsEx;

	public OpenFileName()
	{
		structSize = Marshal.SizeOf(this);
		filter = "(" + LocalString.imageFile + ")\0*.png;*.jpg;*.bmp;*.jpeg\0";
		file = new string(new char[256]);
		maxFile = file.Length;
		fileTitle = new string(new char[64]);
		maxFileTitle = fileTitle.Length;
		initialDir = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		title = LocalString.openproj;
		defExt = "JPG";
		flags = 530952;
	}
}
