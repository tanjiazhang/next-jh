using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SwitchMatePanel : MonoBehaviour
{
	public HuaShanLunJianView huashanView;

	public RectTransform content;

	public UIItemGrid mateGrid;

	public RectTransform prefab;

	public Image icon;

	public Image taolu;

	public TextMeshProUGUI nameText;

	public Image level;

	public RectTransform details;

	public RectTransform charactor;

	public Button btn_Close;

	public Button btn_Detail;

	public Button btn_Inline;

	private Dictionary<AttriType, TextMeshProUGUI> attriTextDic;

	private List<RectTransform> mates = new List<RectTransform>();

	public List<long> team = new List<long>();

	private NpcEntity npcEntity;

	private int selectedTeamIndex;

	private int selectedNpcIndex;

	private void Awake()
	{
		prefab.SetActivate(active: false);
		btn_Close.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
		});
		btn_Detail.onClick.AddListener(delegate
		{
			if (npcEntity != null)
			{
				Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npcEntity);
			}
		});
		btn_Inline.onClick.AddListener(delegate
		{
			OnClickInline();
		});
	}

	private void OnClickInline()
	{
		if (npcEntity == null)
		{
			Tools.ShowItemUsedPop(LocalString.nomate);
			return;
		}
		List<NpcEntity> npcs = new List<NpcEntity>();
		if (selectedTeamIndex >= huashanView.mainPanel.myTeamInfos.Count)
		{
			npcs.Add(npcEntity);
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				return;
			}
			string[] array = HuaShanLunJianManager.ToJsonCombatTeamMember(npcs);
			Singleton<HuaShanLunJianManager>.Instance.UploadZr(array, delegate
			{
				Tools.ShowItemUsedPop(LocalString.createteamsuccess);
				base.gameObject.SetActivate(active: false);
				huashanView.GetDataFromServer(delegate
				{
					huashanView.Submit(delegate
					{
						huashanView.editPanel.RefreshMates(selectedTeamIndex);
						huashanView.editPanel.RefreshDetails(selectedTeamIndex);
					});
				});
			});
			return;
		}
		ZrData zrData = huashanView.mainPanel.myTeamInfos[selectedTeamIndex];
		JsonMapper.ToObject(zrData.zhenrong_json);
		npcs = huashanView.mainPanel.myTeams[selectedTeamIndex];
		int num = -1;
		for (int num2 = 0; num2 < npcs.Count; num2++)
		{
			if (npcs[num2].guid == npcEntity.guid)
			{
				num = num2;
				break;
			}
		}
		if (num != -1)
		{
			Tools.ShowItemUsedPop(LocalString.npcinteam);
			return;
		}
		if (selectedNpcIndex < npcs.Count)
		{
			npcs[selectedNpcIndex] = npcEntity;
		}
		else
		{
			npcs.Add(npcEntity);
		}
		int zr_id = zrData.zr_id;
		string json = zrData.name_json;
		long num3 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text = zr_id.ToString() + num3 + "digua";
		if (Debuger.EnableLog)
		{
			Debuger.Log(text);
		}
		string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(text);
		string[] array2 = new string[3]
		{
			$"zr_id={zr_id}",
			$"time={num3}",
			"code=" + text2
		};
		Singleton<HuaShanLunJianManager>.Instance.DeleteZr(array2, delegate
		{
			huashanView.mainPanel.myTeamInfos.Remove(zrData);
			huashanView.mainPanel.RefreshLeft(2);
			string[] array3 = HuaShanLunJianManager.ToJsonCombatTeamMember(npcs);
			Singleton<HuaShanLunJianManager>.Instance.UploadZr(array3, delegate
			{
				base.gameObject.SetActivate(active: false);
				huashanView.GetDataFromServer(delegate
				{
					zrData = huashanView.mainPanel.myTeamInfos[selectedTeamIndex];
					zr_id = zrData.zr_id;
					long num4 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
					string text3 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(zr_id + json + num4 + "digua");
					string[] array4 = new string[4]
					{
						$"zr_id={zr_id}",
						"name_json=" + json,
						$"time={num4}",
						"code=" + text3
					};
					Singleton<HuaShanLunJianManager>.Instance.UpdateZr(array4, delegate
					{
						huashanView.GetDataFromServer(delegate
						{
							huashanView.editPanel.RefreshMates(selectedTeamIndex);
							huashanView.editPanel.RefreshDetails(selectedTeamIndex);
						});
					});
				});
			});
		});
	}

	public void Open(int selectedTeamIndex, int selectedNpcIndex)
	{
		base.gameObject.SetActivate(active: true);
		this.selectedTeamIndex = selectedTeamIndex;
		this.selectedNpcIndex = selectedNpcIndex;
		if (attriTextDic == null)
		{
			attriTextDic = new Dictionary<AttriType, TextMeshProUGUI>();
			for (int i = 0; i < 95; i++)
			{
				TextMeshProUGUI childComponentRecursively = details.GetChildComponentRecursively<TextMeshProUGUI>(i.ToString());
				if (childComponentRecursively != null)
				{
					attriTextDic.Add((AttriType)i, childComponentRecursively);
				}
			}
		}
		team = TeamManager.Instance.GetAllPlayerTeam();
		if (team == null)
		{
			team = new List<long>();
		}
		team.Add(1L);
		List<UIItemData> list = new List<UIItemData>();
		if (team != null)
		{
			details.SetActivate(active: true);
			charactor.SetActivate(active: true);
			foreach (long item in team)
			{
				_ = item;
				list.Add(new UIItemData());
			}
			mateGrid.AutoSelect = true;
			mateGrid.DataProvider = list;
		}
		else
		{
			npcEntity = null;
			details.SetActivate(active: false);
			charactor.SetActivate(active: false);
		}
	}

	private void Update()
	{
		if (WorldManager.Instance.IsClickEscape())
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
		}
	}

	private void OnMouseClick(PointerEventData data)
	{
		for (int i = 0; i < mates.Count; i++)
		{
			mates[i].FindChildCustom<Image>("select").SetActivate(active: false);
		}
		data.pointerClick.transform.FindChildCustom<Image>("select").SetActivate(active: true);
	}

	public void RefreshNpcInfo(NpcEntity npc)
	{
		npcEntity = npc;
		string iconName = ((npc.guid == 1) ? $"{-1}_{(npc as PlayerEntity).modelClothesId}" : npc.GetHeadIcon().ToString());
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		icon.sprite = iconSprite;
		nameText.SetLocalText(npc.GetNpcName());
		taolu.sprite = huashanView.taolus[Mathf.Clamp((int)npc.m_SpellManager.curTaoluType, 0, huashanView.taolus.Count - 1)];
		int index = Math.Clamp(npc.jingjieGangLevel, 0, huashanView.levels.Count - 1);
		level.sprite = huashanView.levels[index];
		foreach (KeyValuePair<AttriType, TextMeshProUGUI> item in attriTextDic)
		{
			AttriType key = item.Key;
			RefreshProp(attriTextDic[key], key, npc);
		}
	}

	private void RefreshProp(TextMeshProUGUI text, AttriType type, NpcEntity entity)
	{
		switch (type)
		{
		case AttriType.FieldHp:
			text.SetLocalText($"{entity.m_AttriManager.GetAttriResult(type)}/{entity.m_AttriManager.GetAttriResult(AttriType.HpMax)}");
			break;
		case AttriType.FieldMp:
			text.SetLocalText($"{entity.m_AttriManager.GetAttriResult(type)}/{entity.m_AttriManager.GetAttriResult(AttriType.MpMax)}");
			break;
		default:
			text.SetLocalText($"{((entity.m_AttriManager.GetAttriResult(type) >= 0) ? entity.m_AttriManager.GetAttriResult(type) : 0)}");
			break;
		}
	}

	private void RefreshContent(RectTransform parent, RectTransform child, int num, List<RectTransform> list)
	{
		int count = list.Count;
		if (count > num)
		{
			for (int i = num; i < count; i++)
			{
				list[i].SetActivate(active: false);
			}
			return;
		}
		for (int j = count; j < num; j++)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(child, parent);
			rectTransform.SetActivate(active: true);
			list.Add(rectTransform);
		}
	}
}
