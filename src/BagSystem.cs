using Excalibur;
using SweetPotato;
using UnityEngine;

public class BagSystem : Singleton<BagSystem>
{
	public void ShowItemDetail(long itemid, DetailPosType posType = DetailPosType.Living)
	{
		MainUILayer.Instance.PushForm("ItemDetailView");
	}

	public Vector2 GetPosByPosType(DetailPosType type)
	{
		Vector2 result = Vector2.zero;
		switch (type)
		{
		case DetailPosType.AWARD:
			result = new Vector2(790f, -150f);
			break;
		}
		return result;
	}
}
