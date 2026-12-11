using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

public class MouseSimulator : MonoBehaviour
{
	[Flags]
	private enum MouseEventFlag : uint
	{
		Move = 1u,
		LeftDown = 2u,
		LeftUp = 4u,
		RightDown = 8u,
		RightUp = 0x10u,
		MiddleDown = 0x20u,
		MiddleUp = 0x40u,
		XDown = 0x80u,
		XUp = 0x100u,
		Wheel = 0x800u,
		VirtualDesk = 0x4000u,
		Absolute = 0x8000u
	}

	public struct Rect
	{
		public int Left { get; set; }

		public int Top { get; set; }

		public int Right { get; set; }

		public int Bottom { get; set; }
	}

	private int Dx;

	private int Dy;

	private int Window_Width;

	private int Window_Height;

	private static float Resolution_Scale = 1f;

	private bool hasMouseDown;

	public static MouseSimulator Instance;

	private static int Resolution_Width => Screen.width;

	private static int Resolution_Height => Screen.height;

	[DllImport("user32.dll")]
	private static extern int SetCursorPos(int x, int y);

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(ref int x, ref int y);

	[DllImport("user32.dll")]
	private static extern void mouse_event(MouseEventFlag flags, int dx, int dy, uint data, UIntPtr extraInfo);

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr FindWindow(string strClassName, string strWindowName);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	private void Start()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("MouseSimulator Start");
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Unity的屏幕分辨率" + Screen.width + "x" + Screen.height);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("系统的分辨率" + Screen.currentResolution.ToString());
		}
		GetTheChildWindowInfo();
	}

	public static bool GetCursorPosTemp(ref int x, ref int y)
	{
		return GetCursorPos(ref x, ref y);
	}

	public void MouseClickSimulate(int x, int y)
	{
		SetCursorPos(x, y);
		mouse_event(MouseEventFlag.LeftDown, 0, 0, 0u, UIntPtr.Zero);
		mouse_event(MouseEventFlag.LeftUp, 0, 0, 0u, UIntPtr.Zero);
	}

	public void MouseClickSimulate()
	{
		mouse_event(MouseEventFlag.LeftDown, 0, 0, 0u, UIntPtr.Zero);
		mouse_event(MouseEventFlag.LeftUp, 0, 0, 0u, UIntPtr.Zero);
	}

	public void MouseRightClickSimulate()
	{
		mouse_event(MouseEventFlag.RightDown, 0, 0, 0u, UIntPtr.Zero);
		mouse_event(MouseEventFlag.RightUp, 0, 0, 0u, UIntPtr.Zero);
	}

	public void CloseSelf()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("点击鼠标，调用了CloseSelf()");
		}
	}

	public Vector2 ConvertUnityScreenToSystemScreen(float x, float y)
	{
		float x2 = (float)Dx + x * Resolution_Scale + ((float)Window_Width - (float)Resolution_Width * Resolution_Scale) * 0.5f;
		float y2 = (float)Dy + ((float)Window_Height + (float)Resolution_Height * Resolution_Scale) * 0.5f - y * Resolution_Scale;
		return new Vector2(x2, y2);
	}

	public void GetTheCurrentWindowInfo()
	{
		IntPtr foregroundWindow = GetForegroundWindow();
		GetWindowInfo(foregroundWindow);
	}

	public void GetTheWindowInfoByProcessName(string processname)
	{
		IntPtr mainWindowHandle = Process.GetProcessesByName(processname)[0].MainWindowHandle;
		GetWindowInfo(mainWindowHandle);
	}

	public void GetTheChildWindowInfo()
	{
		IntPtr intPtr = FindWindowEx(FindWindow("UnityContainerWndClass", null), IntPtr.Zero, "UnityGUIViewWndClass", "UnityEditor.GameView");
		if (intPtr != IntPtr.Zero)
		{
			GetWindowInfo(intPtr);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.Log("Cannot find the childWindow");
		}
	}

	private void GetWindowInfo(IntPtr ptr)
	{
		Rect rectangle = default(Rect);
		GetWindowRect(ptr, ref rectangle);
		Window_Width = rectangle.Right - rectangle.Left;
		Window_Height = rectangle.Bottom - rectangle.Top;
		if (Debuger.EnableLog)
		{
			Debuger.Log(Window_Width + "," + Window_Height);
		}
		Dx = rectangle.Left;
		Dy = rectangle.Top;
		if (Debuger.EnableLog)
		{
			Debuger.Log(Dx + " " + Dy);
		}
	}

	public bool MoveTo(float x, float y)
	{
		Vector2 vector = ConvertUnityScreenToSystemScreen(x, y);
		SetCursorPos(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y));
		return true;
	}

	public void LeftClick(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.LeftDown, 0, 0, 0u, UIntPtr.Zero);
			mouse_event(MouseEventFlag.LeftUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void RightClick(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.RightDown, 0, 0, 0u, UIntPtr.Zero);
			mouse_event(MouseEventFlag.RightUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void MiddleClick(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.MiddleDown, 0, 0, 0u, UIntPtr.Zero);
			mouse_event(MouseEventFlag.MiddleUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void LeftDown(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.LeftDown, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void LeftDown()
	{
		mouse_event(MouseEventFlag.LeftDown, 0, 0, 0u, UIntPtr.Zero);
	}

	public void LeftUp(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.LeftUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void LeftUp()
	{
		mouse_event(MouseEventFlag.LeftUp, 0, 0, 0u, UIntPtr.Zero);
	}

	public void RightDown(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.RightDown, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void RightUp(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.RightUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void MiddleDown(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.MiddleDown, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void MiddleUp(float x = -1f, float y = -1f)
	{
		if (MoveTo(x, y))
		{
			mouse_event(MouseEventFlag.MiddleUp, 0, 0, 0u, UIntPtr.Zero);
		}
	}

	public void ScrollWheel(float value)
	{
		mouse_event(MouseEventFlag.Wheel, 0, 0, (uint)value, UIntPtr.Zero);
	}
}
