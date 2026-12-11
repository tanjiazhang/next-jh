using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtistryView : Form
{
	public GameObject obj_ReadConsult;

	public GameObject obj_Compare;

	public GameObject obj_Preach;

	public GameObject obj_Hunt;

	public Button btn_Close;

	public Button btn_GiveUp;

	public Button btn_TipYes;

	public Button btn_TipNo;

	public Image img_BG;

	public Image img_Title;

	public Image img_FillAmount;

	public TextMeshProUGUI txt_Value;

	public TextMeshProUGUI txt_Des;

	public TextMeshProUGUI txt_Tip;

	public RectTransform rtf_BG;

	public RectTransform rtf_Effect;

	public RectTransform rtf_FillAmount;

	public ArtistryButtonSlot btn_Slot;

	private float width_FillAmount;

	private float time;

	private float timer;

	private bool working;

	private const float posX = 58f;

	private const float posY1 = 2f;

	private const float posY2 = 77f;

	private ArtistryLearnType type = Singleton<ArtistrySystem>.Instance.LearnType;

	private ArtistryType subtype = Singleton<ArtistrySystem>.Instance.ArtType;

	[HideInInspector]
	public bool pause;

	private int tipType;

	public Action<bool> preachResultCallback;

	private static int drawGroupID = 3061;

	private static int textGroupID = 3062;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Artistry);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Artistry);
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		rtf_Effect.pivot = Vector2.one * 0.5f;
		rtf_Effect.anchorMin = new Vector2(0f, 0.5f);
		rtf_Effect.anchorMax = new Vector2(0f, 0.5f);
		width_FillAmount = rtf_FillAmount.rect.width;
		btn_Close.onClick.AddListener(OnBtnCloseClick);
		btn_GiveUp.onClick.AddListener(OnGiveupClick);
		btn_TipYes.onClick.AddListener(OnGiveupYesClick);
		btn_TipNo.onClick.AddListener(OnGiveupNoClick);
	}

	protected override void Update()
	{
		base.Update();
		if (type == ArtistryLearnType.Read || type == ArtistryLearnType.Consult || type == ArtistryLearnType.LingWu || type == ArtistryLearnType.Draw || type == ArtistryLearnType.Text)
		{
			if (!working)
			{
				return;
			}
			timer += Time.unscaledDeltaTime;
			UpdateFillAmount();
			if (timer > time)
			{
				PlayerController.Instance.DoingAction = false;
				working = false;
				m_inUse = false;
				if (type == ArtistryLearnType.Read)
				{
					ReadComplete();
				}
				else if (type == ArtistryLearnType.LingWu)
				{
					LingWuComplete();
				}
				else if (type == ArtistryLearnType.Draw)
				{
					DrawComplete();
				}
				else if (type == ArtistryLearnType.Text)
				{
					TextComplete();
				}
				else
				{
					ConsultComplete();
				}
			}
		}
		if (type == ArtistryLearnType.Compare && btn_Slot.isGameUnderway)
		{
			if (btn_Slot.intervalTimer > 0f)
			{
				btn_Slot.intervalTimer -= Time.unscaledDeltaTime;
				btn_Slot.enterNextState = true;
				btn_Slot.HideQTE();
			}
			else if (btn_Slot.enterNextState)
			{
				btn_Slot.gameObject.SetActive(value: true);
				btn_Slot.GoToNextState();
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Singleton<ArtistrySystem>.Instance.NpcEntity != null && Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController != null)
		{
			(Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController as NpcController)?.EnterChat();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (Singleton<ArtistrySystem>.Instance.NpcEntity != null && Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController != null)
		{
			(Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController as NpcController)?.LeaveChat();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ARTISTRY;
	}

	protected override void OnReset()
	{
		base.OnReset();
		working = false;
		m_inUse = false;
		type = Singleton<ArtistrySystem>.Instance.LearnType;
		subtype = Singleton<ArtistrySystem>.Instance.ArtType;
		int num = (int)type;
		string iconName = "a_" + num;
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_ARTISTRY, iconName);
		if ((bool)iconSprite)
		{
			img_Title.sprite = iconSprite;
		}
		btn_GiveUp.gameObject.SetActive(value: false);
		Vector2 anchoredPosition = Vector2.zero;
		bool active = false;
		bool active2 = false;
		bool active3 = false;
		bool active4 = false;
		switch (type)
		{
		case ArtistryLearnType.Read:
			txt_Des.SetLocalText(LocalString.kuduing);
			active = true;
			iconName = $"{(int)type}";
			anchoredPosition = new Vector2(58f, 77f);
			ResetRead();
			btn_Close.SetActivate(active: false);
			break;
		case ArtistryLearnType.Consult:
			txt_Des.SetLocalText(LocalString.qijiaoing);
			active = true;
			iconName = $"{(int)type}";
			anchoredPosition = new Vector2(58f, 77f);
			ResetConsult();
			break;
		case ArtistryLearnType.Compare:
			txt_Tip.SetLocalText(LocalString.renshu);
			active2 = true;
			iconName = $"{(int)subtype}";
			ResetCompare();
			anchoredPosition = new Vector2(58f, 2f);
			break;
		case ArtistryLearnType.Preach:
			txt_Tip.SetLocalText(LocalString.renshu2);
			active3 = true;
			iconName = $"{(int)subtype}";
			ResetPreach();
			anchoredPosition = new Vector2(58f, 2f);
			break;
		case ArtistryLearnType.Hunt:
			active4 = true;
			break;
		case ArtistryLearnType.LingWu:
			txt_Des.SetLocalText(LocalString.linwuing);
			active = true;
			iconName = $"{(int)type}";
			anchoredPosition = new Vector2(58f, 77f);
			ResetRead();
			btn_Close.SetActivate(active: false);
			break;
		case ArtistryLearnType.Draw:
			txt_Des.SetLocalText(LocalString.pomoing);
			active = true;
			iconName = $"{(int)type}";
			anchoredPosition = new Vector2(58f, 77f);
			ResetRead();
			btn_Close.SetActivate(active: false);
			break;
		case ArtistryLearnType.Text:
			txt_Des.SetLocalText(LocalString.huihaoing);
			active = true;
			iconName = $"{(int)type}";
			anchoredPosition = new Vector2(58f, 77f);
			ResetRead();
			btn_Close.SetActivate(active: false);
			break;
		}
		obj_ReadConsult.SetActive(active);
		obj_Compare.SetActive(active2);
		obj_Preach.SetActive(active3);
		obj_Hunt.SetActive(active4);
		btn_TipYes.transform.parent.gameObject.SetActive(value: false);
		iconSprite = Tools.GetIconSprite(IconType.IT_ARTISTRY, iconName);
		if (!iconSprite)
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_ARTISTRY, "1");
		}
		img_BG.sprite = iconSprite;
		img_BG.SetNativeSize();
		rtf_BG.anchoredPosition = anchoredPosition;
	}

	private void ResetRead()
	{
		ResetReadConsultData();
	}

	private void ResetConsult()
	{
		ResetReadConsultData();
	}

	private void ResetCompare()
	{
		btn_GiveUp.gameObject.SetActive(value: true);
		btn_Slot.ReStart();
	}

	private void ResetPreach()
	{
		(MainUILayer.Instance.PushForm("PreachView") as PreachView).InitPreach(Singleton<ArtistrySystem>.Instance.AttriType, Singleton<ArtistrySystem>.Instance.PreachGroupID, PreachCallBack);
		btn_Close.SetActivate(active: false);
	}

	private void ResetReadConsultData()
	{
		time = 1f;
		timer = 0f;
		UpdateFillAmount();
		working = true;
		m_inUse = true;
		PlayerController.Instance.DoingAction = true;
	}

	private void UpdateFillAmount()
	{
		float num = Mathf.Clamp01(timer / time);
		img_FillAmount.fillAmount = num;
		txt_Value.SetLocalText($"{(int)(num * 100f)}%");
		txt_Value.gameObject.SetActive(num > 0f);
		rtf_Effect.gameObject.SetActive(num > 0f);
		rtf_Effect.anchoredPosition = new Vector2(width_FillAmount * num, rtf_Effect.anchoredPosition.y);
	}

	private void DrawComplete()
	{
		ItemCreateAndCoverName itemCreateAndCoverName = CommonTipView.Instance.ItemCreateAndCoverName;
		_ = WorldManager.Instance.m_PlayerEntity;
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(Singleton<ArtistrySystem>.Instance.LootID);
		long lootItemid = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)].lootItemid;
		itemCreateAndCoverName.OnInit(lootItemid, ItemCoverNameType.Draw);
		OnBtnCloseClick();
	}

	private void TextComplete()
	{
		ItemCreateAndCoverName itemCreateAndCoverName = CommonTipView.Instance.ItemCreateAndCoverName;
		_ = WorldManager.Instance.m_PlayerEntity;
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(Singleton<ArtistrySystem>.Instance.LootID);
		long lootItemid = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)].lootItemid;
		itemCreateAndCoverName.OnInit(lootItemid, ItemCoverNameType.Text);
		OnBtnCloseClick();
	}

	private void LingWuComplete()
	{
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(Singleton<ArtistrySystem>.Instance.AddItemID, 1);
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.linwuget + Tools.GetQualityDes(item.m_Quality, item.Name_NOS));
		OnBtnCloseClick();
	}

	private void ReadComplete()
	{
		NpcEntity npcEntity = ((!(LearnViewNew.Instance != null) || !LearnViewNew.Instance.isShowNpc || LearnViewNew.Instance.npcEntity == null) ? WorldManager.Instance.m_PlayerEntity : LearnViewNew.Instance.npcEntity);
		npcEntity.m_AttriManager.GetAttriResult(Singleton<ArtistrySystem>.Instance.AttriType);
		Item item = Singleton<ArtistrySystem>.Instance.Item;
		Singleton<ArtistrySystem>.Instance.Read(item.m_pProtoId);
		int num = int.Parse(item.GetItemPro().miscvalue2.Split('|')[0].Split('&')[1]);
		if (num > 0)
		{
			int num2 = 0;
			if (npcEntity.m_StuntManager != null)
			{
				if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.DaoXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Daoxue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.MoXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Moxue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.FoXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Foxue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.RuXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Foxue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.BinXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Bingxue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.GuiXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Guixue_Ganwu, num);
				}
				else if (Singleton<ArtistrySystem>.Instance.AttriType == AttriType.NongXue)
				{
					num2 = (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_Nongxue_Ganwu, num);
				}
				num2 += (int)npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Yuedu_TiShengXueShiXueXiSuDu, num);
			}
			num += num2;
			npcEntity.m_AttriManager.GetAttriPoint(Singleton<ArtistrySystem>.Instance.AttriType, num);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.XiuYang, item.m_Level, isBuyOrSell: true);
		}
		OnBtnCloseClick();
	}

	private void ConsultComplete()
	{
		NpcEntity npcEntity = ((!(LearnViewNew.Instance != null) || !LearnViewNew.Instance.isShowNpc || LearnViewNew.Instance.npcEntity == null) ? WorldManager.Instance.m_PlayerEntity : LearnViewNew.Instance.npcEntity);
		AttriManager attriManager = npcEntity.m_AttriManager;
		float num = (float)attriManager.GetAttriResult(Singleton<ArtistrySystem>.Instance.AttriType) / (float)Singleton<ArtistrySystem>.Instance.NpcEntity.m_AttriManager.GetAttriResult(Singleton<ArtistrySystem>.Instance.AttriType);
		num += npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Chenggonglv_QingJiao, num);
		string empty = string.Empty;
		if (num < 1f || Singleton<ArtistrySystem>.Instance.NpcEntity.m_ForceQingJiao)
		{
			float value = UnityEngine.Random.value;
			bool flag = value >= num;
			if (!flag)
			{
				flag = value > num;
			}
			if (value > num)
			{
				int point = Tools.GetPoint(success: true);
				attriManager.GetAttriPoint(Singleton<ArtistrySystem>.Instance.AttriType, point);
			}
			empty = (flag ? LocalString.qingjiaores : LocalString.qingjiaores2);
			Singleton<EntrustGlobalManager>.Instance.OnQingJiaoFinished(Singleton<ArtistrySystem>.Instance.NpcEntity.guid, flag);
			if (flag)
			{
				Singleton<ArtistrySystem>.Instance.NpcEntity.m_ForceQingJiao = false;
			}
		}
		else
		{
			empty = LocalString.qingjiaores3;
		}
		ShowTipView(0, empty);
	}

	public void CompareComplete()
	{
		int point = Tools.GetPoint(btn_Slot.completeCtn >= 5);
		long guid = Singleton<ArtistrySystem>.Instance.NpcEntity.guid;
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(Singleton<ArtistrySystem>.Instance.AttriType, point);
		string tipMsg = LocalString.bidouend;
		if (type == ArtistryLearnType.Compare)
		{
			Singleton<EntrustGlobalManager>.Instance.OnBiDouFinished(guid, success: true);
			Singleton<ArtistrySystem>.Instance.NpcEntity.m_ForceBiDou = false;
		}
		if (type == ArtistryLearnType.Preach)
		{
			tipMsg = LocalString.lundaoend;
			WorldManager.Instance.m_PlayerEntity.m_LunDaoWithNpc[guid] = 1;
			WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnLunDaoFinish(guid);
		}
		ShowTipView(0, tipMsg);
	}

	private void OnBtnCloseClick()
	{
		if (!(FormManager.Instance.FindStack("PreachView") as PreachView != null))
		{
			if (Singleton<ArtistrySystem>.Instance.NpcEntity != null && Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController != null && Singleton<ArtistrySystem>.Instance.NpcEntity.m_UnitController is NpcController npcController)
			{
				npcController.m_AutomatAIScript.m_bUpdateable = true;
			}
			if (!Form.SafeClose(GetFormType()))
			{
				Close();
			}
		}
	}

	private void OnGiveupClick()
	{
		btn_GiveUp.gameObject.SetActive(value: false);
		string tipMsg = LocalString.renshu;
		if (type == ArtistryLearnType.Preach)
		{
			tipMsg = LocalString.renshu3;
		}
		ShowTipView(1, tipMsg);
	}

	private void ShowTipView(int showType, string tipMsg)
	{
		pause = true;
		tipType = showType;
		txt_Tip.SetLocalText(tipMsg);
		switch (showType)
		{
		case 0:
		{
			btn_TipNo.gameObject.SetActive(value: false);
			btn_TipYes.gameObject.SetActive(value: true);
			RectTransform component = btn_TipYes.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, component.anchoredPosition.y);
			break;
		}
		case 1:
		{
			btn_TipNo.gameObject.SetActive(value: true);
			btn_TipYes.gameObject.SetActive(value: true);
			RectTransform component = btn_TipYes.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(73f, component.anchoredPosition.y);
			break;
		}
		}
		btn_TipYes.transform.parent.gameObject.SetActive(value: true);
	}

	private void OnGiveupYesClick()
	{
		int num = tipType;
		if (num != 0 && num == 1 && type == ArtistryLearnType.Compare)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(Singleton<ArtistrySystem>.Instance.AttriType, 1);
		}
		OnBtnCloseClick();
	}

	private void OnGiveupNoClick()
	{
		btn_TipYes.transform.parent.gameObject.SetActive(value: false);
		btn_GiveUp.gameObject.SetActive(value: true);
		pause = false;
	}

	private void PreachCallBack(bool success, string tip = "")
	{
		int point = Tools.GetPoint(success);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(Singleton<ArtistrySystem>.Instance.AttriType, point);
		string tipMsg = (success ? LocalString.correct : LocalString.error);
		if (Tools.IsStrAvailable(tip))
		{
			tipMsg = tip;
		}
		ShowTipView(0, tipMsg);
		if (preachResultCallback != null)
		{
			preachResultCallback(success);
		}
		Singleton<EntrustGlobalManager>.Instance.OnZhiDianFinished(Singleton<ArtistrySystem>.Instance.NpcEntity.guid, success);
		if (success)
		{
			Singleton<ArtistrySystem>.Instance.NpcEntity.m_ForceZhiDian = false;
		}
	}
}
