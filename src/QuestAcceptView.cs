using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestAcceptView : Form
{
	public RectTransform bgMask;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	public TextMeshProUGUI m_Type;

	public TextMeshProUGUI m_Title;

	public TextMeshProUGUI m_DeadLineTime;

	public TextMeshProUGUI m_Who;

	public Image m_ZhuXianRenWuImage;

	public Sprite m_BiaoTiXiao_ZhuXian;

	public Sprite m_BiaoTiXiao_Qiyu;

	public Sprite m_BiaoTiXiao_WeiTuo;

	public Sprite m_BiaoTiXiao_ZiXian;

	public Sprite m_BiaoTiXiao_XuanShang;

	public Sprite m_BiaoTiXiao_JieMi;

	public Sprite m_BiaoTiXiao_JinDu;

	public Sprite m_BiaoTiXiao_NeiRong;

	public Sprite m_BiaoTiXiao_JiangLi;

	public RectTransform m_NeiRong;

	public Toggle m_NeiRongXiaLaKuang;

	public RectTransform m_NeiRongScrollView;

	public QuestViewNeiRongListAdapter m_QuestViewNeiRongListAdapter;

	public QuestViewRewardItemListAdapter m_QuestViewRewardItemListAdapter;

	public RectTransform m_JingDu;

	public RectTransform m_JingDuContent;

	public RectTransform m_JingDuItemPrefab;

	public TextMeshProUGUI xuanhongTip;

	public Button acceptBtn;

	public Button xuanghongBtn;

	public Button cancelBtn;

	private Vector2 m_NeiRongOriginPos;

	private Vector2 m_JingDuOriginPos;

	private Vector2 m_NeiRongOSAOriginSize;

	private Sequence m_NeiRongSizeChangeSeq;

	private Action m_AcceptAciton;

	private Action m_CancleAciton;

	private long m_CurNpcId;

	private QuestViewWTXSListAdapterModle m_Model;

	private bool onlyAcceptBtn;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.XuanShang);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void Awake()
	{
		base.Awake();
		m_NeiRongOriginPos = m_NeiRong.anchoredPosition;
		m_JingDuOriginPos = m_JingDu.anchoredPosition;
		m_NeiRongOSAOriginSize = m_NeiRong.FindChildCustom<RectTransform>("OSA").sizeDelta;
		m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: false);
		acceptBtn?.onClick.AddListener(delegate
		{
			MessageBox.Instance.Show(LocalString.acceptweituo, delegate
			{
				if (m_Model.m_XuanShangQuest != null || m_Model.m_EntrustInfo != null)
				{
					m_AcceptAciton?.Invoke();
					m_AcceptAciton = null;
					m_CancleAciton = null;
					RefreshButtonAndTip();
					OnClickClose();
				}
			});
		});
		cancelBtn?.onClick.AddListener(delegate
		{
			if (m_Model.m_XuanShangQuest != null)
			{
				if (m_Model.m_XuanShangQuest.CanFinish(isAutoCheck: false))
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantcancel);
				}
				else
				{
					MessageBox.Instance.Show(LocalString.cancelweituo, delegate
					{
						Singleton<XuanShangManager>.Instance.CancelXuanShangQuest(m_CurNpcId, m_Model.m_XuanShangQuest);
						m_CancleAciton?.Invoke();
						m_AcceptAciton = null;
						m_CancleAciton = null;
						OnClickClose();
					});
				}
			}
		});
		xuanghongBtn?.onClick.AddListener(delegate
		{
			if (m_Model.m_XuanShangQuest != null && CanXuanhong())
			{
				CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
				if (!m_Model.m_XuanShangQuest.IsMarkable)
				{
					commonTipView.ItemUseResultPop.ShowPop(LocalString.onlyxuanhong);
				}
				else if (m_Model.m_XuanShangQuest.IsMarked)
				{
					commonTipView.ItemUseResultPop.ShowPop(LocalString.yixuanhong);
				}
				else
				{
					int.TryParse(CustomDataInfo.GetValue(1), out var money);
					if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < money)
					{
						commonTipView.PopTiShiMsg(LocalString.nomoney3);
					}
					else
					{
						MessageBox.Instance.Show(LocalString.costmoneytoxuanhong, delegate
						{
							WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -money);
							Singleton<XuanShangManager>.Instance.MarkXuanShangQuest(m_CurNpcId, m_Model.m_XuanShangQuest);
							RefreshButtonAndTip();
						});
					}
				}
			}
		});
	}

	private void RefreshButtonAndTip()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		if (m_Model.m_XuanShangQuest == null)
		{
			HideAllBtn();
			xuanhongTip.SetLocalText("");
			return;
		}
		if (CanShowBuKuaiButton())
		{
			cancelBtn.SetActivate(active: true);
			xuanghongBtn.SetActivate(active: true);
			if (m_Model.m_XuanShangQuest.IsMarked)
			{
				xuanhongTip.SetLocalText(LocalString.yixuanhong2);
			}
			else
			{
				xuanhongTip.SetLocalText("");
			}
		}
		else
		{
			cancelBtn.SetActivate(active: false);
			xuanghongBtn.SetActivate(active: false);
			xuanhongTip.SetLocalText("");
		}
		if (Singleton<XuanShangManager>.Instance.IsAccepted(m_Model.m_XuanShangQuest))
		{
			acceptBtn.SetActivate(active: false);
		}
		else
		{
			acceptBtn.SetActivate(active: true);
		}
		SetBtnWidth();
	}

	private void SetBtnWidth()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			int num = 0;
			if (acceptBtn != null && acceptBtn.gameObject.activeSelf)
			{
				num++;
			}
			if (xuanghongBtn != null && xuanghongBtn.gameObject.activeSelf)
			{
				num++;
			}
			if (cancelBtn != null && cancelBtn.gameObject.activeSelf)
			{
				num++;
			}
			Vector2 zero = Vector2.zero;
			zero = ((num != 1) ? new Vector2(264f, 81f) : new Vector2(375f, 81f));
			acceptBtn.transform.GetComponent<RectTransform>().sizeDelta = zero;
			cancelBtn.transform.GetComponent<RectTransform>().sizeDelta = zero;
			xuanghongBtn.transform.GetComponent<RectTransform>().sizeDelta = zero;
		}
	}

	private bool CanShowBuKuaiButton()
	{
		return m_CurNpcId == 75155;
	}

	private bool CanXuanhong()
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(10105L))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.bukuailv);
			return false;
		}
		XuanShangQuest markedQuest = Singleton<XuanShangManager>.Instance.GetMarkedQuest();
		if (markedQuest != m_Model.m_XuanShangQuest && markedQuest != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.yixuanhong3);
			return false;
		}
		return true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		DoOpenAnim();
		HideAllBtn();
	}

	private void HideAllBtn()
	{
		acceptBtn.SetActivate(active: false);
		cancelBtn.SetActivate(active: false);
		xuanghongBtn.SetActivate(active: false);
	}

	public void OnQuestLogSelect(QuestViewWTXSListAdapterModle model, Action acceptAction = null, Action cancleAction = null, bool onlyAcceptBtn = false)
	{
		m_AcceptAciton = acceptAction;
		m_CancleAciton = cancleAction;
		m_CurNpcId = 0L;
		this.onlyAcceptBtn = onlyAcceptBtn;
		acceptBtn.SetActivate(active: true);
		m_Model = model;
		m_DisableEscClose = false;
		if (onlyAcceptBtn)
		{
			m_DisableEscClose = true;
		}
		if (model != null && model.m_EntrustInfo != null)
		{
			EntrustInfo entrustInfo = null;
			if (model != null && model.m_EntrustInfo != null)
			{
				entrustInfo = model.m_EntrustInfo;
			}
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
			EntrustManager entrustManager = npcEntity.m_EntrustManager;
			string text = "";
			text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
			m_Title.SetLocalText(LocalString.weituo3, text);
			if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
			{
				m_Title.SetLocalText(infoById.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_WeiTuo;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.wei);
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_4);
				}
			}
			string text2 = "";
			text2 = ((infoById.timeLimit > 0) ? string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)infoById.timeLimit)) : ((entrustManager == null || entrustManager.m_FromMenPaiId <= 0) ? LocalString.deadline2 : string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)(Tools.mDay * 30f)))));
			if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity2)
			{
				string str = DataManager.LinkNpc(npcEntity2.GetNpcName(), entrustInfo.m_NpcId.ToString());
				str = DataManager.UnderLine(str);
				if (AppGame.Instance.m_MobileTest)
				{
					m_Who.SetLocalText(LocalString.jiaojie, str);
				}
				else
				{
					text2 += string.Format(LocalString.jiaojie2, str);
				}
			}
			else if (AppGame.Instance.m_MobileTest)
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			else
			{
				text2 += LocalString.jiaojie4;
			}
			m_DeadLineTime.SetLocalText(text2);
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_NeiRong.anchoredPosition = m_JingDuOriginPos + Vector2.down * 30f;
				Vector2 sizeDelta = m_NeiRongScrollView.sizeDelta;
				sizeDelta.y = 370f;
				m_NeiRongScrollView.sizeDelta = sizeDelta;
			}
			List<QuestViewNeiRongListAdapterModel> list = new List<QuestViewNeiRongListAdapterModel>();
			List<Dialoguelist> list2 = new List<Dialoguelist>();
			foreach (int item in new List<int> { infoById.eventAcceptDialog })
			{
				long num = item;
				if (!Dialoguelist.mTemplateList.ContainsKey(num))
				{
					continue;
				}
				Dialoguelist infoById2 = Dialoguelist.GetInfoById(num);
				NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
				while (infoById2 != null && npcEntity3 != null)
				{
					infoById2.nameid = npcEntity3.m_NpcPrototype.nameId;
					string npcName = npcEntity3.GetNpcName();
					long guid = npcEntity3.guid;
					string replaceIStr = "";
					string replaceEStr = "";
					string text3 = "";
					string replaceNStr = "";
					if (entrustInfo.m_WaitEntrustTargetItemId > 0 && ItemPrototype.mTemplateList.TryGetValue(entrustInfo.m_WaitEntrustTargetItemId, out var value))
					{
						replaceIStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkItem(Stringlang.GetStr(value.nameId), value.itemId.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetNpcId > 0)
					{
						if (WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) is NpcEntity npcEntity4 && !string.IsNullOrEmpty(npcEntity4.GetNpcName()))
						{
							replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity4.GetNpcName(), npcEntity4.guid.ToString()), "f46e34"));
						}
					}
					else if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity5 && !string.IsNullOrEmpty(npcEntity5.GetNpcName()))
					{
						replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity5.GetNpcName(), npcEntity5.guid.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetItemCount > 0)
					{
						replaceNStr = entrustInfo.m_WaitEntrustTargetItemCount.ToString();
					}
					text3 = entrustInfo.m_NpcName;
					list2.Add(infoById2);
					QuestViewNeiRongListAdapterModel questViewNeiRongListAdapterModel = new QuestViewNeiRongListAdapterModel();
					questViewNeiRongListAdapterModel._dialoguelist = infoById2;
					questViewNeiRongListAdapterModel.m_NpcName = npcName;
					questViewNeiRongListAdapterModel.nameNpcId = guid;
					questViewNeiRongListAdapterModel.m_ReplaceIStr = replaceIStr;
					questViewNeiRongListAdapterModel.m_ReplaceEStr = replaceEStr;
					questViewNeiRongListAdapterModel.m_ReplaceAStr = text3;
					questViewNeiRongListAdapterModel.m_ReplaceNStr = replaceNStr;
					list.Add(questViewNeiRongListAdapterModel);
					num = infoById2.nextid;
					infoById2 = Dialoguelist.GetInfoById(num);
				}
			}
			m_QuestViewNeiRongListAdapter.SetItems(list);
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list3 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem in entrustInfo.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle = new QuestViewRewardItemListModle();
				questViewRewardItemListModle.item = rewardItem;
				list3.Add(questViewRewardItemListModle);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list3);
			_ = CommonTipView.Instance;
			if (!AppGame.Instance.m_MobileTest)
			{
				MessageBox.Instance.Show(LocalString.acceptweituo2, delegate
				{
					m_AcceptAciton?.Invoke();
					m_AcceptAciton = null;
					m_CancleAciton = null;
					OnClickClose();
				}, onlyAcceptBtn, LocalString.ok, LocalString.cancel, delegate
				{
					m_CancleAciton?.Invoke();
					m_AcceptAciton = null;
					m_CancleAciton = null;
					OnClickClose();
				});
				MessageBox.Instance.SetAnchoredPos(new Vector2(400f, 59f));
			}
		}
		else if (model != null && model.m_XuanShangQuest != null)
		{
			XuanShangQuest xuanShangQuest = null;
			xuanShangQuest = model.m_XuanShangQuest;
			string text4 = "";
			text4 = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
			string arg = "";
			if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
			{
				arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
			}
			m_Title.SetLocalText(string.Format(LocalString.level3, text4, arg, LocalString.xuanshang));
			if (!string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
			{
				m_Title.SetLocalText(xuanShangQuest.Prototype.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_XuanShang;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.xuanshang2);
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_5);
				}
			}
			string text5 = "";
			text5 = ((xuanShangQuest.Prototype.timeLimit <= 0) ? LocalString.deadline2 : string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(xuanShangQuest.m_AcceptTime + (double)xuanShangQuest.Prototype.timeLimit)));
			if (WorldManager.Instance.GetEntity(xuanShangQuest.m_NpcId) is NpcEntity npcEntity6)
			{
				string str2 = DataManager.LinkNpc(npcEntity6.GetNpcName(), xuanShangQuest.m_NpcId.ToString());
				str2 = DataManager.UnderLine(str2);
				if (AppGame.Instance.m_MobileTest)
				{
					m_Who.SetLocalText(LocalString.jiaojie, str2);
				}
				else
				{
					text5 += string.Format(LocalString.jiaojie2, str2);
				}
			}
			else if (AppGame.Instance.m_MobileTest)
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			else
			{
				text5 += LocalString.jiaojie4;
			}
			m_DeadLineTime.SetLocalText(text5);
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_NeiRong.anchoredPosition = m_JingDuOriginPos + Vector2.down * 30f;
				Vector2 sizeDelta2 = m_NeiRongScrollView.sizeDelta;
				sizeDelta2.y = 370f;
				m_NeiRongScrollView.sizeDelta = sizeDelta2;
			}
			string des = xuanShangQuest.GetDes();
			m_QuestViewNeiRongListAdapter.SetItems(new List<QuestViewNeiRongListAdapterModel>
			{
				new QuestViewNeiRongListAdapterModel
				{
					_str = des
				}
			});
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list4 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem2 in xuanShangQuest.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle2 = new QuestViewRewardItemListModle();
				questViewRewardItemListModle2.item = rewardItem2;
				list4.Add(questViewRewardItemListModle2);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list4);
			OnpenMsg();
		}
		else
		{
			OnClickClose();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_JingDuContent);
		SetBtnWidth();
	}

	public void OnQuestLogSelectXuanshang(QuestViewWTXSListAdapterModle model, Action acceptAction = null, Action cancelAction = null, long npcId = 0L)
	{
		m_AcceptAciton = acceptAction;
		m_CancleAciton = cancelAction;
		m_CurNpcId = npcId;
		HideAllBtn();
		m_Model = model;
		m_DisableEscClose = false;
		if (onlyAcceptBtn)
		{
			m_DisableEscClose = true;
		}
		if (model != null && model.m_EntrustInfo != null)
		{
			EntrustInfo entrustInfo = null;
			if (model != null && model.m_EntrustInfo != null)
			{
				entrustInfo = model.m_EntrustInfo;
			}
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
			EntrustManager entrustManager = npcEntity.m_EntrustManager;
			string text = "";
			text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
			m_Title.SetLocalText(LocalString.weituo3, text);
			if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
			{
				m_Title.SetLocalText(infoById.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_WeiTuo;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.xuanshang2);
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_5);
				}
			}
			string text2 = "";
			if (infoById.timeLimit > 0)
			{
				text2 = string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)infoById.timeLimit));
				m_DeadLineTime.SetLocalText(text2);
			}
			else if (entrustManager != null && entrustManager.m_FromMenPaiId > 0)
			{
				text2 = string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)(Tools.mDay * 30f)));
				m_DeadLineTime.SetLocalText(text2);
			}
			else
			{
				text2 = LocalString.deadline2;
				m_DeadLineTime.SetLocalText(text2);
			}
			if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity2)
			{
				string str = DataManager.LinkNpc(npcEntity2.GetNpcName(), entrustInfo.m_NpcId.ToString());
				str = DataManager.UnderLine(str);
				if (AppGame.Instance.m_MobileTest)
				{
					m_Who.SetLocalText(LocalString.jiaojie, str);
				}
				else
				{
					text2 += string.Format(LocalString.jiaojie2, str);
					m_DeadLineTime.SetLocalText(text2);
				}
			}
			else
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			List<QuestViewNeiRongListAdapterModel> list = new List<QuestViewNeiRongListAdapterModel>();
			List<Dialoguelist> list2 = new List<Dialoguelist>();
			foreach (int item in new List<int> { infoById.eventAcceptDialog })
			{
				long num = item;
				if (!Dialoguelist.mTemplateList.ContainsKey(num))
				{
					continue;
				}
				Dialoguelist infoById2 = Dialoguelist.GetInfoById(num);
				NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
				while (infoById2 != null && npcEntity3 != null)
				{
					infoById2.nameid = npcEntity3.m_NpcPrototype.nameId;
					string npcName = npcEntity3.GetNpcName();
					long guid = npcEntity3.guid;
					string replaceIStr = "";
					string replaceEStr = "";
					string text3 = "";
					string replaceNStr = "";
					if (entrustInfo.m_WaitEntrustTargetItemId > 0 && ItemPrototype.mTemplateList.TryGetValue(entrustInfo.m_WaitEntrustTargetItemId, out var value))
					{
						replaceIStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkItem(Stringlang.GetStr(value.nameId), value.itemId.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetNpcId > 0)
					{
						if (WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) is NpcEntity npcEntity4 && !string.IsNullOrEmpty(npcEntity4.GetNpcName()))
						{
							replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity4.GetNpcName(), npcEntity4.guid.ToString()), "f46e34"));
						}
					}
					else if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity5 && !string.IsNullOrEmpty(npcEntity5.GetNpcName()))
					{
						replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity5.GetNpcName(), npcEntity5.guid.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetItemCount > 0)
					{
						replaceNStr = entrustInfo.m_WaitEntrustTargetItemCount.ToString();
					}
					text3 = entrustInfo.m_NpcName;
					list2.Add(infoById2);
					QuestViewNeiRongListAdapterModel questViewNeiRongListAdapterModel = new QuestViewNeiRongListAdapterModel();
					questViewNeiRongListAdapterModel._dialoguelist = infoById2;
					questViewNeiRongListAdapterModel.m_NpcName = npcName;
					questViewNeiRongListAdapterModel.nameNpcId = guid;
					questViewNeiRongListAdapterModel.m_ReplaceIStr = replaceIStr;
					questViewNeiRongListAdapterModel.m_ReplaceEStr = replaceEStr;
					questViewNeiRongListAdapterModel.m_ReplaceAStr = text3;
					questViewNeiRongListAdapterModel.m_ReplaceNStr = replaceNStr;
					list.Add(questViewNeiRongListAdapterModel);
					num = infoById2.nextid;
					infoById2 = Dialoguelist.GetInfoById(num);
				}
			}
			m_QuestViewNeiRongListAdapter.SetItems(list);
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list3 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem in entrustInfo.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle = new QuestViewRewardItemListModle();
				questViewRewardItemListModle.item = rewardItem;
				list3.Add(questViewRewardItemListModle);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list3);
		}
		else if (model != null && model.m_XuanShangQuest != null)
		{
			XuanShangQuest xuanShangQuest = null;
			RefreshButtonAndTip();
			xuanShangQuest = model.m_XuanShangQuest;
			string text4 = "";
			text4 = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
			string arg = "";
			if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
			{
				arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
			}
			m_Title.SetLocalText(string.Format(LocalString.level3, text4, arg, LocalString.xuanshang));
			if (!string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
			{
				m_Title.SetLocalText(xuanShangQuest.Prototype.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_XuanShang;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.xuanshang2);
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_5);
				}
			}
			if (xuanShangQuest.Prototype.timeLimit > 0)
			{
				m_DeadLineTime.SetLocalText(LocalString.deadline, Tools.GetTaskGameTimeDate(xuanShangQuest.m_AcceptTime + (double)xuanShangQuest.Prototype.timeLimit));
			}
			else
			{
				m_DeadLineTime.SetLocalText(LocalString.deadline2);
			}
			if (WorldManager.Instance.GetEntity(xuanShangQuest.m_NpcId) is NpcEntity npcEntity6)
			{
				string str2 = DataManager.LinkNpc(npcEntity6.GetNpcName(), xuanShangQuest.m_NpcId.ToString());
				str2 = DataManager.UnderLine(str2);
				m_Who.SetLocalText(LocalString.jiaojie, str2);
			}
			else
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			string des = xuanShangQuest.GetDes();
			m_QuestViewNeiRongListAdapter.SetItems(new List<QuestViewNeiRongListAdapterModel>
			{
				new QuestViewNeiRongListAdapterModel
				{
					_str = des
				}
			});
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list4 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem2 in xuanShangQuest.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle2 = new QuestViewRewardItemListModle();
				questViewRewardItemListModle2.item = rewardItem2;
				list4.Add(questViewRewardItemListModle2);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list4);
		}
		else
		{
			OnClickClose();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_JingDuContent);
	}

	private void OnpenMsg()
	{
		if (m_Model.m_XuanShangQuest == null || Singleton<XuanShangManager>.Instance.IsAccepted(m_Model.m_XuanShangQuest))
		{
			Button orAddComponent = bgMask.GetOrAddComponent<Button>();
			orAddComponent.transition = Selectable.Transition.None;
			orAddComponent.onClick.AddListener(OnClickClose);
			return;
		}
		MessageBox.Instance.Show(LocalString.acceptweituo, delegate
		{
			m_AcceptAciton?.Invoke();
			m_AcceptAciton = null;
			m_CancleAciton = null;
			OnClickClose();
		}, onlyAcceptBtn, LocalString.ok, LocalString.cancel, delegate
		{
			m_CancleAciton?.Invoke();
			m_AcceptAciton = null;
			m_CancleAciton = null;
			OnClickClose();
		});
		MessageBox.Instance.SetAnchoredPos(new Vector2(400f, 59f));
	}

	private void DoOpenAnim()
	{
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
	}

	private void DoCloseAnim(Action act)
	{
		if (!doCloseAnim)
		{
			if (openAnimSequece != null && openAnimSequece.IsPlaying())
			{
				openAnimSequece.Kill();
				openAnimSequece = null;
			}
			doCloseAnim = true;
			CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
			bgMaskCanvasGroup.alpha = 1f;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 0f, 0.25f))
				.AppendCallback(delegate
				{
					act?.Invoke();
				});
		}
	}

	public void OnClickClose()
	{
		DoCloseAnim(delegate
		{
			if (!SafeClose())
			{
				Close();
			}
		});
	}

	protected override void OnClose()
	{
		base.OnClose();
		_ = CommonTipView.Instance;
		MessageBox.Instance.OnClickClose();
		m_CancleAciton?.Invoke();
		m_CancleAciton = null;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QUEST_ACCEPT_VIEW;
	}

	private IEnumerator WaitForDo(Action action)
	{
		yield return new WaitForEndOfFrame();
		action?.Invoke();
	}

	private void LateUpdate()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			QuestViewNew.CheckTextLink(m_Who);
		}
		else
		{
			QuestViewNew.CheckTextLink(m_DeadLineTime);
		}
	}
}
