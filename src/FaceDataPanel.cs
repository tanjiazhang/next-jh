using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FaceDataPanel : MonoBehaviour
{
	public UploadFile upload;

	public Button btn_Prefab;

	public RectTransform content;

	private List<UnityAction> actions = new List<UnityAction>();

	private void Awake()
	{
		btn_Prefab.SetActivate(active: false);
	}

	public void OnInit(List<string> strList, List<UnityAction> actionList)
	{
		upload.HideAllPart();
		this.SetActivate(active: true);
		actions = actionList;
		for (int i = 0; i < strList.Count; i++)
		{
			Button btn = Object.Instantiate(btn_Prefab, content);
			btn.SetActivate(active: true);
			btn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(strList[i]);
			btn.name = i.ToString();
			btn.onClick.AddListener(delegate
			{
				int index = int.Parse(btn.name);
				actions[index]?.Invoke();
			});
		}
		Button button = Object.Instantiate(btn_Prefab, content);
		button.SetActivate(active: true);
		button.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.close);
		button.onClick.AddListener(OnClose);
	}

	public void OnClose()
	{
		upload.Close();
	}
}
