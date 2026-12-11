using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShiLiItemInteractSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private ShiLiItemInteract data;

	public Button btn;

	public TextMeshProUGUI txt_BtnName;

	public Color[] nameTextColor;

	protected override void Awake()
	{
		base.Awake();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(OnSlotClick);
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ShiLiItemInteract>();
		if (data != null)
		{
			string text = string.Empty;
			switch (data.type)
			{
			case ShiLiItemInteract.ShiLiInteract.SLI_GongJi:
				text = LocalString.attack;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_JinRu:
				text = LocalString.enter;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_FenPei:
				text = LocalString.fenpei;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_YiDong:
				text = LocalString.zhuzha;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_ChuZheng:
				text = LocalString.chuzheng;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_ZhuShou:
				text = LocalString.zhushou;
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_QinZheng:
				text = LocalString.qinzheng;
				break;
			}
			txt_BtnName.SetLocalText(text);
			txt_BtnName.color = nameTextColor[0];
			base.gameObject.SetActivate(active: true);
		}
	}

	private void OnSlotClick()
	{
		if (data != null)
		{
			if (base.transform.parent.GetComponent<UIItemGrid>() != null)
			{
				AudioController.PlayBtn("system_tongyongdj", mbOverlap: true);
			}
			switch (data.type)
			{
			case ShiLiItemInteract.ShiLiInteract.SLI_GongJi:
				MapViewNew.Instance.ArmyMoveSelected(MouseCursorType.MHT_Attack);
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_FenPei:
				MapViewNew.Instance.m_ShiLiInfo.shiLiPanel.ClosePanel();
				MapViewNew.Instance.m_ShiLiInfo.ShowOrHideInteractSlot(show: false);
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_YiDong:
				MapViewNew.Instance.ArmyMoveSelected(MouseCursorType.MHT_Move);
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_ChuZheng:
				(MainUILayer.Instance.FindOrElsePushForm(FormType.MenPaiView, "MenPaiView") as MenPaiView).OnOpen(BuildType.队伍出征, data.menPaiId);
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_ZhuShou:
				MapViewNew.Instance.ArmyMoveSelected(MouseCursorType.MHT_Join);
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_QinZheng:
				OnQinZhengClick();
				break;
			case ShiLiItemInteract.ShiLiInteract.SLI_JinRu:
				break;
			}
		}
	}

	private void OnQinZhengClick()
	{
		if (MenPaiWarManager.PLAYER_IN_WAR)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.onrealbattle);
			return;
		}
		MenPaiWarInfo curWarInfo = Singleton<MenPaiWarManager>.Instance.GetCurWarInfo(data.menPaiId);
		if (curWarInfo == null)
		{
			MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(data.menPaiId);
			if (menPaiEntity.IsMain && !menPaiEntity.IsSingle)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.otherstation);
				return;
			}
			Singleton<MenPaiWarManager>.Instance.OnPlayerOneOnOne(data.menPaiId);
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.ononeonone);
		}
		else if (curWarInfo.IsOneOnOne)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.onqinzheng);
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaiinbattle);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		txt_BtnName.color = nameTextColor[0];
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		txt_BtnName.color = nameTextColor[1];
	}
}
