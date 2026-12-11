using System.Collections.Generic;
using UnityEngine;

public class MPEventManager : MonoBehaviour
{
	public delegate bool OnEventHandler(MPEventArgs args);

	private static MPEventManager mInstance;

	private Queue<MPEventArgs> mEventsQueue = new Queue<MPEventArgs>();

	private Queue<MPEventArgs> mtempEventsQueue = new Queue<MPEventArgs>();

	private Queue<MPEventArgs> mRedHintEventsQueue = new Queue<MPEventArgs>();

	public OnEventHandler onMPEvent;

	public OnEventHandler onMPRedHintEvent;

	private HashSet<MPETypes> mPETypes = new HashSet<MPETypes>();

	public static MPEventManager Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	public bool HasTypeInEventsQueue(MPETypes nTypes)
	{
		foreach (MPEventArgs item in mEventsQueue)
		{
			if (item.Type == nTypes)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearEvent()
	{
		mEventsQueue.Clear();
		mtempEventsQueue.Clear();
		mRedHintEventsQueue.Clear();
	}

	public void AddNewEvent(MPETypes nTypes)
	{
		MPEventArgs item = new MPEventArgs(nTypes);
		mEventsQueue.Enqueue(item);
	}

	public void AddNewEventSingle(MPETypes nTypes)
	{
		if (!mPETypes.Contains(nTypes))
		{
			mPETypes.Add(nTypes);
			MPEventArgs item = new MPEventArgs(nTypes);
			mEventsQueue.Enqueue(item);
		}
	}

	public void AddNewRedHintEvent(MPETypes nTypes)
	{
		MPEventArgs item = new MPEventArgs(nTypes);
		mRedHintEventsQueue.Enqueue(item);
	}

	public void AddNewEvent(MPETypes nTypes, ulong uid)
	{
		MPEventArgs item = new MPEventArgs(nTypes, uid);
		mEventsQueue.Enqueue(item);
	}

	public void AddNewEvent(MPEventArgs args)
	{
		mEventsQueue.Enqueue(args);
	}

	public void AddNewEventImmediately(MPETypes nTypes)
	{
		if (onMPEvent != null)
		{
			MPEventArgs args = new MPEventArgs(nTypes);
			onMPEvent(args);
		}
	}

	public void AddNewEventImmediately(MPEventArgs args)
	{
		if (onMPEvent != null)
		{
			onMPEvent(args);
		}
	}

	public void ManagerUpdate()
	{
		mPETypes.Clear();
		Queue<MPEventArgs>.Enumerator enumerator = mEventsQueue.GetEnumerator();
		while (enumerator.MoveNext())
		{
			mtempEventsQueue.Enqueue(enumerator.Current);
		}
		enumerator.Dispose();
		mEventsQueue.Clear();
		enumerator = mtempEventsQueue.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (onMPEvent != null)
			{
				onMPEvent(enumerator.Current);
			}
		}
		enumerator.Dispose();
		mtempEventsQueue.Clear();
		enumerator = mRedHintEventsQueue.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (onMPRedHintEvent != null)
			{
				onMPRedHintEvent(enumerator.Current);
			}
		}
		enumerator.Dispose();
		mRedHintEventsQueue.Clear();
	}
}
