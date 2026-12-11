using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class LunDaoBattle : MonoBehaviour
{
	public Transform m_root;

	public CardTeam cur;

	private List<LunDaoCard> playerCards = new List<LunDaoCard>();

	private LunDaoCard npcCard;

	private List<LunDaoCard> npcCards = new List<LunDaoCard>();

	public List<LunDaoCard> allCards = new List<LunDaoCard>();

	[SerializeField]
	private LunDaoMainView m_mainView;

	private int m_LunCi;

	private bool m_waitReady;

	private bool m_waitOver;

	private bool m_waitBegin;

	public bool m_waitDeaded;

	private int m_waitSkill;

	private int m_waitCount;

	public List<LunDaoCard> m_dyingUnit;

	private Stack<CardTeam> curStack = new Stack<CardTeam>();

	public CardSkillInfo m_selectSkill;

	public List<List<CardSkillInfo>> buff_roundBeginTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public List<List<CardSkillInfo>> buff_roundEndTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public List<List<CardSkillInfo>> buff_attackTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public List<List<CardSkillInfo>> buff_hurtTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public List<List<CardSkillInfo>> buff_dyingTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public List<List<CardSkillInfo>> buff_deadTrigger = new List<List<CardSkillInfo>>
	{
		new List<CardSkillInfo>(),
		new List<CardSkillInfo>()
	};

	public int m_actionIndex;

	public Stack<CardCastSkillInfo> skillStack = new Stack<CardCastSkillInfo>();

	public Stack<Action> actionStack = new Stack<Action>();

	public List<List<float>> m_attryRelation = new List<List<float>>
	{
		new List<float> { 1f, 1.3f, 1.15f, 1f, 0.85f, 0.7f },
		new List<float> { 0.7f, 1f, 1.3f, 1.15f, 1.15f, 0.85f },
		new List<float> { 0.85f, 0.7f, 1f, 1.3f, 1.15f, 1f },
		new List<float> { 1f, 0.85f, 0.7f, 1f, 1.3f, 1.15f },
		new List<float> { 1.15f, 1f, 0.85f, 0.7f, 1.3f, 1f },
		new List<float> { 1.3f, 1.15f, 1f, 0.85f, 0.7f, 1f }
	};

	public int m_PlayerCount = 3;

	public int m_NpcCount = 3;

	public int isSkillState;

	private bool m_roundBegin;

	private CardCastSkillInfo curSkillPop;

	private int ai_CastValue;

	private bool[] ai_skills = new bool[3] { true, true, true };

	public CardSkillInfo curSkill;

	public LunDaoCard m_triggerCast;

	public LunDaoCard m_triggerTarget;

	private void Awake()
	{
		m_root = base.transform.Find("root").transform;
		if (m_mainView == null)
		{
			m_mainView = LunDaoMainView.Instance;
		}
	}

	public void OnBattleInfoInit(LunDaoCard npc, List<LunDaoCard> players, List<LunDaoCard> npcs)
	{
		playerCards = players;
		npcCards = npcs;
		npcCard = npc;
		allCards.Clear();
		allCards.AddRange(players);
		allCards.AddRange(npcs);
		m_PlayerCount = playerCards.Count;
		m_NpcCount = npcCards.Count;
		m_LunCi = 1;
		DelegateInit();
		BaseCurPush();
		StartCoroutine(RoundReady());
	}

	public void DelegateInit()
	{
		for (int i = 0; i < playerCards.Count; i++)
		{
			playerCards[i].OnInit(m_mainView.playerItem[i]);
			playerCards[i].OnBattleInit();
		}
		for (int j = 0; j < npcCards.Count; j++)
		{
			npcCards[j].OnBattleInit();
		}
	}

	public void OnDeaded(LunDaoCard card)
	{
		if (card.m_team == CardTeam.Player)
		{
			m_PlayerCount = playerCards.Count;
			for (int i = 0; i < playerCards.Count; i++)
			{
				m_PlayerCount -= (playerCards[i].m_dead ? 1 : 0);
			}
			if (m_PlayerCount <= 0)
			{
				StartCoroutine(m_mainView.GameOver());
			}
		}
		else
		{
			m_NpcCount = npcCards.Count;
			for (int j = 0; j < npcCards.Count; j++)
			{
				m_NpcCount -= (npcCards[j].m_dead ? 1 : 0);
			}
			if (m_NpcCount <= 0)
			{
				StartCoroutine(m_mainView.GameOver(res: true));
			}
		}
	}

	private void LunCiFinish()
	{
		m_LunCi++;
		BaseCurPush();
	}

	private void BaseCurPush()
	{
		curStack.Push(CardTeam.Npc);
		curStack.Push(CardTeam.Player);
	}

	public IEnumerator RoundReady()
	{
		if (curStack.Count == 0)
		{
			LunCiFinish();
			for (int i = 0; i < playerCards.Count; i++)
			{
				for (int j = 0; j < playerCards[i].m_info.m_skill1.Count; j++)
				{
					playerCards[i].m_info.m_skill1[j].m_curInfo.m_lunciUseCount = 0;
				}
				for (int k = 0; k < playerCards[i].m_info.m_skill2.Count; k++)
				{
					playerCards[i].m_info.m_skill2[k].m_curInfo.m_lunciUseCount = 0;
				}
			}
			for (int l = 0; l < npcCards.Count; l++)
			{
				for (int m = 0; m < npcCards[l].m_info.m_skill1.Count; m++)
				{
					npcCards[l].m_info.m_skill1[m].m_curInfo.m_lunciUseCount = 0;
				}
				for (int n = 0; n < npcCards[l].m_info.m_skill2.Count; n++)
				{
					npcCards[l].m_info.m_skill2[n].m_curInfo.m_lunciUseCount = 0;
				}
			}
			yield return new WaitForSecondsRealtime(1f);
		}
		cur = curStack.Pop();
		StartCoroutine(m_mainView.ShowGameInfo((cur != CardTeam.Player) ? CardTitleView.TargetRound : CardTitleView.SelfRound));
		string str = m_LunCi.ToString();
		m_mainView.RefreshRoundInfo(str, (cur != CardTeam.Player) ? 1 : 0);
		m_waitReady = true;
		for (int num = 0; num < allCards.Count; num++)
		{
			allCards[num].OnActionTrigger(CardTriggerType.Ready);
		}
		PopActionStack();
		ResouceReward();
	}

	public IEnumerator WaitRound()
	{
		WaitRoundBegin();
		yield break;
	}

	public void WaitRoundBegin()
	{
		int num = 0;
		foreach (List<CardSkillInfo> item3 in buff_roundBeginTrigger)
		{
			if (item3.Count == 0)
			{
				continue;
			}
			switch (num)
			{
			case 1:
				foreach (CardSkillInfo item4 in item3)
				{
					item4.m_curInfo.m_curUseCount++;
					if (item4.m_curInfo.m_curUseCount >= item4.m_useCount)
					{
						item4.m_curInfo.m_Owner.RemoveBuff(item4);
					}
				}
				break;
			case 0:
				foreach (CardSkillInfo item in item3)
				{
					item.m_curInfo.buffLevel++;
					if (item.m_curInfo.buffLevel == item.m_buffTriggerIndex)
					{
						Action item2 = delegate
						{
							CardSkillInfo skill = item;
							SetBaseTriggerCast(skill, item.m_curInfo.m_BuffCaster);
							SetBaseTriggerTarget(skill, item.m_curInfo.m_Owner);
							OnInsertSkill(skill, null, item.m_curInfo.m_BuffCaster);
						};
						item.m_curInfo.buffLevel = 0;
						actionStack.Push(item2);
						PopActionStack();
					}
				}
				break;
			}
		}
		m_waitBegin = true;
		for (int num2 = 0; num2 < allCards.Count; num2++)
		{
			allCards[num2].OnActionTrigger(CardTriggerType.RoundBegin);
		}
		PopActionStack();
	}

	public IEnumerator RoundBegin()
	{
		m_roundBegin = true;
		yield return StartCoroutine(m_mainView.ShowGameInfo(CardTitleView.RoundBegin));
		if (cur == CardTeam.Player)
		{
			for (int i = 0; i < playerCards.Count; i++)
			{
				if (!playerCards[i].m_dead)
				{
					playerCards[i].SetStatic(res: false);
				}
			}
			m_mainView.btn_RoundEnd.interactable = true;
		}
		else
		{
			if (cur != CardTeam.Npc)
			{
				yield break;
			}
			for (int j = 0; j < npcCards.Count; j++)
			{
				if (!npcCards[j].m_dead)
				{
					npcCards[j].SetStatic(res: false);
				}
			}
			StartCoroutine(NpcAI());
		}
	}

	public void ResouceReward()
	{
		if (cur == CardTeam.Player)
		{
			for (int i = 0; i < playerCards.Count; i++)
			{
				StartCoroutine(playerCards[i].OnRefreshMP(2));
			}
		}
		else if (cur == CardTeam.Npc)
		{
			for (int j = 0; j < npcCards.Count; j++)
			{
				StartCoroutine(npcCards[j].OnRefreshMP(2));
			}
		}
	}

	public void RoundEnd(bool isPlayer = false)
	{
		m_mainView.btn_RoundEnd.interactable = false;
		if (!m_roundBegin || (isPlayer && cur == CardTeam.Npc) || m_mainView.m_SelectShow)
		{
			return;
		}
		m_roundBegin = false;
		StartCoroutine(m_mainView.ShowGameInfo(CardTitleView.RoundEnd));
		if (cur == CardTeam.Player)
		{
			for (int i = 0; i < playerCards.Count; i++)
			{
				if (!playerCards[i].m_dead)
				{
					playerCards[i].SetStatic(res: true);
				}
			}
		}
		else if (cur == CardTeam.Npc)
		{
			for (int j = 0; j < npcCards.Count; j++)
			{
				if (!npcCards[j].m_dead)
				{
					npcCards[j].SetStatic(res: true);
				}
			}
		}
		int num = 0;
		foreach (List<CardSkillInfo> item3 in buff_roundEndTrigger)
		{
			if (item3.Count != 0)
			{
				switch (num)
				{
				case 1:
					foreach (CardSkillInfo item4 in item3)
					{
						item4.m_curInfo.m_curUseCount++;
						if (item4.m_curInfo.m_curUseCount >= item4.m_useCount)
						{
							item4.m_curInfo.m_Owner.RemoveBuff(item4);
						}
					}
					break;
				case 0:
					foreach (CardSkillInfo item in item3)
					{
						item.m_curInfo.buffLevel++;
						if (item.m_curInfo.buffLevel == item.m_buffTriggerIndex)
						{
							Action item2 = delegate
							{
								CardSkillInfo skill = item;
								SetBaseTriggerCast(skill, item.m_curInfo.m_BuffCaster);
								SetBaseTriggerTarget(skill, item.m_curInfo.m_Owner);
								OnInsertSkill(skill, null, item.m_curInfo.m_BuffCaster);
							};
							item.m_curInfo.buffLevel = 0;
							actionStack.Push(item2);
							PopActionStack();
						}
					}
					break;
				}
			}
			num++;
		}
		m_waitOver = true;
		for (int num2 = 0; num2 < allCards.Count; num2++)
		{
			allCards[num2].OnActionTrigger(CardTriggerType.RoundEnd);
		}
		PopActionStack();
		RereshBuffTime();
	}

	private bool HaveCanUseSkill(LunDaoCard card)
	{
		int num = 0;
		for (int i = 0; i < card.m_info.m_skill1.Count; i++)
		{
			if (card.m_info.m_skill1[i].m_useValue <= card.m_Mp)
			{
				num++;
			}
			else
			{
				ai_skills[i] = false;
			}
		}
		return num > 0;
	}

	private List<CardSkillInfo> SortSkill(List<CardSkillInfo> cards)
	{
		cards.Sort(delegate(CardSkillInfo v1, CardSkillInfo v2)
		{
			if (v1.m_useValue < v2.m_useValue)
			{
				return -1;
			}
			return (v1.m_useValue > v2.m_useValue) ? 1 : 0;
		});
		return cards;
	}

	private CardSkillInfo GetMinSkill(LunDaoCard card)
	{
		List<CardSkillInfo> list = new List<CardSkillInfo>();
		for (int i = 0; i < card.m_info.m_skill1.Count; i++)
		{
			list.Add(card.m_info.m_skill1[i]);
		}
		list = SortSkill(list);
		ai_skills[list[0].m_index] = false;
		return list[0];
	}

	private CardSkillInfo GetMaxSkill(LunDaoCard card)
	{
		List<CardSkillInfo> list = new List<CardSkillInfo>();
		for (int i = 0; i < card.m_info.m_skill1.Count; i++)
		{
			list.Add(card.m_info.m_skill1[i]);
		}
		list = SortSkill(list);
		ai_skills[list[list.Count - 1].m_index] = false;
		return list[list.Count - 1];
	}

	private CardSkillInfo GetRomSkill(LunDaoCard card)
	{
		int num = 0;
		do
		{
			num = UnityEngine.Random.Range(0, card.m_info.m_skill1.Count);
		}
		while (card.m_info.m_skill1[num].m_useValue > card.m_Mp);
		ai_skills[num] = false;
		return card.m_info.m_skill1[num];
	}

	private IEnumerator CanCastSkill(LunDaoCard card)
	{
		if (HaveCanUseSkill(card))
		{
			switch ((NpcCastSkillType)UnityEngine.Random.Range(0, 3))
			{
			case NpcCastSkillType.Min:
				yield return StartCoroutine(OnCastSkill(GetMinSkill(card), null, card));
				break;
			case NpcCastSkillType.Max:
				yield return StartCoroutine(OnCastSkill(GetMaxSkill(card), null, card));
				break;
			case NpcCastSkillType.Rom:
				yield return StartCoroutine(OnCastSkill(GetRomSkill(card), null, card));
				break;
			}
		}
	}

	private IEnumerator NpcAI()
	{
		for (int j = 0; j < npcCards.Count; j++)
		{
			if (npcCards[j].m_static)
			{
				continue;
			}
			for (int i = 0; i < npcCards[j].m_info.m_skill1.Count; i++)
			{
				if (npcCards[j].m_info.m_skill1[i].m_useValue <= npcCards[j].m_Mp)
				{
					ai_skills[i] = true;
				}
				else
				{
					ai_skills[i] = false;
				}
			}
			yield return SingleAI(j);
		}
		RoundEnd();
	}

	private IEnumerator SingleAI(int index)
	{
		if (ai_CastValue == 0)
		{
			ai_CastValue = 60;
		}
		float num = npcCards[index].m_curInfo.m_curHp / npcCards[index].m_curInfo.m_maxHp;
		if ((double)num < 0.5)
		{
			ai_CastValue += 10;
		}
		else if ((double)num < 0.3)
		{
			ai_CastValue += 20;
		}
		else if ((double)num < 0.1)
		{
			ai_CastValue += 100;
		}
		if (npcCards[index].m_Mp <= 3)
		{
			ai_CastValue -= 10;
		}
		else
		{
			ai_CastValue += npcCards[index].m_Mp * 5;
		}
		switch ((NpcAction)((UnityEngine.Random.Range(0, 100) <= ai_CastValue) ? 1 : 0))
		{
		case NpcAction.Wait:
		{
			ai_CastValue = 0;
			for (int i = 0; i < ai_skills.Length; i++)
			{
				ai_skills[i] = true;
			}
			break;
		}
		case NpcAction.CastSkill:
			ai_CastValue -= 20;
			yield return StartCoroutine(CanCastSkill(npcCards[index]));
			if (ai_skills[0] || ai_skills[1] || ai_skills[2])
			{
				yield return SingleAI(index);
			}
			break;
		}
	}

	public void RereshBuffTime()
	{
		for (int i = 0; i < playerCards.Count; i++)
		{
			playerCards[i].OnRefreshBuffInfo(timeRefresh: true);
		}
		for (int j = 0; j < npcCards.Count; j++)
		{
			npcCards[j].OnRefreshBuffInfo(timeRefresh: true);
		}
	}

	public void SelectUnit(CardSkillInfo skill)
	{
		m_selectSkill = skill;
		m_mainView.OnSelected();
	}

	public float GetSkillValue(CardSkillInfo skill, CardValueInfo valueInfo, LunDaoCard cards, LunDaoCard caster)
	{
		float result = 0f;
		CardValueWithUnit valueWithUnit = skill.m_curInfo.m_BaseSkill.m_valueWithUnit;
		switch (skill.m_valueWithAttri)
		{
		case CardAttriType.CurHP:
			switch (valueWithUnit)
			{
			case CardValueWithUnit.Self:
				result = caster.m_curInfo.m_curHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Target:
				result = cards.m_curInfo.m_curHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Caster:
				result = skill.m_curInfo.m_BaseSkill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster.m_curInfo.m_curHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.SelfFixed:
				result = caster.m_curInfo.m_curHp;
				break;
			case CardValueWithUnit.TargetFixed:
				result = cards.m_curInfo.m_curHp;
				break;
			}
			break;
		case CardAttriType.MaxHP:
			switch (valueWithUnit)
			{
			case CardValueWithUnit.Self:
				result = caster.m_curInfo.m_maxHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Target:
				result = cards.m_curInfo.m_maxHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Caster:
				result = skill.m_curInfo.m_BaseSkill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster.m_curInfo.m_maxHp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.SelfFixed:
				result = caster.m_curInfo.m_maxHp;
				break;
			case CardValueWithUnit.TargetFixed:
				result = cards.m_curInfo.m_maxHp;
				break;
			}
			break;
		case CardAttriType.MP:
			switch (valueWithUnit)
			{
			case CardValueWithUnit.Self:
				result = (float)caster.m_Mp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Target:
				result = (float)cards.m_Mp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Caster:
				result = (float)skill.m_curInfo.m_BaseSkill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster.m_Mp * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.SelfFixed:
				result = caster.m_Mp;
				break;
			case CardValueWithUnit.TargetFixed:
				result = cards.m_Mp;
				break;
			}
			break;
		case CardAttriType.ACK:
			switch (valueWithUnit)
			{
			case CardValueWithUnit.Self:
				result = caster.m_curInfo.m_ack * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Target:
				result = cards.m_curInfo.m_ack * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.Caster:
				result = skill.m_curInfo.m_BaseSkill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster.m_curInfo.m_ack * ((float)valueInfo.m_effectValue / 100f);
				break;
			case CardValueWithUnit.SelfFixed:
				result = caster.m_curInfo.m_ack;
				break;
			case CardValueWithUnit.TargetFixed:
				result = cards.m_curInfo.m_ack;
				break;
			}
			break;
		case CardAttriType.Default:
			result = valueInfo.m_effectValue;
			break;
		}
		return result;
	}

	public void OnInsertSkill(CardSkillInfo skill, CardValueInfo valueInfo, LunDaoCard caster)
	{
		StartCoroutine(OnCastSkill(skill, valueInfo, caster));
	}

	public void OnDyingJudge(LunDaoCard card)
	{
		m_dyingUnit.Add(card);
	}

	public void PopActionStack()
	{
		m_mainView.RefreshValidTarget();
		if (actionStack.Count != 0)
		{
			actionStack.Pop()?.Invoke();
		}
	}

	private void Update()
	{
		if (m_dyingUnit.Count > 0 && curSkill == null && actionStack.Count == 0 && isSkillState == 0)
		{
			for (int i = 0; i < m_dyingUnit.Count; i++)
			{
				m_dyingUnit[i].OnDyingJudge();
			}
		}
		if (curSkillPop == null && skillStack.Count != 0)
		{
			PopSkillStack();
		}
		if (curSkillPop == null && skillStack.Count == 0 && isSkillState == 0)
		{
			if (m_waitReady && actionStack.Count == 0)
			{
				m_waitReady = false;
				StartCoroutine(WaitRound());
			}
			if (m_waitBegin && actionStack.Count == 0)
			{
				m_waitBegin = false;
				StartCoroutine(RoundBegin());
			}
			if (m_waitOver && actionStack.Count == 0)
			{
				m_waitOver = false;
				StartCoroutine(RoundReady());
			}
		}
	}

	public void PopSkillStack()
	{
		CardCastSkillInfo cardCastSkillInfo = skillStack.Peek();
		if (curSkill == null || cardCastSkillInfo.m_baseSkill == curSkill)
		{
			skillStack.Pop();
			curSkillPop = cardCastSkillInfo;
			StartCoroutine(OnSkillTrigger(cardCastSkillInfo));
		}
	}

	public void SkillEnd()
	{
		curSkill = null;
		isSkillState--;
		PopActionStack();
	}

	public void SkillStart(CardSkillInfo skill)
	{
		curSkill = skill;
		isSkillState++;
	}

	private bool ValueRelation(CardConditionType type, int value)
	{
		bool result = false;
		if (type.relation == CardValueRelation.Equal)
		{
			result = ((value == type.compareValue) ? true : false);
		}
		else if (type.relation == CardValueRelation.Less)
		{
			result = ((value < type.compareValue) ? true : false);
		}
		else if (type.relation == CardValueRelation.Greater)
		{
			result = ((value > type.compareValue) ? true : false);
		}
		else if (type.relation == CardValueRelation.Remainder)
		{
			result = ((value % (int)type.withUnit == type.compareValue) ? true : false);
		}
		return result;
	}

	public bool ConditionJudge(CardSkillInfo skill, LunDaoCard target = null)
	{
		int num = 0;
		bool flag = false;
		List<CardConditionType> conditionType = skill.m_conditionType;
		if (conditionType.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < conditionType.Count; i++)
		{
			switch (conditionType[i].valueType)
			{
			case CardOtherValue.MP:
				flag = ValueRelation(conditionType[i], skill.m_curInfo.m_Owner.m_Mp);
				break;
			case CardOtherValue.CurHP:
			{
				float num3 = 0f;
				float num4 = 0f;
				if (conditionType[i].withUnit == CardValueWithUnit.Self)
				{
					num3 = skill.m_curInfo.m_Owner.m_curInfo.m_curHp;
					num4 = skill.m_curInfo.m_Owner.m_curInfo.m_maxHp;
				}
				else if (conditionType[i].withUnit == CardValueWithUnit.Target)
				{
					num3 = target.m_curInfo.m_curHp;
					num4 = target.m_curInfo.m_maxHp;
				}
				else if (skill.m_valueWithUnit == CardValueWithUnit.Caster)
				{
					num3 = skill.m_curInfo.m_BuffCaster.m_curInfo.m_curHp;
					num4 = skill.m_curInfo.m_BuffCaster.m_curInfo.m_maxHp;
				}
				if (conditionType[i].relation == CardValueRelation.Equal)
				{
					flag = ((num3 == num4 * ((float)conditionType[i].compareValue / 100f)) ? true : false);
				}
				else if (conditionType[i].relation == CardValueRelation.Less)
				{
					flag = ((num3 < num4 * ((float)conditionType[i].compareValue / 100f)) ? true : false);
				}
				else if (conditionType[i].relation == CardValueRelation.Greater)
				{
					flag = ((num3 > num4 * ((float)conditionType[i].compareValue / 100f)) ? true : false);
				}
				break;
			}
			case CardOtherValue.RoundCur:
				flag = ((conditionType[i].compareValue != 0) ? ((skill.m_curInfo.m_Owner.m_team != cur) ? true : false) : ((skill.m_curInfo.m_Owner.m_team == cur) ? true : false));
				break;
			case CardOtherValue.Team:
				flag = ((conditionType[i].compareValue != 0) ? ((skill.m_curInfo.m_Owner.m_team != target.m_team) ? true : false) : ((skill.m_curInfo.m_Owner.m_team == target.m_team) ? true : false));
				break;
			case CardOtherValue.LunCi:
				flag = ValueRelation(conditionType[i], m_LunCi);
				break;
			case CardOtherValue.SelfTeamCount:
			{
				int num5 = 0;
				flag = ValueRelation(value: (skill.m_curInfo.m_Owner.m_team != CardTeam.Player) ? m_NpcCount : m_PlayerCount, type: conditionType[i]);
				break;
			}
			case CardOtherValue.TargetTeamCount:
			{
				int num2 = 0;
				flag = ValueRelation(value: (skill.m_curInfo.m_Owner.m_team != CardTeam.Player) ? m_PlayerCount : m_NpcCount, type: conditionType[i]);
				break;
			}
			case CardOtherValue.UseSkillCount:
				flag = ValueRelation(conditionType[i], skill.m_curInfo.m_BaseSkill.m_curInfo.m_curUseCount);
				break;
			case CardOtherValue.IsTriggerTarget:
				if (conditionType[i].compareValue == 0)
				{
					flag = ((skill.m_curInfo.m_Owner == m_triggerTarget) ? true : false);
				}
				else if (conditionType[i].compareValue == 1)
				{
					flag = !(skill.m_curInfo.m_Owner == m_triggerTarget);
				}
				else if (conditionType[i].compareValue == 2)
				{
					flag = ((skill.m_curInfo.m_Owner.m_team == m_triggerTarget.m_team) ? true : false);
				}
				else if (conditionType[i].compareValue == 3)
				{
					flag = ((skill.m_curInfo.m_Owner.m_team != m_triggerTarget.m_team) ? true : false);
				}
				break;
			case CardOtherValue.IsTriggerCast:
				if (conditionType[i].compareValue == 0)
				{
					flag = ((skill.m_curInfo.m_Owner == m_triggerCast) ? true : false);
				}
				else if (conditionType[i].compareValue == 1)
				{
					flag = !(skill.m_curInfo.m_Owner == m_triggerCast);
				}
				else if (conditionType[i].compareValue == 2)
				{
					flag = ((skill.m_curInfo.m_Owner.m_team == m_triggerCast.m_team) ? true : false);
				}
				else if (conditionType[i].compareValue == 3)
				{
					flag = ((skill.m_curInfo.m_Owner.m_team != m_triggerCast.m_team) ? true : false);
				}
				break;
			case CardOtherValue.LunCiSkillUseCount:
				flag = ValueRelation(conditionType[i], skill.m_curInfo.m_lunciUseCount);
				break;
			case CardOtherValue.IsHaveBuffByID:
			{
				LunDaoCard lunDaoCard = null;
				lunDaoCard = ((conditionType[i].withUnit != CardValueWithUnit.Target) ? skill.m_curInfo.m_Owner : target);
				flag = CheckHaveBuffByID(lunDaoCard, conditionType[i].compareValue);
				break;
			}
			case CardOtherValue.BaseSkillType:
				flag = skill.m_curInfo.m_BaseSkill.m_createType == (CardCreateType)conditionType[i].compareValue;
				break;
			case CardOtherValue.SkillUseValue:
				flag = ValueRelation(conditionType[i], skill.m_curInfo.m_BaseSkill.m_useValue);
				break;
			}
			if (flag)
			{
				num++;
				flag = false;
			}
		}
		if (skill.m_conditionBool)
		{
			if (num == conditionType.Count)
			{
				return true;
			}
			return false;
		}
		return num > 0;
	}

	public bool CheckHaveBuffByID(LunDaoCard card, int buffID)
	{
		bool result = false;
		if (card.m_buffInfo.ContainsKey(buffID))
		{
			result = true;
		}
		return result;
	}

	public bool MPJudge(CardSkillInfo skill)
	{
		bool result = false;
		if (skill.m_useValue <= skill.m_curInfo.m_Owner.m_Mp)
		{
			result = true;
		}
		return result;
	}

	public LunDaoCard GetBaseTriggerCast(CardSkillInfo skill)
	{
		LunDaoCard result = skill.m_curInfo.m_triggerCast;
		if (skill.m_curInfo.m_BaseSkill != null)
		{
			result = GetBaseTriggerCast(skill.m_curInfo.m_BaseSkill);
		}
		return result;
	}

	public LunDaoCard GetBaseTriggerTarget(CardSkillInfo skill)
	{
		LunDaoCard result = skill.m_curInfo.m_triggerTarget;
		if (skill.m_curInfo.m_BaseSkill != null)
		{
			result = GetBaseTriggerTarget(skill.m_curInfo.m_BaseSkill);
		}
		return result;
	}

	public void SetBaseTriggerCast(CardSkillInfo skill, LunDaoCard card)
	{
		skill.m_curInfo.m_triggerCast = card;
		if (skill.m_curInfo.m_BaseSkill != null)
		{
			SetBaseTriggerCast(skill.m_curInfo.m_BaseSkill, card);
		}
	}

	public void SetBaseTriggerTarget(CardSkillInfo skill, LunDaoCard card)
	{
		skill.m_curInfo.m_triggerTarget = card;
		if (skill.m_curInfo.m_BaseSkill != null)
		{
			SetBaseTriggerTarget(skill.m_curInfo.m_BaseSkill, card);
		}
	}

	public IEnumerator OnSkillTrigger(CardCastSkillInfo Info)
	{
		CardSkillInfo skill = Info.m_skill;
		CardValueInfo valueInfo = Info.m_valueInfo;
		LunDaoCard target = Info.m_target;
		LunDaoCard caster = Info.m_owner;
		CardSkillInfo baseSkill = Info.m_baseSkill;
		if (skill.m_id == 0)
		{
			skill.m_curInfo.m_waitSkill--;
			yield break;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("OnSkillTrigger:ID{0} 名字：{1}", skill.m_id, skill.m_name);
		}
		switch (skill.m_effectType)
		{
		case CardEffectType.Attri:
			switch (skill.m_attriType)
			{
			case CardAttriType.CurHP:
				if (caster.m_team != target.m_team)
				{
					target.m_killer = caster;
					m_triggerCast = caster;
					m_triggerTarget = target;
					for (int i = 0; i < allCards.Count; i++)
					{
						if (baseSkill.m_id != 4905 && baseSkill.m_id != 4931 && baseSkill.m_id != 4903 && skill.m_createType != CardCreateType.BeiDong)
						{
							allCards[i].OnActionTrigger(CardTriggerType.CastAttack, caster, target);
						}
					}
					PopActionStack();
					float value = GetSkillValue(skill, valueInfo, target, caster);
					value *= 1f + caster.m_curInfo.m_damage / 100f;
					value *= 1f - target.m_curInfo.m_def / 100f;
					float num = m_attryRelation[caster.campId][target.campId];
					value *= num;
					int coefficient = (int)(((double)num - 0.5) / 0.25);
					yield return StartCoroutine(caster.OnAck(target, value, coefficient));
					int num2 = 0;
					foreach (List<CardSkillInfo> item3 in buff_attackTrigger)
					{
						if (item3.Count != 0)
						{
							foreach (CardSkillInfo item in item3)
							{
								bool flag = false;
								if (item.m_valueWithUnit == CardValueWithUnit.Self)
								{
									if (caster == item.m_curInfo.m_Owner)
									{
										flag = true;
									}
								}
								else if (target == item.m_curInfo.m_Owner)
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
									if (item.m_curInfo.m_curUseCount >= item.m_useCount)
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
											CardSkillInfo value4 = new CardSkillInfo();
											LunDaoCardSkill.cardSkillInfo.TryGetValue(item.m_buffTriggerID, out value4);
											CardSkillInfo cardSkillInfo3 = CardSkillInfo.Copy(value4);
											cardSkillInfo3.m_curInfo.m_Owner = item.m_curInfo.m_BuffCaster;
											cardSkillInfo3.m_curInfo.m_BuffCaster = item.m_curInfo.m_BuffCaster;
											CardSkillInfo skill2 = cardSkillInfo3;
											SetBaseTriggerCast(skill2, item.m_curInfo.m_BuffCaster);
											SetBaseTriggerTarget(skill2, item.m_curInfo.m_Owner);
											OnInsertSkill(skill2, null, item.m_curInfo.m_BuffCaster);
										};
										item.m_curInfo.buffLevel = 0;
										actionStack.Push(item2);
										PopActionStack();
									}
									break;
								}
							}
						}
						num2++;
					}
				}
				else
				{
					target.m_killer = caster;
					float value = GetSkillValue(skill, valueInfo, target, caster);
					yield return StartCoroutine(target.OnHPChange(value));
				}
				break;
			case CardAttriType.MaxHP:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.MaxHP, value));
				break;
			}
			case CardAttriType.MP:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.MP, value));
				break;
			}
			case CardAttriType.ACK:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.ACK, value));
				break;
			}
			case CardAttriType.Def:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.Def, value));
				break;
			}
			case CardAttriType.Damage:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.Damage, value));
				break;
			}
			case CardAttriType.Chance:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.Chance, value));
				break;
			}
			case CardAttriType.AddHP:
			{
				float value = GetSkillValue(skill, valueInfo, target, caster);
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.AddHP, value));
				break;
			}
			case CardAttriType.Static:
			{
				float value = valueInfo.m_effectValue;
				yield return StartCoroutine(target.OnAttryChange(CardAttriType.Static, value));
				break;
			}
			}
			break;
		case CardEffectType.CastSkill:
		{
			for (int num3 = 0; num3 < skill.m_triggerID.Length; num3++)
			{
				CardSkillInfo value2 = new CardSkillInfo();
				LunDaoCardSkill.cardSkillInfo.TryGetValue(skill.m_triggerID[num3], out value2);
				CardSkillInfo cardSkillInfo = CardSkillInfo.Copy(value2);
				cardSkillInfo.m_curInfo.m_Owner = skill.m_curInfo.m_Owner;
				if (skill.m_curInfo.m_BuffCaster != null)
				{
					cardSkillInfo.m_curInfo.m_BuffCaster = skill.m_curInfo.m_BuffCaster;
					cardSkillInfo.m_curInfo.m_BuffCaster.SetSkillCurValue(cardSkillInfo);
				}
				cardSkillInfo.m_curInfo.m_Owner.SetSkillCurValue(skill);
				new CardValueInfo(skill.m_curInfo.m_triggerChance[num3], skill.m_curInfo.m_effectValue[num3]);
			}
			break;
		}
		case CardEffectType.AddBuff:
		{
			for (int i2 = 0; i2 < skill.m_triggerID.Length; i2++)
			{
				CardSkillInfo value3;
				if (skill.m_triggerID[i2] == 99999)
				{
					value3 = Tools.GetRandomKeyPairDictionary(LunDaoCardSkill.cardConduceBuffInfo).Value;
				}
				else
				{
					LunDaoCardSkill.cardBuffInfo.TryGetValue(skill.m_triggerID[i2], out value3);
				}
				CardSkillInfo cardSkillInfo2 = CardSkillInfo.Copy(value3);
				cardSkillInfo2.m_curInfo.m_Owner = target;
				cardSkillInfo2.m_curInfo.m_BuffCaster = caster;
				cardSkillInfo2.m_curInfo.m_BuffCaster.SetSkillCurValue(cardSkillInfo2);
				yield return StartCoroutine(target.AddBuff(cardSkillInfo2, skill.m_roundTime));
			}
			break;
		}
		case CardEffectType.RemoveBuff:
			StartCoroutine(target.RemoveBuff((CardRemoveBuffType)skill.m_attriType, valueInfo.m_effectValue));
			break;
		case CardEffectType.CurRoundChange:
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				curStack.Push(CardTeam.Player);
			}
			else
			{
				curStack.Push(CardTeam.Npc);
			}
			break;
		}
		skill.m_curInfo.m_waitSkill--;
		curSkillPop = null;
	}

	public IEnumerator OnTriggerSkill(CardSkillInfo skill, CardValueInfo valueInfo, LunDaoCard caster)
	{
		if (caster.m_dead || skill.m_id == 0)
		{
			yield break;
		}
		if (valueInfo != null)
		{
			int num = UnityEngine.Random.Range(0, 100);
			if ((float)valueInfo.m_triggerChance * (caster.m_curInfo.m_chance / 100f) < (float)num)
			{
				if (skill.m_createType == CardCreateType.ZhuDong && skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.uncaused);
				}
				yield break;
			}
		}
		List<LunDaoCard> cards = new List<LunDaoCard>();
		yield return StartCoroutine(m_mainView.SelectUnitShow(skill, cards));
		int num2 = 0;
		for (int i = 0; i < cards.Count; i++)
		{
			if (cards[i].SkillValidTarget(skill))
			{
				num2++;
			}
		}
		skill.m_curInfo.m_waitSkill += num2;
		if (num2 == 0)
		{
			if (skill.m_createType == CardCreateType.ZhuDong && skill.m_id < 4800 && skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied);
			}
			yield break;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("OnTriggerSkill:ID {0} 名字：{1}", skill.m_id, skill.m_name);
		}
		yield return StartCoroutine(SkillProcess(skill, valueInfo, cards, caster, skill.m_curInfo.m_BaseSkill));
		if (skill.m_curInfo.m_waitSkill >= 1)
		{
			while (skill.m_curInfo.m_waitSkill != 0)
			{
				yield return null;
			}
		}
	}

	public IEnumerator OnCastSkill(CardSkillInfo skill, CardValueInfo valueInfo, LunDaoCard caster)
	{
		SkillStart(skill);
		if (!skill.m_curInfo.m_BuffTrigger)
		{
			SkillEnd();
			yield break;
		}
		if (skill.m_id == 0 || skill.m_id == 4999)
		{
			SkillEnd();
			yield break;
		}
		if (skill.m_useCount != 0 && skill.m_curInfo.m_curUseCount >= skill.m_useCount)
		{
			SkillEnd();
			if (skill.m_createType == CardCreateType.ZhuDong && skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.overmaxtimes);
			}
			yield break;
		}
		if (skill.m_createType == CardCreateType.ZhuDong && skill.m_id < 4899 && skill.m_curInfo.m_roundUseCount == 0)
		{
			SkillEnd();
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.overmaxtimes2);
			}
			yield break;
		}
		if (caster.m_dead)
		{
			SkillEnd();
			yield break;
		}
		if (!MPJudge(skill))
		{
			SkillEnd();
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noxingdongli);
			}
			yield break;
		}
		yield return StartCoroutine(skill.m_curInfo.m_Owner.OnRefreshMP(-skill.m_useValue));
		skill.m_curInfo.m_Owner.OnRefreshInfo();
		List<LunDaoCard> cards = new List<LunDaoCard>();
		yield return StartCoroutine(m_mainView.SelectUnitShow(skill, cards));
		if (cards.Count == 0)
		{
			yield return StartCoroutine(skill.m_curInfo.m_Owner.OnRefreshMP(skill.m_useValue));
			skill.m_curInfo.m_Owner.OnRefreshInfo();
			SkillEnd();
			if (skill.m_createType == CardCreateType.ZhuDong && skill.m_id < 4800 && skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied);
			}
			yield break;
		}
		skill.m_curInfo.m_curUseCount++;
		skill.m_curInfo.m_roundUseCount--;
		skill.m_curInfo.m_lunciUseCount++;
		if (valueInfo != null)
		{
			int num = UnityEngine.Random.Range(0, 100);
			if (valueInfo.m_triggerChance < num)
			{
				SkillEnd();
				if (skill.m_createType == CardCreateType.ZhuDong && skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.uncaused);
				}
				yield break;
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("OnCastSkill:ID {0} 名字：{1}", skill.m_id, skill.m_name);
		}
		StartCoroutine(m_mainView.ShowGameInfo(CardTitleView.Skill, 0f, res: false, skill));
		yield return StartCoroutine(SkillProcess(skill, valueInfo, cards, caster, skill));
		while (skill.m_curInfo.m_waitSkill != 0)
		{
			yield return null;
		}
		yield return new WaitForSecondsRealtime(1f);
		SkillEnd();
	}

	private IEnumerator SkillProcess(CardSkillInfo skill, CardValueInfo valueInfo, List<LunDaoCard> cards, LunDaoCard caster, CardSkillInfo baseSkill)
	{
		switch (skill.m_effectType)
		{
		case CardEffectType.Attri:
		{
			for (int l = 0; l < cards.Count; l++)
			{
				CardCastSkillInfo item = new CardCastSkillInfo(skill, cards[l], caster, valueInfo, baseSkill);
				skillStack.Push(item);
			}
			break;
		}
		case CardEffectType.CastSkill:
		{
			for (int j = 0; j < skill.m_triggerID.Length; j++)
			{
				CardSkillInfo value2 = new CardSkillInfo();
				LunDaoCardSkill.cardSkillInfo.TryGetValue(skill.m_triggerID[j], out value2);
				if (value2 == null)
				{
					LunDaoCardSkill.cardSkillInfo.TryGetValue(10003, out value2);
				}
				CardSkillInfo cardSkillInfo2 = CardSkillInfo.Copy(value2);
				cardSkillInfo2.m_curInfo.m_Owner = skill.m_curInfo.m_Owner;
				cardSkillInfo2.m_curInfo.m_BaseSkill = skill;
				cardSkillInfo2.m_curInfo.m_Owner.SetSkillCurValue(skill);
				CardValueInfo valueInfo2 = new CardValueInfo(skill.m_curInfo.m_triggerChance[j], skill.m_curInfo.m_effectValue[j]);
				yield return StartCoroutine(OnTriggerSkill(cardSkillInfo2, valueInfo2, caster));
			}
			break;
		}
		case CardEffectType.AddBuff:
		{
			for (int j = 0; j < skill.m_triggerID.Length; j++)
			{
				for (int k = 0; k < cards.Count; k++)
				{
					CardSkillInfo value;
					if (skill.m_triggerID[j] == 99999)
					{
						value = Tools.GetRandomKeyPairDictionary(LunDaoCardSkill.cardConduceBuffInfo).Value;
					}
					else
					{
						LunDaoCardSkill.cardBuffInfo.TryGetValue(skill.m_triggerID[j], out value);
					}
					CardSkillInfo cardSkillInfo = CardSkillInfo.Copy(value);
					cardSkillInfo.m_curInfo.m_Owner = cards[k];
					cardSkillInfo.m_curInfo.m_BuffCaster = caster;
					cardSkillInfo.m_curInfo.m_BuffCaster.SetSkillCurValue(cardSkillInfo);
					yield return StartCoroutine(cards[k].AddBuff(cardSkillInfo, skill.m_roundTime));
					skill.m_curInfo.m_waitSkill--;
				}
			}
			break;
		}
		case CardEffectType.RemoveBuff:
		{
			for (int j = 0; j < cards.Count; j++)
			{
				yield return StartCoroutine(cards[j].RemoveBuff((CardRemoveBuffType)skill.m_attriType, valueInfo.m_effectValue));
				skill.m_curInfo.m_waitSkill--;
			}
			break;
		}
		case CardEffectType.CurRoundChange:
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				curStack.Push(CardTeam.Player);
			}
			else
			{
				curStack.Push(CardTeam.Npc);
			}
			skill.m_curInfo.m_waitSkill--;
			break;
		case CardEffectType.InitAttry:
		{
			for (int i = 0; i < cards.Count; i++)
			{
				cards[i].m_StaticValue = 0;
				skill.m_curInfo.m_waitSkill--;
			}
			break;
		}
		}
	}
}
