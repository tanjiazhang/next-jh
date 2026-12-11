using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JingMaiEditView : MonoBehaviour
{
	public static JingMaiEditView Instance;

	public RawImage rawImage;

	public TextMeshProUGUI curZhenliText;

	public UIItemGrid grid_attriZhenLi;

	public Button btn_resetCurZhouTian;

	public Button btn_resetAllZhouTian;

	public GameObject gbZhouTianCircle;

	public UIItemGrid grid_zhoutiancircle;

	public GameObject gbZhouTianTip;

	public TextMeshProUGUI zhouTianTipText;

	private int curClickNodeGroup = -1;

	public ScrollRect scrollRect;

	public GameObject gbZanWeiDaTong;

	public Button btn_Sure;

	private Vector2 moveDir;

	public float speed = 30f;

	public NpcEntity oldTargetNpcEntity;

	public JingMaiEditZhouTianCircleSlot curSelectedSlot;

	private int pendingActiveZhouTianId;

	private int pendingCircleId;

	public RectTransform clickShuXingPanel;

	public RectTransform clickBtnJingMai;

	public RectTransform clickBtnResetAll;

	public RectTransform clickBtnResetCur;

	public RectTransform clickZhouTianTip;

	public RectTransform clickZhouTianCircleBg;

	private JingMaiGraphMgr targetJingMaiGraphMgr => targetNpcEntity.m_JingMaiGraphMgr;

	public NpcEntity targetNpcEntity
	{
		get
		{
			if (!(JingMaiGraphView.Instance != null))
			{
				return WorldManager.Instance.m_PlayerEntity;
			}
			return JingMaiGraphView.Instance.m_NpcEntity;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	public void OnOpen()
	{
		oldTargetNpcEntity = targetNpcEntity;
		targetNpcEntity.m_JingMaiEditManager.mbEdit = true;
		pendingActiveZhouTianId = 0;
		pendingCircleId = 0;
		curClickNodeGroup = -1;
		curSelectedSlot = null;
		btn_resetCurZhouTian.SetActivate(active: false);
		btn_resetAllZhouTian.SetActivate(active: false);
		btn_resetAllZhouTian.SetActivate(targetNpcEntity.m_JingMaiEditManager.GetEquipedActiveZhouTianList().Count > 0);
		HideCurZhouTianCirclePanel();
		gbZhouTianTip.SetActive(value: false);
		base.gameObject.SetActive(value: true);
		targetNpcEntity.m_JingMaiEditManager.CreateNormalGridMap();
		curZhenliText.SetLocalText(targetNpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString());
		grid_attriZhenLi.DataProvider = GetItemAttrDatas(targetNpcEntity.m_JingMaiEditManager.GetEditWordEntryList(targetNpcEntity.m_GuanTongManager.curEditPlanId));
		gbZanWeiDaTong.SetActive(grid_attriZhenLi.DataProvider.Count <= 0);
		if (JingMaiGraphView.Instance.yindao)
		{
			scrollRect.horizontalNormalizedPosition = 0f;
			scrollRect.verticalNormalizedPosition = 1f;
		}
		else
		{
			scrollRect.horizontalNormalizedPosition = 0.4f;
			scrollRect.verticalNormalizedPosition = 0.4f;
		}
	}

	private void Update()
	{
		Move();
	}

	private void Move()
	{
		if (LearnViewNew.Instance != null && !LearnViewNew.Instance.m_IsYingDao && WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null)
		{
			moveDir = WorldManager.Instance.m_PlayerInputAction.UI.Scroll.ReadValue<Vector2>();
			if (moveDir.magnitude > 0f)
			{
				float x = moveDir.x;
				float y = moveDir.y;
				float value = scrollRect.content.localPosition.x - x * speed;
				float value2 = scrollRect.content.localPosition.y - y * speed;
				value = Mathf.Clamp(value, -1040f, 0f);
				value2 = Mathf.Clamp(value2, 0f, 1271f);
				scrollRect.content.localPosition = new Vector2(value, value2);
			}
		}
	}

	public void Refresh(bool mbRefreshGridAttri = false)
	{
		curZhenliText.SetLocalText(targetNpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString());
		grid_attriZhenLi.DataProvider = GetItemAttrDatas(targetNpcEntity.m_JingMaiEditManager.GetEditWordEntryList(targetNpcEntity.m_GuanTongManager.curEditPlanId));
		gbZanWeiDaTong.SetActive(grid_attriZhenLi.DataProvider.Count <= 0);
		if (gbZhouTianCircle.gameObject.activeInHierarchy)
		{
			ShowCurZhouTianCirclePanel(curClickNodeGroup);
		}
	}

	public void OnClose()
	{
		HideCurZhouTianCirclePanel();
		pendingActiveZhouTianId = 0;
		pendingCircleId = 0;
		curClickNodeGroup = -1;
		targetNpcEntity.m_JingMaiEditManager.OnCloseView();
		base.gameObject.SetActive(value: false);
		oldTargetNpcEntity = null;
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	public void ShowCurZhouTianCirclePanel(int _curClickNodeGroup, bool mbSetCurSelectedSlotNull = false)
	{
		if (curSelectedSlot != null && mbSetCurSelectedSlotNull)
		{
			curSelectedSlot.ShowTip(mbShow: false);
			curSelectedSlot = null;
		}
		curClickNodeGroup = _curClickNodeGroup;
		gbZhouTianCircle.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		foreach (JingMai_node_zhoutian item in JingMai_node_zhoutian.GetAllZhouTianGroup(curClickNodeGroup))
		{
			JingMaiEditZhouTianCircleItemData jingMaiEditZhouTianCircleItemData = new JingMaiEditZhouTianCircleItemData();
			jingMaiEditZhouTianCircleItemData.zhoutianId = item.id;
			list.Add(jingMaiEditZhouTianCircleItemData);
		}
		grid_zhoutiancircle.AutoSelect = false;
		grid_zhoutiancircle.DataProvider = list;
		if (curSelectedSlot != null)
		{
			grid_zhoutiancircle.SelectItemSlot(curSelectedSlot);
		}
		if (LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: false);
		}
	}

	public void HideCurZhouTianCirclePanel()
	{
		if (grid_zhoutiancircle != null && curSelectedSlot != null)
		{
			curSelectedSlot.ShowTip(mbShow: false);
		}
		gbZhouTianCircle.SetActive(value: false);
		curSelectedSlot = null;
		if (LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: true);
		}
	}

	public void ShowResetCurActiveZhouTianBtn(bool mbShow)
	{
		btn_resetCurZhouTian.SetActivate(mbShow);
		if (mbShow)
		{
			btn_resetAllZhouTian.SetActivate(mbShow);
		}
		else
		{
			btn_resetAllZhouTian.SetActivate(targetNpcEntity.m_JingMaiEditManager.GetEquipedActiveZhouTianList().Count > 0);
		}
	}

	public void ResetAllActiveZhouTian()
	{
		targetNpcEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
		btn_resetCurZhouTian.SetActivate(active: false);
		btn_resetAllZhouTian.SetActivate(active: false);
	}

	public void ResetCurSelectedActiveZhouTian()
	{
		targetNpcEntity.m_JingMaiEditManager.ResetActiveZhouTian();
		btn_resetCurZhouTian.SetActivate(active: false);
		btn_resetAllZhouTian.SetActivate(targetNpcEntity.m_JingMaiEditManager.GetEquipedActiveZhouTianList().Count > 0);
	}

	public void ShowZhouTianActiveTip(int _pendingActiveZhouTianId, int _pendingCircleId, bool mbPerfect)
	{
		pendingActiveZhouTianId = _pendingActiveZhouTianId;
		pendingCircleId = _pendingCircleId;
		gbZhouTianTip.SetActive(value: true);
		if (mbPerfect)
		{
			zhouTianTipText.SetLocalText(LocalString.perfectlink);
		}
		else if (_pendingActiveZhouTianId != 0)
		{
			zhouTianTipText.SetLocalText(LocalString.superlink);
		}
		else
		{
			zhouTianTipText.SetLocalText(LocalString.normallink);
		}
	}

	public void OnClickZhouTianSure()
	{
		targetNpcEntity.m_JingMaiEditManager.SuccessZhouTian(pendingActiveZhouTianId, pendingCircleId);
		gbZhouTianTip.SetActive(value: false);
		pendingActiveZhouTianId = -1;
		pendingCircleId = -1;
	}

	public void OnClickZhouTianCancel()
	{
		gbZhouTianTip.SetActive(value: false);
		pendingActiveZhouTianId = -1;
		pendingCircleId = -1;
	}

	public RawImage GetZhouTianRawImage()
	{
		if (rawImage.texture == null)
		{
			rawImage.texture = new RenderTexture(1024, 1024, 0, RenderTextureFormat.ARGB4444);
			rawImage.name = "zhoutianRT";
		}
		return rawImage;
	}

	public bool CanClickTile(Vector3 screenPos)
	{
		if (clickShuXingPanel.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickShuXingPanel, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		if (clickBtnJingMai.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickBtnJingMai, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		if (clickBtnResetAll.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickBtnResetAll, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		if (clickBtnResetCur.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickBtnResetCur, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		if (clickZhouTianTip.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickZhouTianTip, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		if (clickZhouTianCircleBg.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(clickZhouTianCircleBg, screenPos, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null))
		{
			return false;
		}
		return true;
	}
}
