using System;
using System.Collections.Generic;

[Serializable]
public class CardSkillCurInfo
{
	public LunDaoBuffView m_View;

	public LunDaoCard m_Owner;

	public LunDaoCard m_BuffCaster;

	public int m_roundUseCount = 1;

	public int m_lunciUseCount;

	public int m_waitSkill;

	public bool m_isWaitAction;

	public int m_waitAction;

	public int m_waitSkillCount;

	public int m_curUseCount;

	public CardSkillInfo m_BaseSkill;

	public List<CardSkillInfo> m_BuffTriggerList = new List<CardSkillInfo>();

	public bool m_BuffTrigger = true;

	public LunDaoCard m_triggerCast;

	public LunDaoCard m_triggerTarget;

	public int buffLevel;

	public CardEffectType m_effectType;

	public int m_skillLevel;

	public int[] m_effectValue;

	public int[] m_triggerChance;
}
