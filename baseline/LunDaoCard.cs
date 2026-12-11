using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Serializable]
public class LunDaoCard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public LunDaoMainView m_MainView;

	public LunDaoBattle m_battle;

	public Image img_head;

	public Image img_static;

	public Image img_cardbg;

	public TextMeshProUGUI txt_name;

	public TextMeshProUGUI txt_camp;

	public TextMeshProUGUI txt_ack;

	public TextMeshProUGUI txt_def;

	public TextMeshProUGUI txt_hp;

	public int index;

	public int campId;

	public int m_id;

	public int m_CardLevel;

	public RectTransform m_item;

	public GameObject go_Slot;

	public GameObject skillViewItem;

	public Transform go_skill2;

	public Transform buffContent;

	public GameObject buffItem;

	public LunDaoCardInfo m_info;

	public NpcEntity m_entityInfo;

	public AttriType[] attriTypes;

	public bool m_select;

	public CardTeam m_team = CardTeam.None;

	public bool m_static = true;

	public Item prop_Item;

	[SerializeField]
	public Image img_mask;

	[SerializeField]
	public Image img_dead;

	[SerializeField]
	public Image img_hurt;

	public GameObject go_MpItem;

	public Transform tf_MPTF;

	private List<Image> list_MPImg = new List<Image>();

	public Sprite[] img_CardBG;

	public Color[] colors;

	public static Color[] static_colors;

	public Color[] campColors;

	public CardType cardType;

	public TextMeshProUGUI txt_damage;

	public string[] m_campdes;

	public bool m_dead;

	public float m_baseHp;

	public float m_baseAck;

	public LunDaoCardCurInfo m_curInfo;

	private int m_MpSlot = 7;

	public int m_Mp;

	public int m_StaticValue;

	public Dictionary<int, CardSkillInfo> m_buffInfo = new Dictionary<int, CardSkillInfo>();

	public List<CardSkillInfo> m_nomalBuff = new List<CardSkillInfo>();

	public List<CardSkillInfo> m_conduceBuff = new List<CardSkillInfo>();

	public List<CardSkillInfo> m_deBuff = new List<CardSkillInfo>();

	private string[] campSkill = new string[6] { "4990", "4995", "4991", "4992", "4994", "4993" };

	public bool m_dying;

	public int waitDyingSkillCount;

	public LunDaoCard m_killer;

	private void Start()
	{
		if (m_MainView == null)
		{
			m_MainView = LunDaoMainView.Instance;
		}
		if (m_battle == null)
		{
			m_battle = m_MainView.m_battleControl;
		}
		go_MpItem.SetActivate(active: false);
		txt_damage.SetActivate(active: false);
		static_colors = colors;
		SetStatic(res: true);
	}

	public void OnInit(Item item, CardTeam team = CardTeam.Player)
	{
		prop_Item = item;
		string[] array = new string[0];
		string[] array2 = new string[0];
		List<string> list = new List<string>();
		string[] array3;
		if (item.m_pProtoId > 68006)
		{
			array3 = item.Proto_NOS().miscvalue3.Split("|");
			array = item.Proto_NOS().miscvalue1.Split('|');
			array2 = item.Proto_NOS().miscvalue2.Split('|');
		}
		else
		{
			array3 = item.m_cardInfo.Split("|");
			array = item.m_cardSkill1.Split('|');
			array2 = item.m_cardSkill2.Split('|');
		}
		int itemMiscvalue2Int = Tools.GetItemMiscvalue2Int(array3[0]);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(itemMiscvalue2Int) as NpcEntity;
		m_id = itemMiscvalue2Int;
		if (npcEntity.m_AttriManager != null && npcEntity.m_UnitController == null)
		{
			if (npcEntity.IsNormalNpc())
			{
				npcEntity.InitNpcAtt();
			}
			else
			{
				npcEntity.m_AttriManager.InitLoad();
			}
			npcEntity.m_AttriManager.SetDirty();
		}
		list.AddRange(array2);
		if (itemMiscvalue2Int != WorldManager.Instance.m_PlayerEntity.guid)
		{
			campId = m_MainView.GetEntityCardCamp(npcEntity);
		}
		else if (itemMiscvalue2Int == WorldManager.Instance.m_PlayerEntity.guid)
		{
			campId = WorldManager.Instance.m_PlayerEntity.m_CardCamp;
		}
		m_CardLevel = m_MainView.GetEntityCardLevel(npcEntity);
		m_baseAck = m_MainView.GetMaxAttri(npcEntity.m_AttriManager);
		m_baseHp = m_MainView.GetAllAttri(npcEntity.m_AttriManager);
		if (itemMiscvalue2Int == WorldManager.Instance.m_PlayerEntity.guid)
		{
			int num = m_CardLevel + 1 - array2.Length;
			if (num < 0)
			{
				num = 0;
			}
			string[] array4 = new string[num];
			for (int i = 0; i < num; i++)
			{
				array4[i] = "4999";
			}
			list.AddRange(array4);
			m_MainView.txt_Camp.SetLocalText(string.Format(LocalString.xueshuo, m_campdes[campId]));
			if (WorldManager.Instance.m_PlayerEntity.GetCardSkills() == null || WorldManager.Instance.m_PlayerEntity.GetCardSkills().Count == 0)
			{
				WorldManager.Instance.m_PlayerEntity.AddCardSkills(1);
				WorldManager.Instance.m_PlayerEntity.AddCardSkills(2);
				WorldManager.Instance.m_PlayerEntity.AddCardSkills(3);
				WorldManager.Instance.m_PlayerEntity.AddCardSkills(4);
				WorldManager.Instance.m_PlayerEntity.AddCardSkills(12);
			}
		}
		m_entityInfo = npcEntity;
		m_team = team;
		InitSet(array, list);
		OnRefresh();
	}

	public void InitSet(string[] skillnum1 = null, List<string> skillnum2 = null)
	{
		List<int> list = new List<int>();
		if (skillnum1 != null)
		{
			for (int i = 0; i < skillnum1.Length; i++)
			{
				int itemMiscvalue2Int = Tools.GetItemMiscvalue2Int(skillnum1[i]);
				list.Add(itemMiscvalue2Int);
			}
		}
		List<int> list2 = new List<int>();
		if (skillnum2 != null)
		{
			for (int j = 0; j < skillnum2.Count; j++)
			{
				int itemMiscvalue2Int2 = Tools.GetItemMiscvalue2Int(skillnum2[j]);
				list2.Add(itemMiscvalue2Int2);
			}
		}
		m_info = new LunDaoCardInfo(m_entityInfo, m_baseHp, m_baseAck, list, list2);
		OnBattleInit();
	}

	public int GetCurSkillLevel(CardSkillInfo skill)
	{
		return Mathf.Clamp(LunDaoMainView.Instance.GetEntityCardLevel(skill.m_curInfo.m_Owner.m_entityInfo), skill.m_minLevel, skill.m_maxLevel);
	}

	public int[] GetCurValue(string valueString, int level)
	{
		string[] array = valueString.Split('|');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split("&");
			int[] array4 = new int[2];
			for (int j = 0; j < array3.Length; j++)
			{
				int.TryParse(array3[j], out array4[j]);
			}
			array2[i] = array4[0] + array4[1] * level;
		}
		return array2;
	}

	public void OnRefresh()
	{
		go_Slot.SetActivate(m_info == null);
		base.gameObject.SetActivate(active: true);
		_ = m_entityInfo;
		img_head.sprite = m_info.m_head;
		img_mask.sprite = m_info.m_head;
		img_cardbg.sprite = img_CardBG[m_CardLevel];
		txt_name.SetLocalText(m_info.m_name);
		txt_camp.SetLocalText(m_campdes[campId]);
		txt_ack.SetLocalText(m_info.m_attack.ToString());
		txt_hp.SetLocalText(m_info.m_hp.ToString());
		img_dead.SetActivate(active: false);
		List<CardSkillInfo> list = new List<CardSkillInfo>();
		foreach (KeyValuePair<int, CardSkillInfo> item in m_buffInfo)
		{
			list.Add(item.Value);
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].m_curInfo.m_View.name = "RemoveItem";
			list[i].m_curInfo.m_View.SetActivate(active: false);
			RemoveBuff(list[i]);
		}
		list_MPImg.Clear();
		for (int j = 1; j < tf_MPTF.childCount; j++)
		{
			tf_MPTF.GetChild(j).name = "Item(Clone)";
			tf_MPTF.GetChild(j).SetActivate(active: false);
		}
		for (int k = 0; k < m_MpSlot; k++)
		{
			GameObject obj = (tf_MPTF.Find("Item(Clone)") ? tf_MPTF.Find("Item(Clone)").gameObject : UnityEngine.Object.Instantiate(go_MpItem, tf_MPTF));
			obj.SetActivate(active: true);
			obj.name = "Item(Used)";
			Color color = obj.transform.Find("Image").GetComponent<Image>().color;
			color.a = ((m_Mp > k) ? 1 : 0);
			Image component = obj.transform.Find("Image").GetComponent<Image>();
			component.color = color;
			list_MPImg.Add(component);
		}
	}

	public void OnRefreshInfo()
	{
		txt_ack.SetLocalText(m_curInfo.m_ack.ToString());
		txt_hp.SetLocalText(m_curInfo.m_curHp.ToString());
	}

	public IEnumerator OnRefreshMP(int mp)
	{
		int baseIndex = m_Mp;
		if (mp < 0)
		{
			int index = -mp;
			m_Mp += mp;
			if (m_Mp < 0)
			{
				m_Mp = 0;
			}
			if (m_Mp > m_MpSlot)
			{
				m_Mp = m_MpSlot;
			}
			for (int i = 0; i < index; i++)
			{
				Color color = list_MPImg[baseIndex - 1 - i].color;
				color.a = 1f;
				list_MPImg[baseIndex - 1 - i].color = color;
				list_MPImg[baseIndex - 1 - i].DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
				yield return new WaitForSecondsRealtime(0.5f);
			}
		}
		else
		{
			int index;
			if (m_Mp + mp > m_MpSlot)
			{
				index = m_MpSlot - m_Mp;
				m_Mp = m_MpSlot;
			}
			else
			{
				index = mp;
				m_Mp += mp;
			}
			for (int i = 0; i < index; i++)
			{
				Color color2 = list_MPImg[baseIndex + i].color;
				color2.a = 0f;
				list_MPImg[baseIndex + i].color = color2;
				list_MPImg[baseIndex + i].DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
				yield return new WaitForSecondsRealtime(0.5f);
			}
		}
	}

	public void OnRefreshBuffInfo(bool timeRefresh = false)
	{
		List<CardSkillInfo> list = new List<CardSkillInfo>();
		foreach (KeyValuePair<int, CardSkillInfo> item in m_buffInfo)
		{
			if (timeRefresh)
			{
				item.Value.m_roundTime--;
				item.Value.m_curInfo.m_View.OnRefreshTime();
			}
			if (item.Value.m_roundTime <= 0)
			{
				list.Add(item.Value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].m_curInfo.m_View.name = "RemoveItem";
			list[i].m_curInfo.m_View.SetActivate(active: false);
			RemoveBuff(list[i]);
		}
	}

	public void OnBattleInit()
	{
		m_curInfo = new LunDaoCardCurInfo(m_baseHp, m_baseAck, m_baseHp, 0f, 0f, 100f, 100f);
		if (m_info.m_skill1.Count == 0)
		{
			LunDaoCardSkill.cardSkillInfo.TryGetValue(31, out var value);
			m_info.m_skill1.Add(value);
		}
		for (int i = 0; i < m_info.m_skill1.Count; i++)
		{
			CardSkillInfo cardSkillInfo = m_info.m_skill1[i];
			cardSkillInfo.m_curInfo.m_Owner = this;
			SetSkillCurValue(cardSkillInfo);
		}
		for (int j = 0; j < m_info.m_skill2.Count; j++)
		{
			if (m_info.m_skill2[j].m_id >= 4800 && m_info.m_skill2[j].m_id < 4900)
			{
				m_MainView.m_AwardSkill.Add(m_info.m_skill2[j]);
			}
			CardSkillInfo cardSkillInfo2 = m_info.m_skill2[j];
			cardSkillInfo2.m_curInfo.m_Owner = this;
			SetSkillCurValue(cardSkillInfo2);
			if (cardSkillInfo2.m_triggerType != CardTriggerType.Init)
			{
				continue;
			}
			for (int k = 0; k < cardSkillInfo2.m_triggerID.Length; k++)
			{
				CardSkillInfo value2 = new CardSkillInfo();
				LunDaoCardSkill.cardSkillInfo.TryGetValue(cardSkillInfo2.m_triggerID[k], out value2);
				if (value2 == null)
				{
					LunDaoCardSkill.cardSkillInfo.TryGetValue(10003, out value2);
				}
				CardSkillInfo cardSkillInfo3 = CardSkillInfo.Copy(value2);
				cardSkillInfo3.m_curInfo.m_Owner = cardSkillInfo2.m_curInfo.m_Owner;
				cardSkillInfo3.m_curInfo.m_BaseSkill = cardSkillInfo2;
				cardSkillInfo3.m_curInfo.m_Owner.SetSkillCurValue(cardSkillInfo2);
				CardValueInfo valueInfo = new CardValueInfo(cardSkillInfo2.m_curInfo.m_triggerChance[k], cardSkillInfo2.m_curInfo.m_effectValue[k]);
				float skillValue = m_battle.GetSkillValue(cardSkillInfo3, valueInfo, this, this);
				OnInitAttryChange(cardSkillInfo3.m_attriType, skillValue);
			}
		}
	}

	public void OnInitAttryChange(CardAttriType type, float value)
	{
		switch (type)
		{
		case CardAttriType.CurHP:
			m_curInfo.m_curHp += Mathf.Round(value);
			if (m_curInfo.m_curHp > m_curInfo.m_maxHp)
			{
				m_curInfo.m_curHp = m_curInfo.m_maxHp;
			}
			break;
		case CardAttriType.MaxHP:
			m_curInfo.m_maxHp += Mathf.Round(value);
			break;
		case CardAttriType.MP:
			StartCoroutine(OnRefreshMP((int)Mathf.Round(value)));
			break;
		case CardAttriType.ACK:
			m_curInfo.m_ack += MathF.Round(value);
			break;
		case CardAttriType.Def:
			m_curInfo.m_def += Mathf.Round(value);
			break;
		case CardAttriType.Damage:
			m_curInfo.m_damage += Mathf.Round(value);
			break;
		case CardAttriType.Chance:
			m_curInfo.m_chance += Mathf.Round(value);
			if (m_curInfo.m_chance < 0f)
			{
				m_curInfo.m_chance = 0f;
			}
			break;
		case CardAttriType.AddHP:
			m_curInfo.m_addHp += Mathf.Round(value);
			if (m_curInfo.m_addHp < 0f)
			{
				m_curInfo.m_addHp = 0f;
			}
			break;
		case CardAttriType.Static:
			m_StaticValue = (((float)m_StaticValue < value) ? ((int)value) : m_StaticValue);
			break;
		}
	}

	public void SetSkillCurValue(CardSkillInfo skill)
	{
		int skillLevel = (int)(skill.m_quality = (CardQuality)GetCurSkillLevel(skill));
		skill.m_curInfo.m_skillLevel = skillLevel;
		skill.m_curInfo.m_effectValue = GetCurValue(skill.m_effectValue, skill.m_curInfo.m_skillLevel);
		skill.m_curInfo.m_triggerChance = GetCurValue(skill.m_triggerChance, skill.m_curInfo.m_skillLevel);
	}

	public bool SkillValidTarget(CardSkillInfo skill, bool mask = false)
	{
		bool flag = false;
		bool flag2 = false;
		if (m_dead)
		{
			return false;
		}
		if (skill.m_unitType == CardUnitType.EnemySingle || skill.m_unitType == CardUnitType.EnemyAll || skill.m_unitType == CardUnitType.EnemyMid || skill.m_unitType == CardUnitType.EnemyLeft || skill.m_unitType == CardUnitType.EnemyRight)
		{
			if (m_team != skill.m_curInfo.m_Owner.m_team)
			{
				flag = true;
			}
		}
		else if (skill.m_unitType == CardUnitType.TeamSingle || ((skill.m_unitType == CardUnitType.TeamAll) | (skill.m_unitType == CardUnitType.Self)) || skill.m_unitType == CardUnitType.TeamLeft || skill.m_unitType == CardUnitType.TeamMid || skill.m_unitType == CardUnitType.TeamRight)
		{
			if (m_team == skill.m_curInfo.m_Owner.m_team)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		flag2 = m_battle.ConditionJudge(skill, this);
		if (mask)
		{
			img_mask.color = m_MainView.maskColor[(!(flag && flag2)) ? 1u : 0u];
			SetMaskState(flag && flag2, close: false, CardColor.TargetSelect);
		}
		return flag && flag2;
	}

	public void SetMaskState(bool active, bool close = false, CardColor color = CardColor.None)
	{
		if (close)
		{
			if (!m_static)
			{
				img_hurt.SetActivate(active: true);
				img_hurt.color = colors[1];
			}
			else
			{
				img_hurt.SetActivate(active);
			}
		}
		else
		{
			img_hurt.SetActivate(active);
		}
		if (color != CardColor.None)
		{
			img_hurt.color = colors[(int)color];
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (m_MainView.ViewInfo == CardViewInfo.Battle)
		{
			txt_hp.SetLocalText($"{m_curInfo.m_curHp}\n({m_curInfo.m_maxHp})");
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (m_MainView.ViewInfo == CardViewInfo.Battle)
		{
			txt_hp.SetLocalText(m_curInfo.m_curHp.ToString());
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		AudioController.PlayBtn("system_tongyongdj");
		if (m_MainView.ViewInfo == CardViewInfo.Default)
		{
			switch (cardType)
			{
			case CardType.Battle:
				m_MainView.OnEntityShow(this);
				m_MainView.ShowHead(m_entityInfo, battle: false);
				break;
			case CardType.Slot:
			{
				if (m_id != 0)
				{
					m_MainView.m_SelectCard = this;
				}
				LunDaoSlot component = GetComponent<LunDaoSlot>();
				component.setView.OnSlotSelect(component.slotID);
				if (m_info != null)
				{
					m_MainView.OnEntityShow(this);
					m_MainView.ShowHead(m_entityInfo, battle: false);
					m_MainView.btn_SetSkill.SetActivate(m_id == WorldManager.Instance.m_PlayerEntity.guid);
					if (m_id == WorldManager.Instance.m_PlayerEntity.guid)
					{
						m_MainView.yindao.OnNextYindao();
					}
				}
				else
				{
					m_MainView.btn_SetSkill.SetActivate(active: false);
				}
				break;
			}
			case CardType.Bag:
				m_MainView.m_SelectCard = this;
				m_MainView.m_lundaosetview.OnBagSelect(prop_Item, this);
				m_MainView.OnEntityShow(this);
				m_MainView.ShowHead(m_entityInfo, battle: false);
				break;
			}
		}
		else
		{
			if (m_MainView.ViewInfo != CardViewInfo.Battle)
			{
				return;
			}
			if (m_MainView.m_SelectShow)
			{
				if (SkillValidTarget(m_MainView.m_LineSkill, mask: true))
				{
					m_MainView.OnLineClose(this);
				}
			}
			else if (m_MainView.m_battleControl.isSkillState <= 0 && m_battle.actionStack.Count <= 0)
			{
				if (!m_static)
				{
					m_MainView.m_SelectCard = this;
				}
				m_MainView.OnEntityShow(this);
				m_MainView.ShowHead(m_entityInfo);
			}
		}
	}

	public void OnSkillItemClick(int ItemId)
	{
		CardSkillInfo cardSkillInfo = m_info.m_skill1[ItemId];
		if (cardSkillInfo.m_triggerType == CardTriggerType.CastSkill)
		{
			m_battle.SelectUnit(cardSkillInfo);
		}
	}

	public void SetStatic(bool res)
	{
		go_Slot.SetActivate(m_info == null);
		if (m_info == null)
		{
			return;
		}
		if (!res)
		{
			if (m_StaticValue > 0)
			{
				m_StaticValue--;
				return;
			}
			m_StaticValue--;
			if (m_StaticValue < 0)
			{
				m_StaticValue = 0;
			}
		}
		m_static = res;
		for (int i = 0; i < m_info.m_skill1.Count; i++)
		{
			m_info.m_skill1[i].m_curInfo.m_roundUseCount = 1;
		}
		SetMaskState(!m_static, close: false, CardColor.CurSelect);
	}

	public IEnumerator AddBuff(CardSkillInfo buff, int time = 0)
	{
		m_battle.m_triggerCast = buff.m_curInfo.m_BuffCaster;
		m_battle.m_triggerTarget = this;
		for (int i = 0; i < m_battle.allCards.Count; i++)
		{
			m_battle.allCards[i].OnActionTrigger(CardTriggerType.AddBuff, buff.m_curInfo.m_BuffCaster, this);
		}
		m_battle.PopActionStack();
		if (m_buffInfo.TryGetValue(buff.m_id, out var value))
		{
			value.m_roundTime = ((time == 0) ? buff.m_roundTime : time);
			value.m_curInfo.m_View.OnRefreshTime();
		}
		else
		{
			m_buffInfo.Add(buff.m_id, buff);
			switch ((CardBuffType)buff.m_subType)
			{
			case CardBuffType.Nomal:
				m_nomalBuff.Add(buff);
				break;
			case CardBuffType.ConduceBuff:
				m_conduceBuff.Add(buff);
				break;
			case CardBuffType.DeBuff:
				m_deBuff.Add(buff);
				break;
			}
			AddBuffEffect(buff);
			GameObject gameObject = null;
			for (int j = 0; j < buffContent.childCount; j++)
			{
				if (buffContent.Find(string.Format("RemoveItem", j)) != null)
				{
					gameObject = buffContent.Find(string.Format("RemoveItem", j)).gameObject;
				}
			}
			if (gameObject == null)
			{
				gameObject = UnityEngine.Object.Instantiate(buffItem);
				gameObject.transform.SetParent(buffContent, worldPositionStays: false);
			}
			gameObject.SetActivate(active: true);
			gameObject.name = "Item(Clone)";
			LunDaoBuffView component = gameObject.GetComponent<LunDaoBuffView>();
			buff.m_roundTime = ((time == 0) ? buff.m_roundTime : time);
			component.OnInit(buff);
		}
		CardColor color = CardColor.Buff;
		switch ((CardBuffType)buff.m_subType)
		{
		case CardBuffType.Nomal:
			color = CardColor.NomalBuff;
			break;
		case CardBuffType.ConduceBuff:
			color = CardColor.Buff;
			break;
		case CardBuffType.DeBuff:
			color = CardColor.DeBuff;
			break;
		}
		SetMaskState(active: true, close: false, color);
		Color color2 = img_hurt.color;
		color2.a = 0f;
		img_hurt.color = color2;
		img_hurt.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		img_hurt.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		SetMaskState(active: false, close: true);
		OnRefreshInfo();
	}

	public IEnumerator RemoveBuff(CardRemoveBuffType type, int count)
	{
		CardColor color = CardColor.NomalBuff;
		SetMaskState(active: true, close: false, color);
		Color color2 = img_hurt.color;
		color2.a = 0f;
		img_hurt.color = color2;
		img_hurt.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		img_hurt.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		SetMaskState(active: false, close: true);
		if (m_buffInfo.Count == 0 || count == 0)
		{
			yield break;
		}
		CardSkillInfo cardSkillInfo = null;
		switch (type)
		{
		case CardRemoveBuffType.Nomal:
			if (m_nomalBuff.Count != 0)
			{
				cardSkillInfo = m_nomalBuff[UnityEngine.Random.Range(0, m_nomalBuff.Count)];
				RemoveBuff(cardSkillInfo);
				m_nomalBuff.Remove(cardSkillInfo);
			}
			break;
		case CardRemoveBuffType.Buff:
			if (m_conduceBuff.Count != 0)
			{
				cardSkillInfo = m_conduceBuff[UnityEngine.Random.Range(0, m_conduceBuff.Count)];
				RemoveBuff(cardSkillInfo);
				m_conduceBuff.Remove(cardSkillInfo);
			}
			break;
		case CardRemoveBuffType.DeBuff:
			if (m_deBuff.Count != 0)
			{
				cardSkillInfo = m_deBuff[UnityEngine.Random.Range(0, m_deBuff.Count)];
				RemoveBuff(cardSkillInfo);
				m_deBuff.Remove(cardSkillInfo);
			}
			break;
		case CardRemoveBuffType.Rom:
			cardSkillInfo = Tools.GetRandomKeyPairDictionary(m_buffInfo).Value;
			RemoveBuff(cardSkillInfo);
			break;
		}
		if (cardSkillInfo != null && m_buffInfo.Count > 0 && count > 0)
		{
			yield return StartCoroutine(RemoveBuff(type, count--));
		}
	}

	public void RemoveBuff(CardSkillInfo buff)
	{
		m_buffInfo.TryGetValue(buff.m_id, out var _);
		m_battle.m_triggerCast = buff.m_curInfo.m_BuffCaster;
		m_battle.m_triggerTarget = this;
		for (int i = 0; i < m_battle.allCards.Count; i++)
		{
			m_battle.allCards[i].OnActionTrigger(CardTriggerType.RemoveBuff, buff.m_curInfo.m_BuffCaster, this);
		}
		m_battle.PopActionStack();
		buff.m_curInfo.m_View.SetActivate(active: false);
		buff.m_curInfo.m_View.name = "RemoveItem";
		m_buffInfo.Remove(buff.m_id);
		buff.m_curInfo.m_BuffTrigger = false;
		RemoveBuffEffect(buff);
		OnRefreshInfo();
	}

	public void RemoveBuffEffect(CardSkillInfo buff)
	{
		OnAttryChange(buff, isAdd: false);
	}

	public void AddBuffEffect(CardSkillInfo buff)
	{
		OnAttryChange(buff);
		buff.m_curInfo.m_BuffTrigger = true;
		switch ((CardTriggerType)buff.m_effectType)
		{
		case CardTriggerType.RoundBegin:
			m_battle.buff_roundBeginTrigger[1].Add(buff);
			break;
		case CardTriggerType.RoundEnd:
			m_battle.buff_roundEndTrigger[1].Add(buff);
			break;
		case CardTriggerType.OnHit:
			m_battle.buff_hurtTrigger[1].Add(buff);
			break;
		case CardTriggerType.CastAttack:
			m_battle.buff_attackTrigger[1].Add(buff);
			break;
		case CardTriggerType.Dying:
			m_battle.buff_dyingTrigger[1].Add(buff);
			break;
		case CardTriggerType.Dead:
			m_battle.buff_deadTrigger[1].Add(buff);
			break;
		}
		switch (buff.m_buffTriggerType)
		{
		case CardTriggerType.RoundBegin:
			m_battle.buff_roundBeginTrigger[0].Add(buff);
			break;
		case CardTriggerType.RoundEnd:
			m_battle.buff_roundEndTrigger[0].Add(buff);
			break;
		case CardTriggerType.OnHit:
			m_battle.buff_hurtTrigger[0].Add(buff);
			break;
		case CardTriggerType.CastAttack:
			m_battle.buff_attackTrigger[0].Add(buff);
			break;
		case CardTriggerType.Dying:
			m_battle.buff_dyingTrigger[0].Add(buff);
			break;
		case CardTriggerType.Dead:
			m_battle.buff_deadTrigger[0].Add(buff);
			break;
		}
		if (buff.m_triggerID == null)
		{
			return;
		}
		for (int i = 0; i < buff.m_triggerID.Length; i++)
		{
			if (buff.m_triggerID[i] != 0)
			{
				CardSkillInfo value = new CardSkillInfo();
				LunDaoCardSkill.cardSkillInfo.TryGetValue(buff.m_triggerID[i], out value);
				CardSkillInfo cardSkillInfo = CardSkillInfo.Copy(value);
				cardSkillInfo.m_curInfo.m_Owner = buff.m_curInfo.m_Owner;
				cardSkillInfo.m_conditionType = buff.m_conditionType;
				cardSkillInfo.m_curInfo.m_BaseSkill = buff;
				buff.m_curInfo.m_BuffTriggerList.Add(cardSkillInfo);
			}
		}
	}

	private void OnAttryChange(CardSkillInfo buff, bool isAdd = true)
	{
		int num = (isAdd ? 1 : (-1));
		for (int i = 0; i < buff.m_AttriList.Count; i++)
		{
			float num2 = 0f;
			switch (buff.m_AttriList[i].m_attryType)
			{
			case CardAttriType.MaxHP:
				num2 = m_baseHp * ((float)buff.m_AttriList[i].m_value / 100f);
				SetAttriValue(CardAttriType.MaxHP, m_curInfo.m_maxHp + num2 * (float)num);
				break;
			case CardAttriType.ACK:
				num2 = m_baseAck * ((float)buff.m_AttriList[i].m_value / 100f);
				SetAttriValue(CardAttriType.ACK, m_curInfo.m_ack + num2 * (float)num);
				break;
			case CardAttriType.Damage:
				num2 = buff.m_AttriList[i].m_value;
				SetAttriValue(CardAttriType.Damage, m_curInfo.m_damage + num2 * (float)num);
				break;
			case CardAttriType.Def:
				num2 = buff.m_AttriList[i].m_value;
				SetAttriValue(CardAttriType.Def, m_curInfo.m_def + num2 * (float)num);
				break;
			case CardAttriType.Chance:
				num2 = buff.m_AttriList[i].m_value;
				SetAttriValue(CardAttriType.Chance, m_curInfo.m_chance + num2 * (float)num);
				break;
			case CardAttriType.AddHP:
				num2 = buff.m_AttriList[i].m_value;
				SetAttriValue(CardAttriType.AddHP, m_curInfo.m_addHp = num2 * (float)num);
				break;
			}
		}
	}

	public void SetAttriValue(CardAttriType type, float value)
	{
		switch (type)
		{
		case CardAttriType.CurHP:
			m_curInfo.m_curHp = Mathf.Round(value);
			break;
		case CardAttriType.ACK:
			m_curInfo.m_ack = Mathf.Round(value);
			break;
		case CardAttriType.Damage:
			m_curInfo.m_damage = Mathf.Round(value);
			break;
		case CardAttriType.Def:
			m_curInfo.m_def = Mathf.Round(value);
			break;
		case CardAttriType.Chance:
			m_curInfo.m_chance = Mathf.Round(value);
			break;
		case CardAttriType.AddHP:
			m_curInfo.m_addHp = Mathf.Round(value);
			break;
		case CardAttriType.MaxHP:
		case CardAttriType.MP:
			break;
		}
	}

	public IEnumerator OnAttryChange(CardAttriType type, float value)
	{
		switch (type)
		{
		case CardAttriType.MaxHP:
			m_curInfo.m_maxHp += Mathf.Round(value);
			break;
		case CardAttriType.MP:
			StartCoroutine(OnRefreshMP((int)Mathf.Round(value)));
			break;
		case CardAttriType.ACK:
			m_curInfo.m_ack += MathF.Round(value);
			break;
		case CardAttriType.Def:
			m_curInfo.m_def += Mathf.Round(value);
			break;
		case CardAttriType.Damage:
			m_curInfo.m_damage += Mathf.Round(value);
			break;
		case CardAttriType.Chance:
			m_curInfo.m_chance += Mathf.Round(value);
			if (m_curInfo.m_chance < 0f)
			{
				m_curInfo.m_chance = 0f;
			}
			break;
		case CardAttriType.AddHP:
			m_curInfo.m_addHp += Mathf.Round(value);
			if (m_curInfo.m_addHp < 0f)
			{
				m_curInfo.m_addHp = 0f;
			}
			break;
		case CardAttriType.Static:
			m_StaticValue = (((float)m_StaticValue < value) ? ((int)value) : m_StaticValue);
			break;
		}
		SetMaskState(active: true, close: false, (value < 0f) ? CardColor.DeBuff : CardColor.Buff);
		Color color = img_hurt.color;
		color.a = 0f;
		img_hurt.color = color;
		img_hurt.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		img_hurt.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		SetMaskState(active: false, close: true);
		OnRefreshInfo();
	}

	public IEnumerator OnHPChange(float value)
	{
		if (value < 0f)
		{
			float num = ((m_curInfo.m_addHp / 100f < 0f) ? 0f : (m_curInfo.m_addHp / 100f));
			m_curInfo.m_curHp -= Mathf.Round(value) * num;
			if (m_curInfo.m_curHp > m_curInfo.m_maxHp)
			{
				m_curInfo.m_curHp = m_curInfo.m_maxHp;
			}
			SetMaskState(active: true, close: false, CardColor.AddHP);
			txt_damage.color = campColors[5];
		}
		else
		{
			m_curInfo.m_curHp -= Mathf.Round(value);
			if (m_curInfo.m_curHp <= 0f)
			{
				yield return StartCoroutine(OnDying());
			}
			SetMaskState(active: true, close: false, CardColor.Hurt);
			txt_damage.color = campColors[4];
		}
		txt_damage.SetActivate(active: true);
		txt_damage.SetLocalText(Mathf.Round(0f - value).ToString());
		txt_damage.transform.DOScale(Vector3.one * 3f, 0.5f).SetUpdate(isIndependentUpdate: true);
		Color color = img_hurt.color;
		color.a = 0f;
		img_hurt.color = color;
		img_hurt.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.5f);
		txt_damage.transform.DOScale(Vector3.one, 0.3f).SetUpdate(isIndependentUpdate: true);
		img_hurt.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.3f);
		txt_damage.SetActivate(active: false);
		yield return new WaitForSecondsRealtime(0.2f);
		SetMaskState(active: false, close: true);
		OnRefreshInfo();
	}

	public IEnumerator OnHurt(LunDaoCard ackter, float value, int coefficient)
	{
		ackter.m_item.DOLocalMove(Vector3.zero, 0.3f).SetUpdate(isIndependentUpdate: true);
		float num = 0.85f;
		SetMaskState(active: true, close: false, CardColor.Hurt);
		txt_damage.SetActivate(active: true);
		txt_damage.color = campColors[coefficient];
		txt_damage.SetLocalText(Mathf.Round(0f - value).ToString());
		txt_damage.transform.DOScale(Vector3.one * 3f, 0.5f).SetUpdate(isIndependentUpdate: true);
		m_item.DOScale(Vector3.one * num, 0.15f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.15f);
		m_item.DOScale(Vector3.one, 0.15f).SetUpdate(isIndependentUpdate: true);
		m_MainView.m_cardRoot.DOMoveX(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		m_MainView.m_cardRoot.DOMoveY(0f, 0.5f).SetUpdate(isIndependentUpdate: true);
		m_MainView.m_cardRoot.DOScale(Vector3.one, 0.5f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.3f);
		SetMaskState(active: false, close: true);
		txt_damage.transform.DOScale(Vector3.one, 0.3f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.2f);
		txt_damage.SetActivate(active: false);
		m_curInfo.m_curHp -= Mathf.Round(value);
		if (m_curInfo.m_curHp <= 0f && !m_dying)
		{
			yield return StartCoroutine(OnDying());
		}
		OnRefreshInfo();
		int num2 = 0;
		using List<List<CardSkillInfo>>.Enumerator enumerator = m_battle.buff_hurtTrigger.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			yield break;
		}
		List<CardSkillInfo> current = enumerator.Current;
		if (current.Count != 0)
		{
			foreach (CardSkillInfo item in current)
			{
				bool flag = false;
				if (item.m_valueWithUnit == CardValueWithUnit.Self)
				{
					if (ackter == item.m_curInfo.m_Owner)
					{
						flag = true;
					}
				}
				else if (this == item.m_curInfo.m_Owner)
				{
					flag = true;
				}
				if (!flag)
				{
					continue;
				}
				switch (num2)
				{
				case 1:
					item.m_curInfo.m_curUseCount++;
					if (item.m_curInfo.m_curUseCount >= item.m_useCount && flag)
					{
						item.m_curInfo.m_Owner.RemoveBuff(item);
					}
					break;
				case 0:
					item.m_curInfo.buffLevel++;
					if (item.m_curInfo.buffLevel == item.m_buffTriggerIndex)
					{
						Action item2 = delegate
						{
							CardSkillInfo skill = item;
							m_battle.SetBaseTriggerCast(skill, item.m_curInfo.m_BuffCaster);
							m_battle.SetBaseTriggerTarget(skill, item.m_curInfo.m_Owner);
							m_battle.OnInsertSkill(skill, null, item.m_curInfo.m_BuffCaster);
						};
						item.m_curInfo.buffLevel = 0;
						m_battle.actionStack.Push(item2);
						m_battle.PopActionStack();
					}
					break;
				}
			}
		}
		m_battle.m_triggerCast = ackter;
		m_battle.m_triggerTarget = this;
		for (int num3 = 0; num3 < m_battle.allCards.Count; num3++)
		{
			m_battle.allCards[num3].OnActionTrigger(CardTriggerType.OnHit, ackter, this);
		}
		m_battle.PopActionStack();
	}

	public IEnumerator OnDying()
	{
		m_dying = true;
		m_battle.OnDyingJudge(this);
		waitDyingSkillCount = m_battle.actionStack.Count;
		m_battle.m_triggerCast = this;
		m_battle.m_triggerTarget = m_killer;
		for (int i = 0; i < m_battle.allCards.Count; i++)
		{
			m_battle.allCards[i].OnActionTrigger(CardTriggerType.Dying, this, m_killer);
		}
		m_battle.PopActionStack();
		yield break;
	}

	public void OnDyingJudge()
	{
		if (m_battle.skillStack.Count <= waitDyingSkillCount)
		{
			if (m_curInfo.m_curHp <= 0f)
			{
				OnDeaded();
			}
			else
			{
				m_dying = false;
			}
		}
	}

	public void OnDeaded()
	{
		ExUtils.SetUIGray(img_head.gameObject);
		m_dead = true;
		m_curInfo.m_curHp = 0f;
		img_dead.SetActivate(active: true);
		m_battle.m_dyingUnit.Remove(this);
		m_battle.OnDeaded(this);
		m_battle.m_triggerCast = this;
		m_battle.m_triggerTarget = m_killer;
		for (int i = 0; i < m_battle.allCards.Count; i++)
		{
			m_battle.allCards[i].OnActionTrigger(CardTriggerType.Dead, this, m_killer);
		}
		m_battle.PopActionStack();
		OnRefreshInfo();
	}

	public IEnumerator OnAck(LunDaoCard target, float value, int coefficient)
	{
		float endValue = ((target.m_team == CardTeam.Player) ? 500 : (-500));
		float endValue2 = ((target.m_team == CardTeam.Player) ? (500 * target.index) : (-500 * target.index));
		m_MainView.m_cardRoot.DOLocalMoveX(endValue2, 0.3f).SetUpdate(isIndependentUpdate: true);
		m_MainView.m_cardRoot.DOLocalMoveY(endValue, 0.3f).SetUpdate(isIndependentUpdate: true);
		m_MainView.m_cardRoot.DOScale(Vector3.one * 1.5f, 0.3f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.3f);
		m_item.DOMove(target.m_item.position, 0.3f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.3f);
		yield return StartCoroutine(target.OnHurt(this, value, coefficient));
	}

	public void OnActionTrigger(CardTriggerType type, LunDaoCard caster = null, LunDaoCard target = null)
	{
		for (int i = 0; i < m_info.m_skill2.Count; i++)
		{
			if (m_info.m_skill2[i].m_triggerType == type)
			{
				CardSkillInfo skill = m_info.m_skill2[i];
				Action item = delegate
				{
					m_battle.SetBaseTriggerCast(skill, caster);
					m_battle.SetBaseTriggerTarget(skill, target);
					m_battle.OnInsertSkill(skill, null, skill.m_curInfo.m_Owner);
				};
				m_battle.actionStack.Push(item);
			}
		}
		foreach (KeyValuePair<int, CardSkillInfo> item3 in m_buffInfo)
		{
			if (item3.Value.m_triggerType == type)
			{
				CardSkillInfo value = new CardSkillInfo();
				LunDaoCardSkill.cardSkillInfo.TryGetValue(item3.Value.m_triggerID[0], out value);
				CardSkillInfo cardSkillInfo = CardSkillInfo.Copy(value);
				cardSkillInfo.m_curInfo.m_Owner = item3.Value.m_curInfo.m_Owner;
				cardSkillInfo.m_conditionType = item3.Value.m_conditionType;
				cardSkillInfo.m_curInfo.m_BaseSkill = item3.Value;
				CardSkillInfo skill2 = cardSkillInfo;
				Action item2 = delegate
				{
					m_battle.SetBaseTriggerCast(skill2, caster);
					m_battle.SetBaseTriggerTarget(skill2, target);
					m_battle.OnInsertSkill(skill2, null, skill2.m_curInfo.m_Owner);
				};
				m_battle.actionStack.Push(item2);
			}
		}
	}
}
