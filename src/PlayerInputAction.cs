using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PlayerInputAction : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct MainActions
	{
		private PlayerInputAction m_Wrapper;

		public InputAction Move => m_Wrapper.m_Main_Move;

		public InputAction Jump => m_Wrapper.m_Main_Jump;

		public InputAction Attack => m_Wrapper.m_Main_Attack;

		public InputAction Intereact => m_Wrapper.m_Main_Intereact;

		public InputAction QingGong => m_Wrapper.m_Main_QingGong;

		public InputAction QingShenGong => m_Wrapper.m_Main_QingShenGong;

		public InputAction ShiJiaoKongZhi => m_Wrapper.m_Main_ShiJiaoKongZhi;

		public InputAction SuoDingMuBiao => m_Wrapper.m_Main_SuoDingMuBiao;

		public InputAction QieHuanDaoJu => m_Wrapper.m_Main_QieHuanDaoJu;

		public InputAction QieHuanWuXue => m_Wrapper.m_Main_QieHuanWuXue;

		public InputAction DaoJu1 => m_Wrapper.m_Main_DaoJu1;

		public InputAction DaoJu2 => m_Wrapper.m_Main_DaoJu2;

		public InputAction JiNeng1 => m_Wrapper.m_Main_JiNeng1;

		public InputAction JiNeng2 => m_Wrapper.m_Main_JiNeng2;

		public InputAction JiNeng3 => m_Wrapper.m_Main_JiNeng3;

		public InputAction JiNeng4 => m_Wrapper.m_Main_JiNeng4;

		public InputAction KuaiSuCunDang => m_Wrapper.m_Main_KuaiSuCunDang;

		public InputAction KuaiSuDuDang => m_Wrapper.m_Main_KuaiSuDuDang;

		public InputAction XinFa => m_Wrapper.m_Main_XinFa;

		public InputAction ZhaoHuanMa => m_Wrapper.m_Main_ZhaoHuanMa;

		public InputAction CaiDanJieMian => m_Wrapper.m_Main_CaiDanJieMian;

		public InputAction ShiJieDiTu => m_Wrapper.m_Main_ShiJieDiTu;

		public InputAction KongZhongPiao => m_Wrapper.m_Main_KongZhongPiao;

		public InputAction RightTrigger => m_Wrapper.m_Main_RightTrigger;

		public InputAction QianXing => m_Wrapper.m_Main_QianXing;

		public bool enabled => Get().enabled;

		public MainActions(PlayerInputAction wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_Main;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(MainActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IMainActions instance)
		{
			if (instance != null && !m_Wrapper.m_MainActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_MainActionsCallbackInterfaces.Add(instance);
				Move.started += instance.OnMove;
				Move.performed += instance.OnMove;
				Move.canceled += instance.OnMove;
				Jump.started += instance.OnJump;
				Jump.performed += instance.OnJump;
				Jump.canceled += instance.OnJump;
				Attack.started += instance.OnAttack;
				Attack.performed += instance.OnAttack;
				Attack.canceled += instance.OnAttack;
				Intereact.started += instance.OnIntereact;
				Intereact.performed += instance.OnIntereact;
				Intereact.canceled += instance.OnIntereact;
				QingGong.started += instance.OnQingGong;
				QingGong.performed += instance.OnQingGong;
				QingGong.canceled += instance.OnQingGong;
				QingShenGong.started += instance.OnQingShenGong;
				QingShenGong.performed += instance.OnQingShenGong;
				QingShenGong.canceled += instance.OnQingShenGong;
				ShiJiaoKongZhi.started += instance.OnShiJiaoKongZhi;
				ShiJiaoKongZhi.performed += instance.OnShiJiaoKongZhi;
				ShiJiaoKongZhi.canceled += instance.OnShiJiaoKongZhi;
				SuoDingMuBiao.started += instance.OnSuoDingMuBiao;
				SuoDingMuBiao.performed += instance.OnSuoDingMuBiao;
				SuoDingMuBiao.canceled += instance.OnSuoDingMuBiao;
				QieHuanDaoJu.started += instance.OnQieHuanDaoJu;
				QieHuanDaoJu.performed += instance.OnQieHuanDaoJu;
				QieHuanDaoJu.canceled += instance.OnQieHuanDaoJu;
				QieHuanWuXue.started += instance.OnQieHuanWuXue;
				QieHuanWuXue.performed += instance.OnQieHuanWuXue;
				QieHuanWuXue.canceled += instance.OnQieHuanWuXue;
				DaoJu1.started += instance.OnDaoJu1;
				DaoJu1.performed += instance.OnDaoJu1;
				DaoJu1.canceled += instance.OnDaoJu1;
				DaoJu2.started += instance.OnDaoJu2;
				DaoJu2.performed += instance.OnDaoJu2;
				DaoJu2.canceled += instance.OnDaoJu2;
				JiNeng1.started += instance.OnJiNeng1;
				JiNeng1.performed += instance.OnJiNeng1;
				JiNeng1.canceled += instance.OnJiNeng1;
				JiNeng2.started += instance.OnJiNeng2;
				JiNeng2.performed += instance.OnJiNeng2;
				JiNeng2.canceled += instance.OnJiNeng2;
				JiNeng3.started += instance.OnJiNeng3;
				JiNeng3.performed += instance.OnJiNeng3;
				JiNeng3.canceled += instance.OnJiNeng3;
				JiNeng4.started += instance.OnJiNeng4;
				JiNeng4.performed += instance.OnJiNeng4;
				JiNeng4.canceled += instance.OnJiNeng4;
				KuaiSuCunDang.started += instance.OnKuaiSuCunDang;
				KuaiSuCunDang.performed += instance.OnKuaiSuCunDang;
				KuaiSuCunDang.canceled += instance.OnKuaiSuCunDang;
				KuaiSuDuDang.started += instance.OnKuaiSuDuDang;
				KuaiSuDuDang.performed += instance.OnKuaiSuDuDang;
				KuaiSuDuDang.canceled += instance.OnKuaiSuDuDang;
				XinFa.started += instance.OnXinFa;
				XinFa.performed += instance.OnXinFa;
				XinFa.canceled += instance.OnXinFa;
				ZhaoHuanMa.started += instance.OnZhaoHuanMa;
				ZhaoHuanMa.performed += instance.OnZhaoHuanMa;
				ZhaoHuanMa.canceled += instance.OnZhaoHuanMa;
				CaiDanJieMian.started += instance.OnCaiDanJieMian;
				CaiDanJieMian.performed += instance.OnCaiDanJieMian;
				CaiDanJieMian.canceled += instance.OnCaiDanJieMian;
				ShiJieDiTu.started += instance.OnShiJieDiTu;
				ShiJieDiTu.performed += instance.OnShiJieDiTu;
				ShiJieDiTu.canceled += instance.OnShiJieDiTu;
				KongZhongPiao.started += instance.OnKongZhongPiao;
				KongZhongPiao.performed += instance.OnKongZhongPiao;
				KongZhongPiao.canceled += instance.OnKongZhongPiao;
				RightTrigger.started += instance.OnRightTrigger;
				RightTrigger.performed += instance.OnRightTrigger;
				RightTrigger.canceled += instance.OnRightTrigger;
				QianXing.started += instance.OnQianXing;
				QianXing.performed += instance.OnQianXing;
				QianXing.canceled += instance.OnQianXing;
			}
		}

		private void UnregisterCallbacks(IMainActions instance)
		{
			Move.started -= instance.OnMove;
			Move.performed -= instance.OnMove;
			Move.canceled -= instance.OnMove;
			Jump.started -= instance.OnJump;
			Jump.performed -= instance.OnJump;
			Jump.canceled -= instance.OnJump;
			Attack.started -= instance.OnAttack;
			Attack.performed -= instance.OnAttack;
			Attack.canceled -= instance.OnAttack;
			Intereact.started -= instance.OnIntereact;
			Intereact.performed -= instance.OnIntereact;
			Intereact.canceled -= instance.OnIntereact;
			QingGong.started -= instance.OnQingGong;
			QingGong.performed -= instance.OnQingGong;
			QingGong.canceled -= instance.OnQingGong;
			QingShenGong.started -= instance.OnQingShenGong;
			QingShenGong.performed -= instance.OnQingShenGong;
			QingShenGong.canceled -= instance.OnQingShenGong;
			ShiJiaoKongZhi.started -= instance.OnShiJiaoKongZhi;
			ShiJiaoKongZhi.performed -= instance.OnShiJiaoKongZhi;
			ShiJiaoKongZhi.canceled -= instance.OnShiJiaoKongZhi;
			SuoDingMuBiao.started -= instance.OnSuoDingMuBiao;
			SuoDingMuBiao.performed -= instance.OnSuoDingMuBiao;
			SuoDingMuBiao.canceled -= instance.OnSuoDingMuBiao;
			QieHuanDaoJu.started -= instance.OnQieHuanDaoJu;
			QieHuanDaoJu.performed -= instance.OnQieHuanDaoJu;
			QieHuanDaoJu.canceled -= instance.OnQieHuanDaoJu;
			QieHuanWuXue.started -= instance.OnQieHuanWuXue;
			QieHuanWuXue.performed -= instance.OnQieHuanWuXue;
			QieHuanWuXue.canceled -= instance.OnQieHuanWuXue;
			DaoJu1.started -= instance.OnDaoJu1;
			DaoJu1.performed -= instance.OnDaoJu1;
			DaoJu1.canceled -= instance.OnDaoJu1;
			DaoJu2.started -= instance.OnDaoJu2;
			DaoJu2.performed -= instance.OnDaoJu2;
			DaoJu2.canceled -= instance.OnDaoJu2;
			JiNeng1.started -= instance.OnJiNeng1;
			JiNeng1.performed -= instance.OnJiNeng1;
			JiNeng1.canceled -= instance.OnJiNeng1;
			JiNeng2.started -= instance.OnJiNeng2;
			JiNeng2.performed -= instance.OnJiNeng2;
			JiNeng2.canceled -= instance.OnJiNeng2;
			JiNeng3.started -= instance.OnJiNeng3;
			JiNeng3.performed -= instance.OnJiNeng3;
			JiNeng3.canceled -= instance.OnJiNeng3;
			JiNeng4.started -= instance.OnJiNeng4;
			JiNeng4.performed -= instance.OnJiNeng4;
			JiNeng4.canceled -= instance.OnJiNeng4;
			KuaiSuCunDang.started -= instance.OnKuaiSuCunDang;
			KuaiSuCunDang.performed -= instance.OnKuaiSuCunDang;
			KuaiSuCunDang.canceled -= instance.OnKuaiSuCunDang;
			KuaiSuDuDang.started -= instance.OnKuaiSuDuDang;
			KuaiSuDuDang.performed -= instance.OnKuaiSuDuDang;
			KuaiSuDuDang.canceled -= instance.OnKuaiSuDuDang;
			XinFa.started -= instance.OnXinFa;
			XinFa.performed -= instance.OnXinFa;
			XinFa.canceled -= instance.OnXinFa;
			ZhaoHuanMa.started -= instance.OnZhaoHuanMa;
			ZhaoHuanMa.performed -= instance.OnZhaoHuanMa;
			ZhaoHuanMa.canceled -= instance.OnZhaoHuanMa;
			CaiDanJieMian.started -= instance.OnCaiDanJieMian;
			CaiDanJieMian.performed -= instance.OnCaiDanJieMian;
			CaiDanJieMian.canceled -= instance.OnCaiDanJieMian;
			ShiJieDiTu.started -= instance.OnShiJieDiTu;
			ShiJieDiTu.performed -= instance.OnShiJieDiTu;
			ShiJieDiTu.canceled -= instance.OnShiJieDiTu;
			KongZhongPiao.started -= instance.OnKongZhongPiao;
			KongZhongPiao.performed -= instance.OnKongZhongPiao;
			KongZhongPiao.canceled -= instance.OnKongZhongPiao;
			RightTrigger.started -= instance.OnRightTrigger;
			RightTrigger.performed -= instance.OnRightTrigger;
			RightTrigger.canceled -= instance.OnRightTrigger;
			QianXing.started -= instance.OnQianXing;
			QianXing.performed -= instance.OnQianXing;
			QianXing.canceled -= instance.OnQianXing;
		}

		public void RemoveCallbacks(IMainActions instance)
		{
			if (m_Wrapper.m_MainActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IMainActions instance)
		{
			foreach (IMainActions mainActionsCallbackInterface in m_Wrapper.m_MainActionsCallbackInterfaces)
			{
				UnregisterCallbacks(mainActionsCallbackInterface);
			}
			m_Wrapper.m_MainActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public struct UIActions
	{
		private PlayerInputAction m_Wrapper;

		public InputAction GuangBiaoKongZhi => m_Wrapper.m_UI_GuangBiaoKongZhi;

		public InputAction QueRen => m_Wrapper.m_UI_QueRen;

		public InputAction QuXiao => m_Wrapper.m_UI_QuXiao;

		public InputAction ZhuiZongWuPin => m_Wrapper.m_UI_ZhuiZongWuPin;

		public InputAction KuaiSuShiYong => m_Wrapper.m_UI_KuaiSuShiYong;

		public InputAction Drag => m_Wrapper.m_UI_Drag;

		public InputAction Scroll => m_Wrapper.m_UI_Scroll;

		public InputAction ToLeft => m_Wrapper.m_UI_ToLeft;

		public InputAction ToRight => m_Wrapper.m_UI_ToRight;

		public InputAction ToForward => m_Wrapper.m_UI_ToForward;

		public InputAction ToBack => m_Wrapper.m_UI_ToBack;

		public InputAction DragUp => m_Wrapper.m_UI_DragUp;

		public InputAction Fish => m_Wrapper.m_UI_Fish;

		public InputAction BigMenuToLeft => m_Wrapper.m_UI_BigMenuToLeft;

		public InputAction BigMenuToRight => m_Wrapper.m_UI_BigMenuToRight;

		public InputAction SmallMenuToLeft => m_Wrapper.m_UI_SmallMenuToLeft;

		public InputAction SmallMenuToRight => m_Wrapper.m_UI_SmallMenuToRight;

		public InputAction Locate => m_Wrapper.m_UI_Locate;

		public InputAction Start => m_Wrapper.m_UI_Start;

		public InputAction Select => m_Wrapper.m_UI_Select;

		public InputAction RighStickPress => m_Wrapper.m_UI_RighStickPress;

		public InputAction LeftStickPress => m_Wrapper.m_UI_LeftStickPress;

		public bool enabled => Get().enabled;

		public UIActions(PlayerInputAction wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_UI;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(UIActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IUIActions instance)
		{
			if (instance != null && !m_Wrapper.m_UIActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_UIActionsCallbackInterfaces.Add(instance);
				GuangBiaoKongZhi.started += instance.OnGuangBiaoKongZhi;
				GuangBiaoKongZhi.performed += instance.OnGuangBiaoKongZhi;
				GuangBiaoKongZhi.canceled += instance.OnGuangBiaoKongZhi;
				QueRen.started += instance.OnQueRen;
				QueRen.performed += instance.OnQueRen;
				QueRen.canceled += instance.OnQueRen;
				QuXiao.started += instance.OnQuXiao;
				QuXiao.performed += instance.OnQuXiao;
				QuXiao.canceled += instance.OnQuXiao;
				ZhuiZongWuPin.started += instance.OnZhuiZongWuPin;
				ZhuiZongWuPin.performed += instance.OnZhuiZongWuPin;
				ZhuiZongWuPin.canceled += instance.OnZhuiZongWuPin;
				KuaiSuShiYong.started += instance.OnKuaiSuShiYong;
				KuaiSuShiYong.performed += instance.OnKuaiSuShiYong;
				KuaiSuShiYong.canceled += instance.OnKuaiSuShiYong;
				Drag.started += instance.OnDrag;
				Drag.performed += instance.OnDrag;
				Drag.canceled += instance.OnDrag;
				Scroll.started += instance.OnScroll;
				Scroll.performed += instance.OnScroll;
				Scroll.canceled += instance.OnScroll;
				ToLeft.started += instance.OnToLeft;
				ToLeft.performed += instance.OnToLeft;
				ToLeft.canceled += instance.OnToLeft;
				ToRight.started += instance.OnToRight;
				ToRight.performed += instance.OnToRight;
				ToRight.canceled += instance.OnToRight;
				ToForward.started += instance.OnToForward;
				ToForward.performed += instance.OnToForward;
				ToForward.canceled += instance.OnToForward;
				ToBack.started += instance.OnToBack;
				ToBack.performed += instance.OnToBack;
				ToBack.canceled += instance.OnToBack;
				DragUp.started += instance.OnDragUp;
				DragUp.performed += instance.OnDragUp;
				DragUp.canceled += instance.OnDragUp;
				Fish.started += instance.OnFish;
				Fish.performed += instance.OnFish;
				Fish.canceled += instance.OnFish;
				BigMenuToLeft.started += instance.OnBigMenuToLeft;
				BigMenuToLeft.performed += instance.OnBigMenuToLeft;
				BigMenuToLeft.canceled += instance.OnBigMenuToLeft;
				BigMenuToRight.started += instance.OnBigMenuToRight;
				BigMenuToRight.performed += instance.OnBigMenuToRight;
				BigMenuToRight.canceled += instance.OnBigMenuToRight;
				SmallMenuToLeft.started += instance.OnSmallMenuToLeft;
				SmallMenuToLeft.performed += instance.OnSmallMenuToLeft;
				SmallMenuToLeft.canceled += instance.OnSmallMenuToLeft;
				SmallMenuToRight.started += instance.OnSmallMenuToRight;
				SmallMenuToRight.performed += instance.OnSmallMenuToRight;
				SmallMenuToRight.canceled += instance.OnSmallMenuToRight;
				Locate.started += instance.OnLocate;
				Locate.performed += instance.OnLocate;
				Locate.canceled += instance.OnLocate;
				Start.started += instance.OnStart;
				Start.performed += instance.OnStart;
				Start.canceled += instance.OnStart;
				Select.started += instance.OnSelect;
				Select.performed += instance.OnSelect;
				Select.canceled += instance.OnSelect;
				RighStickPress.started += instance.OnRighStickPress;
				RighStickPress.performed += instance.OnRighStickPress;
				RighStickPress.canceled += instance.OnRighStickPress;
				LeftStickPress.started += instance.OnLeftStickPress;
				LeftStickPress.performed += instance.OnLeftStickPress;
				LeftStickPress.canceled += instance.OnLeftStickPress;
			}
		}

		private void UnregisterCallbacks(IUIActions instance)
		{
			GuangBiaoKongZhi.started -= instance.OnGuangBiaoKongZhi;
			GuangBiaoKongZhi.performed -= instance.OnGuangBiaoKongZhi;
			GuangBiaoKongZhi.canceled -= instance.OnGuangBiaoKongZhi;
			QueRen.started -= instance.OnQueRen;
			QueRen.performed -= instance.OnQueRen;
			QueRen.canceled -= instance.OnQueRen;
			QuXiao.started -= instance.OnQuXiao;
			QuXiao.performed -= instance.OnQuXiao;
			QuXiao.canceled -= instance.OnQuXiao;
			ZhuiZongWuPin.started -= instance.OnZhuiZongWuPin;
			ZhuiZongWuPin.performed -= instance.OnZhuiZongWuPin;
			ZhuiZongWuPin.canceled -= instance.OnZhuiZongWuPin;
			KuaiSuShiYong.started -= instance.OnKuaiSuShiYong;
			KuaiSuShiYong.performed -= instance.OnKuaiSuShiYong;
			KuaiSuShiYong.canceled -= instance.OnKuaiSuShiYong;
			Drag.started -= instance.OnDrag;
			Drag.performed -= instance.OnDrag;
			Drag.canceled -= instance.OnDrag;
			Scroll.started -= instance.OnScroll;
			Scroll.performed -= instance.OnScroll;
			Scroll.canceled -= instance.OnScroll;
			ToLeft.started -= instance.OnToLeft;
			ToLeft.performed -= instance.OnToLeft;
			ToLeft.canceled -= instance.OnToLeft;
			ToRight.started -= instance.OnToRight;
			ToRight.performed -= instance.OnToRight;
			ToRight.canceled -= instance.OnToRight;
			ToForward.started -= instance.OnToForward;
			ToForward.performed -= instance.OnToForward;
			ToForward.canceled -= instance.OnToForward;
			ToBack.started -= instance.OnToBack;
			ToBack.performed -= instance.OnToBack;
			ToBack.canceled -= instance.OnToBack;
			DragUp.started -= instance.OnDragUp;
			DragUp.performed -= instance.OnDragUp;
			DragUp.canceled -= instance.OnDragUp;
			Fish.started -= instance.OnFish;
			Fish.performed -= instance.OnFish;
			Fish.canceled -= instance.OnFish;
			BigMenuToLeft.started -= instance.OnBigMenuToLeft;
			BigMenuToLeft.performed -= instance.OnBigMenuToLeft;
			BigMenuToLeft.canceled -= instance.OnBigMenuToLeft;
			BigMenuToRight.started -= instance.OnBigMenuToRight;
			BigMenuToRight.performed -= instance.OnBigMenuToRight;
			BigMenuToRight.canceled -= instance.OnBigMenuToRight;
			SmallMenuToLeft.started -= instance.OnSmallMenuToLeft;
			SmallMenuToLeft.performed -= instance.OnSmallMenuToLeft;
			SmallMenuToLeft.canceled -= instance.OnSmallMenuToLeft;
			SmallMenuToRight.started -= instance.OnSmallMenuToRight;
			SmallMenuToRight.performed -= instance.OnSmallMenuToRight;
			SmallMenuToRight.canceled -= instance.OnSmallMenuToRight;
			Locate.started -= instance.OnLocate;
			Locate.performed -= instance.OnLocate;
			Locate.canceled -= instance.OnLocate;
			Start.started -= instance.OnStart;
			Start.performed -= instance.OnStart;
			Start.canceled -= instance.OnStart;
			Select.started -= instance.OnSelect;
			Select.performed -= instance.OnSelect;
			Select.canceled -= instance.OnSelect;
			RighStickPress.started -= instance.OnRighStickPress;
			RighStickPress.performed -= instance.OnRighStickPress;
			RighStickPress.canceled -= instance.OnRighStickPress;
			LeftStickPress.started -= instance.OnLeftStickPress;
			LeftStickPress.performed -= instance.OnLeftStickPress;
			LeftStickPress.canceled -= instance.OnLeftStickPress;
		}

		public void RemoveCallbacks(IUIActions instance)
		{
			if (m_Wrapper.m_UIActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IUIActions instance)
		{
			foreach (IUIActions uIActionsCallbackInterface in m_Wrapper.m_UIActionsCallbackInterfaces)
			{
				UnregisterCallbacks(uIActionsCallbackInterface);
			}
			m_Wrapper.m_UIActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public interface IMainActions
	{
		void OnMove(InputAction.CallbackContext context);

		void OnJump(InputAction.CallbackContext context);

		void OnAttack(InputAction.CallbackContext context);

		void OnIntereact(InputAction.CallbackContext context);

		void OnQingGong(InputAction.CallbackContext context);

		void OnQingShenGong(InputAction.CallbackContext context);

		void OnShiJiaoKongZhi(InputAction.CallbackContext context);

		void OnSuoDingMuBiao(InputAction.CallbackContext context);

		void OnQieHuanDaoJu(InputAction.CallbackContext context);

		void OnQieHuanWuXue(InputAction.CallbackContext context);

		void OnDaoJu1(InputAction.CallbackContext context);

		void OnDaoJu2(InputAction.CallbackContext context);

		void OnJiNeng1(InputAction.CallbackContext context);

		void OnJiNeng2(InputAction.CallbackContext context);

		void OnJiNeng3(InputAction.CallbackContext context);

		void OnJiNeng4(InputAction.CallbackContext context);

		void OnKuaiSuCunDang(InputAction.CallbackContext context);

		void OnKuaiSuDuDang(InputAction.CallbackContext context);

		void OnXinFa(InputAction.CallbackContext context);

		void OnZhaoHuanMa(InputAction.CallbackContext context);

		void OnCaiDanJieMian(InputAction.CallbackContext context);

		void OnShiJieDiTu(InputAction.CallbackContext context);

		void OnKongZhongPiao(InputAction.CallbackContext context);

		void OnRightTrigger(InputAction.CallbackContext context);

		void OnQianXing(InputAction.CallbackContext context);
	}

	public interface IUIActions
	{
		void OnGuangBiaoKongZhi(InputAction.CallbackContext context);

		void OnQueRen(InputAction.CallbackContext context);

		void OnQuXiao(InputAction.CallbackContext context);

		void OnZhuiZongWuPin(InputAction.CallbackContext context);

		void OnKuaiSuShiYong(InputAction.CallbackContext context);

		void OnDrag(InputAction.CallbackContext context);

		void OnScroll(InputAction.CallbackContext context);

		void OnToLeft(InputAction.CallbackContext context);

		void OnToRight(InputAction.CallbackContext context);

		void OnToForward(InputAction.CallbackContext context);

		void OnToBack(InputAction.CallbackContext context);

		void OnDragUp(InputAction.CallbackContext context);

		void OnFish(InputAction.CallbackContext context);

		void OnBigMenuToLeft(InputAction.CallbackContext context);

		void OnBigMenuToRight(InputAction.CallbackContext context);

		void OnSmallMenuToLeft(InputAction.CallbackContext context);

		void OnSmallMenuToRight(InputAction.CallbackContext context);

		void OnLocate(InputAction.CallbackContext context);

		void OnStart(InputAction.CallbackContext context);

		void OnSelect(InputAction.CallbackContext context);

		void OnRighStickPress(InputAction.CallbackContext context);

		void OnLeftStickPress(InputAction.CallbackContext context);
	}

	private readonly InputActionMap m_Main;

	private List<IMainActions> m_MainActionsCallbackInterfaces = new List<IMainActions>();

	private readonly InputAction m_Main_Move;

	private readonly InputAction m_Main_Jump;

	private readonly InputAction m_Main_Attack;

	private readonly InputAction m_Main_Intereact;

	private readonly InputAction m_Main_QingGong;

	private readonly InputAction m_Main_QingShenGong;

	private readonly InputAction m_Main_ShiJiaoKongZhi;

	private readonly InputAction m_Main_SuoDingMuBiao;

	private readonly InputAction m_Main_QieHuanDaoJu;

	private readonly InputAction m_Main_QieHuanWuXue;

	private readonly InputAction m_Main_DaoJu1;

	private readonly InputAction m_Main_DaoJu2;

	private readonly InputAction m_Main_JiNeng1;

	private readonly InputAction m_Main_JiNeng2;

	private readonly InputAction m_Main_JiNeng3;

	private readonly InputAction m_Main_JiNeng4;

	private readonly InputAction m_Main_KuaiSuCunDang;

	private readonly InputAction m_Main_KuaiSuDuDang;

	private readonly InputAction m_Main_XinFa;

	private readonly InputAction m_Main_ZhaoHuanMa;

	private readonly InputAction m_Main_CaiDanJieMian;

	private readonly InputAction m_Main_ShiJieDiTu;

	private readonly InputAction m_Main_KongZhongPiao;

	private readonly InputAction m_Main_RightTrigger;

	private readonly InputAction m_Main_QianXing;

	private readonly InputActionMap m_UI;

	private List<IUIActions> m_UIActionsCallbackInterfaces = new List<IUIActions>();

	private readonly InputAction m_UI_GuangBiaoKongZhi;

	private readonly InputAction m_UI_QueRen;

	private readonly InputAction m_UI_QuXiao;

	private readonly InputAction m_UI_ZhuiZongWuPin;

	private readonly InputAction m_UI_KuaiSuShiYong;

	private readonly InputAction m_UI_Drag;

	private readonly InputAction m_UI_Scroll;

	private readonly InputAction m_UI_ToLeft;

	private readonly InputAction m_UI_ToRight;

	private readonly InputAction m_UI_ToForward;

	private readonly InputAction m_UI_ToBack;

	private readonly InputAction m_UI_DragUp;

	private readonly InputAction m_UI_Fish;

	private readonly InputAction m_UI_BigMenuToLeft;

	private readonly InputAction m_UI_BigMenuToRight;

	private readonly InputAction m_UI_SmallMenuToLeft;

	private readonly InputAction m_UI_SmallMenuToRight;

	private readonly InputAction m_UI_Locate;

	private readonly InputAction m_UI_Start;

	private readonly InputAction m_UI_Select;

	private readonly InputAction m_UI_RighStickPress;

	private readonly InputAction m_UI_LeftStickPress;

	private int m_DefaultSchemeIndex = -1;

	public InputActionAsset asset { get; }

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public IEnumerable<InputBinding> bindings => asset.bindings;

	public MainActions Main => new MainActions(this);

	public UIActions UI => new UIActions(this);

	public InputControlScheme DefaultScheme
	{
		get
		{
			if (m_DefaultSchemeIndex == -1)
			{
				m_DefaultSchemeIndex = asset.FindControlSchemeIndex("Default");
			}
			return asset.controlSchemes[m_DefaultSchemeIndex];
		}
	}

	public PlayerInputAction()
	{
		asset = InputActionAsset.FromJson("{\n    \"name\": \"PlayerInputAction\",\n    \"maps\": [\n        {\n            \"name\": \"Main\",\n            \"id\": \"ccb64cbe-8842-4204-8794-0f05a0449ed7\",\n            \"actions\": [\n                {\n                    \"name\": \"Move\",\n                    \"type\": \"Value\",\n                    \"id\": \"0f501824-8692-4c66-8fd9-ae14af64139f\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Jump\",\n                    \"type\": \"Button\",\n                    \"id\": \"0d0171b1-19b1-4c6a-837f-be2567552cfa\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Attack\",\n                    \"type\": \"Button\",\n                    \"id\": \"89373eec-c1f1-4e10-aef7-ba65d29a9203\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Intereact\",\n                    \"type\": \"Button\",\n                    \"id\": \"5d569859-cc22-429d-a3d8-32d27bfd478f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QingGong\",\n                    \"type\": \"Button\",\n                    \"id\": \"55b7d90b-6d7a-47c1-aaa0-82dce6963562\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QingShenGong\",\n                    \"type\": \"Button\",\n                    \"id\": \"2264513e-4061-4826-92f3-a6de1915a164\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ShiJiaoKongZhi\",\n                    \"type\": \"Value\",\n                    \"id\": \"f12bafda-5aab-4c00-8184-1ce431f2ffd9\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"SuoDingMuBiao\",\n                    \"type\": \"Button\",\n                    \"id\": \"e0d85053-638b-4f8f-af01-a6c0b9758dde\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QieHuanDaoJu\",\n                    \"type\": \"Button\",\n                    \"id\": \"16ff339b-ba24-42ed-b29f-98237d27dce5\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QieHuanWuXue\",\n                    \"type\": \"Button\",\n                    \"id\": \"91214136-2e85-4467-a619-305a529e0561\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"DaoJu1\",\n                    \"type\": \"Button\",\n                    \"id\": \"61b8fa94-746f-45fd-80d7-5277862d49db\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"DaoJu2\",\n                    \"type\": \"Button\",\n                    \"id\": \"e1a63f00-90ea-4c86-8d83-99d1b77bdc26\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"JiNeng1\",\n                    \"type\": \"Button\",\n                    \"id\": \"42fd8604-e3db-4442-9221-2362d51800ee\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"JiNeng2\",\n                    \"type\": \"Button\",\n                    \"id\": \"c1c12eb6-62b3-4a12-b1e6-54580f88eb2e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"JiNeng3\",\n                    \"type\": \"Button\",\n                    \"id\": \"b012430f-de42-40e6-9fae-1816884918a9\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"JiNeng4\",\n                    \"type\": \"Button\",\n                    \"id\": \"523c758c-219f-41bb-841a-5d953acac2e7\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"KuaiSuCunDang\",\n                    \"type\": \"Button\",\n                    \"id\": \"95f6e3a6-239b-4ce2-b3b9-51ec2ba6d19f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"KuaiSuDuDang\",\n                    \"type\": \"Button\",\n                    \"id\": \"44e2ebaf-ce5c-4cdc-998e-64b3b59960fe\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"XinFa\",\n                    \"type\": \"Button\",\n                    \"id\": \"68a2519a-d16d-4be8-b479-3bad6f36e789\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ZhaoHuanMa\",\n                    \"type\": \"Button\",\n                    \"id\": \"dd673dca-3734-4e8b-8508-7a3f1d1368e1\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"CaiDanJieMian\",\n                    \"type\": \"Button\",\n                    \"id\": \"6b06f998-d55c-41e1-a833-d52a030babfc\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ShiJieDiTu\",\n                    \"type\": \"Button\",\n                    \"id\": \"90b93114-e7b8-4037-b0a4-283c30c6baf1\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"KongZhongPiao\",\n                    \"type\": \"Button\",\n                    \"id\": \"37fb1a26-9e7e-4dd0-9275-8197722ca1ea\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RightTrigger\",\n                    \"type\": \"Button\",\n                    \"id\": \"cc61dd90-f31a-4783-8026-eef8dfe33661\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QianXing\",\n                    \"type\": \"Button\",\n                    \"id\": \"8f03d345-1981-48b0-baf3-0cd23bebf445\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"8ab739a5-d7ae-4403-94a8-ebef8bc3c8cb\",\n                    \"path\": \"<Gamepad>/leftStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Default\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ca930dbe-8d63-46e9-b508-31a0007eedcf\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"57616f6e-97fc-440a-b313-31e95b4d1f9f\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Attack\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"30eed213-b719-432b-802b-806898895707\",\n                    \"path\": \"<Gamepad>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Intereact\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"39b42d65-ea71-47a7-a51c-f59daf9e7c24\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QingGong\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a2cf4dc3-4951-4921-9cd6-d7891c467c9c\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QingShenGong\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b8fe7faf-d4de-45a6-ae2b-5860b469db97\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ShiJiaoKongZhi\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"386de47d-f505-48b3-8b73-27975f6b038c\",\n                    \"path\": \"<Gamepad>/rightStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"SuoDingMuBiao\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5a7a43b6-3bd2-4005-8ab8-42f759287ee0\",\n                    \"path\": \"<Gamepad>/dpad/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QieHuanDaoJu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4cfc3594-6e22-4f9d-9742-b3cf6774a829\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QieHuanWuXue\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b910a8b2-13d4-4ec2-be12-4fbb74d679af\",\n                    \"path\": \"<Gamepad>/dpad/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"DaoJu1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"390a545e-7acc-4763-9f8d-330d230c1159\",\n                    \"path\": \"<Gamepad>/dpad/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"DaoJu2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"39190763-1c7f-495c-9fea-2a480663c7ca\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng1\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"694cbcf6-65d5-4e55-8047-181454134169\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"b0c1c2ca-82e2-4eea-afd3-46e451536eba\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"50dc4f2c-c12d-4350-8102-3ed96d6591a1\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng2\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"b282cdd0-4fed-4bd8-bae8-e45c8b2e9c32\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"5a9f2519-2941-4477-9370-8d7da00f5dba\",\n                    \"path\": \"<Gamepad>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"2c2e2c75-702e-4438-93ba-e767ccba1d9d\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng3\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"92ab102f-31c7-4f7f-b652-6cbe8914e637\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"a8e3070e-7089-4e92-829a-05afa543c7cf\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"892ed4fb-ce5b-49b8-a66e-64cc9078022d\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng4\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"dcfe3d85-0809-4b0e-b0dd-014d1a4f044c\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng4\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"ec50f620-e97c-43a5-b6fd-a817314ce38a\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JiNeng4\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"e8a3a040-af42-4113-8221-599a9dfb32c1\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuCunDang\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"1156ee50-ae44-469f-9252-40d66feba54b\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuCunDang\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"edcfb54d-53f0-47ce-b84c-b02b0746bad2\",\n                    \"path\": \"<Gamepad>/dpad/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuCunDang\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b63ec66e-85ba-4925-bb44-1d1a3d92be50\",\n                    \"path\": \"<Gamepad>/leftShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"XinFa\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3ffd3a4f-01f5-419e-a16d-535793fa7566\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ZhaoHuanMa\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ac552794-fd09-4253-9cab-9d540b52b736\",\n                    \"path\": \"<XInputController>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"CaiDanJieMian\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6c3dd8e5-07fd-457d-8b50-3f17d0c31bc9\",\n                    \"path\": \"<XInputController>/select\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ShiJieDiTu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ac22cd8e-4f3a-47ae-9cc8-2afd87a8d71d\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"Hold\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KongZhongPiao\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e2925a86-04be-4d3a-9955-9a9f166cba26\",\n                    \"path\": \"<Gamepad>/leftStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"RightTrigger\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"54b59f42-6065-4a51-8528-7ea5885d28c4\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QianXing\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"ba4b6f24-9a5b-4c8a-963e-174b965b4749\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QianXing\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"09839535-8e16-40c9-b234-6a13e9c61957\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QianXing\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"2119e578-640f-4e4f-b207-b7d080a2a834\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuDuDang\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"d209ebbb-18ed-4526-8e10-d8ff73c9310d\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuDuDang\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"d35e6fde-2e7d-47f2-b5a0-d3ca36f6902c\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuDuDang\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                }\n            ]\n        },\n        {\n            \"name\": \"UI\",\n            \"id\": \"c2d6357f-a1f6-4efd-a750-3280f85fdb74\",\n            \"actions\": [\n                {\n                    \"name\": \"GuangBiaoKongZhi\",\n                    \"type\": \"Value\",\n                    \"id\": \"7dd3e418-40e3-4b16-a8d4-4d9eb99325ed\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"QueRen\",\n                    \"type\": \"Button\",\n                    \"id\": \"5c6ee339-c2fb-4990-9a01-8c2b247e8d3d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QuXiao\",\n                    \"type\": \"Button\",\n                    \"id\": \"c65bd57b-fbf2-454e-9206-a469f885ed48\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ZhuiZongWuPin\",\n                    \"type\": \"Button\",\n                    \"id\": \"77906982-1b48-4ea3-ad41-a7e49a9df0a4\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"KuaiSuShiYong\",\n                    \"type\": \"Button\",\n                    \"id\": \"746380e9-c54a-40d3-981b-b0e86f8bbbf0\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Drag\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"c135dfa0-4681-4fd2-a7a7-8e1c89206006\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Hold\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Scroll\",\n                    \"type\": \"Value\",\n                    \"id\": \"6d2b004c-1c72-4f10-9bed-ce8c0d53ddbe\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"ToLeft\",\n                    \"type\": \"Button\",\n                    \"id\": \"fef19ec8-4c36-4685-b5b0-1538ce90044b\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToRight\",\n                    \"type\": \"Button\",\n                    \"id\": \"c4d8c290-1dbb-4d75-bb35-dd9cc477f938\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToForward\",\n                    \"type\": \"Button\",\n                    \"id\": \"728501fb-b9c5-4dd6-b41e-807f23ba3f4f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToBack\",\n                    \"type\": \"Button\",\n                    \"id\": \"dcce6f0b-d755-45ee-8b77-49d00ba98266\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"DragUp\",\n                    \"type\": \"Button\",\n                    \"id\": \"42f42bc5-5caf-4885-a45c-5c15f4a34913\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Fish\",\n                    \"type\": \"Button\",\n                    \"id\": \"50b1c84f-9f53-41ab-b6b2-e56bfb527d3e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Hold\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"BigMenuToLeft\",\n                    \"type\": \"Button\",\n                    \"id\": \"b2895b0b-2167-431e-8780-7de5bfcd4b3c\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"BigMenuToRight\",\n                    \"type\": \"Button\",\n                    \"id\": \"4ced45ad-078c-4608-9e45-9fa3572c688f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SmallMenuToLeft\",\n                    \"type\": \"Button\",\n                    \"id\": \"b0789ee2-75d6-4648-a3ee-ab40edd5acaf\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SmallMenuToRight\",\n                    \"type\": \"Button\",\n                    \"id\": \"704f97a9-3b85-466f-936b-a5135a22dab6\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Locate\",\n                    \"type\": \"Button\",\n                    \"id\": \"c69ca130-b51f-433c-afe7-3f0c2ce28954\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Start\",\n                    \"type\": \"Button\",\n                    \"id\": \"2001c390-82bc-4ae6-8f4c-3c7fddd05049\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Select\",\n                    \"type\": \"Button\",\n                    \"id\": \"ed855381-9521-46be-a965-0d956eb0b61e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RighStickPress\",\n                    \"type\": \"Button\",\n                    \"id\": \"49327b27-6bf6-457e-99a9-22a91d52021c\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"LeftStickPress\",\n                    \"type\": \"Button\",\n                    \"id\": \"74f54dae-1a20-4a1a-ba15-12653879c95d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"c1d936a6-2e82-44a5-b1f7-f888b4087d51\",\n                    \"path\": \"<Gamepad>/leftStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"GuangBiaoKongZhi\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"24fc1046-f234-4030-ba75-a90a5ae71657\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QueRen\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0dc6e108-3b54-4b49-92ab-9169a8938ff1\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QuXiao\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0b8e751e-6092-4b9a-8df3-0997f843321b\",\n                    \"path\": \"<Gamepad>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ZhuiZongWuPin\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a5616838-a765-46e0-bbb3-466dcee3816a\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"KuaiSuShiYong\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3015e282-563f-4072-a95f-e0b5e388a357\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"Hold\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Drag\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"fc4c6791-b05b-4a1e-8bec-5f3596599a92\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Scroll\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ec2bb0e9-f09a-40d5-9260-1a5727598b37\",\n                    \"path\": \"<Gamepad>/dpad/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ToLeft\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e14f3453-3a20-4db1-ae15-731052cb9bca\",\n                    \"path\": \"<Gamepad>/dpad/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ToRight\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"82cc4713-d89d-4197-8996-330650f8a970\",\n                    \"path\": \"<Gamepad>/dpad/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ToForward\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"00e95a1e-9936-4749-a49b-72e528f2a132\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ToBack\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e999a3f2-f556-4dc3-bac6-4a10abeb0549\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"DragUp\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"27ff4761-2dcb-4459-a3cb-817702803402\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Fish\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"046b7519-0543-4631-9d80-157ab2966a1b\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BigMenuToLeft\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9055ec95-67d9-4886-a76b-e3e41a400a7c\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BigMenuToRight\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"fefd164a-ba99-4e15-86a4-d94bceb0dae2\",\n                    \"path\": \"<Gamepad>/leftShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"SmallMenuToLeft\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6d5e80c3-1ef3-4ae0-a736-826f0fcb0f55\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"SmallMenuToRight\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b59685c8-c4d9-4989-a592-6a396b801f1c\",\n                    \"path\": \"<Gamepad>/rightStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Locate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b2bfe83f-4884-4d69-a1dc-7cd43c620cfb\",\n                    \"path\": \"<Gamepad>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Start\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"65773ebe-fe67-4787-bdea-f833034d1e4c\",\n                    \"path\": \"<Gamepad>/select\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Select\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"501730db-8414-426c-b071-f1b9c14d816b\",\n                    \"path\": \"<Gamepad>/rightStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"RighStickPress\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1ff010a6-e7f7-49d6-b8cd-3e4e482940df\",\n                    \"path\": \"<Gamepad>/leftStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"LeftStickPress\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"Default\",\n            \"bindingGroup\": \"Default\",\n            \"devices\": []\n        }\n    ]\n}");
		m_Main = asset.FindActionMap("Main", throwIfNotFound: true);
		m_Main_Move = m_Main.FindAction("Move", throwIfNotFound: true);
		m_Main_Jump = m_Main.FindAction("Jump", throwIfNotFound: true);
		m_Main_Attack = m_Main.FindAction("Attack", throwIfNotFound: true);
		m_Main_Intereact = m_Main.FindAction("Intereact", throwIfNotFound: true);
		m_Main_QingGong = m_Main.FindAction("QingGong", throwIfNotFound: true);
		m_Main_QingShenGong = m_Main.FindAction("QingShenGong", throwIfNotFound: true);
		m_Main_ShiJiaoKongZhi = m_Main.FindAction("ShiJiaoKongZhi", throwIfNotFound: true);
		m_Main_SuoDingMuBiao = m_Main.FindAction("SuoDingMuBiao", throwIfNotFound: true);
		m_Main_QieHuanDaoJu = m_Main.FindAction("QieHuanDaoJu", throwIfNotFound: true);
		m_Main_QieHuanWuXue = m_Main.FindAction("QieHuanWuXue", throwIfNotFound: true);
		m_Main_DaoJu1 = m_Main.FindAction("DaoJu1", throwIfNotFound: true);
		m_Main_DaoJu2 = m_Main.FindAction("DaoJu2", throwIfNotFound: true);
		m_Main_JiNeng1 = m_Main.FindAction("JiNeng1", throwIfNotFound: true);
		m_Main_JiNeng2 = m_Main.FindAction("JiNeng2", throwIfNotFound: true);
		m_Main_JiNeng3 = m_Main.FindAction("JiNeng3", throwIfNotFound: true);
		m_Main_JiNeng4 = m_Main.FindAction("JiNeng4", throwIfNotFound: true);
		m_Main_KuaiSuCunDang = m_Main.FindAction("KuaiSuCunDang", throwIfNotFound: true);
		m_Main_KuaiSuDuDang = m_Main.FindAction("KuaiSuDuDang", throwIfNotFound: true);
		m_Main_XinFa = m_Main.FindAction("XinFa", throwIfNotFound: true);
		m_Main_ZhaoHuanMa = m_Main.FindAction("ZhaoHuanMa", throwIfNotFound: true);
		m_Main_CaiDanJieMian = m_Main.FindAction("CaiDanJieMian", throwIfNotFound: true);
		m_Main_ShiJieDiTu = m_Main.FindAction("ShiJieDiTu", throwIfNotFound: true);
		m_Main_KongZhongPiao = m_Main.FindAction("KongZhongPiao", throwIfNotFound: true);
		m_Main_RightTrigger = m_Main.FindAction("RightTrigger", throwIfNotFound: true);
		m_Main_QianXing = m_Main.FindAction("QianXing", throwIfNotFound: true);
		m_UI = asset.FindActionMap("UI", throwIfNotFound: true);
		m_UI_GuangBiaoKongZhi = m_UI.FindAction("GuangBiaoKongZhi", throwIfNotFound: true);
		m_UI_QueRen = m_UI.FindAction("QueRen", throwIfNotFound: true);
		m_UI_QuXiao = m_UI.FindAction("QuXiao", throwIfNotFound: true);
		m_UI_ZhuiZongWuPin = m_UI.FindAction("ZhuiZongWuPin", throwIfNotFound: true);
		m_UI_KuaiSuShiYong = m_UI.FindAction("KuaiSuShiYong", throwIfNotFound: true);
		m_UI_Drag = m_UI.FindAction("Drag", throwIfNotFound: true);
		m_UI_Scroll = m_UI.FindAction("Scroll", throwIfNotFound: true);
		m_UI_ToLeft = m_UI.FindAction("ToLeft", throwIfNotFound: true);
		m_UI_ToRight = m_UI.FindAction("ToRight", throwIfNotFound: true);
		m_UI_ToForward = m_UI.FindAction("ToForward", throwIfNotFound: true);
		m_UI_ToBack = m_UI.FindAction("ToBack", throwIfNotFound: true);
		m_UI_DragUp = m_UI.FindAction("DragUp", throwIfNotFound: true);
		m_UI_Fish = m_UI.FindAction("Fish", throwIfNotFound: true);
		m_UI_BigMenuToLeft = m_UI.FindAction("BigMenuToLeft", throwIfNotFound: true);
		m_UI_BigMenuToRight = m_UI.FindAction("BigMenuToRight", throwIfNotFound: true);
		m_UI_SmallMenuToLeft = m_UI.FindAction("SmallMenuToLeft", throwIfNotFound: true);
		m_UI_SmallMenuToRight = m_UI.FindAction("SmallMenuToRight", throwIfNotFound: true);
		m_UI_Locate = m_UI.FindAction("Locate", throwIfNotFound: true);
		m_UI_Start = m_UI.FindAction("Start", throwIfNotFound: true);
		m_UI_Select = m_UI.FindAction("Select", throwIfNotFound: true);
		m_UI_RighStickPress = m_UI.FindAction("RighStickPress", throwIfNotFound: true);
		m_UI_LeftStickPress = m_UI.FindAction("LeftStickPress", throwIfNotFound: true);
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return asset.FindBinding(bindingMask, out action);
	}
}
