using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.Events;

public class MenPaiQuest
{
	private MenPaiQuestProtype protype;

	public int protypeId;

	public double initTime;

	public int curNumber;

	public long npcId;

	public bool auto;

	public string rewards;

	public int finishTime;

	public int livingType;

	public double startTime;

	public double time;

	public string finalRewards;

	public long targetNpcId;

	public int[] rewards2;

	private int count;

	private int itemId;

	private UnityAction<Item> itemAttriAction;

	private UnityAction<Item> itemAddCiTiaoAction;

	public void Transform()
	{
		if (!string.IsNullOrEmpty(rewards))
		{
			rewards2 = Tools.SplitToIntArray(rewards, '|');
		}
	}

	public MenPaiQuestProtype GetProtype()
	{
		if (protype == null)
		{
			protype = MenPaiQuestProtype.GetInfoByID(protypeId);
		}
		return protype;
	}

	public void CheckRemove()
	{
		NpcEntity obj = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		bool flag = false;
		if (obj == null)
		{
			flag = true;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcId);
		int num = npcMenPai?.m_MenPaiId ?? 0;
		int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity).m_MenPaiId;
		if (npcMenPai == null || (num != menPaiId && npcMenPai.MainMenPaiId != menPaiId))
		{
			flag = true;
		}
		if (flag)
		{
			WorldManager.Instance.m_PlayerEntity.GetMenPai().RemoveQuestByGuid(npcId);
		}
	}

	public void CheckFinishCount()
	{
		if (GetCurState() == MenPaiQuestState.已完成 && auto)
		{
			int num = Mathf.FloorToInt((float)(PlayerQuest.mainQuestTimeSecond - initTime) / (float)finishTime);
			for (int i = 0; i < num; i++)
			{
				Finish();
			}
			StartQuest();
		}
	}

	public void StartFabrication(LivingType type)
	{
		livingType = (int)type;
		StartQuest();
	}

	public void StartNaXian()
	{
		StartQuest();
	}

	public void StartQuest()
	{
		startTime = PlayerQuest.mainQuestTimeSecond;
		initTime = PlayerQuest.mainQuestTimeSecond;
		finishTime = GetProtype().finishTime;
		if (!new List<int> { 4, 6, 7, 9 }.Contains(protype.group))
		{
			rewards2 = protype.rewards;
		}
		if (!new List<int> { 5, 7 }.Contains(protype.group))
		{
			MenPaiView.Instance.ModAttri(MenPaiAttriType.人数, -curNumber);
		}
	}

	public void Finish()
	{
		initTime = 0.0;
		AddRewards();
		time = AppGame.Instance.GetMainQuestTime();
		if (new List<MenPaiQuestGroupType>
		{
			MenPaiQuestGroupType.坊堂,
			MenPaiQuestGroupType.发展,
			MenPaiQuestGroupType.纳贤,
			MenPaiQuestGroupType.天工
		}.Contains((MenPaiQuestGroupType)protype.group))
		{
			PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.RemoveQuest((MenPaiQuestGroupType)protype.group, this);
			return;
		}
		if (!CheckAuto())
		{
			Over();
			return;
		}
		MenPaiQuest data = (MenPaiQuest)MemberwiseClone();
		PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.RemoveQuest((MenPaiQuestGroupType)protype.group, this);
		PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.AddQuest((MenPaiQuestGroupType)protype.group, data);
	}

	private bool CheckAuto()
	{
		bool result = true;
		if (!auto)
		{
			return false;
		}
		if (MenPaiView.Instance.GetCurAttri(MenPaiAttriType.人数) < GetProtype().min)
		{
			return false;
		}
		return result;
	}

	public void Over()
	{
		PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.RemoveQuest((MenPaiQuestGroupType)protype.group, this);
		if (protype.group < 4)
		{
			MenPaiQuest randomQuest = PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.GetRandomQuest((MenPaiQuestGroupType)protype.group);
			PlayerController.Instance.m_PlayerEntity.GetMenPai().QuestManager.AddQuest((MenPaiQuestGroupType)protype.group, randomQuest);
			if (protype.group != 5)
			{
				MenPaiView.Instance.ModAttri(MenPaiAttriType.人数, curNumber);
			}
		}
	}

	private List<MenPaiTalent> AddCurNpcTalent()
	{
		List<MenPaiTalent> result = new List<MenPaiTalent>();
		if (!(WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity))
		{
			return result;
		}
		return npcEntity.GetNpcMenPaiTalents();
	}

	private int TalentEffectByQuest(int _type)
	{
		int num = 0;
		List<MenPaiTalent> talentByWorkType = PlayerController.Instance.m_PlayerEntity.GetMenPai().GetTalentByWorkType(MenPaiTalentTriggerType.任务完成, (MenPaiQuestGroupType)GetProtype().group);
		talentByWorkType.AddRange(AddCurNpcTalent());
		List<string> list = new List<string>();
		int num2 = 100;
		for (int i = 0; i < talentByWorkType.Count; i++)
		{
			string[] array = talentByWorkType[i].value.Split('|');
			int.TryParse(array[0], out var result);
			if (result == 0)
			{
				if (array[1].Contains(_type.ToString()))
				{
					int.TryParse(array[2], out var result2);
					num2 += result2;
					list.Add(Stringlang.GetStr(talentByWorkType[i].name));
					num++;
				}
			}
			else
			{
				_ = 1;
			}
		}
		if (num > 0)
		{
			finalRewards += string.Format(LocalString.menpaiquestreward, string.Join("・", list), (float)(num2 - 100) % 100f, LocalStringArray.menpaiAttriTypes[_type]);
		}
		return num2;
	}

	public string GetLevelDes()
	{
		return (new string[4]
		{
			LocalString.menpaiquestLv_1,
			LocalString.menpaiquestLv_2,
			LocalString.menpaiquestLv_3,
			LocalString.menpaiquestLv_4
		})[GetProtype().difficulty];
	}

	public string GetRewardsDes(bool fromEvent = false)
	{
		string result = string.Empty;
		int[] array = ((!fromEvent) ? GetProtype().rewards : rewards2);
		if (array == null || array.Length == 0)
		{
			return result;
		}
		switch ((MenPaiQuestRewardType)array[0])
		{
		case MenPaiQuestRewardType.属性:
		{
			int num3 = array[1];
			int num4 = array[2];
			MenPaiAttriType index = (MenPaiAttriType)num3;
			result = string.Format(LocalString.menpaiquestrewardtype, LocalStringArray.menpaiAttriTypes[(int)index], num4);
			break;
		}
		case MenPaiQuestRewardType.装备:
		{
			int num = array[1];
			int num2 = array[2];
			result = $"{Stringlang.GetStr(ItemPrototype.GetItemPrototype(num).nameId)}x{num2}";
			break;
		}
		}
		return result;
	}

	private float GetCompareResult()
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(targetNpcId) as NpcEntity;
		if (npcEntity == null || npcEntity2 == null)
		{
			return 0f;
		}
		return (0.42f + (float)npcEntity.m_AttriManager.GetRenGeAttri() / 1200f) * Mathf.Pow(1.2f, 2.8f * (float)(npcEntity.jingjieGangLevel - npcEntity2.jingjieGangLevel - 1) + (float)npcEntity.m_AttriManager.GetRenGeAttri() / 1200f);
	}

	public void CreateItem(List<MenPaiTalent> talents)
	{
		talents.AddRange(AddCurNpcTalent());
		int citiaoCount = 0;
		for (int i = 0; i < talents.Count; i++)
		{
			string[] effect = talents[i].value.Split('|');
			if (!effect[0].Contains(livingType.ToString()))
			{
				continue;
			}
			int.TryParse(effect[1], out var result);
			switch (result)
			{
			case 0:
			{
				int.TryParse(effect[2], out var result2);
				if (Random.Range(0, 100) <= result2)
				{
					int.TryParse(effect[3], out var result3);
					count += result3;
					finalRewards += string.Format(LocalString.menpaiquestreward2, Stringlang.GetStr(talents[i].name), result3);
				}
				break;
			}
			case 1:
				itemAttriAction = delegate(Item item)
				{
					if (item.IsEquip_NOS)
					{
						string[] array = effect[2].Split(",");
						for (int j = 0; j < array.Length; j++)
						{
							int.TryParse(array[j], out var result4);
							int.TryParse(effect[3], out var result5);
							switch (result4)
							{
							case -1:
								item.m_Tenacity += (int)((float)item.m_Tenacity * ((float)result5 / 100f));
								break;
							case -2:
								item.m_Sharp += (int)((float)item.m_Sharp * ((float)result5 / 100f));
								break;
							case -3:
								item.m_Durability += (int)((float)item.m_Durability * ((float)result5 / 100f));
								break;
							default:
								if (item.m_BaseAttri.ContainsKey(result4))
								{
									item.m_BaseAttri[result4] += (int)((float)item.m_BaseAttri[result4] * ((float)result5 / 100f));
								}
								break;
							}
						}
						finalRewards += LocalString.menpaiquestreward3;
					}
				};
				break;
			case 3:
				itemAddCiTiaoAction = delegate(Item item)
				{
					if (item.IsEquip_NOS)
					{
						int num2 = citiaoCount;
						citiaoCount = num2 + 1;
						if (item.m_WordEntryList.Count > 0 && item.m_WordEntryList.Count >= citiaoCount)
						{
							item.m_WordEntryList.RemoveAt(0);
						}
						string[] array = effect[2].Split(",");
						int.TryParse(array[Random.Range(0, array.Length)], out var result4);
						WordEntry wordEntry = WordEntry.GetWordEntry(result4);
						WordEntryItem item2 = new WordEntryItem(result4, Random.Range(wordEntry.min, wordEntry.max + 1));
						item.m_WordEntryList.Add(item2);
						finalRewards += LocalString.menpaiquestreward4;
					}
				};
				break;
			}
		}
		for (int num = 0; num < count; num++)
		{
			Item arg = PlayerController.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, 1);
			if (itemAttriAction != null)
			{
				itemAttriAction(arg);
			}
			if (itemAddCiTiaoAction != null)
			{
				itemAddCiTiaoAction(arg);
			}
		}
	}

	private void AddRewards()
	{
		itemAttriAction = null;
		itemAddCiTiaoAction = null;
		finalRewards = "";
		int[] array = rewards2;
		if (array == null || array.Length == 0)
		{
			return;
		}
		float num = 1f;
		int num2 = Random.Range(0, 100);
		if ((float)num2 > (float)GetProtype().succeed + (float)curNumber * 0.4f)
		{
			num = ((protype.difficulty == 0) ? 0.25f : ((protype.difficulty == 1) ? 0.15f : ((protype.difficulty != 2) ? 0f : 0.5f)));
		}
		switch ((MenPaiQuestRewardType)array[0])
		{
		case MenPaiQuestRewardType.属性:
		{
			int num3 = array[1];
			int num4 = array[2];
			int num5 = TalentEffectByQuest(num3);
			num4 = (int)((float)num4 * ((float)num5 / 100f) * num);
			MenPaiAttriType menPaiAttriType = (MenPaiAttriType)num3;
			if (GetProtype().group == 8 && WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity3)
			{
				float num6 = ((menPaiAttriType != MenPaiAttriType.商业) ? 0.008f : 0.002f);
				int num7 = (int)((float)npcEntity3.m_AttriManager.GetMenPaiAttri(menPaiAttriType) * num6);
				num4 = (int)((float)(num4 * (100 + num7)) / 100f);
			}
			PlayerController.Instance.m_PlayerEntity.GetMenPai().AttriManager.ModifyAttri(menPaiAttriType, num4);
			break;
		}
		case MenPaiQuestRewardType.装备:
			itemId = array[1];
			count = array[2];
			if (protype.group == 4)
			{
				List<MenPaiTalent> talentByWorkType = PlayerController.Instance.m_PlayerEntity.GetMenPai().GetTalentByWorkType(MenPaiTalentTriggerType.打造完成, MenPaiQuestGroupType.坊堂);
				CreateItem(talentByWorkType);
			}
			else if (protype.group == 8)
			{
				List<MenPaiTalent> talents = new List<MenPaiTalent>();
				CreateItem(talents);
			}
			else if (protype.group == 9)
			{
				List<MenPaiTalent> talents2 = new List<MenPaiTalent>();
				CreateItem(talents2);
			}
			else
			{
				PlayerController.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, count);
			}
			break;
		case MenPaiQuestRewardType.纳贤:
		{
			if (MenPaiView.MenPaiEntity.IsMenRenFull())
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menrenfull2);
				break;
			}
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(targetNpcId) as NpcEntity;
			NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
			if (npcEntity != null && npcEntity2 != null)
			{
				if ((float)num2 > GetCompareResult() * 100f)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.questrefused, npcEntity2.GetNpcName(), npcEntity.GetNpcName()));
					break;
				}
				Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, PlayerController.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.shuofu, npcEntity2.GetNpcName(), npcEntity.GetNpcName()));
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.manunfound);
			}
			break;
		}
		case MenPaiQuestRewardType.发展:
			break;
		}
	}

	public float GetRefreshRemainTime()
	{
		float num = (float)(PlayerQuest.mainQuestTimeSecond - initTime);
		return Mathf.Max((float)finishTime - num, 0f);
	}

	public MenPaiQuestState GetCurState()
	{
		if (initTime == 0.0)
		{
			return MenPaiQuestState.待派遣;
		}
		if (PlayerQuest.mainQuestTimeSecond < initTime + (double)finishTime)
		{
			return MenPaiQuestState.进行中;
		}
		return MenPaiQuestState.已完成;
	}

	public bool IsFinish()
	{
		return GetCurState() == MenPaiQuestState.已完成;
	}
}
