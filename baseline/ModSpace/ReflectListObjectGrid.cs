namespace ModSpace;

public class ReflectListObjectGrid : UIModItemGrid
{
	public ReflectListGridTitlesSlot title;

	public PropertyDescription targetProperty;

	public object target;

	protected override void Awake()
	{
		base.Awake();
		if (title != null)
		{
			title.transform.SetAsFirstSibling();
		}
	}

	public override void RefreshSlots(int targetCount)
	{
		base.RefreshSlots(targetCount);
		if (title != null)
		{
			title.transform.SetAsFirstSibling();
		}
	}
}
