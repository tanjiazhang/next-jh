using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MyScrollRect : ScrollRect
{
	private UnitInfoListView m_unitInfoListView;

	public void SetMyScrollRect(UnitInfoListView view)
	{
		m_unitInfoListView = view;
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		if (m_unitInfoListView != null)
		{
			m_unitInfoListView.OnClickScreen();
		}
	}
}
