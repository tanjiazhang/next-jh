using System;
using System.Collections.Generic;
using UnityEngine;

namespace KWS;

public class KWS_BufferedRTHandleSystem : IDisposable
{
	private Dictionary<int, KWS_RTHandle[]> m_RTHandles = new Dictionary<int, KWS_RTHandle[]>();

	private KWS_RTHandleSystem m_RTHandleSystem = new KWS_RTHandleSystem();

	private bool m_DisposedValue;

	public int maxWidth => m_RTHandleSystem.GetMaxWidth();

	public int maxHeight => m_RTHandleSystem.GetMaxHeight();

	public RTHandleProperties rtHandleProperties => m_RTHandleSystem.rtHandleProperties;

	public KWS_RTHandle GetFrameRT(int bufferId, int frameIndex)
	{
		if (!m_RTHandles.ContainsKey(bufferId))
		{
			return null;
		}
		return m_RTHandles[bufferId][frameIndex];
	}

	public void AllocBuffer(int bufferId, Func<KWS_RTHandleSystem, int, KWS_RTHandle> allocator, int bufferCount)
	{
		KWS_RTHandle[] array = new KWS_RTHandle[bufferCount];
		m_RTHandles.Add(bufferId, array);
		array[0] = allocator(m_RTHandleSystem, 0);
		int i = 1;
		for (int num = array.Length; i < num; i++)
		{
			array[i] = allocator(m_RTHandleSystem, i);
			m_RTHandleSystem.SwitchResizeMode(array[i], KWS_RTHandleSystem.ResizeMode.OnDemand);
		}
	}

	public void ReleaseBuffer(int bufferId)
	{
		if (m_RTHandles.TryGetValue(bufferId, out var value))
		{
			KWS_RTHandle[] array = value;
			foreach (KWS_RTHandle rth in array)
			{
				m_RTHandleSystem.Release(rth);
			}
		}
		m_RTHandles.Remove(bufferId);
	}

	public void SwapAndSetReferenceSize(int width, int height)
	{
		Swap();
		m_RTHandleSystem.SetReferenceSize(width, height);
	}

	public void ResetReferenceSize(int width, int height)
	{
		m_RTHandleSystem.ResetReferenceSize(width, height);
	}

	public int GetNumFramesAllocated(int bufferId)
	{
		if (!m_RTHandles.ContainsKey(bufferId))
		{
			return 0;
		}
		return m_RTHandles[bufferId].Length;
	}

	public Vector2 CalculateRatioAgainstMaxSize(int width, int height)
	{
		return m_RTHandleSystem.CalculateRatioAgainstMaxSize(new Vector2Int(width, height));
	}

	private void Swap()
	{
		foreach (KeyValuePair<int, KWS_RTHandle[]> rTHandle in m_RTHandles)
		{
			if (rTHandle.Value.Length > 1)
			{
				KWS_RTHandle kWS_RTHandle = rTHandle.Value[rTHandle.Value.Length - 1];
				int i = 0;
				for (int num = rTHandle.Value.Length - 1; i < num; i++)
				{
					rTHandle.Value[i + 1] = rTHandle.Value[i];
				}
				rTHandle.Value[0] = kWS_RTHandle;
				m_RTHandleSystem.SwitchResizeMode(rTHandle.Value[0], KWS_RTHandleSystem.ResizeMode.Auto);
				m_RTHandleSystem.SwitchResizeMode(rTHandle.Value[1], KWS_RTHandleSystem.ResizeMode.OnDemand);
			}
			else
			{
				m_RTHandleSystem.SwitchResizeMode(rTHandle.Value[0], KWS_RTHandleSystem.ResizeMode.Auto);
			}
		}
	}

	private void Dispose(bool disposing)
	{
		if (!m_DisposedValue)
		{
			if (disposing)
			{
				ReleaseAll();
				m_RTHandleSystem.Dispose();
				m_RTHandleSystem = null;
			}
			m_DisposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void ReleaseAll()
	{
		foreach (KeyValuePair<int, KWS_RTHandle[]> rTHandle in m_RTHandles)
		{
			int i = 0;
			for (int num = rTHandle.Value.Length; i < num; i++)
			{
				m_RTHandleSystem.Release(rTHandle.Value[i]);
			}
		}
		m_RTHandles.Clear();
	}
}
