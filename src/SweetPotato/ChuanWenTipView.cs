using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChuanWenTipView : Form
{
	private TextMeshProUGUI desc;

	private RectTransform mask;

	private bool m_IsDoAnim;

	private CanvasGroup _canvasGroup;

	private LinkedList<string> contentList = new LinkedList<string>();

	private List<ChuanWenSlotData> dataList = new List<ChuanWenSlotData>();

	public Button btn;

	private ChuanWenSlotData curData;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_CHUANWENTIPVIEW;
	}

	protected override void Awake()
	{
		base.Awake();
		desc = base.transform.FindChildCustom<TextMeshProUGUI>("Desc");
		mask = desc.transform.parent.GetComponent<RectTransform>();
		_canvasGroup = this.GetOrAddComponent<CanvasGroup>();
		btn.onClick.AddListener(delegate
		{
			MainViewSettings.X_Instance?.OnClickChuanWen();
			ChuanWenMgr.DispatchOnShowCW(curData);
		});
		_canvasGroup.alpha = 0f;
		_canvasGroup.blocksRaycasts = false;
	}

	public void SetContent(string msg, ChuanWenSlotData data = null)
	{
	}

	private void ShowContent(string msg, ChuanWenSlotData data = null)
	{
	}

	private IEnumerator WaitShowMsg(string msg, ChuanWenSlotData data = null)
	{
		curData = data;
		while (m_IsDoAnim || Tools.HasOtherViewOpen())
		{
			if (Tools.HasOtherViewOpen())
			{
				_canvasGroup.alpha = 0f;
			}
			yield return null;
		}
		if (m_IsDoAnim)
		{
			_canvasGroup.alpha = 1f;
		}
		MainView mainView = FormManager.Instance.FindStack("MainView") as MainView;
		if (mainView != null)
		{
			Image whiteImg = mainView.transform.FindChildCustom<Image>("white");
			while (mainView != null && whiteImg.gameObject.activeSelf && whiteImg.color.a >= 0.5f)
			{
				yield return new WaitForSecondsRealtime(1f);
			}
		}
		if (!string.IsNullOrEmpty(msg))
		{
			ShowContent(msg, data);
		}
	}
}
