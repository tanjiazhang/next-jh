using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato.ExcaliburView.ExcaliburSystem.LearnViewNew;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato.BagView;

public class BagTianGongTuYinDaoTip : MonoBehaviour
{
	public int index;

	public List<RectTransform> showTips;

	public RoleBag _RoleBag;

	public ItemDetailView _ItemDetailView;

	private Button btn_stop;

	private Button btn_last;

	private RoleBagItemListHolder _roleBagItemListHolder;

	private TianGongTuViewItemHolder _TianGongTuViewItemHolder;

	private RoleBagItemListHolder _RoleBagItemCuiQuedListHolder;

	private const int c_yingdaoId = 6;

	private float remainTime;

	private float maxTime = 10f;

	private bool enterGuide;

	private void Awake()
	{
		btn_stop = base.transform.FindChildCustom<Button>("btn_stop");
		btn_last = base.transform.FindChildCustom<Button>("btn_last");
		AddCanvasAndGraphicRaycaster(base.transform, 9000);
	}

	private void OnEnable()
	{
		ShowTipByIndex(-1);
		btn_stop.onClick.AddListener(FinishTipFromBtn);
		btn_last.onClick.AddListener(DoLastTip);
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = true;
			learnViewNew.m_DisableEscClose = true;
		}
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = true;
			LearnViewNew.Instance.m_DisableEscClose = true;
		}
		_RoleBag.isFullMatch = true;
	}

	private void OnDisable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = false;
			learnViewNew.m_DisableEscClose = false;
		}
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = false;
			LearnViewNew.Instance.m_DisableEscClose = false;
		}
		btn_stop.onClick.RemoveListener(FinishTipFromBtn);
		btn_last.onClick.RemoveListener(DoLastTip);
		if (_RoleBag != null)
		{
			_RoleBag.m_InputField.text = "";
			_RoleBag._BagFilterHanlder = null;
		}
		if (_roleBagItemListHolder != null)
		{
			if (_roleBagItemListHolder.root != null)
			{
				RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			}
			PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
		}
		if (_ItemDetailView != null)
		{
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
			_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick6FuXie);
		}
		TianGongTuView tianGongTuView = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
		if (tianGongTuView != null)
		{
			tianGongTuView.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Remove(tianGongTuView.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandler));
			tianGongTuView.m_OnItemSelectHandler = (Action)Delegate.Remove(tianGongTuView.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandler));
			tianGongTuView.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Remove(tianGongTuView.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandlerFuXie));
			tianGongTuView.m_OnItemSelectHandler = (Action)Delegate.Remove(tianGongTuView.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandlerFuXie));
			RemoveCanvasAndGraphicRaycaster(tianGongTuView.m_CiTiaoCentent);
			RemoveCanvasAndGraphicRaycaster(tianGongTuView.m_CuiQuBtn.transform);
			tianGongTuView.m_OnCuiQuBtnClick = (Action)Delegate.Remove(tianGongTuView.m_OnCuiQuBtnClick, new Action(OnButtonClick4));
			RemoveCanvasAndGraphicRaycaster(tianGongTuView.m_FuXieBtn.transform);
			RemoveCanvasAndGraphicRaycaster(tianGongTuView.m_FuXiePanelRight);
			RemoveCanvasAndGraphicRaycaster(tianGongTuView.m_CiTiaoScrollView.transform);
			tianGongTuView.m_FuXieCancleBtn.interactable = true;
			tianGongTuView.m_AddDaoJuBtn.interactable = true;
			tianGongTuView.m_AddSkillBtn.interactable = true;
			tianGongTuView.m_OnFuXieBtnClick = (Action)Delegate.Remove(tianGongTuView.m_OnFuXieBtnClick, new Action(OnButtonClick8TianGongTuFuXieBtnClick));
		}
		if (_TianGongTuViewItemHolder != null && _TianGongTuViewItemHolder.root != null)
		{
			RemoveCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
		}
		if (_RoleBagItemCuiQuedListHolder != null && _RoleBagItemCuiQuedListHolder.root != null)
		{
			RemoveCanvasAndGraphicRaycaster(_RoleBagItemCuiQuedListHolder.root);
		}
		_RoleBag.isFullMatch = false;
	}

	public void StartTip()
	{
		enterGuide = true;
		index = -1;
		DoNextTip();
	}

	private void FinishTipFromBtn()
	{
		FinishTip();
	}

	public void FinishTip()
	{
		enterGuide = false;
		this.SetActivate(active: false);
		WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(6);
	}

	public void DoLastTip()
	{
		index--;
		btn_last.SetActivate(index != 0);
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
		{
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
			RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet2 = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet2.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet2.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			_roleBagItemListHolder.OnMouseClick(null);
			string nameStr2 = ItemPrototype.GetNameStr(54433L, mbUseQuaColor: false);
			_RoleBag.OpenAllBag();
			_RoleBag.m_InputField.text = nameStr2;
			_RoleBag._BagFilterHanlder = BagCuiQuFilter;
			_RoleBag.btn_Find.onClick.Invoke();
			_roleBagItemListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			AddCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet3 = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet3.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet3.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			break;
		}
		case 1:
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.AddListener(OnButtonClick2);
			break;
		case 2:
		{
			btn_last.SetActivate(active: false);
			TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
			RemoveCanvasAndGraphicRaycaster(obj.m_CiTiaoCentent);
			RemoveCanvasAndGraphicRaycaster(obj.m_CuiQuBtn.transform);
			obj.m_OnCuiQuBtnClick = (Action)Delegate.Remove(obj.m_OnCuiQuBtnClick, new Action(OnButtonClick4));
			obj.OnItemSelect(null);
			obj.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Combine(obj.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandler));
			obj.m_Toggles[AppGame.Instance.m_MobileTest ? 1 : 0].SetIsOnWithoutNotify(value: true);
			obj.RefreshBag();
			obj.m_OnItemSelectHandler = (Action)Delegate.Combine(obj.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandler));
			AddCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
			break;
		}
		case 3:
			btn_last.SetActivate(active: false);
			break;
		case 4:
		{
			btn_last.SetActivate(active: false);
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick6FuXie);
			if (_RoleBagItemCuiQuedListHolder.Model.m_Select)
			{
				_RoleBagItemCuiQuedListHolder.OnMouseClick(null);
			}
			btn_last.SetActivate(active: false);
			string nameStr = ItemPrototype.GetNameStr(54433L, mbUseQuaColor: false);
			_RoleBag.OpenAllBag();
			_RoleBag.m_InputField.text = nameStr;
			_RoleBag._BagFilterHanlder = BagFuXieFilter;
			_RoleBag.btn_Find.onClick.Invoke();
			_RoleBagItemCuiQuedListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			AddCanvasAndGraphicRaycaster(_RoleBagItemCuiQuedListHolder.root);
			_RoleBagItemCuiQuedListHolder.UpdateFromModel(_RoleBagItemCuiQuedListHolder.Model);
			PointerInOutClickComponnet pointerInOutClickComponnet = _RoleBagItemCuiQuedListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick5XuanZeFuXieTianGongTu));
			break;
		}
		case 5:
			btn_last.SetActivate(active: false);
			break;
		case 6:
			btn_last.SetActivate(active: false);
			break;
		}
	}

	public void DoNextTip()
	{
		index++;
		btn_last.SetActivate(index != 0);
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		remainTime = 0f;
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
		{
			string nameStr = ItemPrototype.GetNameStr(54433L, mbUseQuaColor: false);
			_RoleBag.OpenAllBag();
			_RoleBag.m_InputField.text = nameStr;
			_RoleBag._BagFilterHanlder = BagCuiQuFilter;
			_RoleBag.Refresh();
			_roleBagItemListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			AddCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet2 = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet2.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet2.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			break;
		}
		case 1:
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.AddListener(OnButtonClick2);
			break;
		case 2:
		{
			btn_last.SetActivate(active: false);
			TianGongTuView obj4 = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
			obj4.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Combine(obj4.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandler));
			obj4.m_Toggles[AppGame.Instance.m_MobileTest ? 1 : 0].SetIsOnWithoutNotify(value: true);
			obj4.RefreshBag();
			obj4.m_OnItemSelectHandler = (Action)Delegate.Combine(obj4.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandler));
			AddCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
			break;
		}
		case 3:
		{
			TianGongTuView obj3 = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
			AddCanvasAndGraphicRaycaster(obj3.m_CiTiaoCentent);
			AddCanvasAndGraphicRaycaster(obj3.m_CuiQuBtn.transform);
			obj3.m_OnCuiQuBtnClick = (Action)Delegate.Combine(obj3.m_OnCuiQuBtnClick, new Action(OnButtonClick4));
			break;
		}
		case 4:
		{
			btn_last.SetActivate(active: false);
			string tiangongtu = LocalString.tiangongtu;
			_RoleBag.OpenAllBag();
			_RoleBag.m_InputField.text = tiangongtu;
			_RoleBag._BagFilterHanlder = BagFuXieFilter;
			_RoleBag.Refresh();
			_RoleBag.OnItemSelect(null);
			_RoleBagItemCuiQuedListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			if (_RoleBagItemCuiQuedListHolder.Model.m_Select)
			{
				_RoleBagItemCuiQuedListHolder.OnMouseClick(null);
			}
			AddCanvasAndGraphicRaycaster(_RoleBagItemCuiQuedListHolder.root);
			_RoleBagItemCuiQuedListHolder.UpdateFromModel(_RoleBagItemCuiQuedListHolder.Model);
			PointerInOutClickComponnet pointerInOutClickComponnet = _RoleBagItemCuiQuedListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick5XuanZeFuXieTianGongTu));
			break;
		}
		case 5:
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.AddListener(OnButtonClick6FuXie);
			break;
		case 6:
		{
			btn_last.SetActivate(active: false);
			TianGongTuView obj2 = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
			obj2.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Combine(obj2.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandlerFuXie));
			obj2.m_OnItemSelectHandler = (Action)Delegate.Combine(obj2.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandlerFuXie));
			_RoleBag.OpenAllBag();
			AddCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
			break;
		}
		case 7:
		{
			btn_last.SetActivate(active: false);
			TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
			AddCanvasAndGraphicRaycaster(obj.m_FuXieBtn.transform);
			AddCanvasAndGraphicRaycaster(obj.m_FuXiePanelRight);
			AddCanvasAndGraphicRaycaster(obj.m_CiTiaoScrollView.transform);
			obj.m_FuXieCancleBtn.interactable = false;
			obj.m_AddDaoJuBtn.interactable = false;
			obj.m_AddSkillBtn.interactable = false;
			obj.m_OnFuXieBtnClick = (Action)Delegate.Combine(obj.m_OnFuXieBtnClick, new Action(OnButtonClick8TianGongTuFuXieBtnClick));
			break;
		}
		}
	}

	private void Update()
	{
		if (remainTime >= maxTime && index < showTips.Count && enterGuide && index >= 0)
		{
			switch (index)
			{
			case 0:
				_roleBagItemListHolder.PointerInOutClickComponnet.On_MouseClick?.Invoke(null);
				_roleBagItemListHolder.PointerInOutClickComponnet.On_MouseClickLeft?.Invoke(null);
				break;
			case 1:
				_ItemDetailView.btn_Use.onClick?.Invoke();
				break;
			case 2:
			{
				TianGongTuView tianGongTuView2 = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
				tianGongTuView2.m_SelectItemsHandler?.Invoke(tianGongTuView2.m_TianGongTuViewItemListAdapter?.Data.List);
				tianGongTuView2.m_OnItemSelectHandler?.Invoke();
				break;
			}
			case 3:
				(FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView).m_OnCuiQuBtnClick?.Invoke();
				break;
			case 4:
				_RoleBag._BagFilterHanlder?.Invoke(_RoleBag.m_RoleBagItemListAdapter?.Data.List);
				_RoleBagItemCuiQuedListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
				_RoleBagItemCuiQuedListHolder.PointerInOutClickComponnet.On_MouseClick?.Invoke(null);
				_RoleBagItemCuiQuedListHolder.PointerInOutClickComponnet.On_MouseClickLeft?.Invoke(null);
				break;
			case 5:
				_ItemDetailView.btn_Use.onClick?.Invoke();
				break;
			case 6:
			{
				TianGongTuView tianGongTuView = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
				tianGongTuView.m_SelectItemsHandler?.Invoke(tianGongTuView.m_TianGongTuViewItemListAdapter?.Data.List);
				tianGongTuView.m_OnItemSelectHandler?.Invoke();
				break;
			}
			case 7:
				(FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView).m_OnFuXieBtnClick?.Invoke();
				break;
			}
		}
	}

	private void OnButtonClick1(PointerEventData obj)
	{
		PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
		pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
		RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
		DoNextTip();
	}

	private void OnButtonClick2()
	{
		_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
		DoNextTip();
	}

	private void OnButtonClick3()
	{
		TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
		obj.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Remove(obj.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandler));
		obj.m_OnItemSelectHandler = (Action)Delegate.Remove(obj.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandler));
		RemoveCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
		DoNextTip();
	}

	private void OnButtonClick4()
	{
		TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
		obj.m_OnCuiQuBtnClick = (Action)Delegate.Remove(obj.m_OnCuiQuBtnClick, new Action(OnButtonClick4));
		RemoveCanvasAndGraphicRaycaster(obj.m_CiTiaoCentent);
		RemoveCanvasAndGraphicRaycaster(obj.m_CuiQuBtn.transform);
		DoNextTip();
	}

	private void OnButtonClick5XuanZeFuXieTianGongTu(PointerEventData obj)
	{
		_RoleBag._BagFilterHanlder = null;
		PointerInOutClickComponnet pointerInOutClickComponnet = _RoleBagItemCuiQuedListHolder.PointerInOutClickComponnet;
		pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick5XuanZeFuXieTianGongTu));
		RemoveCanvasAndGraphicRaycaster(_RoleBagItemCuiQuedListHolder.root);
		DoNextTip();
	}

	private void OnButtonClick6FuXie()
	{
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
		_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick6FuXie);
		DoNextTip();
	}

	private void OnButtonClick7SelectFuXieZhuangBei()
	{
		TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
		obj.m_SelectItemsHandler = (Action<List<TianGongTuViewItemModel>>)Delegate.Remove(obj.m_SelectItemsHandler, new Action<List<TianGongTuViewItemModel>>(TianGongTuViewSelectItemsHandlerFuXie));
		obj.m_OnItemSelectHandler = (Action)Delegate.Remove(obj.m_OnItemSelectHandler, new Action(TianGongTuViewOnItemSelectHandlerFuXie));
		RemoveCanvasAndGraphicRaycaster(_TianGongTuViewItemHolder.root);
		DoNextTip();
	}

	private void OnButtonClick8TianGongTuFuXieBtnClick()
	{
		TianGongTuView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW) as TianGongTuView;
		RemoveCanvasAndGraphicRaycaster(obj.m_FuXieBtn.transform);
		RemoveCanvasAndGraphicRaycaster(obj.m_FuXiePanelRight);
		obj.m_FuXieCancleBtn.interactable = true;
		obj.m_OnFuXieBtnClick = (Action)Delegate.Remove(obj.m_OnFuXieBtnClick, new Action(OnButtonClick8TianGongTuFuXieBtnClick));
		DoNextTip();
	}

	private void TianGongTuViewSelectItemsHandler(List<TianGongTuViewItemModel> tianGongTuViewItemModels)
	{
		List<long> iwantItemIds = new List<long> { 49040L };
		List<TianGongTuViewItemModel> collection = tianGongTuViewItemModels.Where((TianGongTuViewItemModel e) => iwantItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		tianGongTuViewItemModels.Clear();
		tianGongTuViewItemModels.AddRange(collection);
	}

	private void TianGongTuViewSelectItemsHandlerFuXie(List<TianGongTuViewItemModel> tianGongTuViewItemModels)
	{
		List<long> iwantItemIds = new List<long> { 45063L };
		List<TianGongTuViewItemModel> collection = tianGongTuViewItemModels.Where((TianGongTuViewItemModel e) => iwantItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		tianGongTuViewItemModels.Clear();
		tianGongTuViewItemModels.AddRange(collection);
	}

	private void TianGongTuViewOnItemSelectHandler()
	{
		OnButtonClick3();
	}

	private void TianGongTuViewOnItemSelectHandlerFuXie()
	{
		OnButtonClick7SelectFuXieZhuangBei();
	}

	private void BagCuiQuFilter(List<RoleBagItemListModel> obj)
	{
		List<RoleBagItemListModel> collection = obj.Where((RoleBagItemListModel e) => e.m_Item != null && !e.m_Item.m_IsCuiQu).ToList();
		obj.Clear();
		obj.AddRange(collection);
	}

	private void BagFuXieFilter(List<RoleBagItemListModel> obj)
	{
		List<RoleBagItemListModel> collection = obj.Where((RoleBagItemListModel e) => e.m_Item != null && e.m_Item.m_IsCuiQu).ToList();
		obj.Clear();
		obj.AddRange(collection);
	}

	public static void AddCanvasAndGraphicRaycaster(Transform transform, int order = -1)
	{
		Canvas orAddComponent = transform.GetOrAddComponent<Canvas>();
		transform.SetActivate(active: true);
		if (!transform.gameObject.activeInHierarchy)
		{
			Transform parent = transform.parent;
			while (parent != null && !parent.gameObject.activeInHierarchy)
			{
				parent.SetActivate(active: true);
				parent = parent.parent;
			}
		}
		orAddComponent.overrideSorting = true;
		orAddComponent.sortingOrder = ((order == -1) ? 10000 : order);
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		transform.GetOrAddComponent<GraphicRaycaster>();
	}

	public static void RemoveCanvasAndGraphicRaycaster(Transform transform)
	{
		GraphicRaycaster component = transform.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		Canvas component2 = transform.GetComponent<Canvas>();
		if (component2 != null)
		{
			UnityEngine.Object.DestroyImmediate(component2);
		}
	}

	public void ShowTipByIndex(int index)
	{
		for (int i = 0; i < showTips.Count; i++)
		{
			if (i < showTips.Count && i == index)
			{
				showTips[i].SetActivate(active: true);
			}
			else
			{
				showTips[i].SetActivate(active: false);
			}
		}
	}
}
