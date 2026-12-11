using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MailManager
{
	private ulong unionIdCounter = 1000uL;

	private List<MailInfo> delayMailList = new List<MailInfo>();

	public Dictionary<long, List<MailInfo>> guidMailDirFinish = new Dictionary<long, List<MailInfo>>();

	public Dictionary<long, List<MailInfo>> guidMailDirUnFinish = new Dictionary<long, List<MailInfo>>();

	private Dictionary<long, List<int>> guidMailCondIdListSpecial = new Dictionary<long, List<int>>();

	public List<long> lingJunIdList = new List<long>();

	public List<long> systemIdList = new List<long>();

	public List<long> roleOnly389List = new List<long>();

	public List<long> roleBoth389AndNormalList = new List<long>();

	public List<long> roleOnlyNormalList = new List<long>();

	public Dictionary<ulong, List<Item>> mailItemsDic = new Dictionary<ulong, List<Item>>();

	public double lastXiaYunLuTimeRewards;

	public double newlastXiaYunLuTimeRewards;

	public bool IsNpcLingJun(long guid)
	{
		return guid == 2015;
	}

	public bool IsNpcSystem(long guid)
	{
		if (guid != 31713)
		{
			return guid == 31712;
		}
		return true;
	}

	public void RemoveMailByGuid(long guid)
	{
		if (guidMailDirFinish.ContainsKey(guid))
		{
			guidMailDirFinish.Remove(guid);
		}
		if (guidMailDirUnFinish.ContainsKey(guid))
		{
			guidMailDirUnFinish.Remove(guid);
		}
		if (guidMailCondIdListSpecial.ContainsKey(guid))
		{
			guidMailCondIdListSpecial.Remove(guid);
		}
		if (roleOnly389List.Contains(guid))
		{
			roleOnly389List.Remove(guid);
		}
		if (roleBoth389AndNormalList.Contains(guid))
		{
			roleBoth389AndNormalList.Remove(guid);
		}
		if (roleOnlyNormalList.Contains(guid))
		{
			roleOnlyNormalList.Remove(guid);
		}
	}

	public List<Item> GetMailItemById(ulong _id)
	{
		if (mailItemsDic.TryGetValue(_id, out var value))
		{
			return value;
		}
		return null;
	}

	private void UpdateXiaYunLu()
	{
		if (newlastXiaYunLuTimeRewards == 0.0)
		{
			newlastXiaYunLuTimeRewards = AppGame.Instance.GetRealGamePassTime();
		}
		int num = Mathf.CeilToInt((float)((double)AppGame.Instance.GetRealGamePassTime() - newlastXiaYunLuTimeRewards) / 720f) - 1;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				Singleton<XiaYunLuManager>.Instance.FeiGeTongZhiPlayerFengLu();
			}
			newlastXiaYunLuTimeRewards = AppGame.Instance.GetRealGamePassTime();
		}
	}

	public void ManagerUpdate()
	{
		for (int i = 0; i < delayMailList.Count; i++)
		{
			if (delayMailList[i].delayLeftTime > 0f && PlayerQuest.mainQuestTimeSecond - delayMailList[i].mailTime >= (double)delayMailList[i].delayLeftTime)
			{
				delayMailList[i].delayLeftTime = 0f;
			}
			if (delayMailList[i].delayLeftTime <= 0f)
			{
				delayMailList[i].delayLeftTime = 0f;
				delayMailList[i].mailTime = PlayerQuest.mainQuestTimeSecond;
				AddMailImmediately(delayMailList[i]);
				delayMailList.RemoveAt(i);
				i--;
			}
		}
		UpdateXiaYunLu();
	}

	public void Load(JsonData data)
	{
		delayMailList.Clear();
		guidMailDirFinish.Clear();
		guidMailDirUnFinish.Clear();
		guidMailCondIdListSpecial.Clear();
		lingJunIdList.Clear();
		systemIdList.Clear();
		roleOnly389List.Clear();
		roleBoth389AndNormalList.Clear();
		roleOnlyNormalList.Clear();
		if (data.ContainsKey("delayMailList"))
		{
			delayMailList = JsonMapper.ToObject<List<MailInfo>>(data["delayMailList"].ToString());
		}
		if (data.ContainsKey("guidMailDirFinish"))
		{
			guidMailDirFinish = JsonMapper.ToObject<Dictionary<long, List<MailInfo>>>(data["guidMailDirFinish"].ToString());
			List<MailInfo> value = null;
			if (guidMailDirFinish.TryGetValue(45858L, out value))
			{
				value.Sort((MailInfo x, MailInfo y) => y.mailTime.CompareTo(x.mailTime));
				value = value.Take(20).ToList();
				guidMailDirFinish[45858L] = value;
			}
		}
		if (data.ContainsKey("guidMailDirUnFinish"))
		{
			guidMailDirUnFinish = JsonMapper.ToObject<Dictionary<long, List<MailInfo>>>(data["guidMailDirUnFinish"].ToString());
			List<MailInfo> value2 = null;
			if (guidMailDirUnFinish.TryGetValue(45858L, out value2))
			{
				value2.Sort((MailInfo x, MailInfo y) => y.mailTime.CompareTo(x.mailTime));
				value2 = value2.Take(20).ToList();
				guidMailDirUnFinish[45858L] = value2;
			}
		}
		if (data.ContainsKey("guidMailCondIdListSpecial"))
		{
			guidMailCondIdListSpecial = JsonMapper.ToObject<Dictionary<long, List<int>>>(data["guidMailCondIdListSpecial"].ToString());
		}
		if (data.ContainsKey("lingJunIdList"))
		{
			lingJunIdList = JsonMapper.ToObject<List<long>>(data["lingJunIdList"].ToString());
		}
		if (data.ContainsKey("systemIdList"))
		{
			systemIdList = JsonMapper.ToObject<List<long>>(data["systemIdList"].ToString());
		}
		if (data.ContainsKey("roleOnly389List"))
		{
			roleOnly389List = JsonMapper.ToObject<List<long>>(data["roleOnly389List"].ToString());
		}
		if (data.ContainsKey("roleBoth389AndNormalList"))
		{
			roleBoth389AndNormalList = JsonMapper.ToObject<List<long>>(data["roleBoth389AndNormalList"].ToString());
		}
		if (data.ContainsKey("roleOnlyNormalList"))
		{
			roleOnlyNormalList = JsonMapper.ToObject<List<long>>(data["roleOnlyNormalList"].ToString());
		}
		if (data.ContainsKey("unionIdCounter"))
		{
			ulong.TryParse(data["unionIdCounter"].ToString(), out unionIdCounter);
		}
		if (data.ContainsKey("mailItemsDic_Keys"))
		{
			foreach (string item2 in JsonMapper.ToObject<List<string>>(data["mailItemsDic_Keys"].ToString()))
			{
				if (!data.ContainsKey("mailItemsDic_" + item2 + "_Count"))
				{
					continue;
				}
				List<Item> list = new List<Item>();
				int num = (int)data["mailItemsDic_" + item2 + "_Count"];
				for (int num2 = 0; num2 < num; num2++)
				{
					if (data.ContainsKey($"mailItemsDic_{item2}_Index_{num2}"))
					{
						Item item = new Item();
						item.Load(data[$"mailItemsDic_{item2}_Index_{num2}"]);
						if (item.GetItemPro() != null)
						{
							list.Add(item);
						}
					}
				}
				if (ulong.TryParse(item2, out var result))
				{
					mailItemsDic.Add(result, list);
				}
			}
		}
		if (data.ContainsKey("newlastXiaYunLuTimeRewards"))
		{
			newlastXiaYunLuTimeRewards = double.Parse(data["newlastXiaYunLuTimeRewards"].ToString());
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (delayMailList.Count > 0)
		{
			data.WritePropertyJson("delayMailList", delayMailList);
		}
		if (guidMailDirFinish.Count > 0)
		{
			data.WritePropertyJson("guidMailDirFinish", guidMailDirFinish);
		}
		if (guidMailDirUnFinish.Count > 0)
		{
			data.WritePropertyJson("guidMailDirUnFinish", guidMailDirUnFinish);
		}
		if (guidMailCondIdListSpecial.Count > 0)
		{
			data.WritePropertyJson("guidMailCondIdListSpecial", guidMailCondIdListSpecial);
		}
		if (lingJunIdList.Count > 0)
		{
			data.WritePropertyJson("lingJunIdList", lingJunIdList);
		}
		if (systemIdList.Count > 0)
		{
			data.WritePropertyJson("systemIdList", systemIdList);
		}
		if (roleOnly389List.Count > 0)
		{
			data.WritePropertyJson("roleOnly389List", roleOnly389List);
		}
		if (roleBoth389AndNormalList.Count > 0)
		{
			data.WritePropertyJson("roleBoth389AndNormalList", roleBoth389AndNormalList);
		}
		if (roleOnlyNormalList.Count > 0)
		{
			data.WritePropertyJson("roleOnlyNormalList", roleOnlyNormalList);
		}
		data.WriteProperty("unionIdCounter", unionIdCounter.ToString());
		data.WriteProperty("newlastXiaYunLuTimeRewards", newlastXiaYunLuTimeRewards);
		if (mailItemsDic.Count <= 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<ulong, List<Item>> item in mailItemsDic)
		{
			string text = item.Key.ToString();
			list.Add(text);
			List<Item> value = item.Value;
			data.WriteProperty("mailItemsDic_" + text + "_Count", value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap = data.NewJsonData($"mailItemsDic_{text}_Index_{i}");
				jsonWriterWrap.WriteObjectStart();
				value[i].Save(jsonWriterWrap);
				jsonWriterWrap.WriteEndObject();
			}
		}
		data.WritePropertyJson("mailItemsDic_Keys", list);
	}

	public void OnTrigger(AnswerViewNew.ExtraConditonType triggerType)
	{
		if (!MailCondition.mTemplateListDicSpecial.ContainsKey((int)triggerType))
		{
			return;
		}
		foreach (int item in MailCondition.mTemplateListDicSpecial[(int)triggerType])
		{
			MailCondition infoById = MailCondition.GetInfoById(item);
			if (infoById == null || !AnswerViewNew.IsMatchMultCondition(infoById.triggerCondition, null))
			{
				continue;
			}
			foreach (int npcSpecial in infoById.npcSpecialList)
			{
				if (!guidMailCondIdListSpecial.ContainsKey(npcSpecial))
				{
					guidMailCondIdListSpecial.Add(npcSpecial, new List<int>());
				}
				if (!guidMailCondIdListSpecial[npcSpecial].Contains(infoById.id))
				{
					AddMail(npcSpecial, infoById, infoById.id);
					guidMailCondIdListSpecial[npcSpecial].Add(infoById.id);
				}
			}
		}
	}

	public void AddMail(long npcGuid, MailCondition mailCondition, int falagId = 0)
	{
		if (mailCondition == null)
		{
			return;
		}
		bool flag = false;
		string text = "";
		switch ((MailSubType)mailCondition.mailSubtype)
		{
		case MailSubType.INCOME_WEITUO:
			text = 0.ToString();
			flag = true;
			break;
		case MailSubType.INCOME_SONGLI:
		{
			List<long> giftItemIdList2 = GetGiftItemIdList(npcGuid, mailCondition);
			for (int j = 0; j < giftItemIdList2.Count; j++)
			{
				text = ((j != giftItemIdList2.Count - 1) ? (text + giftItemIdList2[j] + "|") : (text + giftItemIdList2[j]));
			}
			flag = giftItemIdList2.Count > 0;
			break;
		}
		case MailSubType.INCOME_CHAT:
			flag = true;
			break;
		case MailSubType.INCOME_QINGBAO:
			flag = true;
			break;
		case MailSubType.INCOME_SUOYAOLIWU:
		{
			List<long> giftItemIdList = GetGiftItemIdList(npcGuid, mailCondition);
			for (int i = 0; i < giftItemIdList.Count; i++)
			{
				text = ((i != giftItemIdList.Count - 1) ? (text + giftItemIdList[i] + "|") : (text + giftItemIdList[i]));
			}
			flag = giftItemIdList.Count > 0;
			break;
		}
		case MailSubType.INCOME_INVATE_XIAYUNLU:
		case MailSubType.INCOME_CHAT_LINGJUN:
		case MailSubType.INCOME_INVITE_ACCEPTWEITUO:
		case MailSubType.INCOME_XIAYUNBANG_PAIMING:
		case MailSubType.INCOME_XIAYUNBANG_FENGLU:
			flag = true;
			break;
		}
		if (!flag)
		{
			return;
		}
		int descId = 0;
		if (MailCondition.IsSpecial(mailCondition.id))
		{
			RandomTalk infoById = RandomTalk.GetInfoById(mailCondition.randomTalkId);
			if (infoById != null)
			{
				descId = infoById.stringId;
			}
		}
		else
		{
			List<int> randomTalkDialogIdList = GetRandomTalkDialogIdList((MailSubType)mailCondition.mailSubtype, 1, mailCondition);
			if (randomTalkDialogIdList.Count == 1)
			{
				descId = randomTalkDialogIdList[0];
			}
		}
		AddMail(npcGuid, MailType.MT_INCOMEMAIL, (MailSubType)mailCondition.mailSubtype, descId, text, falagId, mailCondition.delayTime);
	}

	public bool AddMailRole(long npcGuid)
	{
		if (WorldManager.Instance.IsPlayer(npcGuid))
		{
			return false;
		}
		if (!(WorldManager.Instance.GetEntity(npcGuid) is NpcEntity npcEntity))
		{
			return false;
		}
		if (IsNpcLingJun(npcGuid))
		{
			return false;
		}
		if (IsNpcSystem(npcGuid) && !systemIdList.Contains(npcGuid))
		{
			systemIdList.Add(npcGuid);
		}
		if (!guidMailDirFinish.ContainsKey(npcGuid))
		{
			guidMailDirFinish.Add(npcGuid, new List<MailInfo>());
			guidMailDirUnFinish.Add(npcGuid, new List<MailInfo>());
			if (!IsNpcLingJun(npcGuid) && (npcEntity.m_NpcPrototype.npcAttribute & 0x10) == 0)
			{
				CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
				if (commonTipView != null)
				{
					commonTipView.PopTiShiMsg(string.Format(LocalString.canfeige, npcEntity.GetNpcName()));
				}
			}
		}
		return true;
	}

	public int GetAllUnReadCount()
	{
		int num = 0;
		foreach (KeyValuePair<long, List<MailInfo>> item in guidMailDirUnFinish)
		{
			num += GetMailUnReadCount(item.Key);
		}
		return num;
	}

	public int GetMailUnReadCount(long npcGuid)
	{
		int num = 0;
		if (guidMailDirUnFinish.ContainsKey(npcGuid))
		{
			foreach (MailInfo item in guidMailDirUnFinish[npcGuid])
			{
				if (item != null && !IsNpcLingJun(npcGuid) && !item.mbRead)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void SetMailRead(long npcGuid)
	{
		bool flag = false;
		if (!guidMailDirUnFinish.ContainsKey(npcGuid))
		{
			return;
		}
		for (int i = 0; i < guidMailDirUnFinish[npcGuid].Count; i++)
		{
			if (guidMailDirUnFinish[npcGuid][i] == null || guidMailDirUnFinish[npcGuid][i].mbRead)
			{
				continue;
			}
			guidMailDirUnFinish[npcGuid][i].mbRead = true;
			if (guidMailDirUnFinish[npcGuid][i].mailSubType == MailSubType.INCOME_SUOYAOLIWU)
			{
				continue;
			}
			if (guidMailDirUnFinish[npcGuid][i].mailSubType == MailSubType.INCOME_XIAYUNBANG_PAIMING)
			{
				string[] array = guidMailDirUnFinish[npcGuid][i].contentStr.Split('&');
				new Dictionary<int, int>();
				if (array.Length >= 2)
				{
					string[] array2 = array[1].Split(';');
					int result = 0;
					int result2 = 0;
					for (int j = 0; j < array2.Length; j++)
					{
						string[] array3 = array2[j].Split('|');
						int.TryParse(array3[0], out result);
						int.TryParse(array3[1], out result2);
						if (ItemPrototype.GetItemPrototype(result) != null && result2 > 0)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(result, result2);
						}
					}
				}
			}
			if (guidMailDirUnFinish[npcGuid][i].mailSubType == MailSubType.INCOME_XIAYUNBANG_FENGLU)
			{
				string[] array4 = guidMailDirUnFinish[npcGuid][i].contentStr.Split(';');
				int result3 = 0;
				int result4 = 0;
				for (int k = 0; k < array4.Length; k++)
				{
					string[] array5 = array4[k].Split('|');
					int.TryParse(array5[0], out result3);
					int.TryParse(array5[1], out result4);
					if (ItemPrototype.GetItemPrototype(result3) != null && result4 > 0)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(result3, result4);
					}
				}
			}
			else if (guidMailDirUnFinish[npcGuid][i].mailSubType == MailSubType.INCOME_ShiHao)
			{
				RelationShipManager.Instance.ModifyHaoganValue(guidMailDirUnFinish[npcGuid][i].npcGuid, WorldManager.Instance.m_PlayerEntity.guid, 5);
			}
			if (!new List<MailSubType>
			{
				MailSubType.INCOME_NpcPresent,
				MailSubType.INCOME_NpcEntrust,
				MailSubType.INCOME_Exchange,
				MailSubType.INCOME_JieBai,
				MailSubType.INCOME_Marry
			}.Contains(guidMailDirUnFinish[npcGuid][i].mailSubType))
			{
				guidMailDirUnFinish[npcGuid][i].mbFinish = true;
			}
			guidMailDirFinish[npcGuid].Add(guidMailDirUnFinish[npcGuid][i]);
			guidMailDirUnFinish[npcGuid].Remove(guidMailDirUnFinish[npcGuid][i]);
			i--;
			if (!flag)
			{
				flag = true;
			}
		}
		if (flag)
		{
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_MailFinish);
		}
		MPEventArgs e = new MPEventArgs(MPETypes.ON_MAIL_REFRESH_COUNT);
		e.UID = (ulong)npcGuid;
		MPEventManager.Instance.AddNewEvent(e);
		AppGame.Instance.StartCoroutine(MailFinishConditionCheckRoutine());
	}

	private IEnumerator MailFinishConditionCheckRoutine()
	{
		while (MainUILayer.Instance.TopForm() is MailView)
		{
			yield return null;
		}
		PlayerQuest obj = WorldManager.Instance.m_PlayerEntity?.m_Quest;
		obj.DispatchQiYuConditionCheck(NewConditionType.MailFinish);
		obj.DispatchJieMiConditionCheck(NewConditionType.MailFinish);
	}

	public void SetMailFinish(MailInfo mailInfo)
	{
		bool flag = false;
		bool flag2 = false;
		long npcGuid = mailInfo.npcGuid;
		if (guidMailDirUnFinish.ContainsKey(npcGuid))
		{
			foreach (MailInfo item in guidMailDirUnFinish[npcGuid])
			{
				if (item != null && item.mailType == mailInfo.mailType && item.mailSubType == mailInfo.mailSubType && item.descId == mailInfo.descId && item.contentStr == mailInfo.contentStr && item.mailTime == mailInfo.mailTime)
				{
					item.mbFinish = true;
					item.mbRead = true;
					flag2 = true;
					guidMailDirFinish[npcGuid].Add(item);
					guidMailDirUnFinish[npcGuid].Remove(item);
					if (!flag)
					{
						flag = true;
					}
					break;
				}
			}
		}
		if (flag)
		{
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_MailFinish);
		}
		if (flag2)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.ON_MAIL_REFRESH_COUNT);
			e.UID = (ulong)npcGuid;
			MPEventManager.Instance.AddNewEvent(e);
			AppGame.Instance.StartCoroutine(MailFinishConditionCheckRoutine());
		}
	}

	public bool IsNpcMailfish(long npcGuid, int flagId)
	{
		if (guidMailDirFinish.ContainsKey(npcGuid))
		{
			foreach (MailInfo item in guidMailDirFinish[npcGuid])
			{
				if (item.flagId == flagId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsFeiGeHaoYou(int npcGuid)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_MailManager.guidMailDirFinish.ContainsKey(npcGuid))
		{
			return RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, npcGuid) > 5;
		}
		return false;
	}

	public MailInfo AddMail(long npcGuid, MailType mailType, MailSubType mailSubType, int descId, string mailContentStr = "", int flagId = 0, float delayLeftTime = 0f, List<Item> mailItems = null, List<long> mailContentNew = null)
	{
		if (mailSubType == MailSubType.INCOME_QINGBAO || (uint)(mailSubType - 8) <= 1u)
		{
			if (roleOnlyNormalList.Contains(npcGuid))
			{
				if (!roleBoth389AndNormalList.Contains(npcGuid))
				{
					roleBoth389AndNormalList.Add(npcGuid);
				}
				roleOnlyNormalList.Remove(npcGuid);
			}
			else if (!roleOnly389List.Contains(npcGuid))
			{
				roleOnly389List.Add(npcGuid);
			}
		}
		else if (roleOnly389List.Contains(npcGuid))
		{
			if (!roleBoth389AndNormalList.Contains(npcGuid))
			{
				roleBoth389AndNormalList.Add(npcGuid);
			}
			roleOnly389List.Remove(npcGuid);
		}
		else if (!roleOnlyNormalList.Contains(npcGuid))
		{
			roleOnlyNormalList.Add(npcGuid);
		}
		MailInfo mailInfo = new MailInfo();
		mailInfo.npcGuid = npcGuid;
		mailInfo.mailType = mailType;
		mailInfo.mailSubType = mailSubType;
		mailInfo.descId = descId;
		mailInfo.contentStr = mailContentStr;
		mailInfo.mbFinish = false;
		mailInfo.mbRead = false;
		mailInfo.mailTime = PlayerQuest.mainQuestTimeSecond;
		mailInfo.delayLeftTime = delayLeftTime;
		mailInfo.flagId = flagId;
		mailInfo.unionId = unionIdCounter++;
		mailInfo.contentNew = mailContentNew;
		if (mailItems != null && mailItems.Count > 0)
		{
			List<Item> list = new List<Item>();
			list.AddRange(mailItems);
			mailItemsDic[mailInfo.unionId] = list;
		}
		if (delayLeftTime > 0f)
		{
			delayMailList.Add(mailInfo);
		}
		else
		{
			AddMailImmediately(mailInfo);
		}
		return mailInfo;
	}

	private void AddMailImmediately(MailInfo mailInfo)
	{
		if (mailInfo == null || !AddMailRole(mailInfo.npcGuid))
		{
			return;
		}
		if (mailInfo.mbFinish)
		{
			guidMailDirFinish[mailInfo.npcGuid].Add(mailInfo);
		}
		else
		{
			guidMailDirUnFinish[mailInfo.npcGuid].Add(mailInfo);
		}
		switch (mailInfo.mailSubType)
		{
		case MailSubType.INCOME_SONGLI:
		{
			new List<UIItemData>();
			string[] array2 = mailInfo.contentStr.Split('|');
			for (int i = 0; i < array2.Length; i++)
			{
				int num2 = int.Parse(array2[i]);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num2, 1);
			}
			break;
		}
		case MailSubType.INCOME_PAIMAIHANG_GETITEM:
		{
			if (!mailItemsDic.TryGetValue(mailInfo.unionId, out var value))
			{
				break;
			}
			foreach (Item item in value)
			{
				if (item.m_ChengJiaoSuccess)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1).CreateData(item);
					continue;
				}
				int chuJiaPrice = item.m_ChuJiaPrice;
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, chuJiaPrice);
			}
			break;
		}
		case MailSubType.INCOME_绝影楼杀人杀完了:
			try
			{
				string[] array = mailInfo.contentStr.Split("|");
				int num = int.Parse(array[0]);
				UnitEntity entity = WorldManager.Instance.GetEntity(num);
				if (entity != null)
				{
					if (entity is NpcEntity npcEntity)
					{
						npcEntity.SetDead(isDead: true);
					}
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -8);
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -5);
				}
				mailInfo.contentStr = array[1];
				if (mailInfo.contentNew != null)
				{
					string str = Singleton<LocalMgr>.Instance.GetStr((int)(-mailInfo.contentNew[0]));
					mailInfo.contentStr = str.Split("|")[1];
				}
			}
			catch (Exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("mail is error!!");
				}
			}
			break;
		case MailSubType.INCOME_京谕珠散落至天下各处提示语:
		case MailSubType.INCOME_京谕珠散落至天下各处:
			mailInfo.contentStr = mailInfo.contentStr;
			break;
		}
		AudioController.Play("system_feige");
		MPEventArgs e = new MPEventArgs(MPETypes.ON_MAIL_REFRESH);
		e.UID = (ulong)mailInfo.npcGuid;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public List<MailInfo> GetMailInfoList(long npcGuid, MailType mailType, MailSubType mailSubType, bool mbReply)
	{
		List<MailInfo> list = new List<MailInfo>();
		foreach (MailInfo mailInfo in GetMailInfoList(npcGuid))
		{
			if (mailInfo != null && mailInfo.mailType == mailType && mailInfo.mailSubType == mailSubType && mailInfo.mbFinish == mbReply)
			{
				list.Add(mailInfo);
			}
		}
		return list;
	}

	public List<MailInfo> GetMailInfoList(long npcGuid)
	{
		List<MailInfo> list = new List<MailInfo>();
		if (guidMailDirUnFinish.ContainsKey(npcGuid))
		{
			foreach (MailInfo item in guidMailDirUnFinish[npcGuid])
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		if (guidMailDirFinish.ContainsKey(npcGuid))
		{
			foreach (MailInfo item2 in guidMailDirFinish[npcGuid])
			{
				if (item2 != null)
				{
					list.Add(item2);
				}
			}
		}
		list.Sort((MailInfo x, MailInfo y) => x.mailTime.CompareTo(y.mailTime));
		return list;
	}

	private List<long> GetGiftItemIdList(long npcGuid, MailCondition mailCondition)
	{
		List<long> result = new List<long>();
		if (mailCondition == null)
		{
			return result;
		}
		Gift gift = null;
		gift = ((!MailCondition.IsSpecial(mailCondition.id)) ? Gift.GetMailGiftByAttriAtendency(npcGuid, mailCondition.giftSystemIdList) : Gift.GetInfoById(mailCondition.giftSystemIdList[0]));
		if (gift != null)
		{
			result = Gift.GetMailGiftItemIdList(gift.id);
		}
		return result;
	}

	public List<int> GetRandomTalkDialogIdList(MailSubType mailSubType, int randomCount, MailCondition mailCondition = null)
	{
		List<int> list = new List<int>();
		List<RandomTalk> list2 = new List<RandomTalk>();
		if (mailCondition != null && Tools.IsStrAvailable(mailCondition.npcSpecialCondition))
		{
			RandomTalk infoById = RandomTalk.GetInfoById(mailCondition.giftSystemIdList[0]);
			if (infoById != null)
			{
				list2.Add(infoById);
			}
		}
		else if (RandomTalk.mTemplateMailDic.ContainsKey((int)(mailSubType + 200)))
		{
			list2 = RandomTalk.mTemplateMailDic[(int)(mailSubType + 200)];
		}
		List<RandomTalk> list3 = new List<RandomTalk>();
		foreach (RandomTalk item in list2)
		{
			list3.Add(item);
		}
		if (list3.Count > 0)
		{
			randomCount = Mathf.Min(randomCount, list3.Count);
			for (int i = 0; i < randomCount; i++)
			{
				int index = UnityEngine.Random.Range(0, list3.Count);
				list.Add(list3[index].stringId);
				list3.RemoveAt(index);
			}
		}
		return list;
	}

	public void ResetLingJunMail()
	{
		foreach (long lingJunId in lingJunIdList)
		{
			if (guidMailDirFinish.ContainsKey(lingJunId))
			{
				guidMailDirFinish[lingJunId].Clear();
			}
			if (guidMailDirUnFinish.ContainsKey(lingJunId))
			{
				guidMailDirUnFinish[lingJunId].Clear();
			}
			MailCondition infoById = MailCondition.GetInfoById(2015001);
			if (infoById != null)
			{
				AddMail(lingJunId, infoById);
			}
		}
	}
}
