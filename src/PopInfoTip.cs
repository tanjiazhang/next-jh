using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopInfoTip : MonoBehaviour
{
	[SerializeField]
	private RectTransform menpaiContent;

	[SerializeField]
	private RectTransform npcContent;

	[SerializeField]
	private Image icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Description;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private TextMeshProUGUI txt_Shili;

	[SerializeField]
	private TextMeshProUGUI txt_Shenfen;

	[SerializeField]
	private TextMeshProUGUI txt_Haogan;

	[SerializeField]
	private TextMeshProUGUI txt_Qingfen;

	[SerializeField]
	private TextMeshProUGUI txt_Jingli;

	[SerializeField]
	private TextMeshProUGUI txt_Xingbie;

	[SerializeField]
	private TextMeshProUGUI txt_Xingqv;

	[SerializeField]
	private Image img_ZhanDouLi;

	[SerializeField]
	private TextMeshProUGUI txt_ZhanDouLi;

	[SerializeField]
	private Sprite[] sp_ZhanDouLi;

	[SerializeField]
	private Image img_JingJie;

	[SerializeField]
	private Sprite[] sp_JingJie;

	[SerializeField]
	private TextMeshProUGUI txt_MenPaiName;

	[SerializeField]
	private Image img_value;

	[SerializeField]
	private TextMeshProUGUI txt_value;

	[SerializeField]
	private Sprite[] sp_value;

	[SerializeField]
	private TextMeshProUGUI txt_Weapon;

	[SerializeField]
	private TextMeshProUGUI txt_MenPaiDes;

	[SerializeField]
	private TextMeshProUGUI txt_Friend;

	[SerializeField]
	private TextMeshProUGUI txt_Enemy;

	[SerializeField]
	private GameObject[] attriList;

	[SerializeField]
	private Button btn_Close;

	private NpcEntity m_Entity;

	public Action closeAction;

	private void Update()
	{
		if (WorldManager.Instance.IsClickEscape())
		{
			OnClickClose();
		}
	}

	private void Awake()
	{
		this.SetActivate(active: false);
		btn_Close.onClick.AddListener(OnClickClose);
	}

	private void OnDisable()
	{
		if (icon.sprite != null)
		{
			Resources.UnloadAsset(icon.sprite);
			icon.sprite = null;
		}
	}

	public void ShowMenPaiInfo(MenPai menpai)
	{
		this.SetActivate(active: true);
		menpaiContent.SetActivate(active: true);
		npcContent.SetActivate(active: false);
		txt_MenPaiName.SetLocalText(menpai.name);
		int npcMenPaiHaoGan = Singleton<MenPaiManager>.Instance.GetNpcMenPaiHaoGan(PlayerController.Instance.guid, menpai.sectid);
		img_value.sprite = sp_value[(npcMenPaiHaoGan < 0) ? 1u : 0u];
		img_value.fillAmount = (float)Mathf.Abs(npcMenPaiHaoGan) / 100f;
		txt_value.SetLocalText(npcMenPaiHaoGan.ToString());
		txt_MenPaiDes.SetLocalText(Stringlang.GetStr(menpai.des));
		txt_Weapon.SetLocalText(Stringlang.GetStr(menpai.weapon));
		List<string> list = new List<string>();
		string[] array = menpai.haoyou.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			MenPai infoById = MenPai.GetInfoById(int.Parse(array[i]));
			list.Add(infoById.name);
		}
		txt_Friend.SetLocalText(string.Join(",", list.ToArray()));
		List<string> list2 = new List<string>();
		string[] array2 = menpai.didui.Split("|");
		for (int j = 0; j < array2.Length; j++)
		{
			MenPai infoById2 = MenPai.GetInfoById(int.Parse(array2[j]));
			list2.Add(infoById2.name);
		}
		txt_Enemy.SetLocalText(string.Join(",", list2.ToArray()));
		for (int k = 0; k < attriList.Length; k++)
		{
			attriList[k].SetActivate(active: false);
		}
		string[] array3 = menpai.attri.Split("|");
		for (int l = 0; l < array3.Length; l++)
		{
			int num = int.Parse(array3[l]);
			attriList[num].SetActivate(active: true);
		}
	}

	public bool onShowRoleInformation(MPEventArgs args)
	{
		this.SetActivate(active: true);
		menpaiContent.SetActivate(active: false);
		npcContent.SetActivate(active: true);
		if (args.Type == MPETypes.ON_RELATIONMAP_ROLEUI_CLICKED)
		{
			int num = (int)args.Params[0];
			if (num > 0)
			{
				ShowInformation(num);
			}
			else
			{
				ShowInformation((string)args.Params[1], (string)args.Params[2], (bool)args.Params[3], (long)args.Params[4], (RELATION_TYPE)args.Params[5]);
			}
		}
		return true;
	}

	public void ShowInformation(int guid)
	{
		NpcEntity npcEntity = (m_Entity = WorldManager.Instance.GetEntity(guid, mbFromUI: true) as NpcEntity);
		bool flag = WorldManager.Instance.IsPlayer(guid);
		string iconName = (flag ? npcEntity.guid.ToString() : npcEntity.GetHeadIcon().ToString());
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		if (iconSprite != null)
		{
			icon.sprite = iconSprite;
		}
		txt_Name.SetLocalText(npcEntity.GetNpcName());
		string empty = string.Empty;
		string text = LocalString.unknown2;
		if (flag)
		{
			empty = Stringlang.GetStr(npcEntity.titleId);
			MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity);
			text = ((npcMenPai.m_MenPaiId == 0) ? LocalString.youxia : LocalStringArray.menpaiNameList[(int)npcMenPai.GetNpcMenPaiMenType(PlayerController.Instance.guid)]);
		}
		else
		{
			empty = Stringlang.GetStr(npcEntity.titleId);
		}
		string text2;
		string text3;
		if (WorldManager.Instance.m_DeadEntityInfoDir.ContainsKey(guid))
		{
			text2 = "0";
			text = npcEntity.GenrePostName_NOS;
			img_JingJie.sprite = sp_JingJie[sp_JingJie.Length - 1];
			text3 = LocalString.unknown2;
		}
		else
		{
			text2 = ((npcEntity.m_AttriManager == null) ? "0" : npcEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi).ToString());
			if (!flag)
			{
				text = npcEntity.GenrePostName_NOS;
			}
			img_JingJie.sprite = sp_JingJie[npcEntity.jingjieGangLevel];
			List<string> list = Gift.NpcFeelItemTypeDes(guid);
			List<string> list2 = Gift.NpcFeelSpecialItemTypeDes(guid);
			string text4 = "";
			if (list.Count > 0 && list2.Count > 0)
			{
				text4 = LocalString.and2;
			}
			string text5 = "";
			if (npcEntity != null)
			{
				int number = (npcEntity.jingjieGangLevel + 2) / 2;
				text5 = string.Format(LocalString.uplevel, Tools.NumberToChinese(number));
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = text5 + list[i];
			}
			text3 = string.Join("、", list) + text4 + string.Join("、", list2);
			if (!Tools.IsStrAvailable(text3))
			{
				text3 = LocalString.unknown2;
			}
		}
		txt_Title.SetLocalText(empty);
		txt_Description.SetLocalText(flag ? DataManager.ParseString(null, (npcEntity as PlayerEntity).m_PlayerPrototype.des) : npcEntity.NpcIntroduce_NOS);
		txt_Haogan.SetLocalText(LocalString.haogan2, RelationShipManager.Instance.GetHaoGanDescription(npcEntity.guid));
		txt_Qingfen.SetLocalText(LocalString.qingfen2, RelationShipManager.Instance.GetQingFenValue(npcEntity.guid));
		txt_Jingli.SetLocalText(LocalString.jingli2, text2);
		txt_Xingbie.SetLocalText(LocalString.gender, npcEntity.IsMale() ? LocalString.male : LocalString.female);
		txt_Shili.SetLocalText(LocalString.shili2, npcEntity.SectNameExpect0_NOS);
		txt_Shenfen.SetLocalText(LocalString.shenfen, text);
		SetShenfenText(guid);
		txt_Xingqv.SetLocalText(LocalString.interest, text3);
		ExUtils.SetUIGray(icon.gameObject, npcEntity.IsDead());
	}

	public void ShowInformation(string name, string description, bool isdead, long ownedGuid, RELATION_TYPE relationType)
	{
		txt_Title.SetLocalText("");
		txt_Name.SetLocalText(name);
		txt_Haogan.SetLocalText(LocalString.haogan4);
		txt_Qingfen.SetLocalText(LocalString.qingfen2, 0);
		txt_Shenfen.SetLocalText(LocalString.shenfen2);
		img_JingJie.sprite = sp_JingJie[sp_JingJie.Length - 1];
		txt_Shili.SetLocalText(LocalString.shili3);
		txt_Jingli.SetLocalText(LocalString.jingli2, isdead ? "0" : "100");
		txt_Description.SetLocalText(description);
		string text = "";
		txt_Xingqv.SetLocalText(LocalString.interest2);
		text = ((!Tools.HasAttribute(NpcPrototypeBase.GetNpcPrototypeBase(int.Parse(RandomHeadIcon.GetInfoById(RelationShipManager.Instance.m_RandomRelationShip[ownedGuid].m_HeadIconId[(int)relationType]).headicon)).type, 8)) ? LocalString.male : LocalString.female);
		txt_Xingbie.SetLocalText(LocalString.gender, text);
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, RelationShipManager.Instance.GetRandomRelationShipHeadIcon(ownedGuid, relationType));
		if (iconSprite != null)
		{
			icon.sprite = iconSprite;
		}
		ExUtils.SetUIGray(icon.gameObject, isdead);
	}

	private string GetMilitaryDes()
	{
		string text = "";
		float zhanLi = m_Entity.GetZhanLi();
		float zhanLi2 = WorldManager.Instance.m_PlayerEntity.GetZhanLi();
		float num = zhanLi / zhanLi2;
		if (num <= 1f)
		{
			if ((double)num >= 0.9)
			{
				text = LocalString.xiangdang;
				img_ZhanDouLi.sprite = sp_ZhanDouLi[0];
			}
			else if ((double)num >= 0.7)
			{
				text = LocalString.caiduan;
				img_ZhanDouLi.sprite = sp_ZhanDouLi[2];
			}
			else
			{
				text = LocalString.ruo;
				img_ZhanDouLi.sprite = sp_ZhanDouLi[1];
			}
		}
		else if ((double)num <= 1.1)
		{
			text = LocalString.xiangdang;
			img_ZhanDouLi.sprite = sp_ZhanDouLi[0];
		}
		else if ((double)num <= 1.3)
		{
			text = LocalString.shencang;
			img_ZhanDouLi.sprite = sp_ZhanDouLi[3];
		}
		else
		{
			text = LocalString.lidi;
			img_ZhanDouLi.sprite = sp_ZhanDouLi[4];
		}
		return text;
	}

	private void SetShenfenText(int guid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid, mbFromUI: true) as NpcEntity;
		if (npcEntity.sectid <= 0)
		{
			return;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity);
		if (npcMenPai != null)
		{
			string text = "";
			switch (npcMenPai.GetNpcMenPaiMenType(npcEntity.guid))
			{
			case MenPaiMenType.外门:
				text += LocalString.waimen;
				break;
			case MenPaiMenType.内门:
				text += LocalString.neimen;
				break;
			case MenPaiMenType.关门:
				text += LocalString.guanmen;
				break;
			case MenPaiMenType.亲传:
				text += LocalString.qinchuan;
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				txt_Shenfen.SetLocalText(LocalString.shenfen, text);
			}
		}
	}

	public void OnClickClose()
	{
		this.SetActivate(active: false);
		UnityEngine.Object.Destroy(base.gameObject);
		closeAction?.Invoke();
	}
}
