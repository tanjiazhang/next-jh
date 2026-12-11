using System;

[Serializable]
public struct LunDaoCardCurInfo
{
	public float m_maxHp;

	public float m_ack;

	public float m_curHp;

	public float m_def;

	public float m_damage;

	public float m_chance;

	public float m_addHp;

	public LunDaoCardCurInfo(float maxHp, float ack, float curHp, float def, float damage, float chance, float addHp)
	{
		m_maxHp = maxHp;
		m_ack = ack;
		m_curHp = curHp;
		m_def = def;
		m_damage = damage;
		m_chance = chance;
		m_addHp = addHp;
	}
}
