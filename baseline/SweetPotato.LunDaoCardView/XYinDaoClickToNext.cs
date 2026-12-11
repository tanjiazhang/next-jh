using UnityEngine;
using UnityEngine.EventSystems;

namespace SweetPotato.LunDaoCardView;

public class XYinDaoClickToNext : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public XYindao _XYindao;

	public XYinDaoShowChild _XYinDaoShowChild;

	private void OnEnable()
	{
		if (!_XYinDaoShowChild)
		{
			_XYinDaoShowChild = base.transform.GetComponentInParent<XYinDaoShowChild>();
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if ((!_XYinDaoShowChild || !(_XYinDaoShowChild.m_WaitSetTime > 0f) || _XYinDaoShowChild.m_TimerTrigger) && _XYindao != null)
		{
			_XYindao.OnNextYindao();
		}
	}
}
