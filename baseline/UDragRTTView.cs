using UnityEngine.EventSystems;

public class UDragRTTView : EventTrigger
{
	private InitialCharacterView m_InitialCharacterView;

	public void SetScrollView(InitialCharacterView view)
	{
		m_InitialCharacterView = view;
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		if (m_InitialCharacterView != null)
		{
			m_InitialCharacterView.OnDragRTTViewMove(eventData.delta);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);
		if (m_InitialCharacterView != null)
		{
			m_InitialCharacterView.OnDragRTTViewEnd();
		}
	}
}
