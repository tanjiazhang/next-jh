using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleInformation : MonoBehaviour
{
	private NpcEntity entity;

	private Button talentBtn;

	private Button talentMaskBtn;

	private Image portrait;

	private Image desImage;

	private TextMeshProUGUI nameText;

	private TextMeshProUGUI titleText;

	private TextMeshProUGUI weaponText;

	public TextMeshProUGUI haoganText;

	private TextMeshProUGUI qingfenText;

	private TextMeshProUGUI shiliText;

	private TextMeshProUGUI jingliText;

	private TextMeshProUGUI shenfenText;

	private TextMeshProUGUI otherText;

	private TextMeshProUGUI desText;

	private TextMeshProUGUI[] talentTexts;

	private TextMeshProUGUI[] talentDetailTitleTexts;

	private TextMeshProUGUI[] talentDetailDesTexts;

	public TextMeshProUGUI xingbieText;

	public TextMeshProUGUI xingqvText;

	public RectTransform m_LiuPaiBtn;

	public Image m_LiuPaiSkillIcon;

	public TextMeshProUGUI m_LiuPaiSkillName;

	public RectTransform m_LiuPaiMask;

	public TextMeshProUGUI m_SkillName;

	public TextMeshProUGUI m_SkillDes;

	public RectTransform m_TalentText;

	private NpcEntity m_Entity;

	private bool m_FromBag;

	public Sprite[] otherSp;

	public Sprite[] jingjieSp;

	public Image otherImg;

	public Image jingjieImg;

	public GameObject chenghaoLine;

	public GameObject destitle;

	public GameObject menpaiTalentRoot;

	public TextMeshProUGUI[] menpaiTalentTextList;

	public Button btn_MenPaiTalent;

	private void Awake()
	{
		portrait = base.transform.GetChildComponentRecursively<Image>("Portrait");
		desImage = base.transform.GetChildComponentRecursively<Image>("DesImage");
		nameText = base.transform.GetChildComponentRecursively<Transform>("Name").GetComponentInChildren<TextMeshProUGUI>();
		titleText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Title");
		weaponText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("WeaponDes");
		haoganText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("HaoGan");
		qingfenText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("QingFen");
		shenfenText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("ShenFen");
		jingliText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("JingLi");
		shiliText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("ShiLi");
		otherText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Other");
		desText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Des");
		otherImg = base.transform.GetChildComponentRecursively<Image>("OtherBG");
		talentTexts = base.transform.GetChildComponentRecursively<Transform>("Talent").GetComponentsInChildren<TextMeshProUGUI>();
		talentBtn = base.transform.GetChildComponentRecursively<Button>("Talent");
		talentBtn.onClick.RemoveAllListeners();
		talentBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			talentMaskBtn.SetActivate(!talentMaskBtn.gameObject.activeSelf);
			RefreshTalent(entity);
		});
		talentMaskBtn = base.transform.GetChildComponentRecursively<Button>("TalentMask");
		talentMaskBtn.SetActivate(active: false);
		talentMaskBtn.onClick.RemoveAllListeners();
		talentMaskBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			talentMaskBtn.SetActivate(active: false);
		});
		btn_MenPaiTalent.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			talentMaskBtn.SetActivate(!talentMaskBtn.gameObject.activeSelf);
			RefreshTalentFromMenPai(entity);
		});
		talentDetailTitleTexts = new TextMeshProUGUI[3];
		talentDetailDesTexts = new TextMeshProUGUI[3];
		for (int num = 0; num < talentDetailTitleTexts.Length; num++)
		{
			Transform childComponentRecursively = talentMaskBtn.transform.GetChildComponentRecursively<Transform>($"Talent{num}");
			talentDetailTitleTexts[num] = childComponentRecursively.GetChild(0).GetComponent<TextMeshProUGUI>();
			talentDetailDesTexts[num] = childComponentRecursively.GetChild(1).GetComponent<TextMeshProUGUI>();
		}
		m_LiuPaiMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			m_LiuPaiMask.SetActivate(active: false);
		};
		Button orAddComponent = m_LiuPaiBtn.GetOrAddComponent<Button>();
		orAddComponent.onClick.RemoveAllListeners();
		orAddComponent.onClick.AddListener(delegate
		{
			ShowLiuPaiSkillInfo();
		});
		m_LiuPaiMask.SetActivate(active: false);
		m_LiuPaiBtn.SetActivate(active: true);
		menpaiTalentRoot.SetActivate(active: false);
	}

	private void ShowLiuPaiSkillInfo()
	{
		if (m_Entity != null && m_Entity.IsChongWu())
		{
			return;
		}
		m_LiuPaiMask.SetActivate(active: false);
		m_LiuPaiMask.SetActivate(active: false);
		m_LiuPaiBtn.SetActivate(active: true);
		if (m_Entity != null)
		{
			NpcSpellContainer npcSpellContainer = m_Entity.GetNpcSpellContainer();
			if (npcSpellContainer != null)
			{
				m_LiuPaiMask.SetActivate(active: true);
				m_SkillName.SetLocalText(Stringlang.GetStr(npcSpellContainer.name));
				m_SkillDes.SetLocalText(Stringlang.GetStr(npcSpellContainer.desc));
			}
		}
	}

	private void OnEnable()
	{
		talentMaskBtn.SetActivate(active: false);
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onShowRoleInformation));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onShowRoleInformation));
		}
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onShowRoleInformation));
		}
	}

	private bool onShowRoleInformation(MPEventArgs args)
	{
		if (args.Type == MPETypes.ON_RELATIONMAP_ROLEUI_CLICKED)
		{
			int num = (int)args.Params[0];
			if (num > 0)
			{
				ShowInformation(num);
			}
			else
			{
				ShowInformation((string)args.Params[1], (string)args.Params[2], (bool)args.Params[3], (int)args.Params[4], (RELATION_TYPE)args.Params[5]);
			}
		}
		return true;
	}

	public void ShowInformation(long guid, bool fromBag = false)
	{
		entity = WorldManager.Instance.GetEntity(guid, mbFromUI: true) as NpcEntity;
		m_FromBag = fromBag;
		m_Entity = entity;
		bool flag = WorldManager.Instance.IsPlayer(guid);
		nameText.SetLocalText(entity.GetNpcName());
		string empty = string.Empty;
		string text = "";
		if (flag)
		{
			empty = Stringlang.GetStr(entity.titleId);
			shenfenText.SetLocalText(LocalString.shenfen, string.IsNullOrEmpty(entity.GenrePostName_NOS) ? LocalString.youxia : entity.GenrePostName_NOS);
			SetShenfenText(guid);
			text = (entity.IsMale() ? LocalString.male : LocalString.female);
			jingliText.SetLocalText(LocalString.jingli2, entity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi));
			xingbieText.SetLocalText(LocalString.gender, text);
			shiliText.SetLocalText(LocalString.shili2, entity.SectNameExpect0_NOS);
		}
		else
		{
			long titleId = entity.m_NpcPrototype.titleId;
			if (titleId > 0)
			{
				empty = Stringlang.GetStr(titleId);
				chenghaoLine.transform.localPosition = new Vector3(-(175 + empty.Length * 25), chenghaoLine.transform.localPosition.y, chenghaoLine.transform.localPosition.z);
			}
			else
			{
				empty = "";
				chenghaoLine.SetActivate(active: false);
			}
		}
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) != null)
		{
			fromBag = true;
		}
		titleText.SetActivate(active: true);
		titleText.SetLocalText($"{empty}");
		if (weaponText != null)
		{
			if (entity.m_itemStorage != null)
			{
				weaponText.SetLocalText($"{entity.m_itemStorage.GetWeaponDes()}");
			}
			else if (WorldManager.Instance.m_DeadEntityInfoDir.ContainsKey(guid))
			{
				weaponText.SetLocalText($"{WorldManager.Instance.m_DeadEntityInfoDir[guid].weapondes}");
			}
		}
		if (!flag)
		{
			if (WorldManager.Instance.m_DeadEntityInfoDir.ContainsKey(guid))
			{
				haoganText.SetLocalText(LocalString.haogan2, RelationShipManager.Instance.GetHaoGanDescription(entity.guid));
				qingfenText.SetLocalText(LocalString.qingfen2, RelationShipManager.Instance.GetQingFenValue(entity.guid));
				jingliText.SetLocalText(LocalString.jingli2, 0);
				shenfenText.SetLocalText(LocalString.shenfen, string.IsNullOrEmpty(entity.GenrePostName_NOS) ? LocalString.unknown2 : entity.GenrePostName_NOS);
				SetShenfenText(guid);
				if (jingjieImg != null)
				{
					jingjieImg.sprite = jingjieSp[0];
				}
				shiliText.SetLocalText(string.Format(LocalString.shili2, entity.SectNameExpect0_NOS));
				text = ((!entity.IsChongWu()) ? (entity.IsMale() ? LocalString.male : LocalString.female) : (entity.IsMale() ? LocalString.male2 : LocalString.female2));
				xingbieText.SetLocalText(LocalString.gender, text);
				xingqvText.SetLocalText(LocalString.interest2);
			}
			else
			{
				haoganText.SetLocalText(LocalString.haogan2, RelationShipManager.Instance.GetHaoGanDescription(entity.guid));
				qingfenText.SetLocalText(LocalString.qingfen2, RelationShipManager.Instance.GetQingFenValue(entity.guid));
				jingliText.SetLocalText(LocalString.jingli2, entity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi));
				shenfenText.SetLocalText(LocalString.shenfen, string.IsNullOrEmpty(entity.GenrePostName_NOS) ? LocalString.unknown2 : entity.GenrePostName_NOS);
				SetShenfenText(guid);
				jingjieImg.sprite = jingjieSp[Math.Clamp(m_Entity.jingjieGangLevel, 0, jingjieSp.Length - 1)];
				shiliText.SetLocalText(LocalString.shili2, entity.SectNameExpect0_NOS);
				text = "";
				if (entity.IsChongWu())
				{
					text = (entity.IsMale() ? LocalString.male2 : LocalString.female2);
					xingqvText.SetActivate(active: false);
					destitle.SetActivate(active: false);
				}
				else
				{
					text = (entity.IsMale() ? LocalString.male : LocalString.female);
					xingqvText.SetActivate(active: true);
					destitle.SetActivate(active: true);
				}
				xingbieText.SetLocalText(LocalString.gender, text);
				List<string> list = Gift.NpcFeelItemTypeDes(guid);
				List<string> list2 = Gift.NpcFeelSpecialItemTypeDes(guid);
				string text2 = "";
				if (list2.Count > 0)
				{
					text2 = LocalString.and2;
				}
				string text3 = "";
				if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
				{
					int number = (npcEntity.jingjieGangLevel + 2) / 2;
					text3 = string.Format(LocalString.uplevel, Tools.NumberToChinese(number));
				}
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = text3 + list[i];
				}
				string text4 = string.Join("、", list) + text2 + string.Join("、", list2);
				if (!Tools.IsStrAvailable(text4))
				{
					text4 = LocalString.unknown2;
				}
				xingqvText.SetLocalText(LocalString.interest, text4);
			}
		}
		m_LiuPaiBtn.SetActivate(!flag);
		weaponText.SetActivate(!flag && !entity.IsChongWu());
		haoganText.SetActivate(!flag);
		qingfenText.SetActivate(!flag);
		xingqvText.SetActivate(!flag && !entity.IsChongWu());
		otherText.SetActivate(!flag && !entity.IsChongWu());
		otherImg.SetActivate(!flag && !entity.IsChongWu());
		desText.SetLocalText(flag ? DataManager.ParseString(null, (entity as PlayerEntity).m_PlayerPrototype.des) : entity.NpcIntroduce_NOS);
		desImage.SetActivate(active: false);
		desImage.sprite = GetNpcDesSprite(entity.guid);
		string iconName = (flag ? entity.guid.ToString() : entity.GetHeadIcon().ToString());
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		if (iconSprite != null)
		{
			portrait.sprite = iconSprite;
		}
		ExUtils.SetUIGray(portrait.gameObject, entity.IsDead());
		RefreshMenPaiTalent(entity);
		RefreshTalentFromMenPai(entity);
		RefreshTalent(entity);
		m_LiuPaiSkillIcon.SetActivate(active: false);
		m_LiuPaiSkillName.SetLocalText("");
		if (!entity.IsChongWu())
		{
			NpcSpellContainer npcSpellContainer = entity.GetNpcSpellContainer();
			if (npcSpellContainer != null)
			{
				m_LiuPaiSkillIcon.SetActivate(active: true);
				m_LiuPaiBtn.SetActivate(active: true);
				m_LiuPaiSkillName.SetLocalText(Stringlang.GetStr(npcSpellContainer.name));
				m_LiuPaiSkillIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, npcSpellContainer.icon);
			}
		}
	}

	private void RefreshTalent(NpcEntity entity)
	{
		List<int> npcTalents = entity.GetNpcTalents();
		talentBtn.SetActivate(active: true);
		talentBtn.transform.parent.SetActivate(active: true);
		if (npcTalents == null || npcTalents.Count != 0)
		{
			talentBtn.interactable = true;
			for (int i = 0; i < talentTexts.Length; i++)
			{
				if (npcTalents == null)
				{
					talentTexts[i].transform.parent.SetActivate(active: false);
					talentTexts[i].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: false);
					talentDetailTitleTexts[i].transform.parent.SetActivate(active: false);
					continue;
				}
				talentTexts[i].transform.parent.SetActivate(i < npcTalents.Count);
				talentTexts[i].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: true);
				talentDetailTitleTexts[i].transform.parent.SetActivate(i < npcTalents.Count);
				if (i < npcTalents.Count)
				{
					talentTexts[i].SetLocalText($"<color={Tools.GetQualityColor(Talentprotype.GetInfoById(npcTalents[i]).quality)}>{Talentprotype.GetName(npcTalents[i])}</color>");
					talentDetailTitleTexts[i].SetActivate(active: true);
					talentDetailTitleTexts[i].SetLocalText(talentTexts[i].text);
					talentDetailDesTexts[i].SetLocalText(DataManager.GetOrigStringLangByStr(Talentprotype.GetDesc(npcTalents[i])));
					LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].GetComponent<RectTransform>());
					LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].transform.parent.GetComponent<RectTransform>());
					LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].transform.parent.parent.GetComponent<RectTransform>());
				}
			}
		}
		else
		{
			for (int j = 1; j < talentTexts.Length; j++)
			{
				talentTexts[j].SetActivate(active: false);
				talentTexts[j].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: false);
			}
			talentBtn.interactable = false;
			talentTexts[0].transform.parent.SetActivate(active: true);
			talentTexts[0].SetLocalText(LocalString.WU);
			talentTexts[0].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: false);
		}
	}

	private void RefreshTalentFromMenPai(NpcEntity entity)
	{
		List<MenPaiTalent> npcMenPaiTalents = entity.GetNpcMenPaiTalents();
		if (npcMenPaiTalents.Count == 0)
		{
			return;
		}
		for (int i = 0; i < menpaiTalentTextList.Length; i++)
		{
			talentDetailTitleTexts[i].transform.parent.SetActivate(i < npcMenPaiTalents.Count);
			if (i < npcMenPaiTalents.Count)
			{
				menpaiTalentTextList[i].SetLocalText($"<color={Tools.GetQualityColor(npcMenPaiTalents[i].quality)}>{Stringlang.GetStr(npcMenPaiTalents[i].name)}</color>");
				talentDetailTitleTexts[i].SetActivate(active: true);
				talentDetailTitleTexts[i].SetLocalText(menpaiTalentTextList[i].text);
				talentDetailDesTexts[i].SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(npcMenPaiTalents[i].des)));
				LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].GetComponent<RectTransform>());
				LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].transform.parent.GetComponent<RectTransform>());
				LayoutRebuilder.ForceRebuildLayoutImmediate(talentDetailTitleTexts[i].transform.parent.parent.GetComponent<RectTransform>());
			}
		}
	}

	private void RefreshMenPaiTalent(NpcEntity entity)
	{
		List<MenPaiTalent> npcMenPaiTalents = entity.GetNpcMenPaiTalents();
		if (npcMenPaiTalents.Count > 0)
		{
			menpaiTalentRoot.SetActivate(active: true);
			for (int i = 0; i < menpaiTalentTextList.Length; i++)
			{
				menpaiTalentTextList[i].SetActivate(active: false);
			}
			for (int j = 0; j < npcMenPaiTalents.Count; j++)
			{
				menpaiTalentTextList[j].SetActivate(active: true);
				menpaiTalentTextList[j].SetLocalText(Stringlang.GetStr(npcMenPaiTalents[j].name));
			}
		}
		else
		{
			menpaiTalentRoot.SetActivate(active: false);
		}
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
				return LocalString.xiangdang;
			}
			if ((double)num >= 0.7)
			{
				return LocalString.caiduan;
			}
			return LocalString.ruo;
		}
		if ((double)num <= 1.1)
		{
			return LocalString.xiangdang;
		}
		if ((double)num <= 1.3)
		{
			return LocalString.shencang;
		}
		return LocalString.lidi;
	}

	private void CloseSkillInfo()
	{
		m_LiuPaiSkillName.SetLocalText("");
		m_LiuPaiSkillIcon.SetActivate(active: false);
		for (int i = 1; i < talentTexts.Length; i++)
		{
			talentTexts[i].transform.parent.SetActivate(active: false);
			talentTexts[i].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: false);
		}
		talentBtn.interactable = false;
		talentTexts[0].transform.parent.SetActivate(active: true);
		talentTexts[0].SetLocalText(LocalString.WU);
		talentTexts[0].transform.parent.FindChildCustom<Image>("Image (1)").SetActivate(active: false);
	}

	public void ShowInformation(string name, string description, bool isdead, int ownedGuid, RELATION_TYPE relationType)
	{
		nameText.SetLocalText(name);
		weaponText.SetLocalText(LocalString.attriName_boji);
		haoganText.SetLocalText(LocalString.haogan4);
		qingfenText.SetLocalText(LocalString.qingfen2, 0);
		shenfenText.SetLocalText(LocalString.shenfen2);
		if (jingjieImg != null)
		{
			jingjieImg.sprite = jingjieSp[0];
		}
		shiliText.SetLocalText(LocalString.shili3);
		jingliText.SetLocalText(LocalString.jingli2, isdead ? "0" : "100");
		desText.SetLocalText(description);
		desImage.sprite = GetNpcDesSprite(0L);
		string text = "";
		xingqvText.SetLocalText(LocalString.interest2);
		text = ((!Tools.HasAttribute(NpcPrototypeBase.GetNpcPrototypeBase(int.Parse(RandomHeadIcon.GetInfoById(RelationShipManager.Instance.m_RandomRelationShip[ownedGuid].m_HeadIconId[(int)relationType]).headicon)).type, 8)) ? LocalString.male : LocalString.female);
		xingbieText.SetLocalText(LocalString.gender, text);
		CloseSkillInfo();
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, RelationShipManager.Instance.GetRandomRelationShipHeadIcon(ownedGuid, relationType));
		if (iconSprite != null)
		{
			portrait.sprite = iconSprite;
		}
		ExUtils.SetUIGray(portrait.gameObject, isdead);
	}

	public static Sprite GetNpcDesSprite(long guid)
	{
		if (WorldManager.Instance.IsPlayer(guid))
		{
			return null;
		}
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return Tools.GetIconSprite(IconType.IT_NPCDes, "1");
		}
		return Tools.GetIconSprite(IconType.IT_NPCDes, ((int)npcEntity.GetShengFen()).ToString());
	}

	private void SetShenfenText(long guid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid, mbFromUI: true) as NpcEntity;
		if (npcEntity.sectid <= 0)
		{
			return;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity);
		if (npcMenPai != null && npcMenPai.m_MenPaiProptype.country > 0)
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
				shenfenText.SetLocalText(LocalString.shenfen, text);
			}
		}
	}
}
