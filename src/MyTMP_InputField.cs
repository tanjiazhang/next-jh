using TMPro;
using UnityEngine.EventSystems;

public class MyTMP_InputField : TMP_InputField
{
	public override void OnPointerDown(PointerEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnPointerDown");
		base.OnPointerDown(eventData);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnSelect");
		base.OnSelect(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnPointerUp");
		base.OnPointerUp(eventData);
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnPointerClick");
		base.OnPointerClick(eventData);
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnDeselect");
		base.OnDeselect(eventData);
	}

	public override void OnSubmit(BaseEventData eventData)
	{
		Debuger.LogError("MyTMP_InputField.OnSubmit");
		base.OnSubmit(eventData);
	}
}
