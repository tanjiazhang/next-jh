using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class ItemDetailFabrication : MonoBehaviour
{
	public TextMeshProUGUI _Desc;

	private Item _Item;

	private List<int> list = new List<int>();

	public CanvasGroup[] hideGO;

	private static int m_selectedLink = -1;

	private static Dictionary<TextMeshProUGUI, int> m_selectedLinkDic = new Dictionary<TextMeshProUGUI, int>();

	public void OnInit(Item item)
	{
		if (!Tools.IsStrAvailable(item.GetItemPro().fabricationList))
		{
			this.SetActivate(active: false);
			return;
		}
		this.SetActivate(active: true);
		_Item = item;
		Refresh();
	}

	public void Refresh()
	{
		GetIDList();
		string zhizuo = LocalString.zhizuo;
		string[] array = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = DataManager.UnderLine(DataManager.LinkItem("【" + ItemPrototype.GetNameStr(list[i]) + "】", list[i].ToString()));
		}
		_Desc.SetLocalText(string.Format(LocalString.mainmaterail, zhizuo, string.Join(",", array)));
	}

	private void GetIDList()
	{
		list.Clear();
		string[] array = _Item.GetItemPro().fabricationList.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(int.Parse(array[i]));
		}
	}

	private void LateUpdate()
	{
		CheckTextLink(_Desc);
	}

	public static void CheckTextLink(TextMeshProUGUI textMeshProUGUI)
	{
		int num = TMP_TextUtilities.FindIntersectingLink(textMeshProUGUI, Input.mousePosition, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null);
		if (!m_selectedLinkDic.TryGetValue(textMeshProUGUI, out m_selectedLink))
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
		}
		if ((num == -1 && m_selectedLink != -1) || num != m_selectedLink)
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
			CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.m_TextMeshLinkTip.HideTip();
				commonTipView.HideQuestRewardItem();
			}
		}
		if (num == -1 || num == m_selectedLink)
		{
			return;
		}
		m_selectedLink = num;
		m_selectedLinkDic[textMeshProUGUI] = num;
		TMP_LinkInfo tMP_LinkInfo = textMeshProUGUI.textInfo.linkInfo[num];
		string linkID = tMP_LinkInfo.GetLinkID();
		if (!string.IsNullOrEmpty(linkID))
		{
			string[] array = linkID.Split("|");
			bool flag = false;
			if (array.Length == 1 && (array[0].Contains("NPCID") || array[0].Contains("ITEMID")))
			{
				array = linkID.Split("\r\n");
				flag = true;
			}
			if (array.Length >= 2 || flag)
			{
				string text = array[0];
				if (text.Equals("NPCID"))
				{
					int num2 = int.Parse(array[1]);
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(num2, mbFromUI: true) as NpcEntity;
					Vector3 pos = npcEntity.savePos;
					if (npcEntity.m_UnitController != null)
					{
						pos = npcEntity.m_UnitController.Position;
					}
					CommonTipView commonTipView2 = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
					if (npcEntity != null)
					{
						string posAreaName = MapManager.Instance.GetPosAreaName(pos);
						string text2 = "";
						text2 = (npcEntity.IsDead() ? LocalString.dead : (string.IsNullOrEmpty(posAreaName) ? string.Format(LocalString.location2, (int)pos.x, (int)pos.z) : string.Format(LocalString.location, posAreaName, (int)pos.x, (int)pos.z)));
						commonTipView2.m_TextMeshLinkTip.ShowTip(text2);
					}
					else
					{
						string location = LocalString.location3;
						commonTipView2.m_TextMeshLinkTip.ShowTip(location);
					}
					commonTipView2.m_TextMeshLinkTip.DisableMask();
				}
				else if (text.Equals("ITEMID"))
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(int.Parse(array[1]));
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
					}
				}
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(tMP_LinkInfo.GetLinkID());
		}
	}
}
