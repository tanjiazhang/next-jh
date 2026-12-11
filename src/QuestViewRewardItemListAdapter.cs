using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;

public class QuestViewRewardItemListAdapter : OSA<BaseParamsWithPrefab, MyListItemViewsHolder>
{
	public SimpleDataHelper<QuestViewRewardItemListModle> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<QuestViewRewardItemListModle>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override MyListItemViewsHolder CreateViewsHolder(int itemIndex)
	{
		MyListItemViewsHolder myListItemViewsHolder = new MyListItemViewsHolder();
		myListItemViewsHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		return myListItemViewsHolder;
	}

	protected override void UpdateViewsHolder(MyListItemViewsHolder newOrRecycled)
	{
		QuestViewRewardItemListModle itemData = Data[newOrRecycled.ItemIndex];
		Item item = itemData.item;
		int attritype = itemData.attritype;
		_ = itemData.attrivalue;
		if (item != null)
		{
			newOrRecycled.m_ItemIcon.sprite = item.Icon_NOS();
			newOrRecycled.m_ItemBg.SetActivate(active: true);
			if (item.IsEquip_NOS)
			{
				newOrRecycled.m_ItemBg.sprite = Tools.GetIconByQua(0);
			}
			else
			{
				newOrRecycled.m_ItemBg.sprite = item.IconBGNotEquip_NOS();
			}
			newOrRecycled.m_ItemName.SetLocalText(Stringlang.GetStr(item.Proto_NOS().nameId));
			newOrRecycled.m_ItemCount.SetLocalText("x" + item.GetOverlap());
			newOrRecycled.MarkForRebuild();
		}
		else
		{
			_ = 68;
		}
		PointerInOutClickComponnet orAddComponent = newOrRecycled.m_ItemIcon.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(itemData.item);
			};
			return;
		}
		orAddComponent.On_MouseIn = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(itemData.item);
		};
		orAddComponent.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
		};
	}

	public void AddItemsAt(int index, IList<QuestViewRewardItemListModle> items)
	{
		Data.InsertItems(index, items);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public void SetItems(IList<QuestViewRewardItemListModle> items)
	{
		Data.ResetItems(items);
	}
}
