using UnityEngine;

namespace SweetPotato;

public class DirtyNode : MonoBehaviour
{
	protected bool mDirty = true;

	public virtual void Dirty(bool isRightNow)
	{
		mDirty = true;
		if (isRightNow)
		{
			OnReset();
			mDirty = false;
		}
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void Update()
	{
		if (mDirty)
		{
			mDirty = false;
			OnReset();
		}
	}
}
