using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FabricateItemSlot : UIItemSlot
{
	public Image itemIcon;

	public TextMeshProUGUI itemName;

	public TextMeshProUGUI itemLevel;

	public TextMeshProUGUI itemQuality;

	public Image qualityImage;

	public RectTransform lockImage;

	private AssemblyData data;

	private ItemPrototype proto;

	private ItemEquip entry;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<AssemblyData>();
		if (data == null)
		{
			return;
		}
		lockImage.SetActivate(active: false);
		proto = ItemPrototype.GetItemPrototype(data.itemId);
		if (ItemEquip.mTemplateList.ContainsKey(data.itemId))
		{
			entry = ItemEquip.GetEntry(data.itemId);
		}
		int minimumValue = BaseProbability.GetMinimumValue(proto.quality);
		BaseProbability.GetMinimumValue(proto.levelPro);
		itemIcon.sprite = ItemPrototype.GetIcon(data.itemId);
		itemName.SetLocalText(string.Format(Tools.GetQualityColorStr(minimumValue), ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false)));
		if (entry != null)
		{
			_ = entry.partTypeId <= 8;
		}
		else
			_ = 0;
		switch (FabricationView.Instance.CurrentFabrication)
		{
		case FabricationView.Fabrication.Delegate:
			itemQuality.SetLocalText(LocalString.qualitytitle);
			break;
		case FabricationView.Fabrication.SelfMake:
		{
			bool flag = FabricationView.Instance.Recipes.Contains(data.recipeId);
			itemQuality.SetLocalText(flag ? LocalString.qualitytitle : string.Empty);
			lockImage.SetActivate(!flag);
			break;
		}
		}
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = delegate
		{
			OnClickItem();
		};
		orAddComponent.On_MouseIn = delegate
		{
			if (data != null)
			{
				Item item = new Item();
				item.Create(proto);
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(item, mbFromDaTing: true);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void OnDisable()
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.DaZaoFinish)
		{
			OnReset();
		}
		return true;
	}
}
