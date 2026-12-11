using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailChatItemSlot : MonoBehaviour
{
	public MailView m_mailView;

	public MailInfo itemData;

	public GameObject leftPart;

	public Image left_icon;

	public GameObject left_gbbtnReply;

	public TextMeshProUGUI left_btnReplyText;

	public TextMeshProUGUI left_descText;

	public GameObject gbLeftLiWuPart;

	public UIItemGrid left_liwuGrid;

	public TextMeshProUGUI left_liwutitleText;

	public GameObject rightPart;

	public Image right_icon;

	public TextMeshProUGUI right_descText;

	public GameObject gbRightLiWuPart;

	public UIItemGrid right_liwuGrid;

	public TextMeshProUGUI right_liwutitleText;

	public GameObject gbRightDesc;

	public GameObject gbSystemReplyPart;

	public RectTransform leftLayout;

	public RectTransform rightLayout;

	public RectTransform leftDescLayout;

	public RectTransform rightDescLayout;

	private PointerInOutClickComponnet pointerInOutClick;

	private NpcEntity npcEntity => WorldManager.Instance.GetEntity(itemData.npcGuid) as NpcEntity;

	private void Awake()
	{
		pointerInOutClick = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
	}

	public void OnReset(MailInfo _info)
	{
		itemData = _info;
		pointerInOutClick.On_MouseClick = null;
		if (itemData != null && npcEntity != null)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		gbLeftLiWuPart.SetActive(value: false);
		gbRightLiWuPart.SetActive(value: false);
		gbSystemReplyPart.SetActive(value: false);
		try
		{
			switch (itemData.mailType)
			{
			case MailType.MT_INCOMEMAIL:
				leftPart.SetActive(value: true);
				rightPart.SetActive(value: false);
				left_icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, this.npcEntity.GetHeadIcon().ToString());
				left_gbbtnReply.SetActive(!itemData.mbFinish);
				left_descText.SetLocalText(DataManager.GetStringLangById(itemData.descId, itemData));
				left_gbbtnReply.SetActive(value: false);
				left_btnReplyText.SetLocalText(LocalString.accept);
				switch (itemData.mailSubType)
				{
				case MailSubType.INCOME_SONGLI:
				{
					List<UIItemData> list2 = new List<UIItemData>();
					string[] array = itemData.contentStr.Split('|');
					foreach (string s2 in array)
					{
						MailLiWuItemData mailLiWuItemData2 = new MailLiWuItemData();
						mailLiWuItemData2.mailInfo = itemData;
						mailLiWuItemData2.id = int.Parse(s2);
						list2.Add(mailLiWuItemData2);
					}
					left_liwuGrid.DataProvider = list2;
					gbLeftLiWuPart.SetActive(value: true);
					left_liwutitleText.SetLocalText(LocalString.presenttoyou);
					break;
				}
				case MailSubType.INCOME_CHAT:
					left_gbbtnReply.SetActive(value: true);
					if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					break;
				case MailSubType.INCOME_QINGBAO:
					if (itemData.contentNew != null)
					{
						if (itemData.contentNew[0] == 0L)
						{
							if (WorldManager.Instance.GetEntity(itemData.contentNew[1], mbFromUI: true) is NpcEntity npcEntity)
							{
								string npcName = npcEntity.GetNpcName();
								Vector3 savePos = npcEntity.savePos;
								string text = MapManager.Instance.GetPosAreaName(savePos);
								if (!string.IsNullOrEmpty(text))
								{
									text = "（" + text + "）";
								}
								string str2 = Stringlang.GetStr(npcEntity.titleId);
								int npcBangIndexNew = Singleton<XiaYunLuManager>.Instance.GetNpcBangIndexNew(npcEntity.guid);
								string bangName = Singleton<XiaYunLuManager>.Instance.GetBangName(npcEntity.guid);
								string text2 = "";
								text2 = (npcEntity.isActive ? string.Format(LocalString.position, str2, npcName, text, (int)savePos.x, (int)savePos.z) : string.Format(LocalString.position2, str2, npcName, text, (int)savePos.x, (int)savePos.z));
								if (npcBangIndexNew > 0)
								{
									text2 = string.Format(LocalString.rank2, bangName, npcBangIndexNew) + text2;
								}
								left_descText.SetLocalText(text2);
							}
						}
						else if (itemData.contentNew[0] == 1)
						{
							string nameStr = ItemPrototype.GetNameStr(itemData.contentNew[0]);
							string text3 = string.Format(LocalString.datingsongda, nameStr);
							left_descText.SetLocalText(text3);
						}
					}
					else if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					pointerInOutClick.On_MouseClick = delegate
					{
						CheckTextLink(left_descText);
					};
					break;
				case MailSubType.INCOME_SUOYAOLIWU:
				{
					List<UIItemData> list3 = new List<UIItemData>();
					string[] array = itemData.contentStr.Split('|');
					foreach (string s3 in array)
					{
						MailLiWuItemData mailLiWuItemData3 = new MailLiWuItemData();
						mailLiWuItemData3.mailInfo = itemData;
						mailLiWuItemData3.id = int.Parse(s3);
						list3.Add(mailLiWuItemData3);
					}
					left_liwuGrid.DataProvider = list3;
					gbLeftLiWuPart.SetActive(value: true);
					left_liwutitleText.SetLocalText(LocalString.presentfromyou);
					left_gbbtnReply.SetActive(!itemData.mbFinish);
					break;
				}
				case MailSubType.INCOME_VISIT:
					pointerInOutClick.On_MouseClick = delegate
					{
						CheckTextLink(left_descText);
					};
					break;
				case MailSubType.INCOME_INVATE_XIAYUNLU:
					left_btnReplyText.SetLocalText(LocalString.check);
					left_gbbtnReply.SetActive(value: true);
					break;
				case MailSubType.INCOME_CHAT_LINGJUN:
					left_gbbtnReply.SetActive(value: true);
					break;
				case MailSubType.INCOME_XIAYUNBANG_PAIMING:
				{
					StringBuilder stringBuilder2 = new StringBuilder(DataManager.GetStringLangById(itemData.descId));
					string text6 = "";
					string[] array2 = itemData.contentStr.Split('&');
					text6 = ((itemData.contentNew == null) ? array2[0] : string.Format(LocalString.bangRank, Singleton<XiaYunLuManager>.Instance.GetNameByIndex((int)itemData.contentNew[0]), Singleton<XiaYunLuManager>.Instance.GetNpcBangIndexByIndex((int)itemData.contentNew[0]).ToString(), ""));
					new Dictionary<int, int>();
					if (array2.Length >= 2)
					{
						stringBuilder2.Append(text6);
						stringBuilder2.Append(LocalString.gotpresent);
						string[] array3 = array2[1].Split(';');
						int result = 0;
						int result2 = 0;
						for (int num2 = 0; num2 < array3.Length; num2++)
						{
							string[] array4 = array3[num2].Split('|');
							int.TryParse(array4[0], out result);
							int.TryParse(array4[1], out result2);
							if (ItemPrototype.GetItemPrototype(result) != null)
							{
								stringBuilder2.Append(ItemPrototype.GetNameStr(result));
								stringBuilder2.Append("*");
								stringBuilder2.Append(result2.ToString());
								if (num2 != array3.Length - 1)
								{
									stringBuilder2.Append(",");
								}
							}
						}
					}
					left_descText.SetLocalText(stringBuilder2.ToString());
					break;
				}
				case MailSubType.INCOME_PAIMAIHANG_GETITEM:
					left_descText.SetLocalText(itemData.contentStr);
					if (itemData.contentNew != null)
					{
						string randomName = "";
						if (itemData.contentNew[1] >= 0)
						{
							RandomName.RandomNameStr((NpcProBaseType)itemData.contentNew[1], ref randomName);
						}
						else
						{
							randomName = (WorldManager.Instance.GetEntity(itemData.contentNew[2], mbFromUI: true) as NpcEntity).GetNpcName();
						}
						string str = Singleton<LocalMgr>.Instance.GetStr((int)(-itemData.contentNew[0]));
						left_descText.SetLocalText(string.Format(str, randomName, itemData.contentNew[3], ItemPrototype.GetNameStr(itemData.contentNew[4])));
					}
					break;
				case MailSubType.INCOME_绝影楼杀人杀完了:
					if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					break;
				case MailSubType.INCOME_京谕珠散落至天下各处提示语:
					left_gbbtnReply.SetActive(value: true);
					if (itemData.contentNew != null)
					{
						left_descText.SetLocalText(Singleton<LocalMgr>.Instance.GetStr(-(int)itemData.contentNew[0]));
					}
					else if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					break;
				case MailSubType.INCOME_京谕珠散落至天下各处:
					left_gbbtnReply.SetActive(value: true);
					if (itemData.contentNew != null)
					{
						string text4 = "";
						if (itemData.contentNew[0] == -1)
						{
							text4 = LocalString.jingyuzhuxiaoxi;
						}
						else if (itemData.contentNew[0] == -2)
						{
							text4 = LocalString.jingyuzhuxiaoxi2;
						}
						else
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append(LocalString.jingyuzhuprefix);
							for (int num = 0; num < itemData.contentNew.Count; num++)
							{
								UnitEntity entity = WorldManager.Instance.GetEntity(itemData.contentNew[num], mbFromUI: true);
								if (entity != null)
								{
									Vector2 vector = new Vector2(entity.savePos.x, entity.savePos.z);
									string text5 = $"<link={entity.savePos.x}|{entity.savePos.z}>" + vector.ToString("F0") + "</link>";
									if (entity is TreasureEntity)
									{
										stringBuilder.Append(LocalString.box + " " + text5 + "  ");
									}
									else if (entity is NpcEntity npcEntity2)
									{
										stringBuilder.Append(npcEntity2.GetNpcName() + " : " + text5 + "  ");
									}
									else
									{
										stringBuilder.Append(text5 + "，");
									}
								}
							}
							stringBuilder.Append(LocalString.jingyuzhusuffix);
							text4 = stringBuilder.ToString();
						}
						left_descText.SetLocalText(text4);
					}
					else if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					pointerInOutClick.On_MouseClick = delegate
					{
						CheckTextLink(left_descText);
					};
					break;
				case MailSubType.INCOME_Exchange:
				case MailSubType.INCOME_NpcPresent:
				{
					gbLeftLiWuPart.SetActive(value: true);
					left_gbbtnReply.SetActive(value: true);
					if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					List<Item> mailItemById = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailItemById(itemData.unionId);
					List<UIItemData> dataProvider = new List<UIItemData>();
					if (mailItemById != null)
					{
						dataProvider = ((IEnumerable<Item>)mailItemById).Select((Func<Item, UIItemData>)((Item e) => new MailLiWuItemData
						{
							mailInfo = itemData,
							id = e.m_pProtoId,
							count = e.Amount_NOS
						})).ToList();
					}
					left_liwuGrid.DataProvider = dataProvider;
					break;
				}
				case MailSubType.INCOME_NpcEntrust:
					left_gbbtnReply.SetActive(value: true);
					if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					break;
				case MailSubType.INCOME_Teleport:
					WorldManager.Instance.GetEntity(itemData.npcGuid);
					if (this.npcEntity != null && !this.npcEntity.IsRandomNpc())
					{
						left_descText.SetLocalText(Stringlang.GetStr(155215L));
					}
					else if (Tools.IsStrAvailable(itemData.contentStr))
					{
						left_descText.SetLocalText(itemData.contentStr);
					}
					break;
				case MailSubType.INCOME_JieBai:
				case MailSubType.INCOME_Marry:
					left_gbbtnReply.SetActive(value: true);
					break;
				case MailSubType.INCOME_WEITUO:
				case MailSubType.INCOME_CHAT_REPLY:
				case MailSubType.INCOME_SUOYAOLIWU_THANKS:
				case MailSubType.INCOME_INVITE_ACCEPTWEITUO:
				case MailSubType.INCOME_XIAYUNBANG_FENGLU:
				case MailSubType.INCOME_ShiHao:
					break;
				}
				break;
			case MailType.MT_SENDMAIL:
				leftPart.SetActive(value: false);
				rightPart.SetActive(value: true);
				gbRightDesc.SetActive(value: true);
				gbSystemReplyPart.SetActive(value: false);
				right_descText.SetLocalText(DataManager.GetStringLangById(itemData.descId));
				right_icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, WorldManager.Instance.m_PlayerEntity.guid.ToString());
				switch (itemData.mailSubType)
				{
				case MailSubType.SEND_SONGLI:
				case MailSubType.SEND_SUOYAOLIWU_REPLY_SUCCESS:
				{
					List<UIItemData> list = new List<UIItemData>();
					string[] array = itemData.contentStr.Split('|');
					foreach (string s in array)
					{
						MailLiWuItemData mailLiWuItemData = new MailLiWuItemData();
						mailLiWuItemData.mailInfo = itemData;
						mailLiWuItemData.id = int.Parse(s);
						list.Add(mailLiWuItemData);
					}
					right_liwuGrid.DataProvider = list;
					gbRightLiWuPart.SetActive(value: true);
					right_liwutitleText.SetLocalText((itemData.mailSubType == MailSubType.SEND_SONGLI) ? LocalString.presentout : LocalString.presentin);
					break;
				}
				case MailSubType.SEND_LINGJUN:
					gbRightDesc.SetActive(value: false);
					gbSystemReplyPart.SetActive(value: true);
					break;
				case MailSubType.SEND_SPECIALEVENT:
				case MailSubType.SEND_CHAT_REPLY:
				case MailSubType.SEND_SUOYAOLIWU_REPLY_FAIL:
					break;
				}
				break;
			}
		}
		catch (Exception message)
		{
			Debuger.LogError(message);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rightDescLayout);
		LayoutRebuilder.ForceRebuildLayoutImmediate(leftDescLayout);
		LayoutRebuilder.ForceRebuildLayoutImmediate(leftLayout);
		LayoutRebuilder.ForceRebuildLayoutImmediate(rightLayout);
		AppGame.Instance.WaitFrameDo(1, delegate
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rightDescLayout);
			LayoutRebuilder.ForceRebuildLayoutImmediate(leftDescLayout);
			LayoutRebuilder.ForceRebuildLayoutImmediate(leftLayout);
			LayoutRebuilder.ForceRebuildLayoutImmediate(rightLayout);
		});
	}

	public static void CheckTextLink(TextMeshProUGUI textMeshProUGUI)
	{
		int num = TMP_TextUtilities.FindIntersectingLink(textMeshProUGUI, Input.mousePosition, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null);
		if (num == -1)
		{
			return;
		}
		TMP_LinkInfo tMP_LinkInfo = textMeshProUGUI.textInfo.linkInfo[num];
		string linkID = tMP_LinkInfo.GetLinkID();
		if (!string.IsNullOrEmpty(linkID))
		{
			string[] array = linkID.Split("|");
			if (array.Length == 2)
			{
				float.TryParse(array[0], out var result);
				float.TryParse(array[1], out var result2);
				Vector3 vector = new Vector3((int)result, 0f, (int)result2);
				WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = vector;
				MapManager.Instance?.OpenMapViewAndSetMapShowPos(vector);
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(tMP_LinkInfo.GetLinkID());
		}
	}

	public void OnSelected()
	{
		_ = itemData;
	}

	public void OnClickReply()
	{
		if (itemData == null)
		{
			return;
		}
		if (itemData.mailType != MailType.MT_INCOMEMAIL)
		{
			_ = 1;
			return;
		}
		switch (itemData.mailSubType)
		{
		case MailSubType.INCOME_SUOYAOLIWU:
		{
			List<int> list = new List<int>();
			string[] array = itemData.contentStr.Split('|');
			foreach (string s in array)
			{
				list.Add(int.Parse(s));
			}
			if (list.Count <= 0)
			{
				break;
			}
			bool flag = false;
			string text = "";
			for (int j = 0; j < list.Count; j++)
			{
				int num = list[j];
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num, IncEqu: false) > 0)
				{
					flag = true;
					text = ((j != 0) ? (text + "|" + num) : num.ToString());
					continue;
				}
				flag = false;
				break;
			}
			if (flag)
			{
				int descId = 0;
				List<int> randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_SUOYAOLIWU_REPLY_SUCCESS, 1);
				if (randomTalkDialogIdList.Count == 1)
				{
					descId = randomTalkDialogIdList[0];
				}
				WorldManager.Instance.m_PlayerEntity.m_MailManager.SetMailFinish(itemData);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_SUOYAOLIWU_REPLY_SUCCESS, descId, text);
				foreach (int item in list)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, 1);
				}
				List<int> randomTalkDialogIdList2 = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.INCOME_SUOYAOLIWU_THANKS, 1);
				if (randomTalkDialogIdList2.Count == 1)
				{
					descId = randomTalkDialogIdList2[0];
				}
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_SUOYAOLIWU_THANKS, descId, "", 0, 1f);
			}
			else
			{
				int descId2 = 0;
				List<int> randomTalkDialogIdList3 = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_SUOYAOLIWU_REPLY_FAIL, 1);
				if (randomTalkDialogIdList3.Count == 1)
				{
					descId2 = randomTalkDialogIdList3[0];
				}
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_SUOYAOLIWU_REPLY_FAIL, descId2);
			}
			break;
		}
		case MailSubType.INCOME_CHAT_LINGJUN:
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_LINGJUN, 0);
			break;
		case MailSubType.INCOME_INVATE_XIAYUNLU:
			MainUILayer.Instance.PushForm("XiaYunLuView");
			break;
		case MailSubType.INCOME_京谕珠散落至天下各处提示语:
		case MailSubType.INCOME_京谕珠散落至天下各处:
			Singleton<BuYeJingManager>.Instance.ShowJingYuZhuFeige();
			break;
		case MailSubType.INCOME_Exchange:
			ExchangeHandle();
			break;
		case MailSubType.INCOME_NpcPresent:
			NpcPresentHandle();
			break;
		case MailSubType.INCOME_NpcEntrust:
			EntrusttHandle();
			break;
		case MailSubType.INCOME_JieBai:
			JieYiHandle();
			break;
		case MailSubType.INCOME_Marry:
			MarryHadle();
			break;
		default:
			if (m_mailView != null)
			{
				m_mailView.OnClickShowReply(itemData);
			}
			break;
		}
	}

	public void MarryHadle()
	{
		RelationShipManager.Instance.CreateMarryRelation(itemData.npcGuid);
		itemData.mbFinish = true;
	}

	public void JieYiHandle()
	{
		RelationShipManager.Instance.CreateJieYiRelation(itemData.npcGuid);
		itemData.mbFinish = true;
	}

	public EntrustInfo GetEntrustState(long _id)
	{
		return Singleton<EntrustGlobalManager>.Instance.GetEntrustState(_id);
	}

	public void EntrusttHandle()
	{
		if (itemData.mbFinish)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infodealt);
			return;
		}
		MailRelation mailRelation = MailRelation.GetInfoById(itemData.relationId);
		int.TryParse(mailRelation.param, out var result);
		List<EntrustPrototype> byGroupId = EntrustPrototype.GetByGroupId(result);
		if (byGroupId == null || byGroupId.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infoout);
			return;
		}
		EntrustPrototype entrustPrototype = byGroupId[UnityEngine.Random.Range(0, byGroupId.Count)];
		if (entrustPrototype == null)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infoout);
			return;
		}
		itemData.mbFinish = true;
		EntrustInfo entrustState = GetEntrustState(entrustPrototype.eventId);
		if (entrustState == null)
		{
			(WorldManager.Instance.GetEntity(itemData.npcGuid) as NpcEntity).m_EntrustManager.AcceptEntrust(result, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_CHAT, mailRelation.GetTalkStrID());
			});
		}
		else if (entrustState.m_CanFinish)
		{
			if (WorldManager.Instance.GetEntity(entrustState.m_NpcId) is NpcEntity npcEntity)
			{
				npcEntity.m_EntrustManager.FinishEntrust(result);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.SetMailFinish(itemData);
			}
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.doing);
		}
	}

	public void ExchangeHandle()
	{
		if (itemData.mbFinish)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infodealt);
			return;
		}
		List<Item> mailItemById = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailItemById(itemData.unionId);
		for (int i = 0; i < mailItemById.Count; i++)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(mailItemById[i].m_pProtoId) == 0)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noitem3);
				return;
			}
		}
		itemData.mbFinish = true;
		for (int j = 0; j < mailItemById.Count; j++)
		{
			Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(mailItemById[j].m_pProtoId);
			RelationShipManager.Instance.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, itemData.npcGuid, firstItem);
			RelationShipManager.Instance.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, itemData.npcGuid, firstItem);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem, mailItemById[j].Amount_NOS);
		}
		MailRelation infoById = MailRelation.GetInfoById(itemData.relationId);
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_CHAT, infoById.GetTalkStrID());
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infodealt2);
	}

	public void NpcPresentHandle()
	{
		if (itemData.mbFinish)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.infodealt);
			return;
		}
		List<Item> mailItemById = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailItemById(itemData.unionId);
		for (int i = 0; i < mailItemById.Count; i++)
		{
			RelationShipManager.Instance.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, itemData.npcGuid, mailItemById[i]);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(mailItemById[i].m_pProtoId, mailItemById[i].Amount_NOS);
		}
		itemData.mbFinish = true;
		MailRelation infoById = MailRelation.GetInfoById(itemData.relationId);
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.npcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_CHAT, infoById.GetTalkStrID());
	}
}
