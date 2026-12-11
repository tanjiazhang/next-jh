using System.Collections.Generic;
using Excalibur;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class QuestRewardSelectView : Form
{
	private Transform content;

	private Button sureBtn;

	private int selectmaxCount;

	private Text desc;

	private List<QuestRewardSelectItem> Ids;

	private RewardItemDetail intro;

	protected override void Awake()
	{
		base.Awake();
		Ids = new List<QuestRewardSelectItem>();
		content = base.transform.FindChildCustom("RewardList");
		sureBtn = base.transform.FindChildCustom<Button>("SureBtn");
		desc = base.transform.FindChildCustom<Text>("Desc");
		intro = base.transform.FindChildCustom("Detail").gameObject.AddComponent<RewardItemDetail>();
	}

	protected override void Start()
	{
		base.Start();
		sureBtn.onClick.RemoveAllListeners();
		sureBtn.onClick.AddListener(OnClickSureCall);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QUESTREWARDSELECTVIEW;
	}

	public void OnSelectItemChanged(bool isSelect, QuestRewardSelectItem slot)
	{
		if (isSelect)
		{
			if (Ids.Contains(slot))
			{
				return;
			}
			if (Ids.Count == selectmaxCount + 1)
			{
				QuestRewardSelectItem questRewardSelectItem = Ids[Ids.Count - 1];
				questRewardSelectItem.ResetSelect();
				Ids.Remove(questRewardSelectItem);
			}
			Ids.Add(slot);
		}
		else
		{
			if (!Ids.Contains(slot))
			{
				return;
			}
			Ids.Remove(slot);
		}
		ShowItemDetail(slot.GetItem());
		desc.text = $"{Ids.Count - 1}/{selectmaxCount}";
		sureBtn.interactable = Ids.Count == selectmaxCount + 1;
	}

	private void ShowItemDetail(RewardItemData itemId)
	{
		if (itemId.specialItem == 0)
		{
			Singleton<BagSystem>.Instance.ShowItemDetail(itemId.itemId, DetailPosType.AWARD);
		}
	}

	private void OnClickSureCall()
	{
		for (int i = 0; i < Ids.Count; i++)
		{
			RewardItemData item = Ids[i].GetItem();
			if (item.specialItem == 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.itemId, item.itemCount, mbPopMsgBox: false);
			}
			else if (item.specialItem >= 1)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)item.specialItem, item.itemCount);
			}
		}
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public void Init(List<RewardItemData> mlist, int rewardCount)
	{
		Ids.Clear();
		for (int i = 0; i < content.childCount; i++)
		{
			content.GetChild(i).gameObject.SetActive(value: false);
		}
		for (int j = 0; j < mlist.Count; j++)
		{
			RewardItemData rewardItemData = mlist[j];
			GameObject obj = content.gameObject.InstantiateChild(j);
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
			QuestRewardSelectItem component = obj.GetComponent<QuestRewardSelectItem>();
			if (component != null)
			{
				Object.Destroy(component);
			}
			component = obj.AddComponent<QuestRewardSelectItem>();
			component.Init(this, rewardItemData);
			obj.SetActive(rewardItemData.specialItem == 0);
		}
		selectmaxCount = rewardCount;
		desc.text = $"{Ids.Count - 1}/{selectmaxCount}";
		sureBtn.interactable = Ids.Count == selectmaxCount + 1;
	}
}
