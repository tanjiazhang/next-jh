using System;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XuanShangLingItem : MonoBehaviour
{
	public Sprite m_gaoshixuanzhang;

	public Sprite m_gaoshizhengchang;

	private RectTransform imageRect;

	private TextMeshProUGUI m_Name;

	private TextMeshProUGUI m_Des;

	private TextMeshProUGUI m_Level;

	private TextMeshProUGUI m_Reward;

	private TextMeshProUGUI m_WeiTuoRen;

	private Button m_FangQiBtn;

	private Image m_FinishMask;

	private Image m_StatusImg;

	private TextMeshProUGUI m_StatusText;

	private Image m_Hong;

	public XuanShangQuest m_XuanShangQuest;

	private long m_NpcId;

	private Sequence sequence;

	private XuanShangBangView xuanShangBang => XuanShangBangView.Instance;

	private void Awake()
	{
		imageRect = GetComponent<RectTransform>();
		m_Name = base.transform.FindChildCustom<TextMeshProUGUI>("Name");
		m_Des = base.transform.FindChildCustom<TextMeshProUGUI>("Des");
		m_Level = base.transform.FindChildCustom<TextMeshProUGUI>("Level");
		m_WeiTuoRen = base.transform.FindChildCustom<TextMeshProUGUI>("WeiTuoRen");
		m_Reward = base.transform.FindChildCustom<TextMeshProUGUI>("Reward");
		m_FangQiBtn = base.transform.FindChildCustom<Button>("FangQIBtn");
		m_FinishMask = base.transform.FindChildCustom<Image>("FinishMask");
		m_StatusImg = base.transform.FindChildCustom<Image>("StatusImg");
		m_StatusText = m_StatusImg.transform.FindChildCustom<TextMeshProUGUI>();
		m_Hong = base.transform.FindChildCustom<Image>("hong");
		PointerInOutClickComponnet pointerInOutClickComponnet = base.gameObject.GetOrAddComponent<PointerInOutClickComponnet>();
		pointerInOutClickComponnet.On_MouseIn = delegate
		{
			imageRect.GetComponent<Image>().sprite = m_gaoshixuanzhang;
			if (sequence != null)
			{
				sequence.Kill();
				sequence = null;
			}
			pointerInOutClickComponnet.transform.SetAsLastSibling();
			sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(imageRect.DOScale(Vector3.one * 1.1f, 0.25f))
				.AppendCallback(delegate
				{
					sequence = null;
				});
		};
		pointerInOutClickComponnet.On_MouseOut = delegate
		{
			imageRect.GetComponent<Image>().sprite = m_gaoshizhengchang;
			if (sequence != null)
			{
				sequence.Kill();
				sequence = null;
			}
			sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(imageRect.DOScale(Vector3.one, 0.25f))
				.AppendCallback(delegate
				{
					sequence = null;
				});
		};
		pointerInOutClickComponnet.On_MouseClick = delegate
		{
			if (xuanShangBang.IsCancelQuest)
			{
				xuanShangBang.CancelButtonState();
				if (m_XuanShangQuest.CanFinish(isAutoCheck: false))
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantcancelxuanshang3);
				}
				else
				{
					MessageBox.Instance.Show(LocalString.cancelxuanshang, delegate
					{
						Singleton<XuanShangManager>.Instance.CancelXuanShangQuest(m_NpcId, m_XuanShangQuest);
					});
				}
			}
			else if (xuanShangBang.IsMarkQuest)
			{
				xuanShangBang.CancelButtonState();
				CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
				if (!m_XuanShangQuest.IsMarkable)
				{
					commonTipView.ItemUseResultPop.ShowPop(LocalString.onlyxuanhong);
				}
				else if (m_XuanShangQuest.IsMarked)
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
							Singleton<XuanShangManager>.Instance.MarkXuanShangQuest(m_NpcId, m_XuanShangQuest);
						});
					}
				}
			}
			else if (!Singleton<XuanShangManager>.Instance.IsFinished(m_XuanShangQuest))
			{
				if (Singleton<XuanShangManager>.Instance.IsAccepted(m_XuanShangQuest))
				{
					if (m_XuanShangQuest.m_FinishTime > 0.0)
					{
						m_XuanShangQuest.DoFail();
						AppGame.Instance.StartCoroutine(XuanShangBangView.Instance.WaitForRefresh());
						return;
					}
					if (m_XuanShangQuest.CanFinish(isAutoCheck: false))
					{
						MessageBox.Instance.Show(LocalString.completexuanshang, delegate
						{
							m_XuanShangQuest.DoFinish();
							MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XUANSHANGBANG);
						});
						return;
					}
				}
				QuestAcceptView questAcceptView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QUEST_ACCEPT_VIEW, "QuestAcceptView") as QuestAcceptView;
				Action acceptAction = delegate
				{
					if (m_XuanShangQuest != null && m_NpcId > 0)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogFormat("接取悬赏:{0} {1}", m_XuanShangQuest.m_ProtoId, m_XuanShangQuest.m_UniqueId);
						}
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.acceptxuanshang, Stringlang.GetStr(m_XuanShangQuest.Prototype.name)));
						Singleton<XuanShangManager>.Instance.AcceptXuanShangQuest(m_NpcId, m_XuanShangQuest.m_UniqueId);
					}
				};
				if (AppGame.Instance.m_MobileTest)
				{
					questAcceptView.OnQuestLogSelectXuanshang(new QuestViewWTXSListAdapterModle
					{
						m_XuanShangQuest = m_XuanShangQuest
					}, acceptAction, null, m_NpcId);
				}
				else
				{
					questAcceptView.OnQuestLogSelect(new QuestViewWTXSListAdapterModle
					{
						m_XuanShangQuest = m_XuanShangQuest
					}, acceptAction);
				}
			}
		};
		m_FangQiBtn.onClick.RemoveAllListeners();
		m_FangQiBtn.onClick.AddListener(FangQiOnClick);
	}

	private void FangQiOnClick()
	{
		m_XuanShangQuest.DoFail();
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XUANSHANGBANG);
	}

	private void LateUpdate()
	{
		if (m_Des.isActiveAndEnabled)
		{
			QuestViewNew.CheckTextLink(m_Des);
		}
	}

	public void SetData(long npcid, XuanShangQuest m_XuanShangQuest)
	{
		m_Name.SetLocalText(Stringlang.GetStr(m_XuanShangQuest.Prototype.name));
		DataManager.m_ReplaceNStr = m_XuanShangQuest.m_CommonTargetCount.ToString();
		string text = DataManager.ParseString(null, m_XuanShangQuest.Prototype.GetDes(), null, m_XuanShangQuest);
		DataManager.m_ReplaceNStr = "";
		m_Des.SetLocalText(text);
		if (m_XuanShangQuest.m_CurrentXuanShangLevel >= 0)
		{
			_ = m_XuanShangQuest.m_CurrentXuanShangLevel;
			_ = LocalStringArray.m_StarStr.Length;
		}
		m_Level.SetLocalText("");
		if (m_XuanShangQuest.m_RewardItems.Count > 0)
		{
			Item item = m_XuanShangQuest.m_RewardItems.First();
			m_Reward.SetLocalText(LocalString.reward, item.Name_NOS, item.Amount_NOS.ToString());
		}
		else
		{
			m_Reward.SetLocalText(LocalString.noreward);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_WeiTuoRen.SetLocalText(m_XuanShangQuest.GetConsignorName());
		}
		else
		{
			m_WeiTuoRen.SetLocalText(LocalString.weituoren, m_XuanShangQuest.GetConsignorName());
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		this.m_XuanShangQuest = m_XuanShangQuest;
		m_NpcId = npcid;
		m_FinishMask.SetActivate(active: false);
		m_StatusImg.SetActivate(active: false);
		m_FangQiBtn.SetActivate(active: false);
		m_Hong.SetActivate(active: false);
		if (Singleton<XuanShangManager>.Instance.IsAccepted(m_XuanShangQuest))
		{
			m_StatusImg.SetActivate(active: true);
			if (m_XuanShangQuest.CanFinish(isAutoCheck: false))
			{
				m_StatusImg.sprite = XuanShangBangView.Instance.m_YiWanChengSp;
				if (m_StatusText != null)
				{
					m_StatusText.SetLocalText(LocalString.cancomplete);
				}
			}
			else if (m_XuanShangQuest.IsMarked)
			{
				m_StatusImg.sprite = XuanShangBangView.Instance.m_XuanHongSp;
				if (m_StatusText != null)
				{
					m_StatusImg.SetActivate(active: false);
				}
				m_Hong.SetActivate(active: true);
			}
			else
			{
				m_StatusImg.sprite = XuanShangBangView.Instance.m_YiJieShouSp;
				if (m_StatusText != null)
				{
					m_StatusText.SetLocalText(LocalString.handling);
				}
			}
		}
		if (Singleton<XuanShangManager>.Instance.IsFinished(m_XuanShangQuest))
		{
			m_StatusImg.SetActivate(active: false);
			m_FinishMask.SetActivate(active: true);
		}
	}

	public void Refresh()
	{
		SetData(m_NpcId, m_XuanShangQuest);
	}

	public void Hide()
	{
		if (base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: false);
		}
		m_XuanShangQuest = null;
	}
}
