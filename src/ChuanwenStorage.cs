using System;
using System.Collections.Generic;
using LitJson;

public class ChuanwenStorage
{
	public List<ChuanWen> chuanWenList = new List<ChuanWen>();

	public ChuanwenStorage()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		return false;
	}

	public void AddChuanWen(int chuanWenId, bool istag = false)
	{
		ChuanWen chuanWenById = ChuanWen.GetChuanWenById(chuanWenId);
		chuanWenById.istag = istag;
		if (chuanWenById != null && !HasChuanWenTriggerd(chuanWenId))
		{
			chuanWenList.Add(chuanWenById);
		}
	}

	public void Load(JsonData data)
	{
		chuanWenList = JsonMapper.ToObject<List<ChuanWen>>(data["chuanWenList"].ToString());
	}

	public void Save(JsonData data)
	{
		data["chuanWenList"] = JsonMapper.ToJson(chuanWenList);
	}

	public bool HasChuanWenTriggerd(int chuanWenId)
	{
		if (ChuanWen.GetChuanWenById(chuanWenId) != null)
		{
			foreach (ChuanWen chuanWen in chuanWenList)
			{
				if (chuanWen.Id == chuanWenId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<ChuanWen> GetChuanWenListByType(ChuanWen.ChuanWenType _chuanWenType)
	{
		List<ChuanWen> list = new List<ChuanWen>();
		foreach (ChuanWen chuanWen in chuanWenList)
		{
			if (chuanWen != null && (ChuanWen.ChuanWenType)chuanWen.type == _chuanWenType)
			{
				list.Add(chuanWen);
			}
		}
		return list;
	}
}
