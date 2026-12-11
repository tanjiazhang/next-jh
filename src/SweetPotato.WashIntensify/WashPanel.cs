using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public class WashPanel : ISubPanel
{
	public RectTransform m_CiTiaoCentent;

	public RectTransform m_CiTiaoPrefab;

	private List<RectTransform> m_CreatedCiTiao = new List<RectTransform>();

	public TextMeshProUGUI m_JianRenText;

	public Image m_JianRenFill;

	public Image m_JianRenFillJiang;

	public Image m_JianRenFillSheng;

	public TextMeshProUGUI m_FengRuiText;

	public Image m_FengRuiFill;

	public Image m_FengRuiFillJiang;

	public Image m_FengRuiFillSheng;

	public Image imgMaterialWash;

	public Sprite[] m_XiLianDi;

	public Image m_XiLianChengGongImage;

	private Sequence m_WashSuccesAnimSeq;

	public override LivingType PanelType => LivingType.L_WASH;

	private void OnEnable()
	{
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnCommonPropSlotUIRefresh, OnPropSlotRefresh);
	}

	private void OnDisable()
	{
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnCommonPropSlotUIRefresh, OnPropSlotRefresh);
	}

	public override void OpenPanel(Item item)
	{
		base.OpenPanel(item);
		btn_DO.transform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.huiduan);
		btn_DO.onClick.RemoveAllListeners();
		btn_DO.onClick.AddListener(OnBtnDoClick);
	}

	public override void RefreshPanel()
	{
		base.RefreshPanel();
		if (m_Item == null)
		{
			HidePanel();
			return;
		}
		m_JianRenText.SetLocalText($"{m_Item.m_Tenacity}(<color=red>-{ISubPanel.WASH_TENACITY_SHARP_CHANGE}</color>)/{m_Item.MaxTenacity_NOS}");
		m_JianRenFillJiang.fillAmount = 0f;
		m_JianRenFillSheng.fillAmount = 0f;
		coroutines.Add(StartCoroutine(SetFill(m_JianRenFill, m_Item.TenacityProportion_NOS)));
		m_FengRuiText.SetLocalText($"{m_Item.SharpDes_NOS}(<color=green>+{ISubPanel.WASH_TENACITY_SHARP_CHANGE}</color>)/{m_Item.MaxSharp_NOS}");
		m_FengRuiFillJiang.fillAmount = 0f;
		m_FengRuiFillSheng.fillAmount = 0f;
		coroutines.Add(StartCoroutine(SetFill(m_FengRuiFill, m_Item.SharpProportion_NOS)));
		HideAllCiTiaoGo();
		List<WordEntryItem> wordEntryList = m_Item.m_WordEntryList;
		for (int i = 0; i < wordEntryList.Count; i++)
		{
			WordEntryItem wordEntryItem = wordEntryList[i];
			RectTransform oneCiTiaoGo = GetOneCiTiaoGo();
			TextMeshProUGUI componentInChildren = oneCiTiaoGo.GetComponentInChildren<TextMeshProUGUI>();
			componentInChildren.SetLocalText(wordEntryItem.Name_NOS() + "   " + wordEntryItem.Description_NOS());
			Vector2 preferredValues = componentInChildren.GetPreferredValues(componentInChildren.text, componentInChildren.rectTransform.rect.width, 0f);
			oneCiTiaoGo.sizeDelta = new Vector2(oneCiTiaoGo.sizeDelta.x, preferredValues.y + 10f);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_CiTiaoCentent);
		m_XiLianChengGongImage.SetActivate(active: false);
		RefreshCostList();
		MonoSingleton<PropSlotUIKit>.Instance.Clear();
	}

	protected override int CalculateCost(int baseCtn, int minQua, int minLevel)
	{
		int num = Mathf.FloorToInt((float)baseCtn * (0.05f * (float)(m_Item.m_Quality - minQua)));
		int num2 = Mathf.FloorToInt((float)baseCtn * (0.1f * (float)(m_Item.m_Level - minLevel)));
		int num3 = Mathf.FloorToInt((float)baseCtn * (0.15f * (float)MonoSingleton<PropSlotUIKit>.Instance.AddCount));
		int num4 = 0;
		int num5 = baseCtn + num + num2 + num3 + num4;
		num5 -= Mathf.CeilToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Cailiaoxiaohao_Xilian, num5));
		if (num5 <= 0)
		{
			num5 = 0;
		}
		return num5;
	}

	private void OnPropSlotRefresh(params object[] datas)
	{
		RefreshCost();
	}

	private void HideAllCiTiaoGo()
	{
		for (int i = 0; i < m_CreatedCiTiao.Count; i++)
		{
			m_CreatedCiTiao[i].SetActivate(active: false);
		}
	}

	private RectTransform GetOneCiTiaoGo()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_CreatedCiTiao.Count; i++)
		{
			if (!m_CreatedCiTiao[i].gameObject.activeSelf)
			{
				rectTransform = m_CreatedCiTiao[i];
				break;
			}
		}
		if (rectTransform == null)
		{
			rectTransform = Object.Instantiate(m_CiTiaoPrefab, m_CiTiaoCentent);
			m_CreatedCiTiao.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		return rectTransform;
	}

	protected override void OnBtnDoClick()
	{
		if (m_Item.m_Quality == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nohuiduaneffect);
		}
		else
		{
			base.OnBtnDoClick();
		}
	}

	protected override void OnBtnDoAnimOver()
	{
		int tenacity = m_Item.m_Tenacity;
		int sharp = m_Item.m_Sharp;
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		float num = 0f;
		List<WordEntryItem> list = new List<WordEntryItem>();
		List<Item> propsItems = MonoSingleton<PropSlotUIKit>.Instance.GetPropsItems();
		for (int i = 0; i < propsItems.Count; i++)
		{
			if (propsItems[i] != null)
			{
				Item item = propsItems[i];
				switch (item.Proto_NOS().subType)
				{
				case 7:
				{
					int[] itemMiscvalue2Int = Tools.GetItemMiscvalue2Int2(item.Proto_NOS().miscvalue2);
					int num2 = itemMiscvalue2Int[0];
					int value = itemMiscvalue2Int[1];
					dictionary.Add(num2, value);
					break;
				}
				case 9:
					num += (float)Tools.GetItemMiscvalue2Int(item.Proto_NOS().miscvalue2) * 0.0001f;
					break;
				case 13:
					list.AddRange(item.m_WordEntryList);
					break;
				}
			}
		}
		if (!(num >= Random.value))
		{
			DetectMaterial();
		}
		if (list.Count > 0)
		{
			m_Item.ReplaceWordItem(list);
		}
		else
		{
			m_Item.CreateOrWashWordEntry(dictionary);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xilan_NoJianRen_Pct, 0f) < Random.value)
		{
			m_Item.ModTenacity(-ISubPanel.WASH_TENACITY_SHARP_CHANGE);
		}
		m_Item.ModSharp(ISubPanel.WASH_TENACITY_SHARP_CHANGE);
		MonoSingleton<PropSlotUIKit>.Instance.DeductItems();
		MonoSingleton<PropSlotUIKit>.Instance.Clear();
		WashIntensifyView.Instance.OnBtnDoComplete();
		m_XiLianChengGongImage.SetActivate(active: true);
		go_NotEnough.SetActivate(active: false);
		grid_Cost.SetActivate(active: false);
		WashIntensifyView.Instance.EnableOrDisableItemMask(enable: true);
		btn_DO.transform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.queding);
		btn_DO.onClick.RemoveAllListeners();
		imgMaterialWash.SetActivate(active: false);
		btn_DO.onClick.AddListener(delegate
		{
			m_XiLianChengGongImage.SetActivate(active: false);
			go_NotEnough.SetActivate(active: true);
			grid_Cost.SetActivate(active: true);
			m_CiTiaoCentent.GetComponent<LayoutGroup>().enabled = true;
			btn_DO.transform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.huiduan);
			btn_DO.onClick.RemoveAllListeners();
			btn_DO.onClick.AddListener(OnBtnDoClick);
			CheckCost(enough: true);
			WashIntensifyView.Instance.EnableOrDisableItemMask(enable: false);
		});
		coroutines.Add(StartCoroutine(SetFill(m_JianRenFillJiang, tenacity / m_Item.MaxTenacity_NOS)));
		coroutines.Add(StartCoroutine(SetFill(m_JianRenFill, m_Item.TenacityProportion_NOS)));
		coroutines.Add(StartCoroutine(SetFill(m_FengRuiFillSheng, sharp / m_Item.MaxSharp_NOS)));
		coroutines.Add(StartCoroutine(SetFill(m_FengRuiFill, m_Item.SharpProportion_NOS)));
		m_CiTiaoCentent.GetComponent<LayoutGroup>().enabled = false;
		btn_DO.interactable = false;
		m_WashSuccesAnimSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		for (int num3 = 0; num3 < m_CreatedCiTiao.Count; num3++)
		{
			RectTransform rectTransform = m_CreatedCiTiao[num3];
			if (rectTransform.gameObject.activeSelf)
			{
				CanvasGroup orAddComponent = rectTransform.transform.GetOrAddComponent<CanvasGroup>();
				orAddComponent.alpha = 0f;
				rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x + 400f, rectTransform.anchoredPosition.y);
				m_WashSuccesAnimSeq.Append(rectTransform.DOAnchorPosX(0f, 0.2f)).Join(orAddComponent.DOFade(1f, 0.2f)).AppendInterval(0.15f);
			}
		}
		m_WashSuccesAnimSeq.AppendCallback(delegate
		{
			btn_DO.interactable = true;
		});
	}
}
