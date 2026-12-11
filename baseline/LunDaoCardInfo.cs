using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class LunDaoCardInfo
{
	public Sprite m_head;

	public Sprite m_icon;

	public string m_name;

	public float m_attack;

	public float m_hp;

	public List<CardSkillInfo> m_skill1 = new List<CardSkillInfo>();

	public List<CardSkillInfo> m_skill2 = new List<CardSkillInfo>();

	public LunDaoCardInfo(NpcEntity npcinfo, float hp, float ack, List<int> skill1, List<int> skill2)
	{
		m_attack = ack;
		m_hp = hp;
		if (npcinfo.guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			m_head = LunDaoMainView.Instance.sp_playerHead;
		}
		else
		{
			m_head = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcinfo.GetHeadIcon().ToString());
		}
		if (npcinfo.guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			m_icon = LunDaoMainView.Instance.sp_playerIcon;
		}
		else
		{
			m_icon = Tools.GetIconSprite(IconType.IT_HEAD, npcinfo.GetHeadIcon().ToString());
		}
		m_name = npcinfo.GetNpcName();
		CardSkillInfo value = new CardSkillInfo();
		new List<int>();
		for (int i = 0; i < skill1.Count; i++)
		{
			LunDaoCardSkill.cardSkillInfo.TryGetValue(skill1[i], out value);
			CardSkillInfo cardSkillInfo = CardSkillInfo.Copy(value);
			cardSkillInfo.m_index = i;
			m_skill1.Add(cardSkillInfo);
		}
		for (int j = 0; j < skill2.Count; j++)
		{
			LunDaoCardSkill.cardSkillInfo.TryGetValue(skill2[j], out value);
			CardSkillInfo cardSkillInfo2 = CardSkillInfo.Copy(value);
			cardSkillInfo2.m_index = j;
			m_skill2.Add(cardSkillInfo2);
		}
	}

	public void SetSkill(int skillID, CardSkillInfo skill)
	{
	}
}
