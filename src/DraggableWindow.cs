using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWindow : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler
{
	private Vector3 m_OriginalPos;

	private Vector2 m_LastMousePos;

	private Vector3 m_DeltaPos;

	private void Start()
	{
		m_OriginalPos = base.transform.localPosition;
	}

	private void OnEnable()
	{
		base.transform.localPosition = m_OriginalPos;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		m_LastMousePos = eventData.position;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogError("     [[   ]]    pressPos: " + eventData.pressPosition.ToString() + "   pos: " + eventData.position.ToString());
		}
		m_DeltaPos = eventData.position - m_LastMousePos;
		base.transform.localPosition += m_DeltaPos;
		m_LastMousePos = eventData.position;
	}
}
