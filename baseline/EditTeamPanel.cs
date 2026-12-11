using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditTeamPanel : MonoBehaviour
{
	public HuaShanLunJianView huashanView;

	public TextMeshProUGUI moshiText;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI teamDesc;

	public List<Toggle> toggles;

	public List<RectTransform> mates;

	public UIItemFixGrid mateFixGrid;

	public Button btn_Return;

	public Button btn_Battle;

	public Button btn_Edit;

	public RectTransform mask;

	public TMP_InputField nameInput;

	public TMP_InputField descInput;

	public TextMeshProUGUI wordNum;

	public Button btn_cancel;

	public Button btn_ok;

	public Button btn_Close;

	public int selectedTeamIndex;

	private void Awake()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[j].onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					selectedTeamIndex = j;
					RefreshMates(j);
					RefreshDetails(j);
				}
			});
			PointerInOutComponnet orAddComponent = toggles[j].GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				if (!toggles[j].isOn)
				{
					toggles[j].graphic.CrossFadeAlpha(0.4f, 0.1f, ignoreTimeScale: true);
				}
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (!toggles[j].isOn)
				{
					toggles[j].graphic.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
				}
			};
		}
		btn_Return.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
		});
		btn_Battle.onClick.AddListener(delegate
		{
			OnClickBattle();
		});
		btn_Edit.onClick.AddListener(delegate
		{
			if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
			{
				Tools.ShowItemUsedPop(LocalString.editteam);
			}
			else
			{
				huashanView.OpenEditTeamNamePanel(selectedTeamIndex);
			}
		});
		btn_Close.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
		});
	}

	private void Submit()
	{
		mask.SetActivate(active: false);
		if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
		{
			Tools.ShowItemUsedPop(LocalString.editteam);
			return;
		}
		int zr_id = huashanView.mainPanel.myTeamInfos[selectedTeamIndex].zr_id;
		JsonData obj = new JsonData
		{
			["name"] = nameInput.text,
			["desc"] = descInput.text
		};
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text = obj.ToJson();
		string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(zr_id + text + num + "digua");
		string[] array = new string[4]
		{
			$"zr_id={zr_id}",
			"name_json=" + text,
			$"time={num}",
			"code=" + text2
		};
		Singleton<HuaShanLunJianManager>.Instance.UpdateZr(array, delegate
		{
			huashanView.GetDataFromServer(delegate
			{
				RefreshDetails(selectedTeamIndex);
			});
		});
	}

	private void OnClickBattle()
	{
		if (Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectteam);
			return;
		}
		if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
		{
			Tools.ShowItemUsedPop(LocalString.editteam);
			return;
		}
		ZrData zrData = huashanView.mainPanel.myTeamInfos[selectedTeamIndex];
		new JsonData();
		JsonMapper.ToObject(zrData.zhenrong_json);
		List<NpcEntity> list = huashanView.mainPanel.myTeams[selectedTeamIndex];
		if (list.Count != 4 && huashanView.mainPanel.moshiDropdown.value == 1)
		{
			Tools.ShowItemUsedPop(LocalString.selectteam2);
			return;
		}
		if (list.Count != 1 && huashanView.mainPanel.moshiDropdown.value == 0)
		{
			Tools.ShowItemUsedPop(LocalString.selectteam2);
			return;
		}
		if (Singleton<HuaShanLunJianManager>.Instance.selectedSect == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectmaperror);
			return;
		}
		base.gameObject.SetActive(value: false);
		huashanView.ShowMain(this);
		huashanView.OnClickClose();
		Singleton<HuaShanLunJianManager>.Instance.myBattleZr = huashanView.mainPanel.myTeamInfos[selectedTeamIndex];
		Singleton<HuaShanLunJianManager>.Instance.ReadyBattle();
	}

	public void Open()
	{
		mask.SetActivate(active: false);
		base.gameObject.SetActivate(active: true);
		toggles[0].isOn = true;
		moshiText.SetLocalText(LocalString.model + huashanView.mainPanel.moshiDropdown.options[huashanView.mainPanel.moshiDropdown.value].text);
		RefreshMates(selectedTeamIndex);
		RefreshDetails(selectedTeamIndex);
	}

	public void ShowOrHideBattleBtn(bool isShow)
	{
		btn_Battle.SetActivate(isShow);
	}

	private void Update()
	{
		if (WorldManager.Instance.IsClickEscape())
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
		}
	}

	public void RefreshMates(int index = 0)
	{
		ZrData zrData = null;
		if (index < huashanView.mainPanel.myTeamInfos.Count)
		{
			zrData = huashanView.mainPanel.myTeamInfos[index];
		}
		List<NpcEntity> source = new List<NpcEntity>();
		if (zrData != null)
		{
			JsonMapper.ToObject(zrData.zhenrong_json);
			source = huashanView.mainPanel.myTeams[index];
		}
		if (mateFixGrid != null)
		{
			List<UIItemData> list = new List<UIItemData>();
			_ = mateFixGrid.GetItemSlots().Count;
			list = ((IEnumerable<NpcEntity>)source).Select((Func<NpcEntity, UIItemData>)((NpcEntity e) => new MateData(e))).ToList();
			for (int num = list.Count; num < 4; num++)
			{
				list.Add(new MateData(null));
			}
			mateFixGrid.DataProvider = list;
		}
	}

	public void OnMouseClick(int selectedNpcIndex)
	{
		huashanView.switchPanel.Open(selectedTeamIndex, selectedNpcIndex);
		if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
		{
			huashanView.OpenEditTeamNamePanel(selectedTeamIndex);
		}
	}

	public void RefreshDetails(int index = 0)
	{
		if (index >= huashanView.mainPanel.myTeamInfos.Count)
		{
			teamName.SetLocalText("");
			teamDesc.SetLocalText("");
			return;
		}
		ZrData zrData = huashanView.mainPanel.myTeamInfos[index];
		new JsonData();
		JsonMapper.ToObject(zrData.zhenrong_json);
		JsonData jsonData = new JsonData();
		if (string.IsNullOrEmpty(zrData.name_json))
		{
			teamName.SetLocalText("");
			teamDesc.SetLocalText("");
			return;
		}
		jsonData = JsonMapper.ToObject(zrData.name_json);
		if (jsonData.Keys.Contains("name"))
		{
			teamName.SetLocalText(jsonData["name"].ToString());
		}
		else
		{
			teamName.SetLocalText("");
		}
		if (jsonData.Keys.Contains("desc"))
		{
			teamDesc.SetLocalText(jsonData["desc"].ToString());
		}
		else
		{
			teamDesc.SetLocalText("");
		}
	}

	internal void KickMate(int nIndex)
	{
		if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
		{
			return;
		}
		ZrData zrData = huashanView.mainPanel.myTeamInfos[selectedTeamIndex];
		new JsonData();
		JsonMapper.ToObject(zrData.zhenrong_json);
		List<NpcEntity> npcs = huashanView.mainPanel.myTeams[selectedTeamIndex];
		npcs.RemoveAt(nIndex);
		int zr_id = zrData.zr_id;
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
			if (npcs.Count > 0)
			{
				string[] array2 = HuaShanLunJianManager.ToJsonCombatTeamMember(npcs);
				Singleton<HuaShanLunJianManager>.Instance.UploadZr(array2, delegate
				{
					huashanView.GetDataFromServer(delegate
					{
						RefreshMates(selectedTeamIndex);
					});
				});
			}
			else
			{
				huashanView.GetDataFromServer(delegate
				{
					RefreshMates(selectedTeamIndex);
					RefreshDetails(selectedTeamIndex);
				});
			}
		});
	}
}
