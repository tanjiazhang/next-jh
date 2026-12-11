using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChuanWenDetail : MonoBehaviour
{
	private Button maskbtn;

	private Button closeBtn;

	private TextMeshProUGUI itemName;

	private TextMeshProUGUI timer;

	private TextMeshProUGUI limitTimer;

	private TextMeshProUGUI desc;

	private TextMeshProUGUI zdResultDesc;

	private static int m_selectedLink = -1;

	private static Dictionary<TextMeshProUGUI, int> m_selectedLinkDic = new Dictionary<TextMeshProUGUI, int>();

	private void Awake()
	{
		maskbtn = base.transform.FindChildCustom<Button>("Mask");
		closeBtn = base.transform.FindChildCustom<Button>("CloseDetail");
		itemName = base.transform.FindChildCustom<TextMeshProUGUI>("ItemName");
		timer = base.transform.FindChildCustom<TextMeshProUGUI>("Time");
		limitTimer = base.transform.FindChildCustom<TextMeshProUGUI>("Limit");
		desc = base.transform.FindChildCustom<TextMeshProUGUI>("Desc/Text");
		zdResultDesc = base.transform.FindChildCustom<TextMeshProUGUI>("ZDResult/Text");
		ChuanWenMgr.OnShowCW += ShowDetail;
		base.transform.localScale = Vector3.zero;
	}

	private void Start()
	{
		maskbtn.onClick.RemoveAllListeners();
		maskbtn.onClick.AddListener(OnCloseDetail);
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(OnCloseDetail);
	}

	private void OnCloseDetail()
	{
		base.transform.localScale = Vector3.zero;
		CommonTipView.Instance?.m_TextMeshLinkTip?.HideTip();
		CommonTipView.Instance?.HideQuestRewardItem();
	}

	private void OnDestroy()
	{
		ChuanWenMgr.OnShowCW -= ShowDetail;
	}

	private void ShowDetail(ChuanWenSlotData data)
	{
		ChuanWenProtoType chuanwenById = ChuanWenProtoType.GetChuanwenById(data.chuanwenPropId);
		if (chuanwenById == null)
		{
			return;
		}
		int num = chuanwenById.type % 100;
		string text = LocalStringArray.chuanwennameColor[num - 1];
		string text2 = null;
		zdResultDesc.transform.parent.gameObject.SetActive(num == 3);
		switch (num)
		{
		case 1:
		{
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(data.zcItemId);
			if (itemPrototype2 == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"itemid {data.mbItemId} 不存在");
				}
			}
			else
			{
				text2 = DataManager.GetStringLangById(itemPrototype2.nameId);
				desc.SetLocalText(DataManager.ParseString(null, Stringlang.GetStr(chuanwenById.desc), null, null, data));
			}
			break;
		}
		case 2:
		{
			if (chuanwenById.type == 102)
			{
				text2 = Stringlang.GetStr(chuanwenById.title);
				desc.SetLocalText(Stringlang.GetStr(chuanwenById.desc));
				break;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.mbItemId);
			if (itemPrototype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"itemid {data.mbItemId} 不存在");
				}
				break;
			}
			text2 = DataManager.GetStringLangById(itemPrototype.nameId);
			desc.SetLocalText(DataManager.ParseString(null, Stringlang.GetStr(chuanwenById.desc), null, null, data));
			if (data.mbNpcId > 0)
			{
				zdResultDesc.transform.parent.gameObject.SetActive(value: true);
				zdResultDesc.SetLocalText(DataManager.ParseString(null, chuanwenById.successContent, null, null, data));
			}
			break;
		}
		case 3:
		{
			ConditionPrototype infoById = ConditionPrototype.GetInfoById(chuanwenById.conditionid);
			if (infoById.type == conditiontype.kill)
			{
				long num2 = ((infoById.conditionData.npcIdsData.npcIds.Count > 0) ? infoById.conditionData.npcIdsData.npcIds[0] : 0);
				NpcPrototype.GetInfoById(num2);
				text2 = NpcPrototype.GetNameStr(num2);
			}
			else
			{
				_ = infoById.type;
				_ = 12;
			}
			desc.SetLocalText(Stringlang.GetStr(infoById.desc));
			if (data.zdResult > 0)
			{
				zdResultDesc.transform.parent.gameObject.SetActive(value: true);
				zdResultDesc.SetLocalText((data.zdResult == 1) ? chuanwenById.failedContent : chuanwenById.successContent);
			}
			else
			{
				zdResultDesc.transform.parent.gameObject.SetActive(value: false);
			}
			break;
		}
		case 4:
			text2 = Stringlang.GetStr(chuanwenById.title);
			desc.SetLocalText(Stringlang.GetStr(chuanwenById.desc));
			break;
		}
		itemName.SetLocalText(text + "·" + text2);
		string gameTimeDate = Tools.GetGameTimeDate(data.showTime);
		timer.SetLocalText(gameTimeDate);
		limitTimer.gameObject.SetActive(chuanwenById.type == 3);
		limitTimer.SetLocalText(LocalString.limittime + GetTimer(chuanwenById.limittime));
		base.transform.localScale = Vector3.one;
		if (!data.runBeginScript && chuanwenById.scriptBegin > 0 && chuanwenById.type > 100 && WorldManager.Instance.m_PlayerEntity.m_ChuanwenMgr.triggerGlobalDict.ContainsKey(chuanwenById.id))
		{
			AutomatScriptManager.Instance.ExeScript(chuanwenById.scriptBegin, null, AutomatScript.ScriptType.ST_NONE);
			data.runBeginScript = true;
		}
	}

	private string GetTimer(float time)
	{
		return $"{1 + (int)time / 86400}{LocalString.day}";
	}

	private void LateUpdate()
	{
		if (!(base.transform.localScale == Vector3.zero))
		{
			CheckTextLink(desc);
		}
	}

	public static void CheckTextLink(TextMeshProUGUI textMeshProUGUI)
	{
		int num = TMP_TextUtilities.FindIntersectingLink(textMeshProUGUI, Input.mousePosition, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null);
		if (!m_selectedLinkDic.TryGetValue(textMeshProUGUI, out m_selectedLink))
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
		}
		if ((num == -1 && m_selectedLink != -1) || num != m_selectedLink)
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
			CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.m_TextMeshLinkTip.HideTip();
				commonTipView.HideQuestRewardItem();
			}
		}
		if (num == -1 || num == m_selectedLink)
		{
			return;
		}
		m_selectedLink = num;
		m_selectedLinkDic[textMeshProUGUI] = num;
		TMP_LinkInfo tMP_LinkInfo = textMeshProUGUI.textInfo.linkInfo[num];
		string linkID = tMP_LinkInfo.GetLinkID();
		if (!string.IsNullOrEmpty(linkID))
		{
			string[] array = linkID.Split("|");
			bool flag = false;
			if (array.Length == 1 && (array[0].Contains("NPCID") || array[0].Contains("ITEMID")))
			{
				array = linkID.Split("\r\n");
				flag = true;
			}
			if (array.Length >= 2 || flag)
			{
				string text = array[0];
				if (text.Equals("NPCID"))
				{
					int num2 = int.Parse(array[1]);
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(num2, mbFromUI: true) as NpcEntity;
					Vector3 pos = npcEntity.savePos;
					if (npcEntity.m_UnitController != null)
					{
						pos = npcEntity.m_UnitController.Position;
					}
					CommonTipView commonTipView2 = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
					if (npcEntity != null)
					{
						string posAreaName = MapManager.Instance.GetPosAreaName(pos);
						string text2 = "";
						text2 = (npcEntity.IsDead() ? LocalString.dead : (string.IsNullOrEmpty(posAreaName) ? string.Format(LocalString.location2, (int)pos.x, (int)pos.z) : string.Format(LocalString.location, posAreaName, (int)pos.x, (int)pos.z)));
						commonTipView2.m_TextMeshLinkTip.ShowTip(text2);
					}
					else
					{
						string location = LocalString.location3;
						commonTipView2.m_TextMeshLinkTip.ShowTip(location);
					}
					commonTipView2.m_TextMeshLinkTip.DisableMask();
				}
				else if (text.Equals("ITEMID"))
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(int.Parse(array[1]));
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
					}
				}
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(tMP_LinkInfo.GetLinkID());
		}
	}
}
