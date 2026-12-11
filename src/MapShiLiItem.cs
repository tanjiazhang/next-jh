using System;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapShiLiItem : MonoBehaviour
{
	public Image m_NameImage;

	public TextMeshProUGUI m_NameText;

	public Color[] nameTextColor;

	public TextMeshProUGUI m_MemberCountText;

	public UIItemGrid m_InteractItemGrid;

	[Space]
	public int shiLiId;

	public new string name;

	public MapAreaShiLiPrototype data;

	public Image titleImg;

	[SerializeField]
	private RectTransform sliderRoot;

	[SerializeField]
	private Image sliderImg;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	private MenPaiWarInfo m_WarInfo;

	private MapShiLiSpriteInfo info => MapViewNew.Instance.m_ShiLiInfo;

	private MenPaiEntity playerMenPai => WorldManager.Instance.m_PlayerEntity.GetMenPai();

	private MapViewNew mapView => MapViewNew.Instance;

	private MenPaiWarInfo WarInfo
	{
		set
		{
			if (m_WarInfo != value)
			{
				m_WarInfo?.RemoveBattleEndCallback(RefreshMenPaiState);
				m_WarInfo = value;
				m_WarInfo?.AddBattleEndCallback(RefreshMenPaiState);
			}
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void Update()
	{
		UpdateSlider();
	}

	public void Init()
	{
		base.gameObject.SetActivate(active: true);
		data = MapAreaShiLiPrototype.GetInfoByID(shiLiId);
		WarInfo = Singleton<MenPaiWarManager>.Instance.GetCurWarInfo(shiLiId);
		if (data == null && Debuger.EnableLog)
		{
			Debuger.LogError($"势力Id为{shiLiId}的无法获取到数据");
		}
		PointerInOutClickComponnet orAddComponent = m_NameImage.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
		orAddComponent.On_MouseClick = SelectOpenItemView;
		m_NameImage.color = new Color(1f, 1f, 1f, 0f);
		m_NameText.SetLocalText(name);
		if (data != null)
		{
			MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(shiLiId);
			m_MemberCountText.SetLocalText(string.Empty);
			titleImg.SetActivate(menPaiEntity.IsMain);
			txt_Title.SetLocalText(menPaiEntity.IsMain ? LocalString.captain : LocalString.station);
		}
	}

	private void SelectOpenItemView(PointerEventData obj)
	{
		if (mapView.m_CurMouseCursorType != MouseCursorType.None)
		{
			if (obj.button == PointerEventData.InputButton.Right)
			{
				mapView.CancelArmyMoveSelect();
				SelectOrUnSelectItem(isSelected: false, operatePanel: false);
			}
			else if (playerMenPai != null && Singleton<MenPaiManager>.Instance.IsPlayerShiLi(data.id))
			{
				if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Join)
				{
					mapView.SetArmyMovePosition(data.id);
				}
			}
			else if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Attack)
			{
				MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(data.id);
				if (menPaiEntity.IsMain && !menPaiEntity.IsSingle)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.otherstation);
					return;
				}
				mapView.SetArmyAttackTarget(data.id);
				SelectOrUnSelectItem(isSelected: false, operatePanel: false);
			}
			else if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Move)
			{
				mapView.SetArmyMovePosition();
			}
		}
		else
		{
			if (mapView.m_CurSelectShiLiItem != null && mapView.m_CurSelectShiLiItem != base.gameObject)
			{
				mapView.HideChengChiPanel();
			}
			mapView.m_CurSelectShiLiItem = base.gameObject;
			SelectOrUnSelectItem(isSelected: true);
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (mapView.m_CurMouseCursorType == MouseCursorType.None)
		{
			return;
		}
		if (playerMenPai != null && Singleton<MenPaiManager>.Instance.IsPlayerShiLi(data.id))
		{
			if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Join || mapView.m_CurMouseCursorType == MouseCursorType.MHT_CreateTeamJoinMenPai)
			{
				SelectOrUnSelectItem(isSelected: false, operatePanel: false);
			}
		}
		else if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Attack)
		{
			SelectOrUnSelectItem(isSelected: false, operatePanel: false);
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (mapView.m_CurMouseCursorType == MouseCursorType.None)
		{
			return;
		}
		if (playerMenPai != null && Singleton<MenPaiManager>.Instance.IsPlayerShiLi(data.id))
		{
			if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Join || mapView.m_CurMouseCursorType == MouseCursorType.MHT_CreateTeamJoinMenPai)
			{
				SelectOrUnSelectItem(isSelected: true, operatePanel: false);
			}
		}
		else if (mapView.m_CurMouseCursorType == MouseCursorType.MHT_Attack)
		{
			SelectOrUnSelectItem(isSelected: true, operatePanel: false);
		}
	}

	public void SelectOrUnSelectItem(bool isSelected, bool operatePanel = true)
	{
		m_NameImage.color = new Color(1f, 1f, 1f, isSelected ? 1 : 0);
		m_NameText.color = nameTextColor[isSelected ? 1 : 0];
		if (operatePanel)
		{
			info.ShowOrHideChengChiPanel(isSelected, this);
		}
	}

	public void UpdateSlider()
	{
		if (m_WarInfo == null || !m_WarInfo.IsInBattle || m_WarInfo.IsInRealBattle)
		{
			sliderRoot.SetActivate(active: false);
			return;
		}
		sliderRoot.SetActivate(active: true);
		sliderImg.fillAmount = 1f - m_WarInfo.RemainingBattleTime / MenPaiWarManager.AUTO_BATTLE_TIME;
	}

	private void RefreshMenPaiState()
	{
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(shiLiId);
		titleImg.SetActivate(menPaiEntity.IsMain);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.OnMenPaiWarBegin && (int)args.Params[0] == shiLiId)
		{
			WarInfo = Singleton<MenPaiWarManager>.Instance.GetCurWarInfo(shiLiId);
		}
		return true;
	}
}
