using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiDetailConditionItem : MonoBehaviour
{
	public Image img_Icon;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_State;

	public void InitItem(int nodeId)
	{
		base.gameObject.SetActive(value: true);
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		bool flag = false;
		string text = string.Empty;
		switch ((JingMaiBigType)infoById.type)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
			if (infoById.group % 100 == 0)
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			if (infoById.group % 100 == 8)
			{
				text = LocalString.active8jingmais2;
			}
			else
			{
				JingMai_node infoById2 = JingMai_node.GetInfoById(infoById.prevId);
				text = ((infoById2 == null) ? "" : Stringlang.GetStr(infoById2.nameId));
			}
			flag = JingMaiGraphViewNew.Instance.IsNodeCanActive(nodeId);
			break;
		case JingMaiBigType.JINGMAI_WUZANG:
			text = LocalString.active8jingmais3;
			flag = JingMaiGraphViewNew.Instance.IsNodeCanActive(nodeId);
			break;
		}
		txt_Name.SetLocalText(text);
		ColorUtility.TryParseHtmlString(flag ? "#79BE6E" : "#CD4948", out var color);
		txt_State.SetLocalText(flag ? LocalString.yitong2 : LocalString.weitong2);
		txt_State.color = color;
	}
}
