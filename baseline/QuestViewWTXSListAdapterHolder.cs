using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class QuestViewWTXSListAdapterHolder : UIItemSlotHolder
{
	public Image m_ItemBg;

	public Image m_SelectImg;

	public Image m_FinishImg;

	public Image m_JingXingZhong;

	public TextMeshProUGUI m_QuestName;

	public TextMeshProUGUI m_QuestDes;

	public QuestViewWTXSListAdapterModle m_Model;

	public QuestViewWTXSListAdapter m_Adapter;

	private Vector2 m_RootOriginSizeData;

	private Sprite m_UnSelectSprite;

	private Sprite m_SelectSprite;

	private PointerInOutClickComponnet pointerInOutClickComponnet;

	public override void CollectViews()
	{
		base.CollectViews();
		m_ItemBg = views.GetComponent<Image>();
		pointerInOutClickComponnet = views.GetOrAddComponent<PointerInOutClickComponnet>();
		views.GetComponentAtPath<Image>("SelectImg", out m_SelectImg);
		views.GetComponentAtPath<TextMeshProUGUI>("QuestName", out m_QuestName);
		views.GetComponentAtPath<TextMeshProUGUI>("QuestDes", out m_QuestDes);
		views.GetComponentAtPath<Image>("FinishImg", out m_FinishImg);
		views.GetComponentAtPath<Image>("JingXingZhong", out m_JingXingZhong);
		pointerInOutClickComponnet.On_MouseIn = delegate
		{
			if (WorldManager.Instance.IsShouBingKeyboard && pointerInOutClickComponnet.On_MouseClick != null)
			{
				pointerInOutClickComponnet.On_MouseClick(null);
			}
		};
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		QuestViewNew.Instance.OnQuestLogSelect(null, m_Model);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		if (!AppGame.Instance.m_MobileTest)
		{
			m_ItemBg.sprite = m_UnSelectSprite;
		}
		m_SelectImg.SetActivate(active: false);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (AppGame.Instance.m_MobileTest)
		{
			m_SelectImg.SetActivate(active: true);
			return;
		}
		m_ItemBg.sprite = m_SelectSprite;
		m_SelectImg.SetActivate(active: false);
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_SelectImg.SetActivate(active: false);
		m_Adapter = Adapter as QuestViewWTXSListAdapter;
		m_Model = modle as QuestViewWTXSListAdapterModle;
		pointerInOutClickComponnet.On_MouseClick = null;
		m_RootOriginSizeData = m_Adapter.Parameters.Grid.CellPrefab.GetComponent<RectTransform>().sizeDelta;
		if (m_Model.m_EntrustInfo != null)
		{
			m_SelectSprite = QuestViewNew.Instance.m_WeiTuoDi_Select;
			m_UnSelectSprite = QuestViewNew.Instance.m_WeiTuoDi;
			EntrustInfo entrustInfo = m_Model.m_EntrustInfo;
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
			string text = "";
			text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
			m_QuestName.SetLocalText(LocalString.weituo3, text);
			if (infoById == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"id为{entrustInfo.m_EntrustId}的委托不存在！");
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
				{
					m_QuestName.SetLocalText(infoById.GetCustomShowName());
				}
				string text2 = "";
				text2 = Tools.GetGameTimeDate(entrustInfo.m_AcceptTime);
				m_QuestDes.SetLocalText(text2);
				pointerInOutClickComponnet.On_MouseClick = delegate
				{
					OnClickItem();
				};
				if (entrustInfo.m_FinishTime > 0.0)
				{
					m_FinishImg.SetActivate(active: true);
					SetAlpha(isFinieshed: true);
					m_JingXingZhong.SetActivate(active: false);
				}
				else
				{
					m_FinishImg.SetActivate(active: false);
					SetAlpha(isFinieshed: false);
					m_JingXingZhong.SetActivate(active: true);
				}
			}
		}
		else if (m_Model.m_XuanShangQuest != null)
		{
			m_SelectSprite = QuestViewNew.Instance.m_XuanShang_Select;
			m_UnSelectSprite = QuestViewNew.Instance.m_XuanShangDi;
			XuanShangQuest xuanShangQuest = m_Model.m_XuanShangQuest;
			string text3 = "";
			text3 = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
			string arg = "";
			if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
			{
				arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
			}
			m_QuestName.SetLocalText(string.Format(LocalString.level3, text3, arg, LocalString.xuanshang));
			if (!string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
			{
				m_QuestName.SetLocalText(xuanShangQuest.Prototype.GetCustomShowName());
			}
			m_QuestDes.SetLocalText(Tools.GetGameTimeDate(xuanShangQuest.m_AcceptTime));
			pointerInOutClickComponnet.On_MouseClick = delegate
			{
				OnClickItem();
			};
			if (xuanShangQuest.m_FinishTime > 0.0)
			{
				m_FinishImg.SetActivate(active: true);
				SetAlpha(isFinieshed: true);
				m_JingXingZhong.SetActivate(active: false);
			}
			else
			{
				m_FinishImg.SetActivate(active: false);
				SetAlpha(isFinieshed: false);
				m_JingXingZhong.SetActivate(active: true);
			}
		}
		m_ItemBg.sprite = m_UnSelectSprite;
		if (!AppGame.Instance.m_MobileTest)
		{
			switch (ItemIndex % 4)
			{
			case 0:
				root.sizeDelta = m_RootOriginSizeData;
				break;
			case 1:
				root.sizeDelta = m_RootOriginSizeData + Vector2.up * 60f + Vector2.right * 120f;
				break;
			case 2:
				root.sizeDelta = m_RootOriginSizeData + Vector2.up * 60f;
				break;
			case 3:
				root.sizeDelta = m_RootOriginSizeData + Vector2.up * 60f + Vector2.right * 120f;
				break;
			}
		}
	}

	private void SetAlpha(bool isFinieshed)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		Graphic[] componentsInChildren = views.GetComponentsInChildren<Graphic>(includeInactive: false);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (!(graphic == m_FinishImg))
			{
				Color color = graphic.color;
				color.a = (isFinieshed ? 0.8f : 1f);
				graphic.color = color;
			}
		}
	}
}
