using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public abstract class ISubPanel : MonoBehaviour
{
	[Header("CommonPart")]
	public GameObject go_ContentRoot;

	public TextMeshProUGUI txt_ItemName;

	public Image img_ItemIcon;

	public Image img_ItemQuality;

	public Sprite[] sp_QualityBG;

	public Image img_Progress;

	public UIItemGrid grid_Cost;

	public Button btn_DO;

	public GameObject go_NotEnough;

	[Space]
	private bool costEnough;

	private float washTime = 2f;

	protected HashSet<Coroutine> coroutines = new HashSet<Coroutine>();

	protected Item m_Item;

	protected List<UIItemData> lst_Cost;

	protected AssemblyData assembly;

	protected static readonly int WASH_TENACITY_SHARP_CHANGE = 5;

	protected static readonly int INTENSIFY_TENACITY_SHARP_CHANGE = 20;

	public abstract LivingType PanelType { get; }

	protected virtual void Awake()
	{
		btn_DO.onClick.RemoveAllListeners();
		btn_DO.onClick.AddListener(OnBtnDoClick);
	}

	public virtual void OpenPanel(Item item)
	{
		base.gameObject.SetActivate(active: true);
		m_Item = item;
		btn_DO.interactable = true;
		RefreshPanel();
	}

	public void RefreshPanel(Item newItem)
	{
		if (m_Item != newItem)
		{
			m_Item = newItem;
			RefreshPanel();
		}
	}

	public virtual void RefreshPanel()
	{
		if (m_Item == null)
		{
			HidePanel();
			return;
		}
		go_ContentRoot.SetActivate(active: true);
		costEnough = true;
		img_Progress.fillAmount = 0f;
		txt_ItemName.SetLocalText(m_Item.NameDesWithIntensify_NOS);
		img_ItemIcon.sprite = m_Item.Icon_NOS();
		img_ItemQuality.sprite = sp_QualityBG[m_Item.m_Quality];
	}

	public virtual void HidePanel()
	{
		foreach (Coroutine coroutine in coroutines)
		{
			StopCoroutine(coroutine);
		}
		coroutines.Clear();
		go_ContentRoot.SetActivate(active: false);
	}

	public virtual void ClosePanel()
	{
		m_Item = null;
		foreach (Coroutine coroutine in coroutines)
		{
			StopCoroutine(coroutine);
		}
		coroutines.Clear();
		base.gameObject.SetActive(value: false);
	}

	protected virtual void OnBtnDoClick()
	{
		coroutines.Add(StartCoroutine(BtnDO()));
	}

	protected IEnumerator BtnDO()
	{
		float time = 2f;
		float timer = 0f;
		float tempTime = 0f;
		btn_DO.interactable = false;
		while (timer < time)
		{
			timer += Time.deltaTime;
			tempTime += Time.deltaTime;
			img_Progress.fillAmount = tempTime / washTime;
			yield return null;
		}
		btn_DO.interactable = true;
		OnBtnDoAnimOver();
	}

	protected abstract void OnBtnDoAnimOver();

	protected void DetectMaterial()
	{
		for (int i = 0; i < lst_Cost.Count; i++)
		{
			LivingElementData livingElementData = lst_Cost[i] as LivingElementData;
			if (livingElementData.ID < 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -livingElementData.Count);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(livingElementData.ID, livingElementData.Count);
			}
		}
	}

	public void CheckCost(bool enough)
	{
		if (!enough)
		{
			costEnough = enough;
		}
		bool flag = ((PanelType == LivingType.L_WASH) ? (m_Item.m_Tenacity >= WASH_TENACITY_SHARP_CHANGE) : (m_Item.m_Intensify < 9 && m_Item.m_Tenacity >= INTENSIFY_TENACITY_SHARP_CHANGE));
		btn_DO.interactable = costEnough && flag;
		go_NotEnough.SetActivate(!btn_DO.interactable);
	}

	protected void RefreshCostList()
	{
		if (m_Item != null)
		{
			assembly = LivingAssemblyConfig.GetWashSingle(m_Item.m_pProtoId, PanelType);
			RefreshCost();
		}
	}

	protected void RefreshCost()
	{
		if (lst_Cost == null)
		{
			lst_Cost = new List<UIItemData>();
		}
		else
		{
			lst_Cost.Clear();
		}
		int minimumValue = BaseProbability.GetMinimumValue(m_Item.Proto_NOS().quality);
		int minimumValue2 = BaseProbability.GetMinimumValue(m_Item.Proto_NOS().levelPro);
		lst_Cost.Add(new LivingElementData
		{
			ID = -1L,
			Count = ((PanelType == LivingType.L_WASH) ? CalculateCost(assembly.money, minimumValue, minimumValue2) : CalculateCost(assembly.money, minimumValue, minimumValue2))
		});
		foreach (KeyValuePair<long, int> element in assembly.elements)
		{
			LivingElementData item = new LivingElementData
			{
				ID = element.Key,
				Count = ((PanelType == LivingType.L_WASH) ? CalculateCost(element.Value, minimumValue, minimumValue2) : CalculateCost(element.Value, minimumValue, minimumValue2))
			};
			lst_Cost.Add(item);
		}
		grid_Cost.DataProvider = lst_Cost;
	}

	protected abstract int CalculateCost(int baseCtn, int minQua, int minLevel);

	protected IEnumerator SetFill(Image fill, float prop)
	{
		float timer = 0f;
		float time = 0.35f;
		while (timer < time)
		{
			float t = timer / time;
			fill.fillAmount = Mathf.Lerp(fill.fillAmount, prop, t);
			timer += Time.deltaTime;
			yield return null;
		}
		fill.fillAmount = prop;
	}
}
