using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class QuestRewardSelectViewNew : Form
{
	private Transform content;

	private Button sureBtn;

	private int selectmaxCount;

	private TextMeshProUGUI desc;

	private List<QuestRewardSelectItemNew> Ids;

	private RewardItemDetail intro;

	private ItemDetailView ItemDetailView;

	protected override void Awake()
	{
		base.Awake();
		Ids = new List<QuestRewardSelectItemNew>();
		content = base.transform.FindChildCustom("RewardList");
		sureBtn = base.transform.FindChildCustom<Button>("SureBtn");
		desc = base.transform.FindChildCustom<TextMeshProUGUI>("Desc");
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
		return FormType.FORM_TYPE_QuestRewardSelectViewNew;
	}

	public void OnSelectItemChanged(bool isSelect, QuestRewardSelectItemNew slot)
	{
		if (isSelect)
		{
			if (Ids.Contains(slot))
			{
				return;
			}
			if (Ids.Count > 0 && Ids.Count == selectmaxCount)
			{
				QuestRewardSelectItemNew questRewardSelectItemNew = Ids[Ids.Count - 1];
				questRewardSelectItemNew.ResetSelect();
				Ids.Remove(questRewardSelectItemNew);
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
		ShowItemDetail(slot.GetRewardItemData());
		desc.SetLocalText($"{Ids.Count}/{selectmaxCount}");
		sureBtn.interactable = Ids.Count != 0;
	}

	private void ShowItemDetail(RewardItemData data)
	{
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(data.item, new Vector2(900f, 0f), mbFromDaTing: false, showButton: false);
	}

	private void OnClickSureCall()
	{
		for (int i = 0; i < Ids.Count; i++)
		{
			RewardItemData rewardItemData = Ids[i].GetRewardItemData();
			Item item = rewardItemData.item;
			long pProtoId = rewardItemData.item.m_pProtoId;
			int num = Mathf.Max(1, rewardItemData.item.GetOverlap());
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(pProtoId, num);
			item2.CreateData(item);
			item2.SetOverlap(num);
		}
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public void InitNpcBag(long npcId, int rewardCount = 1)
	{
		List<RewardItemData> mlist = (from e in (WorldManager.Instance.GetEntity(npcId) as NpcEntity).m_itemStorage.GetAllItemsAsItem(IncEqu: true)
			select new RewardItemData
			{
				item = e
			}).ToList();
		Init(mlist, rewardCount);
	}

	public void Init(List<RewardItemData> mlist, int rewardCount = 1)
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
			QuestRewardSelectItemNew orAddComponent = obj.GetOrAddComponent<QuestRewardSelectItemNew>();
			obj.SetActivate(active: true);
			orAddComponent.Init(this, rewardItemData);
		}
		selectmaxCount = rewardCount;
		desc.SetLocalText($"{Ids.Count}/{selectmaxCount}");
		sureBtn.interactable = Ids.Count != 0;
	}

	protected override void OnClose()
	{
		base.OnClose();
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, Vector2.zero);
	}
}
