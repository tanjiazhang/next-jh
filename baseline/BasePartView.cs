using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasePartView : MonoBehaviour
{
	public Toggle[] toggles;

	public Transform tianfuContent;

	public List<Transform> panels;

	public UIItemGrid itemGrid;

	public GameObject[] gos_BG;

	public TextMeshProUGUI[] txt_NameAndDes;

	private static int[] currentAttri;

	[SerializeField]
	private GameObject go_Detail;

	private void Start()
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnToggleClicked);
		}
	}

	private void OnToggleClicked(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				switch (i)
				{
				case 0:
					OnClickJianJie(panels[0].gameObject);
					break;
				case 1:
					OnClickShuXing(panels[1].gameObject);
					break;
				case 2:
					currentAttri = InstantiateView.GetAttris(0, 0);
					InstantiateUI();
					break;
				case 3:
					currentAttri = InstantiateView.GetAttris(0, 1);
					InstantiateUI();
					break;
				case 4:
					currentAttri = InstantiateView.GetAttris(0, 2);
					InstantiateUI();
					break;
				case 5:
					currentAttri = InstantiateView.GetAttris(1, 0);
					InstantiateUI();
					break;
				case 6:
					currentAttri = InstantiateView.GetAttris(1, 1);
					InstantiateUI();
					break;
				case 7:
					currentAttri = InstantiateView.GetAttris(1, 2);
					InstantiateUI();
					break;
				}
			}
		}
		go_Detail.SetActive(value: false);
	}

	public void Open()
	{
		ShowTalent();
		toggles[0].onValueChanged.Invoke(arg0: true);
		OnClickJianJie(panels[0].gameObject);
	}

	private void InstantiateUI()
	{
		if (currentAttri == null)
		{
			return;
		}
		foreach (Transform panel in panels)
		{
			panel.gameObject.SetActive(value: false);
		}
		panels[panels.Count - 1].gameObject.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < currentAttri.Length; i++)
		{
			CharacterAttriItem characterAttriItem = new CharacterAttriItem();
			characterAttriItem.attri = currentAttri[i];
			characterAttriItem.name = LocalStringArray.m_AttrName[currentAttri[i]];
			characterAttriItem.value = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult((AttriType)currentAttri[i]);
			list.Add(characterAttriItem);
		}
		itemGrid.DataProvider = list;
	}

	public void OnClickJianJie(GameObject openpanel)
	{
		foreach (Transform panel in panels)
		{
			panel.gameObject.SetActive(value: false);
		}
		openpanel.SetActive(value: true);
		Transform obj = openpanel.transform.Find("Viewport/Content");
		obj.Find("name").GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.name + WorldManager.Instance.m_PlayerEntity.m_name);
		obj.Find("title").GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.chenghao + Stringlang.GetStr(WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.titleId));
		obj.Find("menpai").GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.menpai + WorldManager.Instance.m_PlayerEntity.m_GangName);
		obj.Find("introduce").GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.jianjie + Stringlang.GetStr(WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.des));
	}

	public void OnClickShuXing(GameObject openpanel)
	{
		foreach (Transform panel in panels)
		{
			panel.gameObject.SetActive(value: false);
		}
		openpanel.SetActive(value: true);
		openpanel.transform.Find("layout1/waigong").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WaiAttack).ToString());
		openpanel.transform.Find("layout1/waifang").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WaiDefence).ToString());
		openpanel.transform.Find("layout1/neigong").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NeiAttack).ToString());
		openpanel.transform.Find("layout1/neifang").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NeiDefence).ToString());
		openpanel.transform.Find("layout1/minzhong").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Hit).ToString());
		openpanel.transform.Find("layout1/shanbi").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Dodge).ToString());
		openpanel.transform.Find("layout1/yaohai").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.YaoHai).ToString());
		openpanel.transform.Find("layout1/huajie").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HuaJie).ToString());
		openpanel.transform.Find("layout1/zhuxin").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.ZhuXin).ToString());
		openpanel.transform.Find("layout1/yuxin").GetComponentInChildren<TextMeshProUGUI>().SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.YuXin).ToString());
	}

	public void ShowTianFu(bool ison)
	{
		tianfuContent.gameObject.SetActive(ison);
	}

	public void HideTianFu(bool ison)
	{
		tianfuContent.gameObject.SetActive(ison);
	}

	private void ShowTalent()
	{
		List<int> npcTalents = WorldManager.Instance.m_PlayerEntity.GetNpcTalents();
		for (int i = 0; i < 3; i++)
		{
			Talentprotype talentprotype = null;
			if (i < npcTalents?.Count)
			{
				talentprotype = Talentprotype.GetInfoById(npcTalents[i]);
			}
			if (talentprotype != null)
			{
				ExUtils.SetUIGray(gos_BG[i], isGrey: false);
				txt_NameAndDes[i].SetLocalText(Stringlang.GetStr(talentprotype.name));
				txt_NameAndDes[i + 3].SetLocalText(Stringlang.GetStr(talentprotype.desc));
			}
			else
			{
				ExUtils.SetUIGray(gos_BG[i]);
				txt_NameAndDes[i].SetLocalText(LocalString.weijihuo);
				txt_NameAndDes[i + 3].SetLocalText(string.Empty);
			}
		}
	}
}
