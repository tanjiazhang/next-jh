using UnityEngine.UI;

namespace SweetPotato;

public class ScrollRect_fix : ScrollRect
{
	protected override void LateUpdate()
	{
		base.LateUpdate();
		if ((bool)base.verticalScrollbar)
		{
			base.verticalScrollbar.size = 0.2f;
		}
	}

	public override void Rebuild(CanvasUpdate executing)
	{
		base.Rebuild(executing);
		if ((bool)base.verticalScrollbar)
		{
			base.verticalScrollbar.size = 0.2f;
		}
	}
}
