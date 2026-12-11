using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementScollItem : MonoBehaviour
{
	public AchievementScroll achievementScroll;

	public float offset;

	public Vector3 mousepos = default(Vector2);

	public Button btn;

	public Image select;

	public Sprite[] sprites;

	public bool mid;

	public CanvasGroup selectCanvas;

	private XOtherTool tool;

	private void Awake()
	{
		tool = btn.GetComponent<XOtherTool>();
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowSelectTip;
		orAddComponent.On_MouseOut = OnHideSelectTip;
		orAddComponent.On_MouseClick = delegate
		{
			if (WorldManager.Instance.IsShouBingKeyboard)
			{
				btn.onClick.Invoke();
			}
		};
		selectCanvas = select.GetComponent<CanvasGroup>();
		selectCanvas.alpha = 0f;
	}

	private void OnHideSelectTip(PointerEventData obj)
	{
		selectCanvas.alpha = 0f;
		if (tool != null && tool._Text != null)
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
			tool._Text.color = color;
		}
	}

	private void OnShowSelectTip(PointerEventData obj)
	{
		selectCanvas.alpha = 1f;
		if (tool != null && tool._Text != null)
		{
			ColorUtility.TryParseHtmlString("#141313", out var color);
			tool._Text.color = color;
		}
	}
}
