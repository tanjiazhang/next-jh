using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class MenPaiPeiFangListAdapterHolder : UIItemSlotHolder
{
	private MenPaiPeiFangListAdapterModle m_Model;

	public Image iconBGImg;

	public Image iconImg;

	public Image weaponTypeImg;

	public TextMeshProUGUI nameText;

	public Button btn;

	public Image ConditionImg;

	public TextMeshProUGUI conditionText;

	private MenPaiFangTangPanel BasePanel;

	public override void CollectViews()
	{
		base.CollectViews();
		if (BasePanel == null)
		{
			BasePanel = views.GetComponentInParent<MenPaiFangTangPanel>();
		}
		Transform transform = views.Find("root");
		selectImage = transform.FindChildCustom("Select").gameObject;
		transform.GetComponentAtPath<Image>("IconBg", out iconBGImg);
		transform.GetComponentAtPath<Image>("Icon", out iconImg);
		transform.GetComponentAtPath<TextMeshProUGUI>("Name", out nameText);
		transform.GetComponentAtPath<Image>("TypeIcon", out weaponTypeImg);
		transform.GetComponentAtPath<Button>("Button", out btn);
		transform.GetComponentAtPath<Image>("ConditionImg", out ConditionImg);
		transform.GetComponentAtPath<TextMeshProUGUI>("Condition", out conditionText);
		btn.onClick.AddListener(OnClickItem);
	}

	protected override void OnSelected()
	{
		if (!ConditionImg.isActiveAndEnabled)
		{
			base.OnSelected();
			BasePanel.OnSelectItem(m_Model);
		}
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiPeiFangListAdapterModle;
		if (m_Model.data != null)
		{
			m_Model.proto = ItemPrototype.GetItemPrototype(m_Model.data.itemId);
			m_Model.m_Item = new Item();
			m_Model.m_Item.Create(m_Model.proto);
			if (ItemEquip.mTemplateList.ContainsKey(m_Model.data.itemId))
			{
				m_Model.entry = ItemEquip.GetEntry(m_Model.data.itemId);
			}
			int minimumValue = BaseProbability.GetMinimumValue(m_Model.proto.quality);
			BaseProbability.GetMinimumValue(m_Model.proto.levelPro);
			iconBGImg.sprite = Tools.GetIconByQua(minimumValue);
			iconImg.sprite = ItemPrototype.GetIcon(m_Model.data.itemId);
			nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(minimumValue), ItemPrototype.GetNameStr(m_Model.data.itemId, mbUseQuaColor: false)));
			weaponTypeImg.SetActivate(active: true);
			if (m_Model.m_Item.IsEquip_NOS)
			{
				weaponTypeImg.sprite = m_Model.m_Item.WeaponTypeIcon_NOS();
			}
			else
			{
				weaponTypeImg.sprite = m_Model.m_Item.ItemTypeIcon_NOS();
			}
			bool active = m_Model.peifang.m_Level > MenPaiView.Instance.GetBuildInfo(MenPaiBuildType.天工坊).fabricationLevel;
			ConditionImg.SetActivate(active);
			conditionText.SetActivate(active);
			conditionText.SetLocalText(string.Format(LocalString.fangtanglv, m_Model.level));
		}
	}
}
