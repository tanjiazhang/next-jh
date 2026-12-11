using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class JingYuZhuXuanZeView : Form
{
	public RectTransform markpos;

	public static JingYuZhuXuanZeView Instance;

	public RectTransform bgMask;

	public Button m_ZaiXiangXiangBtn;

	public Image m_XiangYaoDeWupImg;

	public RectTransform m_XuanRen;

	public Image m_KongRenImg;

	public Sprite m_RenSelectImg;

	public Sprite m_RenUnSelectImg;

	public JingYuZhuXuanRenListAdapter m_JingYuZhuXuanRenListAdapter;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	public List<Item> m_JingYuZhuItems = new List<Item>();

	private bool m_IsJueYingLou;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_ZaiXiangXiangBtn.onClick.RemoveAllListeners();
		m_ZaiXiangXiangBtn.onClick.AddListener(delegate
		{
			if (BagTipView.Instance != null)
			{
				BagTipView.Instance.CloseBag();
			}
			OnClickClose();
		});
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		foreach (ItemPrototype value in ItemPrototype.mTemplateList_JingYuZhuXuanZe.Values)
		{
			Item item = new Item();
			item.Create(value);
			item.SetSlot(-1);
			m_JingYuZhuItems.Add(item);
		}
		m_DisableEscClose = true;
	}

	public void ShowXuanWu(bool show)
	{
		m_XuanRen.SetActivate(active: false);
		m_XiangYaoDeWupImg.SetActivate(active: true);
		BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
		bagTipView.SetFiltrate();
		ChooseItemData jingYuZhuXuanZe = new ChooseItemData();
		bagTipView.SetJingYuZhuXuanZe(jingYuZhuXuanZe);
		bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
		bagTipView.ShowBag(PlayerController.Instance.guid, AppGame.WorldToScreenPoint(markpos.position), autoSelect: false);
		bagTipView.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
		{
			SelectItem(item.data);
			bagTipView.CloseBag();
		};
		bagTipView.OnCloseFormCallBack = OnClickClose;
	}

	public void SelectItem(Item item)
	{
		MessageBox obj = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox;
		if (AppGame.Instance.m_LockCameraView)
		{
			AppGame.Instance.StartCoroutine(ShowCorsor());
		}
		obj.Show(LocalString.selecttreasure, delegate
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1, mbPopMsgBox: true, item.weaponWeiLi, item.m_Quality).CreateData(item);
			OnClickClose();
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(BuYeJingManager.m_JingYuZhuId, 5);
			Singleton<BuYeJingManager>.Instance.OnJingYuZhuEventFinished();
			if (AppGame.Instance.m_LockCameraView && Cursor.visible)
			{
				WorldManager.Instance.ShowOrHideCursor(show: false);
			}
		}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
		{
			if (AppGame.Instance.m_LockCameraView && Cursor.visible)
			{
				WorldManager.Instance.ShowOrHideCursor(show: false);
			}
		});
	}

	private IEnumerator ShowCorsor()
	{
		while (Instance != null)
		{
			yield return null;
		}
		WorldManager.Instance.ShowOrHideCursor(show: true);
	}

	public void ShowXuanRen(bool show, bool isJueYinLou = false)
	{
		m_XiangYaoDeWupImg.SetActivate(active: false);
		m_XuanRen.SetActivate(active: true);
		List<JingYuZhuXuanRenModel> list = (from e in RelationShipManager.Instance.GetPositiveOrNegativeRealRelation(WorldManager.Instance.m_PlayerEntity.guid, positive: false)
			select WorldManager.Instance.GetEntity(e) as NpcEntity into e
			where e?.IsRandomNpc() ?? false
			select new JingYuZhuXuanRenModel
			{
				m_NpcEntity = e
			}).ToList();
		m_JingYuZhuXuanRenListAdapter.SetItems(list);
		m_KongRenImg.SetActivate(list.Count == 0);
		m_IsJueYingLou = isJueYinLou;
	}

	public void OnRenSelect(NpcEntity npcEntity)
	{
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.killman, delegate
		{
			npcEntity.SetDead(isDead: true);
			foreach (UIItemData allItem in npcEntity.m_itemStorage.GetAllItems(IncEqu: true))
			{
				if (allItem is Item item)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, item.Amount_NOS, mbPopMsgBox: true, item.weaponWeiLi, item.m_Quality).CreateData(item);
				}
			}
			int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			if (attriResult > 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, attriResult);
			}
			WorldManager.Instance.RemoveEntity(npcEntity.guid);
			if (!m_IsJueYingLou)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(BuYeJingManager.m_JingYuZhuId, 5);
				Singleton<BuYeJingManager>.Instance.OnJingYuZhuEventFinished();
			}
			OnClickClose();
		});
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_JINGYUZHUXUANZE;
	}
}
