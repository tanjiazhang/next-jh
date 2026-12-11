using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecipeSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private Image weaponTypeImg;

	[SerializeField]
	private GameObject fabricateGO;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI LvText;

	[SerializeField]
	private TextMeshProUGUI quaLvlText;

	[SerializeField]
	private TextMeshProUGUI durabilityText;

	[SerializeField]
	private TextMeshProUGUI noRecipeText;

	[SerializeField]
	private RectTransform lockImg;

	public List<Sprite> qualitySprites;

	private AssemblyData data;

	private ItemPrototype proto;

	private ItemEquip entry;

	public bool HaveData => data != null;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<AssemblyData>();
		if (data == null)
		{
			return;
		}
		lockImg.SetActivate(active: false);
		proto = ItemPrototype.GetItemPrototype(data.itemId);
		if (ItemEquip.mTemplateList.ContainsKey(data.itemId))
		{
			entry = ItemEquip.GetEntry(data.itemId);
		}
		if (proto == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"道具id{data.itemId}不存在！！！！");
			}
			return;
		}
		int minimumValue = BaseProbability.GetMinimumValue(proto.quality);
		BaseProbability.GetMinimumValue(proto.levelPro);
		iconBGImg.sprite = (AppGame.Instance.m_MobileTest ? Tools.GetIconByQua(minimumValue) : GetIconByQua(minimumValue));
		iconImg.sprite = ItemPrototype.GetIcon(data.itemId);
		nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(minimumValue), ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false)));
		if (entry != null && entry.partTypeId <= 8)
		{
			weaponTypeImg.sprite = Tools.GetIconSprite(IconType.IT_WEAPONTYPE, entry.subTypeId.ToString());
		}
		fabricateGO.SetActivate(FabricationView.Instance.CanAssembly(data));
		switch (FabricationView.Instance.CurrentFabrication)
		{
		case FabricationView.Fabrication.Delegate:
			quaLvlText.SetLocalText(LocalString.qualityrandom);
			LvText.SetLocalText(GetLevelStr());
			noRecipeText.SetLocalText(string.Empty);
			durabilityText.SetLocalText(string.Empty);
			break;
		case FabricationView.Fabrication.SelfMake:
		{
			bool flag = FabricationView.Instance.Recipes.Contains(data.recipeId);
			quaLvlText.SetLocalText(flag ? LocalString.qualityrandom : string.Empty);
			LvText.SetLocalText(flag ? GetLevelStr() : string.Empty);
			noRecipeText.SetLocalText(flag ? string.Empty : LocalString.nopeifang2);
			durabilityText.SetLocalText(LocalString.jianrencond, data.request.ToString());
			lockImg.SetActivate(!flag);
			break;
		}
		}
	}

	private string GetLevelStr()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>(BaseProbability.GetRatioDic(ItemPrototype.GetItemPrototype(data.itemId).levelPro));
		return string.Format(LocalString.level10, dictionary.Keys.Min() + 1, dictionary.Keys.Max() + 1);
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG/道具框-";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	protected override void OnSelected()
	{
		AudioController.PlayBtn("system_tongyongdj");
		base.OnSelected();
		FabricationView.Instance.onAssemblyDataSelectedHander(this);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (data != null)
		{
			Item item = new Item();
			item.Create(proto);
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(item, mbFromDaTing: true, hideScreen: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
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
