using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyTeamPart : MonoBehaviour
{
	public MainPanel mainPanel;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI desc;

	public List<RectTransform> teamMates;

	public Button copyBtn;

	public TextMeshProUGUI code;

	public Button deleteBtn;

	public Button editBtn;

	private ZrData selectZr;

	private void Awake()
	{
		copyBtn.onClick.AddListener(delegate
		{
			if (selectZr != null)
			{
				GUIUtility.systemCopyBuffer = selectZr.zr_id.ToString();
			}
		});
		deleteBtn.onClick.AddListener(delegate
		{
			if (selectZr != null)
			{
				MessageBox.Instance.Show(LocalString.deleteteam, delegate
				{
					int zr_id = selectZr.zr_id;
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
						mainPanel.myTeamInfos.Remove(selectZr);
						mainPanel.RefreshLeft(2);
					});
				});
			}
		});
		editBtn.onClick.AddListener(delegate
		{
			mainPanel.huashanView.editPanel.Open();
			mainPanel.huashanView.editPanel.ShowOrHideBattleBtn(isShow: false);
			mainPanel.ShowLeft(1);
		});
	}

	public void Open()
	{
		base.gameObject.SetActivate(active: true);
	}

	public void RefreshTeam(ZrData data = null)
	{
		teamName.SetLocalText("");
		desc.SetLocalText("");
		code.SetLocalText("");
		selectZr = data;
		if (data == null)
		{
			return;
		}
		JsonData jsonData = new JsonData();
		jsonData = JsonMapper.ToObject(data.zhenrong_json);
		List<NpcEntity> list = HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData);
		for (int i = 0; i < teamMates.Count; i++)
		{
			Image image = teamMates[i].FindChildCustom<Image>("Icon");
			image.SetActivate(i < list.Count);
			if (i >= list.Count)
			{
				continue;
			}
			NpcEntity npcEntity = list[i];
			if (npcEntity != null && image != null)
			{
				if (npcEntity.guid == 1)
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npcEntity as PlayerEntity).modelClothesId.ToString() ?? "");
				}
				else
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
				}
			}
		}
		if (string.IsNullOrEmpty(data.name_json))
		{
			teamName.SetLocalText("");
			desc.SetLocalText("");
		}
		else
		{
			new JsonData();
			jsonData = JsonMapper.ToObject(data.name_json);
			if (jsonData.Keys.Contains("name"))
			{
				teamName.SetLocalText(jsonData["name"].ToString());
			}
			if (jsonData.Keys.Contains("desc"))
			{
				desc.SetLocalText(jsonData["desc"].ToString());
			}
		}
		code.SetLocalText(LocalString.teamcode, data.zr_id);
	}
}
