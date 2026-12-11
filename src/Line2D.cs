using UnityEngine;

public struct Line2D
{
	public enum POINT_CLASSIFICATION
	{
		ON_LINE,
		LEFT_SIDE,
		RIGHT_SIDE
	}

	public enum LINE_CLASSIFICATION
	{
		COLLINEAR,
		LINES_INTERSECT,
		SEGMENTS_INTERSECT,
		A_BISECTS_B,
		B_BISECTS_A,
		PARALELL
	}

	private Vector2 m_PointA;

	private Vector2 m_PointB;

	private Vector2 m_Normal;

	private bool m_NormalCalculated;

	public Line2D(Vector2 PointA, Vector2 PointB)
	{
		m_Normal = Vector2.one;
		m_PointA = PointA;
		m_PointB = PointB;
		m_NormalCalculated = false;
	}

	public Vector2 EndPointB()
	{
		return m_PointB;
	}

	public Vector2 EndPointA()
	{
		return m_PointA;
	}

	private float SignedDistance(Vector2 Point)
	{
		return Vector3.Dot(Point - m_PointA, m_Normal);
	}

	public LINE_CLASSIFICATION Intersection(ref Line2D Line, ref Vector2 pIntersectPoint)
	{
		float num = m_PointA.y - Line.EndPointA().y;
		float num2 = Line.EndPointB().x - Line.EndPointA().x;
		float num3 = m_PointA.x - Line.EndPointA().x;
		float num4 = Line.EndPointB().y - Line.EndPointA().y;
		float num5 = m_PointB.x - m_PointA.x;
		float num6 = m_PointB.y - m_PointA.y;
		float num7 = num * num2 - num3 * num4;
		float num8 = num5 * num4 - num6 * num2;
		if (num8 == 0f)
		{
			if (num7 == 0f)
			{
				return LINE_CLASSIFICATION.COLLINEAR;
			}
			return LINE_CLASSIFICATION.PARALELL;
		}
		float num9 = num7 / num8;
		float num10 = (num * num5 - num3 * num6) / num8;
		pIntersectPoint.x = m_PointA.x + num9 * num5;
		pIntersectPoint.y = m_PointA.y + num9 * num6;
		if (num9 >= 0f && num9 <= 1f && num10 >= 0f && num10 <= 1f)
		{
			return LINE_CLASSIFICATION.SEGMENTS_INTERSECT;
		}
		if (num10 >= 0f && num10 <= 1f)
		{
			return LINE_CLASSIFICATION.A_BISECTS_B;
		}
		if (num9 >= 0f && num9 <= 1f)
		{
			return LINE_CLASSIFICATION.B_BISECTS_A;
		}
		return LINE_CLASSIFICATION.LINES_INTERSECT;
	}

	public POINT_CLASSIFICATION ClassifyPoint(Vector2 Point, float Epsilon = 0f)
	{
		ComputeNormal();
		POINT_CLASSIFICATION result = POINT_CLASSIFICATION.ON_LINE;
		float num = SignedDistance(Point);
		if (num > Epsilon)
		{
			result = POINT_CLASSIFICATION.RIGHT_SIDE;
		}
		else if (num < 0f - Epsilon)
		{
			result = POINT_CLASSIFICATION.LEFT_SIDE;
		}
		return result;
	}

	private void ComputeNormal()
	{
		if (!m_NormalCalculated)
		{
			m_Normal = m_PointB - m_PointA;
			m_Normal.Normalize();
			float value = m_Normal[1];
			m_Normal[1] = 0f - m_Normal[0];
			m_Normal[0] = value;
			m_NormalCalculated = true;
		}
	}
}
