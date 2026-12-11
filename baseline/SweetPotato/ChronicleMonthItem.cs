using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChronicleMonthItem : MonoBehaviour
{
	public int _month;

	private bool isInit;

	private Text monthNum;

	private Transform jgDesc;

	private Transform xgDesc;

	private Transform zgDesc;

	private Transform jhDesc;

	private Transform noEvent;

	private RectTransform jgRect;

	private RectTransform xgRect;

	private RectTransform zgRect;

	private RectTransform jhRect;

	private RectTransform noEventRect;

	private ContentSizeFitter tagFitter;

	private ContentSizeFitter _fitter;

	private Transform tagRoot;

	private const string Jin = "Jin";

	private const string Xia = "Xia";

	private const string Zhou = "Zhou";

	private const string JH = "JH";

	private const string NoEvent = "NoEvent";

	private string[] TagName = new string[5] { "Jin", "Xia", "Zhou", "JH", "NoEvent" };

	private void FindComponent()
	{
		if (!isInit)
		{
			monthNum = base.transform.FindChildCustom<Text>("MonthNum");
			tagRoot = base.transform.FindChildCustom("TagGroupRoot");
			jgDesc = base.transform.FindChildCustom("Jin");
			xgDesc = base.transform.FindChildCustom("Xia");
			zgDesc = base.transform.FindChildCustom("Zhou");
			jhDesc = base.transform.FindChildCustom("JH");
			noEvent = base.transform.FindChildCustom("NoEvent");
			jgRect = jgDesc.GetComponent<RectTransform>();
			xgRect = xgDesc.GetComponent<RectTransform>();
			zgRect = zgDesc.GetComponent<RectTransform>();
			jhRect = jhDesc.GetComponent<RectTransform>();
			noEventRect = noEvent.GetComponent<RectTransform>();
			tagFitter = base.transform.FindChildCustom<ContentSizeFitter>("TagGroup");
			_fitter = base.transform.GetComponent<ContentSizeFitter>();
			isInit = true;
		}
	}

	public void SetItem(ChronicleProtoType monthData)
	{
		FindComponent();
		monthNum.text = $"{monthData.monthId}" + LocalString.month;
		for (int i = 0; i < tagFitter.transform.childCount; i++)
		{
			tagFitter.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		if (monthData.noEvent)
		{
			CreateNewEventNode("NoEvent").GetComponent<Text>().text = monthData.eventDesc ?? "";
			return;
		}
		for (int j = 0; j < monthData.eventlist.Count; j++)
		{
			string tagName = TagName[monthData.eventlist[j].eventType - 1];
			Transform obj = CreateNewEventNode(tagName);
			Text component = obj.GetComponent<Text>();
			component.text = monthData.eventlist[j].eventDesc ?? "";
			RectTransform component2 = obj.GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, component.preferredHeight);
		}
		tagFitter.SetLayoutVertical();
		_fitter.SetLayoutVertical();
	}

	private Transform FindUseObj(string tagName)
	{
		for (int i = 0; i < tagFitter.transform.childCount; i++)
		{
			Transform child = tagFitter.transform.GetChild(i);
			if (child.gameObject.name.Equals(tagName) && !child.gameObject.activeSelf)
			{
				return child;
			}
		}
		return null;
	}

	private Transform CreateNewEventNode(string tagName)
	{
		Transform transform = FindUseObj(tagName);
		if (transform != null)
		{
			transform.SetAsLastSibling();
			transform.gameObject.SetActive(value: true);
			return transform;
		}
		transform = Object.Instantiate(tagRoot.FindChildCustom(tagName), tagFitter.transform);
		transform.gameObject.name = tagName;
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.gameObject.SetActive(value: true);
		return transform;
	}
}
