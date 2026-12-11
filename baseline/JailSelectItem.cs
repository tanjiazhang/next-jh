using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JailSelectItem : MonoBehaviour
{
	public JailView view;

	public Button btn;

	public TextMeshProUGUI text;

	public JailInteractGroup group;

	public JailInteractType type;

	public long guid;

	public RectTransform root;

	private void Awake()
	{
		btn.onClick.AddListener(OnClick);
	}

	private void OnHideSelectTip(PointerEventData obj)
	{
		root.DOLocalMoveX(0f, 0.2f);
	}

	private void OnShowSelectTip(PointerEventData obj)
	{
		root.DOLocalMoveX(view.movePosX, 0.2f);
	}

	public void OnInit(long _guid)
	{
		guid = _guid;
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseIn, new Action<PointerEventData>(OnShowSelectTip));
		orAddComponent.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseOut, new Action<PointerEventData>(OnHideSelectTip));
		Refresh();
	}

	public void Refresh()
	{
		text.SetLocalText(LocalStringArray.jailInteractTypes[(int)((type < JailInteractType.Middle) ? type : (type - 92))]);
	}

	public void OnClick()
	{
		view.OnBtnClick(type);
	}
}
