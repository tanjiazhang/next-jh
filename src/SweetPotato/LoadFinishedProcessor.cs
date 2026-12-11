using UnityEngine;

namespace SweetPotato;

public class LoadFinishedProcessor
{
	public delegate void LoadFinishedCallback(Object obj, LoadFinishedProcessor processor);

	public delegate void LoadFailCallback(LoadFinishedProcessor processor);

	public LoadFinishedCallback callBack;

	public LoadFailCallback failCallBack;

	public Object assetObject;

	public AssetObjectRef assetObjectRef;

	public int value;

	public long value2;

	public long deadGuid;

	public long attackGuid;

	public bool bSetPos = true;

	public MonoBehaviour holder;

	public virtual bool OnLoadAssetFinished(Object obj)
	{
		if (callBack != null)
		{
			callBack(obj, this);
		}
		return true;
	}

	public virtual void OnLoadAssetFail()
	{
		if (failCallBack != null)
		{
			failCallBack(this);
		}
	}

	public virtual void OnLoadAssetFinishedFailed(Object obj)
	{
	}
}
