using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChuanWenCategorySlotItem : MonoBehaviour
{
	public ChuanWenType currentType;

	private ScrollRect rect;

	private void Awake()
	{
		rect = GetComponent<ScrollRect>();
	}

	private void OnEnable()
	{
		ChuanWenMgr.OnAddChuanWen += ChuanWenProtoTypeOnOnAddChuanWen;
		ChuanWenMgr.OnRefreshChuanWen += ChuanWenProtoTypeOnOnAddChuanWen;
	}

	private void OnDisable()
	{
		ChuanWenMgr.OnAddChuanWen -= ChuanWenProtoTypeOnOnAddChuanWen;
		ChuanWenMgr.OnRefreshChuanWen -= ChuanWenProtoTypeOnOnAddChuanWen;
	}

	private void ChuanWenProtoTypeOnOnAddChuanWen(ChuanWenSlotData data)
	{
		Show();
	}

	public void ShowDetail(ChuanWenType type)
	{
		currentType = type;
		Show();
	}

	private void Show()
	{
		List<ChuanWenSlotData> cWTiggerDataListByType = WorldManager.Instance.m_PlayerEntity.m_ChuanwenMgr.GetCWTiggerDataListByType(currentType);
		cWTiggerDataListByType.Sort((ChuanWenSlotData a, ChuanWenSlotData b) => b.showTime.CompareTo(a.showTime));
		for (int num = 0; num < rect.content.childCount; num++)
		{
			rect.content.GetChild(num).gameObject.SetActive(value: false);
		}
		for (int num2 = 0; num2 < cWTiggerDataListByType.Count; num2++)
		{
			GameObject obj = rect.content.gameObject.InstantiateChild(num2);
			ChuanWenSlotData item = cWTiggerDataListByType[num2];
			obj.SetActive(value: true);
			obj.GetComponent<ChuanWenItemSlot>().SetItem(item);
		}
	}
}
