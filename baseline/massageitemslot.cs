using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class massageitemslot : UIItemSlot, IPointerClickHandler, IEventSystemHandler
{
	public GameObject DetailePanel;

	public Button delete;

	protected override void OnReset()
	{
	}

	protected override void OnSelected()
	{
	}

	public void ReLockedMsg()
	{
	}

	public void Buy(string strConditions)
	{
	}

	public void ShowDetailPanel()
	{
	}

	public int SyncItemCondition(string strConditions)
	{
		string[] array = strConditions.Split('&');
		if (array.Length >= 2)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(';');
				for (int j = 0; j < array3.Length; j++)
				{
					string[] array4 = array3[j].Split('|');
					if (int.Parse(array4[0]) == 23)
					{
						return int.Parse(array4[2]);
					}
				}
			}
		}
		return 0;
	}

	public void DeleteMsg()
	{
	}

	public static GameObject ShowTips(string msg, Transform parent, Action action = null, bool typeisconfirm = false, bool nobutton = false)
	{
		GameObject tips = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Gui/ConfirmPanel"), parent);
		if (action == null)
		{
			action = delegate
			{
			};
		}
		tips.transform.Find("name").GetComponent<Text>().text = msg;
		if (!typeisconfirm)
		{
			tips.transform.Find("Confirm").GetComponent<Button>().onClick.AddListener(delegate
			{
				action();
				UnityEngine.Object.Destroy(tips);
			});
			tips.transform.Find("Cancle").GetComponent<Button>().onClick.AddListener(delegate
			{
				UnityEngine.Object.Destroy(tips);
			});
		}
		else
		{
			tips.transform.Find("Confirm").gameObject.SetActive(value: false);
			tips.transform.Find("Cancle").gameObject.SetActive(value: false);
			tips.transform.Find("Cancle1").gameObject.SetActive(value: true);
			tips.transform.Find("Cancle1").GetComponent<Button>().onClick.AddListener(delegate
			{
				action();
				UnityEngine.Object.Destroy(tips);
			});
		}
		if (nobutton)
		{
			tips.transform.Find("Confirm").gameObject.SetActive(value: false);
			tips.transform.Find("Cancle").gameObject.SetActive(value: false);
			tips.transform.Find("Cancle1").gameObject.SetActive(value: false);
		}
		return tips;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnSelected();
	}
}
