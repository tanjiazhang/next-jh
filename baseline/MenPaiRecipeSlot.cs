using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiRecipeSlot : MonoBehaviour
{
	public MenPaiFangTangPanel panel;

	public Image select;

	[SerializeField]
	private Image bgImg;

	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private Image weaponTypeImg;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI quaLvlText;

	[SerializeField]
	private TextMeshProUGUI durabilityText;

	[SerializeField]
	private TextMeshProUGUI noRecipeText;

	public AssemblyData data;

	public ItemPrototype proto;

	public ItemEquip entry;

	private void Awake()
	{
		select.SetActivate(active: false);
	}

	public void OnInit(AssemblyData _data)
	{
		data = _data;
		if (data != null)
		{
			base.gameObject.SetActivate(active: true);
			proto = ItemPrototype.GetItemPrototype(data.itemId);
			if (ItemEquip.mTemplateList.ContainsKey(data.itemId))
			{
				entry = ItemEquip.GetEntry(data.itemId);
			}
			int minimumValue = BaseProbability.GetMinimumValue(proto.quality);
			BaseProbability.GetMinimumValue(proto.levelPro);
			iconBGImg.sprite = Tools.GetIconByQua(minimumValue);
			iconImg.sprite = ItemPrototype.GetIcon(data.itemId);
			nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(minimumValue), ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false)));
			bool flag = entry != null && entry.partTypeId <= 8;
			weaponTypeImg.SetActivate(flag);
			if (flag)
			{
				weaponTypeImg.sprite = Tools.GetIconSprite(IconType.IT_WEAPONTYPE, entry.subTypeId.ToString());
			}
			durabilityText.SetLocalText(string.Format(LocalString.jianrencond, data.request.ToString()));
		}
	}

	public void OnSelect()
	{
		select.SetActivate(active: true);
	}

	public void UnSelect()
	{
		select.SetActivate(active: false);
	}

	public void OnClick()
	{
		select.SetActivate(active: true);
	}
}
