using SweetPotato;
using TMPro;
using UnityEngine;

public class ItemMsgTip : MonoBehaviour
{
	public TextMeshProUGUI txt_Msg;

	public RectTransform bg;

	public RectTransform rtf_This;

	private ItemPrototype prototype;

	private string content = "";

	private Transform target;

	private Vector2 offset = Vector2.zero;

	public bool Showing => base.gameObject.activeSelf;

	private void Awake()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (prototype != null)
		{
			txt_Msg.SetLocalText("\u3000\u3000" + Stringlang.GetStr(prototype.baseDescId));
		}
		else if (Tools.IsStrAvailable(content))
		{
			txt_Msg.SetLocalText(content);
		}
		UpdatePosition();
	}

	public void ShowTip(Transform rect, ItemPrototype prototype = null)
	{
		target = rect;
		this.prototype = prototype;
		base.gameObject.SetActive(prototype != null);
	}

	public void ShowTipString(Transform rect, Vector2 offset, string content = "")
	{
		target = rect;
		this.content = content;
		this.offset = offset;
		base.gameObject.SetActive(content != "");
		bg.SetActivate(content != "");
	}

	private void UpdatePosition()
	{
		if (AppGame.ScreenPointToLocalPointInRectangle(base.transform.parent as RectTransform, (Vector2)Input.mousePosition + offset, out var localPoint))
		{
			rtf_This.anchoredPosition = localPoint;
		}
	}
}
