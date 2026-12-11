using SweetPotato;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class MenPaiWorkerSelectAdapter : UIItemGridOSA<MenPaiWorkerSelectItemModel, MenPaiWorkerSelectItemHolder>
{
	public UnityEvent onScrollValueChanged;

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		onScrollValueChanged?.Invoke();
	}

	public override void OnScroll(PointerEventData eventData)
	{
		base.OnScroll(eventData);
		onScrollValueChanged?.Invoke();
	}
}
