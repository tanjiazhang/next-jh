using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class MacOSCursor
{
	private struct CGPoint
	{
		public double X;

		public double Y;

		public CGPoint(double x, double y)
		{
			X = x;
			Y = y;
		}
	}

	private const string CoreGraphicsLib = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";

	[DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
	private static extern CGPoint CGEventGetLocation(IntPtr eventRef);

	[DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
	private static extern void CGWarpMouseCursorPosition(CGPoint newCursorPosition);

	[DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
	private static extern void CGAssociateMouseAndMouseCursorPosition(bool connected);

	public static void SetCursorPos(int x, int y)
	{
		CGAssociateMouseAndMouseCursorPosition(connected: false);
		CGWarpMouseCursorPosition(new CGPoint(x, y));
		CGAssociateMouseAndMouseCursorPosition(connected: true);
	}

	public static Vector2 GetCursorPos()
	{
		CGPoint cGPoint = CGEventGetLocation(IntPtr.Zero);
		return new Vector2((float)cGPoint.X, (float)cGPoint.Y);
	}
}
