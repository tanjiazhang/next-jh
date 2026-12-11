using UnityEngine;

namespace SweetPotato;

public class CustomTargetInfoData
{
	public CustomTargetInfo data;

	[MemoryInclude(false)]
	private RectTransform rect;

	public RectTransform rectTransform
	{
		get
		{
			return rect;
		}
		set
		{
			rect = value;
		}
	}
}
