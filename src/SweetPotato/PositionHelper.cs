using UnityEngine;

namespace SweetPotato;

public static class PositionHelper
{
	public static Vector3 RayCastV2ToV3(Vector2 pos)
	{
		return new Vector3(pos.x, 0f, pos.y);
	}

	public static Vector3 RayCastXYToV3(float x, float y)
	{
		return new Vector3(x, 0f, y);
	}

	public static Vector3 RayCastV3ToV3(Vector3 pos)
	{
		return new Vector3(pos.x, 0f, pos.z);
	}

	public static Quaternion AngleToQuaternion(int angle)
	{
		return Quaternion.AngleAxis(-angle, Vector3.up) * Quaternion.AngleAxis(90f, Vector3.up);
	}

	public static Quaternion GetVector3ToQuaternion(Vector3 source, Vector3 dire)
	{
		if (source == dire)
		{
			return default(Quaternion);
		}
		return Quaternion.LookRotation((dire - source).normalized, Vector3.up);
	}

	public static float Distance2D(UnitController u1, UnitController u2)
	{
		Vector2 a = new Vector2(u1.Position.x, u1.Position.z);
		Vector2 b = new Vector2(u2.Position.x, u2.Position.z);
		return Vector2.Distance(a, b);
	}

	public static float Distance2D(Vector3 v1, Vector3 v2)
	{
		Vector2 a = new Vector2(v1.x, v1.z);
		Vector2 b = new Vector2(v2.x, v2.z);
		return Vector2.Distance(a, b);
	}

	public static Quaternion GetAngleToQuaternion(float angle)
	{
		return Quaternion.AngleAxis(0f - angle, Vector3.up) * Quaternion.AngleAxis(90f, Vector3.up);
	}

	public static float Vector3ToAngle360(Vector3 from, Vector3 to)
	{
		float num = Vector3.Angle(from, to);
		if (!(Vector3.Cross(from, to).y > 0f))
		{
			return 360f - num;
		}
		return num;
	}

	public static float DistanceOfPointToVector(Vector3 startPoint, Vector3 endPoint, Vector3 point)
	{
		Vector2 vector = startPoint.IgnoreYAxis();
		Vector2 vector2 = endPoint.IgnoreYAxis();
		float num = vector2.y - vector.y;
		float num2 = vector.x - vector2.x;
		float num3 = vector2.x * vector.y - vector.x * vector2.y;
		float num4 = Mathf.Sqrt(num * num + num2 * num2);
		Vector2 vector3 = point.IgnoreYAxis();
		return Mathf.Abs((num * vector3.x + num2 * vector3.y + num3) / num4);
	}

	public static bool RayCastSphere(Ray ray, Vector3 center, float redius, out float dist)
	{
		dist = 0f;
		float num = Vector3.Cross(center - ray.origin, ray.direction).magnitude / ray.direction.magnitude;
		if (num < redius)
		{
			float num2 = GGTheorem(Vector3.Distance(center, ray.origin), num);
			float num3 = GGTheorem(redius, num);
			dist = num2 - num3;
			return true;
		}
		return false;
	}

	public static float GGTheorem(float x, float y)
	{
		return Mathf.Sqrt(x * x + y * y);
	}

	public static Vector2 IgnoreYAxis(this Vector3 vector3)
	{
		return new Vector2(vector3.x, vector3.z);
	}

	public static bool PointOnLeftSideOfVector(this Vector3 vector3, Vector3 originPoint, Vector3 point)
	{
		Vector2 vector4 = originPoint.IgnoreYAxis();
		Vector2 normalized = (point.IgnoreYAxis() - vector4).normalized;
		Vector2 vector5 = vector3.IgnoreYAxis();
		float x = vector4.x;
		float y = (0f - x) * vector5.x / vector5.y;
		return Vector2.Dot(new Vector2(x, y).normalized, normalized) < 0f;
	}
}
