public class CardCastSkillInfo
{
	public CardSkillInfo m_skill;

	public LunDaoCard m_target;

	public LunDaoCard m_owner;

	public CardValueInfo m_valueInfo;

	public CardSkillInfo m_baseSkill;

	public CardCastSkillInfo(CardSkillInfo skill, LunDaoCard target, LunDaoCard owner, CardValueInfo valueInfo, CardSkillInfo baseSkill)
	{
		m_skill = skill;
		m_target = target;
		m_owner = owner;
		m_valueInfo = valueInfo;
		m_baseSkill = baseSkill;
	}
}
