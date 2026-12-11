using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MsgBoard : MonoBehaviour
{
	public Image icon;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI teamDesc;

	public TextMeshProUGUI winText;

	public TextMeshProUGUI loseText;

	public RectTransform likeRect;

	public RectTransform dislikeRect;

	public TextMeshProUGUI likeText;

	public TextMeshProUGUI dislikeText;

	public UIItemGrid msgGrid;

	public TMP_InputField msgInput;

	public Button sendBtn;

	public Button closeBtn;

	public TMP_Dropdown sortDropdown;

	private void Awake()
	{
		closeBtn.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
		});
		sendBtn.onClick.AddListener(delegate
		{
		});
		sortDropdown.onValueChanged.AddListener(delegate(int value)
		{
			Filter(value);
		});
	}

	public void Filter(int value)
	{
		msgGrid.AutoSelect = true;
		msgGrid.DataProvider = null;
	}

	private void Refresh(ZrData data)
	{
		JsonData jsonData = JsonMapper.ToObject(data.zhenrong_json);
		NpcEntity npcEntity = HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData)[0];
		if (npcEntity != null && icon != null)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
		}
		if (string.IsNullOrEmpty(data.name_json))
		{
			teamName.SetLocalText("");
			teamDesc.SetLocalText("");
		}
		else
		{
			JsonData jsonData2 = JsonMapper.ToObject(data.name_json);
			if (jsonData2.Keys.Contains("name"))
			{
				teamName.SetLocalText(jsonData2["name"].ToString());
			}
			else
			{
				teamName.SetLocalText("");
			}
			if (jsonData2.Keys.Contains("desc"))
			{
				teamDesc.SetLocalText(jsonData2["desc"].ToString());
			}
			else
			{
				teamDesc.SetLocalText("");
			}
		}
		if (jsonData.Keys.Contains("win"))
		{
			winText.SetLocalText(LocalString.win2, jsonData["win"].ToString());
		}
		else
		{
			winText.SetLocalText(LocalString.win2, data.win);
		}
		if (jsonData.Keys.Contains("lose"))
		{
			loseText.SetLocalText(LocalString.lose2, jsonData["lose"].ToString());
		}
		else
		{
			loseText.SetLocalText(LocalString.lose2, data.lose);
		}
		int num = 0;
		if (jsonData.Keys.Contains("dianzan_acc"))
		{
			num = int.Parse(jsonData["dianzan_acc"].ToString());
		}
		likeText.SetLocalText(num.ToString());
		int num2 = 0;
		if (jsonData.Keys.Contains("cai_acc"))
		{
			num2 = int.Parse(jsonData["cai_acc"].ToString());
		}
		dislikeText.SetLocalText(num2.ToString());
	}

	public void OpenMsg()
	{
		base.gameObject.SetActivate(active: true);
		msgInput.text = "";
		sortDropdown.value = 0;
	}
}
