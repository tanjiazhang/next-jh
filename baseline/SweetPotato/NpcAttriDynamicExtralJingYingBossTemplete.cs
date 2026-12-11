using System.Collections.Generic;

namespace SweetPotato;

public class NpcAttriDynamicExtralJingYingBossTemplete
{
	public static Dictionary<int, Dictionary<int, NpcAttriDynamicExtralJingYingBossTemplete>> mTemplateList = new Dictionary<int, Dictionary<int, NpcAttriDynamicExtralJingYingBossTemplete>>();

	public int id;

	public int npcjingyingType;

	public int jingjie;

	public KeyValuePair[] extral;

	public static string GetTableName()
	{
		return "npc_attri_dynamic_extral_jingyingboss_templete";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcAttriDynamicExtralJingYingBossTemplete npcAttriDynamicExtralJingYingBossTemplete = new NpcAttriDynamicExtralJingYingBossTemplete();
			int num = 0;
			int.TryParse(array[num++], out npcAttriDynamicExtralJingYingBossTemplete.id);
			int.TryParse(array[num++], out npcAttriDynamicExtralJingYingBossTemplete.npcjingyingType);
			int.TryParse(array[num++], out npcAttriDynamicExtralJingYingBossTemplete.jingjie);
			npcAttriDynamicExtralJingYingBossTemplete.extral = NpcAttriDynamic.ParseExtral(array[num++]);
			if (!mTemplateList.ContainsKey(npcAttriDynamicExtralJingYingBossTemplete.npcjingyingType))
			{
				mTemplateList.Add(npcAttriDynamicExtralJingYingBossTemplete.npcjingyingType, new Dictionary<int, NpcAttriDynamicExtralJingYingBossTemplete>());
			}
			mTemplateList[npcAttriDynamicExtralJingYingBossTemplete.npcjingyingType].Add(npcAttriDynamicExtralJingYingBossTemplete.jingjie, npcAttriDynamicExtralJingYingBossTemplete);
		}
	}

	public static KeyValuePair[] GetExtral(int jingyingType, int jingjie)
	{
		if (mTemplateList.ContainsKey(jingyingType) && mTemplateList[jingyingType].ContainsKey(jingjie))
		{
			return mTemplateList[jingyingType][jingjie].extral;
		}
		return null;
	}

	public static KeyValuePair[] GetExtralValueDir(NpcEntity npcEntity, bool isCheckTeam = true)
	{
		if (npcEntity != null)
		{
			if (TeamManager.Instance.IsPlayerTeamID(npcEntity.m_TeamId) && isCheckTeam)
			{
				return null;
			}
			if (Tools.HasAttribute(npcEntity.NpcGender(), 64))
			{
				return GetExtral(0, npcEntity.jingjieGangLevel);
			}
			if (Tools.HasAttribute(npcEntity.NpcGender(), 16))
			{
				return GetExtral(1, npcEntity.jingjieGangLevel);
			}
		}
		return null;
	}
}
