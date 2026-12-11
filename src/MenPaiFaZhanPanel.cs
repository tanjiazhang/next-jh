using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiFaZhanPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Cancel;

	[SerializeField]
	private Button btn_Sure;

	[Space]
	[SerializeField]
	private TextMeshProUGUI txt_ShiLi;

	[SerializeField]
	private TextMeshProUGUI txt_AttriTitle;

	[SerializeField]
	private Image img_AddFill;

	[SerializeField]
	private Animator m_Anima;

	[SerializeField]
	private CanvasGroup m_Canvas;

	[SerializeField]
	private Image img_CurFill;

	[SerializeField]
	private TextMeshProUGUI txt_ExpValue;

	[SerializeField]
	private TextMeshProUGUI txt_Level;

	[SerializeField]
	private TextMeshProUGUI txt_Expend;

	[SerializeField]
	private TextMeshProUGUI txt_Money;

	[Space]
	[SerializeField]
	private RectTransform poolRect;

	[SerializeField]
	private MenPaiFaZhanPrefab m_Prefab;

	[SerializeField]
	private ScrollRect scroll_Target;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private GameObject go_AddItem;

	[SerializeField]
	private Image img_IconBg;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_PeiFangName;

	[SerializeField]
	private Button btn_OpenListView;

	[SerializeField]
	private TextMeshProUGUI txt_Ratio;

	[Space]
	[SerializeField]
	private TextMeshProUGUI txt_NpcName;

	[SerializeField]
	private TextMeshProUGUI txt_AttriType;

	[SerializeField]
	private TextMeshProUGUI txt_RenGe;

	[SerializeField]
	private TextMeshProUGUI txt_ChengGuo;

	[SerializeField]
	private TextMeshProUGUI txt_GongJi;

	[SerializeField]
	private TextMeshProUGUI txt_Time;

	[SerializeField]
	private MenPaiNaXianAdapter m_Adapter;

	[Space]
	[SerializeField]
	private RectTransform m_PeiFangListView;

	[SerializeField]
	private Button btn_HideListMask;

	[SerializeField]
	private Button btn_HideListView;

	[SerializeField]
	private MenPaiQuestPeiFangAdapter m_ItemAdapter;

	[SerializeField]
	private RectTransform[] rectArray;

	private MenPaiView BaseView;

	private MenPaiQuestPeiFangPrefab m_CurSelectPeiFangPrefab;

	private MenPaiAttriExpend m_ExpendInfo;

	private Stack<MenPaiFaZhanPrefab> m_Stack = new Stack<MenPaiFaZhanPrefab>();

	private List<MenPaiFaZhanPrefab> m_PrefabList = new List<MenPaiFaZhanPrefab>();

	public float speed;

	private int baseLevel;

	private int curLevel;

	private int afterLevel;

	public bool isRun;

	public int dataID;

	public long m_SelfNpcId
	{
		get
		{
			return MenPaiNaXianPanel.m_SelfNpcId;
		}
		set
		{
			MenPaiNaXianPanel.m_SelfNpcId = value;
		}
	}

	public MenPaiAttriType QuestType { get; private set; }

	public bool IsCreateItem
	{
		get
		{
			if (QuestType != MenPaiAttriType.天工)
			{
				return QuestType == MenPaiAttriType.巧匠;
			}
			return true;
		}
	}

	public NpcEntity m_SelfNpc => WorldManager.Instance.GetEntity(m_SelfNpcId) as NpcEntity;

	public MenPaiEntity m_MenPaiEntity => MenPaiView.MenPaiEntity;

	public MenPaiQuestProtype data => MenPaiQuestProtype.GetInfoByID(dataID);

	private void Awake()
	{
		btn_Cancel.onClick.AddListener(OnButtonCancelClick);
		btn_Sure.onClick.AddListener(AddQuest);
		m_Prefab.SetActivate(active: false);
		btn_OpenListView.onClick.AddListener(OpenItemListView);
		btn_HideListMask.onClick.AddListener(OpenItemListView);
		btn_HideListView.onClick.AddListener(OpenItemListView);
	}

	public void OpenPanel(MenPaiAttriType _type)
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		m_SelfNpcId = 0L;
		m_PeiFangListView.SetActivate(active: false);
		base.gameObject.SetActivate(active: true);
		QuestType = _type;
		Init();
		RefreshNpcList();
		RefreshQuestList();
		RefreshExp();
		OnPeiFangRefresh();
		RefreshExpendInfo();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	public bool ProcessEscKey()
	{
		if (m_PeiFangListView.gameObject.activeSelf)
		{
			m_PeiFangListView.SetActivate(active: false);
			return false;
		}
		OnButtonCancelClick();
		return true;
	}

	private void OnButtonCancelClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	private void Init()
	{
		dataID = 0;
		m_CurSelectPeiFangPrefab = null;
		m_ExpendInfo = null;
		txt_ShiLi.SetLocalText(m_MenPaiEntity.m_MenPaiProptype.name);
		MenPaiAttriManager attriManager = m_MenPaiEntity.AttriManager;
		baseLevel = attriManager.GetCurLevelByType(QuestType);
		curLevel = baseLevel;
		afterLevel = baseLevel;
		img_CurFill.fillAmount = (float)attriManager.GetCurAttri(QuestType) / (float)attriManager.GetCurMaxValueByType(QuestType);
		img_AddFill.fillAmount = img_CurFill.fillAmount;
		txt_AttriTitle.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)QuestType]);
		txt_AttriType.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)QuestType]);
		bool flag = QuestType == MenPaiAttriType.巧匠 || QuestType == MenPaiAttriType.天工;
		scroll_Target.SetActivate(!flag);
		go_AddItem.SetActivate(flag);
	}

	public void RefreshInfo()
	{
		bool flag = m_SelfNpc == null;
		txt_RenGe.SetLocalText(flag ? "0" : $"{m_SelfNpc.m_AttriManager.GetMenPaiAttri(QuestType) / 60}");
		int num = ((dataID != 0) ? data.GetValue() : 0);
		float num2 = ((QuestType != MenPaiAttriType.商业) ? 0.008f : 0.002f);
		int num3 = ((!flag) ? ((int)((float)m_SelfNpc.m_AttriManager.GetMenPaiAttri(QuestType) * num2)) : 0);
		txt_GongJi.SetLocalText($"{num3}%");
		txt_Ratio.SetLocalText(flag ? "0" : $"{num3}%");
		txt_ChengGuo.SetLocalText($"{(int)((float)(num * (100 + num3)) / 100f)}");
		txt_Time.SetLocalText(string.Format(LocalString.afterdays, Tools.GetGameTimeDay((dataID != 0) ? data.finishTime : 0)));
		txt_NpcName.SetLocalText(flag ? LocalString.zanwu : m_SelfNpc.GetNpcName());
	}

	public void OpenItemListView()
	{
		if (m_PeiFangListView.gameObject.activeInHierarchy)
		{
			m_PeiFangListView.SetActivate(active: false);
			return;
		}
		m_PeiFangListView.SetActivate(active: true);
		List<MenPaiQuestPeiFangAdapterModle> list = (from e in MenPaiPeiFangProtype.GetInfoByGroup(QuestType)
			select new MenPaiQuestPeiFangAdapterModle(e)).ToList();
		m_ItemAdapter.SetItems(list);
		if (list.Count > 0 && QuestType != MenPaiAttriType.天工 && QuestType != MenPaiAttriType.巧匠)
		{
			m_ItemAdapter.AutoSelectFirst();
		}
	}

	public void OnPeiFangRefresh()
	{
		if (m_CurSelectPeiFangPrefab == null)
		{
			txt_PeiFangName.SetLocalText("");
			img_Icon.SetActivate(active: false);
			img_IconBg.sprite = Tools.GetIconByQua(0);
		}
		else
		{
			img_Icon.SetActivate(active: true);
			img_Icon.sprite = ItemPrototype.GetIcon(m_CurSelectPeiFangPrefab.data.itemId);
			img_IconBg.sprite = Tools.GetIconByQua(m_CurSelectPeiFangPrefab.miniQua);
			txt_PeiFangName.SetLocalText(string.Format(Tools.GetQualityColorStr(m_CurSelectPeiFangPrefab.miniQua), ItemPrototype.GetNameStr(m_CurSelectPeiFangPrefab.data.itemId, mbUseQuaColor: false)));
		}
	}

	private void RefreshExpendInfo()
	{
		if (m_ExpendInfo == null)
		{
			txt_Expend.SetLocalText(LocalString.zanwu);
			txt_Money.SetLocalText("0");
		}
		else
		{
			txt_Expend.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)m_ExpendInfo.type]);
			txt_Money.SetLocalText(m_ExpendInfo.value.ToString());
		}
	}

	public void OnPeiFangSelect(MenPaiQuestPeiFangPrefab _item)
	{
		m_CurSelectPeiFangPrefab = _item;
		m_ExpendInfo = m_CurSelectPeiFangPrefab.data.GetExpend();
		dataID = ((QuestType == MenPaiAttriType.天工) ? 1501 : 1401);
		OnPeiFangRefresh();
		RefreshExpendInfo();
	}

	public bool IsPeiFangSelect(int _id)
	{
		bool result = false;
		if (_id != 0)
		{
			result = _id == m_CurSelectPeiFangPrefab.data.id;
		}
		return result;
	}

	private void RefreshExp()
	{
		isRun = true;
		bool num = m_SelfNpc == null;
		int value = ((dataID != 0) ? data.GetValue() : 0);
		if (!num)
		{
			float num2 = ((QuestType != MenPaiAttriType.商业) ? 0.008f : 0.002f);
			int num3 = (int)((float)m_SelfNpc.m_AttriManager.GetMenPaiAttri(QuestType) * num2);
			value = (int)((float)(value * (100 + num3)) / 100f);
		}
		MenPaiAttriManager menpaiAttri = m_MenPaiEntity.AttriManager;
		afterLevel = menpaiAttri.GetCurLevelByType(QuestType, value);
		m_Anima.enabled = false;
		m_Canvas.alpha = 1f;
		img_CurFill.fillAmount = (float)menpaiAttri.GetCurAttri(QuestType) / (float)menpaiAttri.GetCurMaxValueByType(QuestType);
		if (afterLevel == curLevel)
		{
			img_CurFill.SetActivate(curLevel == baseLevel);
			txt_Level.SetLocalText(string.Format(LocalString.level4, curLevel));
			img_AddFill.DOFillAmount((float)(menpaiAttri.GetCurAttri(QuestType) + value) / (float)menpaiAttri.GetCurMaxValueByType(QuestType, value), speed).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				m_Anima.enabled = true;
				m_Anima.Play("imgFill", -1, 0f);
				curLevel = afterLevel;
				isRun = false;
			});
		}
		else
		{
			bool _Back = afterLevel < curLevel;
			img_CurFill.SetActivate(!_Back);
			txt_Level.SetLocalText(string.Format(LocalString.level4, curLevel));
			img_AddFill.DOFillAmount((!_Back) ? 1 : 0, speed).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				txt_Level.SetLocalText(string.Format(LocalString.level4, afterLevel));
				img_CurFill.SetActivate(_Back && curLevel == baseLevel);
				img_AddFill.fillAmount = (_Back ? 1 : 0);
				img_AddFill.DOFillAmount((float)(menpaiAttri.GetCurAttri(QuestType) + value) / (float)menpaiAttri.GetCurMaxValueByType(QuestType, value), speed).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
				{
					m_Anima.enabled = true;
					m_Anima.Play("imgFill", -1, 0f);
					curLevel = afterLevel;
					isRun = false;
				});
			});
		}
		txt_ExpValue.SetLocalText(value.ToString());
	}

	private void RefreshNpcList()
	{
		List<MenPaiNaXianAdapterModle> list = (from e in m_MenPaiEntity.GetAllNpc()
			select new MenPaiNaXianAdapterModle(e)).ToList();
		m_Adapter.SetItems(list);
		if (list.Count > 0)
		{
			m_Adapter.AutoSelectFirst();
		}
		else
		{
			RefreshInfo();
		}
	}

	private void RefreshQuestList()
	{
		OnPool();
		List<MenPaiQuestProtype> infoByGroup = MenPaiQuestProtype.GetInfoByGroup(MenPaiQuestGroupType.发展, QuestType);
		for (int i = 0; i < infoByGroup.Count; i++)
		{
			CreateObj().Init(infoByGroup[i].id);
		}
	}

	private bool CheckCanAdd()
	{
		bool result = true;
		if (QuestType == MenPaiAttriType.天工 || QuestType == MenPaiAttriType.巧匠)
		{
			MenPaiAttriExpend expend = m_CurSelectPeiFangPrefab.data.GetExpend();
			if (m_MenPaiEntity.AttriManager.GetCurAttri(expend.type) < expend.value)
			{
				result = false;
			}
		}
		return result;
	}

	private void OnExpend()
	{
		if (QuestType == MenPaiAttriType.天工 || QuestType == MenPaiAttriType.巧匠)
		{
			MenPaiAttriExpend expend = m_CurSelectPeiFangPrefab.data.GetExpend();
			m_MenPaiEntity.AttriManager.ModifyAttri(expend.type, -expend.value);
		}
	}

	public void AddQuest()
	{
		if (!m_MenPaiEntity.QuestManager.CheckCanAddQuest())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.limittask);
			return;
		}
		if (!CheckCanAdd())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied3);
			return;
		}
		OnExpend();
		if (!isRun && dataID != 0 && m_SelfNpcId != 0L)
		{
			MenPaiQuest menPaiQuest = new MenPaiQuest();
			menPaiQuest.protypeId = dataID;
			menPaiQuest.npcId = m_SelfNpcId;
			if (QuestType == MenPaiAttriType.天工 || QuestType == MenPaiAttriType.巧匠)
			{
				menPaiQuest.rewards2 = new int[3]
				{
					1,
					m_CurSelectPeiFangPrefab.data.itemId,
					1
				};
			}
			menPaiQuest.StartNaXian();
			m_MenPaiEntity.QuestManager.AddQuest((MenPaiQuestGroupType)menPaiQuest.GetProtype().group, menPaiQuest);
			m_SelfNpcId = 0L;
			RefreshNpcList();
			BaseView.RefreshQuest();
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.selectmenren);
		}
	}

	public bool IsSelect(int _dataId)
	{
		bool result = false;
		if (dataID == _dataId)
		{
			result = true;
		}
		return result;
	}

	public void OnSelect(int _dataId)
	{
		if (dataID != _dataId && !isRun)
		{
			dataID = _dataId;
			m_ExpendInfo = data.GetExpend();
			for (int i = 0; i < m_PrefabList.Count; i++)
			{
				m_PrefabList[i].Refresh();
			}
			RefreshExp();
			RefreshInfo();
			RefreshExpendInfo();
		}
	}

	private MenPaiFaZhanPrefab CreateObj()
	{
		MenPaiFaZhanPrefab menPaiFaZhanPrefab;
		if (m_Stack.Count > 0)
		{
			menPaiFaZhanPrefab = m_Stack.Pop();
		}
		else
		{
			menPaiFaZhanPrefab = Object.Instantiate(m_Prefab, content);
			m_PrefabList.Add(menPaiFaZhanPrefab);
		}
		menPaiFaZhanPrefab.transform.SetParent(content);
		menPaiFaZhanPrefab.transform.localPosition = Vector3.zero;
		menPaiFaZhanPrefab.SetActivate(active: true);
		return menPaiFaZhanPrefab;
	}

	private void OnPool()
	{
		for (int i = 0; i < m_PrefabList.Count; i++)
		{
			MenPaiFaZhanPrefab menPaiFaZhanPrefab = m_PrefabList[i];
			menPaiFaZhanPrefab.SetActivate(active: false);
			menPaiFaZhanPrefab.transform.SetParent(poolRect);
			m_Stack.Push(menPaiFaZhanPrefab);
		}
	}
}
