using System;
using System.Collections.Generic;
using UnityEngine;

public class KDTree<T> where T : class
{
	private class KDNode
	{
		public Vector3 Point;

		public T Value;

		public KDNode Left;

		public KDNode Right;
	}

	private sealed class AxisComparer : IComparer<T>
	{
		private readonly int _axis;

		private readonly Func<T, Vector3> _getter;

		public AxisComparer(int axis, Func<T, Vector3> getter)
		{
			_axis = axis;
			_getter = getter;
		}

		public int Compare(T a, T b)
		{
			if (a == null && b == null)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			float num = _getter(a)[_axis];
			float value = _getter(b)[_axis];
			return num.CompareTo(value);
		}
	}

	private KDNode _root;

	private readonly Func<T, Vector3> _getPosition;

	private readonly List<T> _items = new List<T>();

	private readonly List<T> _buildBuffer = new List<T>();

	public KDTree(IEnumerable<T> items, Func<T, Vector3> getPosition)
	{
		if (getPosition == null)
		{
			throw new ArgumentNullException("getPosition");
		}
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		_getPosition = getPosition;
		_items.AddRange(items);
		_buildBuffer.AddRange(_items);
		_root = Build(_buildBuffer, 0, _buildBuffer.Count - 1, 0);
	}

	public void Rebuild(IEnumerable<T> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		_items.Clear();
		_items.AddRange(items);
		_buildBuffer.Clear();
		_buildBuffer.AddRange(_items);
		_root = Build(_buildBuffer, 0, _buildBuffer.Count - 1, 0);
	}

	private KDNode Build(List<T> items, int start, int end, int depth)
	{
		if (start > end)
		{
			return null;
		}
		int axis = depth % 3;
		int num = end - start + 1;
		AxisComparer comparer = new AxisComparer(axis, _getPosition);
		items.Sort(start, num, comparer);
		int num2 = start + num / 2;
		T val = items[num2];
		return new KDNode
		{
			Point = _getPosition(val),
			Value = val,
			Left = Build(items, start, num2 - 1, depth + 1),
			Right = Build(items, num2 + 1, end, depth + 1)
		};
	}

	public void RadialSearch(Vector3 center, float radius, List<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (radius < 0f)
		{
			radius = 0f;
		}
		if (_root != null)
		{
			float sqrRadius = radius * radius;
			RadialSearch(_root, center, sqrRadius, 0, result);
		}
	}

	public List<T> RadialSearch(Vector3 center, float radius)
	{
		if (radius < 0f)
		{
			radius = 0f;
		}
		List<T> result = new List<T>();
		if (_root == null)
		{
			return result;
		}
		float sqrRadius = radius * radius;
		RadialSearch(_root, center, sqrRadius, 0, result);
		return result;
	}

	private void RadialSearch(KDNode node, Vector3 center, float sqrRadius, int depth, List<T> result)
	{
		if (node != null)
		{
			if ((node.Point - center).sqrMagnitude <= sqrRadius)
			{
				result.Add(node.Value);
			}
			int index = depth % 3;
			float num = center[index] - node.Point[index];
			if (num * num <= sqrRadius)
			{
				RadialSearch(node.Left, center, sqrRadius, depth + 1, result);
				RadialSearch(node.Right, center, sqrRadius, depth + 1, result);
			}
			else if (num < 0f)
			{
				RadialSearch(node.Left, center, sqrRadius, depth + 1, result);
			}
			else
			{
				RadialSearch(node.Right, center, sqrRadius, depth + 1, result);
			}
		}
	}
}
