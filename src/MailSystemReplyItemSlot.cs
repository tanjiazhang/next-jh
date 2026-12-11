using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MailSystemReplyItemSlot : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public MailView m_MailView;

	public MailReplyItemData itemData;

	public GameObject gb0;

	public GameObject gb1;

	public GameObject gbsubitem;

	public TextMeshProUGUI descText0;

	public TextMeshProUGUI descText1;

	public List<Button> btnList;

	private void Awake()
	{
		gb0.SetActive(value: true);
		gb1.SetActive(value: false);
		gbsubitem.SetActive(value: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		gb0.SetActive(value: false);
		gb1.SetActive(value: true);
		gbsubitem.SetActive(value: true);
		VerticalLayoutGroup[] componentsInChildren = GetComponentsInChildren<VerticalLayoutGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i].GetComponent<RectTransform>());
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		gb0.SetActive(value: true);
		gb1.SetActive(value: false);
		gbsubitem.SetActive(value: false);
		VerticalLayoutGroup[] componentsInChildren = GetComponentsInChildren<VerticalLayoutGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i].GetComponent<RectTransform>());
		}
	}

	public void OnClickQuestZhuXian()
	{
		PopTip();
	}

	public void OnClickQuestZhiXian()
	{
		PopTip();
	}

	public void OnClickQuestQiYu()
	{
		PopTip();
	}

	public void OnClickQuestJieMi()
	{
		PopTip();
	}

	public void OnClickXiuLianXiuWei()
	{
		PopTip();
	}

	public void OnClickXiuLianGanWu()
	{
		PopTip();
	}

	public void OnClickXiuLianJingMai()
	{
		PopTip();
	}

	public void OnClickXiuLianJingJie()
	{
		PopTip();
	}

	public void OnClickXiuLianQingGong()
	{
		PopTip();
	}

	public void OnClickBattleMiJi()
	{
		PopTip();
	}

	public void OnClickBattleWanZong()
	{
		PopTip();
	}

	public void OnClickBattleCiTiao()
	{
		PopTip();
	}

	public void OnClickSocialFeiGe()
	{
		PopTip();
	}

	public void OnClickSocialNpc()
	{
		PopTip();
	}

	public void OnClickGrowShenfen()
	{
		PopTip();
	}

	public void OnClickGrowAttri()
	{
		PopTip();
	}

	public void OnClickGrowShenghuoJiNeng()
	{
		PopTip();
	}

	public void OnClickWorldTuJian()
	{
		PopTip();
	}

	public void OnClickWorldEvent()
	{
		PopTip();
	}

	private void PopTip()
	{
		CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.ItemUseResultPop.ShowPop(LocalString.functionclose);
		}
	}
}
