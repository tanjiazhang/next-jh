using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MystiquePanel : MonoBehaviour
{
	private static MystiquePanel instance;

	[SerializeField]
	private Button maskBtn;

	[SerializeField]
	private UIItemGrid grid1;

	public UIItemGrid grid2;

	public TextMeshProUGUI title;

	public TextMeshProUGUI title2;

	public TextMeshProUGUI text;

	public TextMeshProUGUI text2;

	public GameObject bgGo;

	public GameObject citiaoItemPrefab;

	public Action<MystiqueSelectSlot> OnChooseItemCallBack;

	private RectTransform parentRect;

	private RectTransform rect;

	public bool isOpen;

	public static MystiquePanel Instance
	{
		get
		{
			if (instance == null)
			{
				CommonTipView.Instance.mystiqueGO.SetActivate(active: true);
			}
			return instance;
		}
	}

	private void Awake()
	{
		instance = this;
		isOpen = false;
		rect = (RectTransform)base.transform;
		parentRect = (RectTransform)base.transform.parent;
		citiaoItemPrefab.SetActivate(active: false);
	}

	private void Start()
	{
		maskBtn.onClick.AddListener(Close);
		base.gameObject.SetActivate(active: false);
	}

	public void OpenPanel(Vector2 screenPoint, List<UIItemData> mystiques)
	{
		base.gameObject.SetActivate(active: true);
		isOpen = true;
		bgGo.SetActivate(active: false);
		AppGame.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, out var localPoint);
		base.transform.localPosition = localPoint;
		grid1.DataProvider = mystiques;
		OnChooseItemCallBack = null;
	}

	public void OpenPanel2(Vector2 screenPoint, List<UIItemData> mystiques)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.SetToTop();
		base.gameObject.SetActivate(active: true);
		isOpen = true;
		bgGo.SetActivate(active: false);
		AppGame.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, out var localPoint);
		base.transform.GetComponent<RectTransform>().anchoredPosition = localPoint;
		grid1.DataProvider = mystiques;
		OnChooseItemCallBack = null;
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
		isOpen = false;
	}

	public void OnChooseItem(MystiqueSelectSlot item)
	{
		if (OnChooseItemCallBack != null)
		{
			OnChooseItemCallBack(item);
		}
		Close();
	}
}
