using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class attritem : UIItemSlot
{
	private CharacterAttriItem item;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Attri;

	[SerializeField]
	private Slider sld_Value;

	protected override void OnReset()
	{
		base.OnReset();
		item = GetItemData<CharacterAttriItem>();
		if (item != null)
		{
			txt_Name.SetLocalText(item.name + "：" + item.value);
			string text = (InstantiateView.IsZhanDouShuXing(item.attri) ? string.Empty : Tools.GetSkillDes(item.value));
			txt_Attri.GetComponent<TextMeshProUGUI>().SetLocalText(text);
			sld_Value.value = MoleculeDenominator();
		}
	}

	private float MoleculeDenominator()
	{
		float num = item.value;
		int num2 = -1;
		for (int i = 0; i < Tools.LVL_GRADE.Length; i++)
		{
			if (num - (float)Tools.LVL_GRADE[i] <= 0f)
			{
				num2 = i;
				break;
			}
		}
		if (num2 == -1)
		{
			return 1f;
		}
		if (!InstantiateView.IsZhanDouShuXing(item.attri))
		{
			return num / (float)Tools.LVL_GRADE[num2];
		}
		return num / 300f;
	}
}
