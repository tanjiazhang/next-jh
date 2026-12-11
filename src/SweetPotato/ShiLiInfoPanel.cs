using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ShiLiInfoPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_GuiMo;

	public TextMeshProUGUI txt_ZhuShou;

	public Image img_ZhuShou;

	public TextMeshProUGUI[] txt_BuDui;

	public Image fill_ShiQi;

	public TextMeshProUGUI[] txt_DengJi;

	public Image[] fill_DengJi;

	public TextMeshProUGUI[] txt_ZiYuan;

	[Header("特产")]
	public UIItemGrid grid_TeChan;

	[Header("特色")]
	public Transform layout_TeSe;

	public GameObject go_TeSe;

	private List<ShiLiTeSeItem> m_TeSeItems = new List<ShiLiTeSeItem>();

	public GameObject lockTip;

	public MenPaiEntity menPai;

	private void Awake()
	{
		m_TeSeItems = layout_TeSe.GetComponentsInChildren<ShiLiTeSeItem>().ToList();
	}

	public void OpenPanel(MapShiLiItem data)
	{
		base.gameObject.SetActive(value: true);
		menPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(data.shiLiId);
		txt_Name.SetLocalText(data.name);
		RefreshPanel();
		lockTip.SetActivate(active: false);
	}

	public void RefreshPanel()
	{
		if (menPai == null)
		{
			return;
		}
		MenPaiAttriManager attriManager = menPai.AttriManager;
		MenPaiBuildProtype curBuildInfo = menPai.GetCurBuildInfo(MenPaiBuildType.城池);
		string text = string.Empty;
		if (curBuildInfo.level == 1)
		{
			text = LocalString.verysmall;
		}
		else if (curBuildInfo.level == 2)
		{
			text = LocalString.small;
		}
		else if (curBuildInfo.level == 3)
		{
			text = LocalString.middle;
		}
		else if (curBuildInfo.level == 4)
		{
			text = LocalString.big;
		}
		else if (curBuildInfo.level == 5)
		{
			text = LocalString.huge;
		}
		txt_GuiMo.SetLocalText(text);
		if (!(WorldManager.Instance.GetEntity(menPai.GetTopWorkNpc()) is NpcEntity npcEntity))
		{
			txt_ZhuShou.SetLocalText(LocalString.zanwu);
		}
		else
		{
			txt_ZhuShou.SetLocalText(npcEntity.GetNpcName());
			if (WorldManager.Instance.IsPlayer(npcEntity.guid))
			{
				img_ZhuShou.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.guid.ToString());
			}
			else
			{
				img_ZhuShou.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			}
			img_ZhuShou.SetNativeSize();
		}
		txt_BuDui[0].SetLocalText("100");
		fill_ShiQi.fillAmount = 1f;
		txt_BuDui[1].SetLocalText(menPai.SoldierManager.TeamCount.ToString());
		txt_BuDui[2].SetLocalText($"{attriManager.GetCurAttri(MenPaiAttriType.门人)}/{attriManager.GetMaxAttri(MenPaiAttriType.门人)}");
		txt_BuDui[3].SetActivate(active: false);
		txt_BuDui[4].SetLocalText(attriManager.GetCurAttri(MenPaiAttriType.人数).ToString());
		txt_DengJi[0].SetLocalText(LocalString.level4, attriManager.GetCurLevelByType(MenPaiAttriType.商业).ToString());
		fill_DengJi[0].fillAmount = (float)attriManager.GetCurAttri(MenPaiAttriType.商业) / (float)attriManager.GetCurMaxValueByType(MenPaiAttriType.商业);
		txt_DengJi[1].SetLocalText(LocalString.level4, attriManager.GetCurLevelByType(MenPaiAttriType.农业).ToString());
		fill_DengJi[1].fillAmount = (float)attriManager.GetCurAttri(MenPaiAttriType.农业) / (float)attriManager.GetCurMaxValueByType(MenPaiAttriType.农业);
		txt_DengJi[2].SetLocalText(LocalString.level4, attriManager.GetCurLevelByType(MenPaiAttriType.矿业).ToString());
		fill_DengJi[2].fillAmount = (float)attriManager.GetCurAttri(MenPaiAttriType.矿业) / (float)attriManager.GetCurMaxValueByType(MenPaiAttriType.矿业);
		txt_DengJi[3].SetLocalText(LocalString.level4, attriManager.GetCurLevelByType(MenPaiAttriType.名声).ToString());
		fill_DengJi[3].fillAmount = (float)attriManager.GetCurAttri(MenPaiAttriType.名声) / (float)attriManager.GetCurMaxValueByType(MenPaiAttriType.名声);
		txt_DengJi[4].SetLocalText(LocalString.level4, attriManager.GetCurLevelByType(MenPaiAttriType.繁荣).ToString());
		fill_DengJi[4].fillAmount = (float)attriManager.GetCurAttri(MenPaiAttriType.繁荣) / (float)attriManager.GetCurMaxValueByType(MenPaiAttriType.繁荣);
		ShowTeChan();
		ShowTeSe();
	}

	private void ShowTeChan()
	{
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		BuildPrototype buildPrototype = null;
		foreach (BuildEntity value in menPai._BuildEntityDir.Values)
		{
			buildPrototype = BuildPrototype.GetInfoById(value.infoId);
			if (buildPrototype != null && buildPrototype.ouputtype == 1)
			{
				if (dictionary.ContainsKey(buildPrototype.misvalue1))
				{
					dictionary[buildPrototype.misvalue1] += buildPrototype.misvalue2;
				}
				else
				{
					dictionary[buildPrototype.misvalue1] = buildPrototype.misvalue2;
				}
			}
		}
		List<UIItemData> list = new List<UIItemData>();
		ShiLiTeChanItemData shiLiTeChanItemData = null;
		foreach (KeyValuePair<long, int> item in dictionary)
		{
			shiLiTeChanItemData = new ShiLiTeChanItemData();
			shiLiTeChanItemData.itemId = item.Key;
			shiLiTeChanItemData.count = item.Value;
			list.Add(shiLiTeChanItemData);
		}
		grid_TeChan.DataProvider = list;
	}

	private void ShowTeSe()
	{
		foreach (ShiLiTeSeItem teSeItem in m_TeSeItems)
		{
			teSeItem.SetActivate(active: false);
		}
		if (menPai.MainMenPai != null && menPai.MainMenPai.m_MenPaiId != menPai.m_MenPaiId)
		{
			go_TeSe.SetActive(value: false);
			return;
		}
		go_TeSe.SetActive(value: true);
		BuildPrototype buildPrototype = null;
		string empty = string.Empty;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (BuildEntity value in menPai._BuildEntityDir.Values)
		{
			buildPrototype = BuildPrototype.GetInfoById(value.infoId);
			if (buildPrototype != null && buildPrototype.group == 10)
			{
				empty = Stringlang.GetStr(buildPrototype.name).Split("-")[^1];
				if (dictionary.ContainsKey(empty))
				{
					dictionary[empty]++;
				}
				else
				{
					dictionary[empty] = 1;
				}
			}
		}
		int num = dictionary.Count - m_TeSeItems.Count;
		if (num > 0)
		{
			GameObject original = layout_TeSe.GetChild(0).gameObject;
			ShiLiTeSeItem shiLiTeSeItem = null;
			for (int i = 0; i < num; i++)
			{
				shiLiTeSeItem = Object.Instantiate(original, layout_TeSe).GetComponent<ShiLiTeSeItem>();
				m_TeSeItems.Add(shiLiTeSeItem);
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			m_TeSeItems[num2].InitItem(item.Key, item.Value);
			num2++;
		}
	}

	public void ClosePanel()
	{
		menPai = null;
		base.gameObject.SetActivate(active: false);
	}
}
