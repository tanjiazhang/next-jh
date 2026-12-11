using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyTeamSlot : UIItemSlot
{
	public RectTransform have;

	public RectTransform noHave;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI win;

	public TextMeshProUGUI lose;

	public TextMeshProUGUI desc;

	public Image mate;

	public RectTransform code;

	public TextMeshProUGUI codeText;

	public Button btnEdit;

	public Button btnDelet;

	public RectTransform editImage;

	public RectTransform deletImage;

	public TextMeshProUGUI teamIndex;

	public MainPanel mainPanel;

	private ZrData data;

	private List<string> indexs;

	protected override void Awake()
	{
		base.Awake();
		teamIndex = noHave.FindChildCustom<TextMeshProUGUI>("desc");
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (nIndex >= mainPanel.myTeamInfos.Count)
		{
			data = null;
		}
		else
		{
			data = mainPanel.myTeamInfos[nIndex];
		}
		btnEdit.SetActivate(active: false);
		btnDelet.SetActivate(active: false);
		btnEdit.onClick.RemoveAllListeners();
		btnDelet.onClick.RemoveAllListeners();
		btnEdit.onClick.AddListener(delegate
		{
			mainPanel.huashanView.editPanel.Open();
			mainPanel.huashanView.editPanel.ShowOrHideBattleBtn(isShow: false);
			mainPanel.ShowLeft(1);
			HideImage(hide1: true, hide2: false);
		});
		btnDelet.onClick.AddListener(delegate
		{
			MessageBox.Instance.Show(LocalString.deleteteam, delegate
			{
				int zr_id = data.zr_id;
				long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				string text = zr_id.ToString() + num + "digua";
				if (Debuger.EnableLog)
				{
					Debuger.Log(text);
				}
				string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(text);
				string[] array = new string[3]
				{
					$"zr_id={zr_id}",
					$"time={num}",
					"code=" + text2
				};
				Singleton<HuaShanLunJianManager>.Instance.DeleteZr(array, delegate
				{
					mainPanel.myTeamInfos.Remove(data);
					mainPanel.RefreshLeft(2);
				});
			});
		});
		Refresh();
	}

	private void Refresh()
	{
		indexs = new List<string>
		{
			LocalString.one,
			LocalString.two,
			LocalString.three,
			LocalString.four
		};
		if (data == null)
		{
			have.SetActivate(active: false);
			noHave.SetActivate(active: true);
			if (teamIndex != null)
			{
				teamIndex.SetLocalText(LocalString.team2, indexs[nIndex]);
			}
		}
		else
		{
			have.SetActivate(active: true);
			noHave.SetActivate(active: false);
			JsonData jsonData = new JsonData();
			jsonData = JsonMapper.ToObject(data.zhenrong_json);
			if (string.IsNullOrEmpty(data.name_json))
			{
				nameText.SetLocalText("");
				desc.SetLocalText("");
			}
			else
			{
				JsonData jsonData2 = JsonMapper.ToObject(data.name_json);
				if (jsonData2.Keys.Contains("name"))
				{
					nameText.SetLocalText(jsonData2["name"].ToString());
				}
				else
				{
					nameText.SetLocalText("");
				}
				if (jsonData2.Keys.Contains("desc"))
				{
					desc.SetLocalText(jsonData2["desc"].ToString());
				}
				else
				{
					desc.SetLocalText("");
				}
			}
			if (jsonData.Keys.Contains("win"))
			{
				win.SetLocalText(LocalString.win2, jsonData["win"].ToString());
			}
			else
			{
				win.SetLocalText(LocalString.win2, data.win);
			}
			if (jsonData.Keys.Contains("lose"))
			{
				lose.SetLocalText(LocalString.lose2, jsonData["lose"].ToString());
			}
			else
			{
				lose.SetLocalText(LocalString.lose2, data.lose);
			}
			codeText.SetLocalText(LocalString.teamcode, data.zr_id);
			List<NpcEntity> list = mainPanel.myTeams[nIndex];
			if (list.Count > 0)
			{
				NpcEntity npcEntity = list[0];
				if (mate != null)
				{
					if (npcEntity.guid == 1)
					{
						mate.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npcEntity as PlayerEntity).modelClothesId.ToString() ?? "");
					}
					else
					{
						mate.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
					}
				}
			}
		}
		this.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		btnEdit.SetActivate(!AppGame.Instance.m_MobileTest);
		btnDelet.SetActivate(!AppGame.Instance.m_MobileTest);
		if (data == null)
		{
			btnEdit.onClick?.Invoke();
		}
		else
		{
			mainPanel.selectedZrCode = data.zr_id;
			if (AppGame.Instance.m_MobileTest)
			{
				mainPanel.myTeamPart.RefreshTeam(data);
			}
		}
		HideImage(hide1: false, hide2: false);
		SetColor(isSelected: true);
	}

	public void HideImage(bool hide1, bool hide2)
	{
		editImage.SetActivate(hide1);
		deletImage.SetActivate(hide2);
	}

	private void SetColor(bool isSelected)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (ColorUtility.TryParseHtmlString(isSelected ? "#141313" : "#DAAC69", out var color))
			{
				nameText.color = color;
			}
			if (ColorUtility.TryParseHtmlString(isSelected ? "#141313" : "#f0f0f0", out color))
			{
				win.color = color;
				lose.color = color;
			}
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		SetColor(isSelected: false);
		btnEdit.SetActivate(active: false);
		btnDelet.SetActivate(active: false);
	}
}
