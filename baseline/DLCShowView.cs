using System.Collections.Generic;
using Steamworks;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using rail;

public class DLCShowView : Form
{
	public Transform dlcParent;

	public Image dlcImg;

	public TextMeshProUGUI txt_had;

	public Button btnClose;

	private int num = 10;

	public GameObject dlcPrefab;

	public Button Btn_Open;

	public DLCShowViewItemListAdapter Adapter;

	public Sprite[] btn_sprites_open;

	public Sprite[] sprites_have;

	public Sprite[] sprites_open;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI descText;

	private DLCShowViewItemHolder m_selected;

	protected override void Awake()
	{
		base.Awake();
		btnClose.onClick.AddListener(Close);
		Btn_Open.onClick.AddListener(OpenOrCloseDlc);
	}

	protected override void Start()
	{
		base.Start();
		dlcPrefab.SetActivate(active: false);
		CheckDlc();
		SetOpen(m_selected);
	}

	public void CheckDlc()
	{
		if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			CheckWegameDlc();
		}
		else if (AppGame.Instance.m_IsSteamTest)
		{
			CheckStreamDlc();
		}
		else if (AppGame.Instance.m_IsHey)
		{
			CheckHeyDlc();
		}
	}

	private void CheckWegameDlc()
	{
		List<DLCShowViewItemModel> list = new List<DLCShowViewItemModel>();
		foreach (KeyValuePair<int, DLC_Data> mTemplate in DLC_Data.mTemplateList)
		{
			if (mTemplate.Value.dlctype == 0)
			{
				DLCShowViewItemModel dLCShowViewItemModel = new DLCShowViewItemModel();
				dLCShowViewItemModel.dlcid = uint.Parse(mTemplate.Value.dlcId);
				dLCShowViewItemModel.isHad = CheckIsHave(mTemplate.Value.dlcId);
				long.TryParse(mTemplate.Value.desc, out var result);
				dLCShowViewItemModel.content = Stringlang.GetStr(result);
				dLCShowViewItemModel.name = Stringlang.GetStr(mTemplate.Value.dlcName);
				dLCShowViewItemModel.sprite = mTemplate.Value.sprite_bg;
				dLCShowViewItemModel.isUsed = dLCShowViewItemModel.isHad;
				list.Add(dLCShowViewItemModel);
			}
		}
		Adapter.SetData(list);
	}

	private void CheckStreamDlc()
	{
		List<DLCShowViewItemModel> list = new List<DLCShowViewItemModel>();
		foreach (KeyValuePair<int, DLC_Data> mTemplate in DLC_Data.mTemplateList)
		{
			if (mTemplate.Value.dlctype == 1)
			{
				DLCShowViewItemModel dLCShowViewItemModel = new DLCShowViewItemModel();
				dLCShowViewItemModel.dlcid = uint.Parse(mTemplate.Value.dlcId);
				if (SteamManager.Initialized)
				{
					dLCShowViewItemModel.isHad = CheckIsHave(mTemplate.Value.dlcId);
				}
				else
				{
					dLCShowViewItemModel.isHad = true;
				}
				long.TryParse(mTemplate.Value.desc, out var result);
				dLCShowViewItemModel.content = Stringlang.GetStr(result);
				dLCShowViewItemModel.name = Stringlang.GetStr(mTemplate.Value.dlcName);
				dLCShowViewItemModel.sprite = mTemplate.Value.sprite_bg;
				dLCShowViewItemModel.isUsed = dLCShowViewItemModel.isHad;
				list.Add(dLCShowViewItemModel);
			}
		}
		Adapter.SetData(list);
	}

	private void CheckHeyDlc()
	{
		List<DLCShowViewItemModel> list = new List<DLCShowViewItemModel>();
		foreach (KeyValuePair<int, DLC_Data> mTemplate in DLC_Data.mTemplateList)
		{
			if (mTemplate.Value.dlctype == 8)
			{
				DLCShowViewItemModel dLCShowViewItemModel = new DLCShowViewItemModel();
				dLCShowViewItemModel.dlcid = uint.Parse(mTemplate.Value.dlcId);
				dLCShowViewItemModel.isHad = CheckIsHave(mTemplate.Value.dlcId);
				long.TryParse(mTemplate.Value.desc, out var result);
				dLCShowViewItemModel.content = Stringlang.GetStr(result);
				dLCShowViewItemModel.name = Stringlang.GetStr(mTemplate.Value.dlcName);
				dLCShowViewItemModel.sprite = mTemplate.Value.sprite_bg;
				dLCShowViewItemModel.isUsed = dLCShowViewItemModel.isHad;
				list.Add(dLCShowViewItemModel);
			}
		}
	}

	private void CheckFreeDlc()
	{
		List<DLCShowViewItemModel> list = new List<DLCShowViewItemModel>();
		foreach (KeyValuePair<int, DLC_Data> mTemplate in DLC_Data.mTemplateList)
		{
			if (mTemplate.Value.dlctype == 1)
			{
				DLCShowViewItemModel dLCShowViewItemModel = new DLCShowViewItemModel();
				dLCShowViewItemModel.dlcid = uint.Parse(mTemplate.Value.dlcId);
				dLCShowViewItemModel.isHad = true;
				dLCShowViewItemModel.isUsed = dLCShowViewItemModel.isHad;
				long.TryParse(mTemplate.Value.desc, out var result);
				dLCShowViewItemModel.content = Stringlang.GetStr(result);
				dLCShowViewItemModel.name = Stringlang.GetStr(mTemplate.Value.dlcName);
				dLCShowViewItemModel.sprite = mTemplate.Value.sprite_bg;
				list.Add(dLCShowViewItemModel);
			}
		}
		Adapter.SetData(list);
	}

	public bool CheckIsHave(string dlcid)
	{
		if (!Tools.IsStrAvailable(dlcid))
		{
			return true;
		}
		if (AppGame.Instance.m_IsWegame)
		{
			bool result = WeGame_IsOwnedDlc(int.Parse(dlcid));
			WeGame_IsDlcInstalled(int.Parse(dlcid));
			return result;
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			return SteamApps.BIsDlcInstalled((AppId_t)uint.Parse(dlcid));
		}
		_ = AppGame.Instance.m_IsHey;
		return false;
	}

	public bool WeGame_IsOwnedDlc(int wegameDlcId)
	{
		RailDlcID railDlcID = new RailDlcID();
		railDlcID.id_ = (ulong)wegameDlcId;
		if (rail_api.RailFactory().RailDlcHelper().IsOwnedDlc(railDlcID))
		{
			return true;
		}
		return false;
	}

	public bool WeGame_IsDlcInstalled(int wegameDlcId)
	{
		RailDlcID railDlcID = new RailDlcID();
		railDlcID.id_ = (ulong)wegameDlcId;
		if (rail_api.RailFactory().RailDlcHelper().IsDlcInstalled(railDlcID))
		{
			return true;
		}
		return false;
	}

	private void OpenOrCloseDlc()
	{
		if (m_selected == null)
		{
			return;
		}
		m_selected.Data.isUsed = !m_selected.Data.isUsed;
		if (m_selected.Data.isUsed)
		{
			if (!GameSaving.Instance.openDlcs.Contains(m_selected.Data.dlcid.ToString()))
			{
				GameSaving.Instance.openDlcs.Add(m_selected.Data.dlcid.ToString());
			}
		}
		else if (GameSaving.Instance.openDlcs.Contains(m_selected.Data.dlcid.ToString()))
		{
			GameSaving.Instance.openDlcs.Remove(m_selected.Data.dlcid.ToString());
		}
		GameSaving.Instance.SaveLocalFile();
		m_selected.UpdateFromModel(m_selected.Data);
	}

	public void SetOpen(DLCShowViewItemHolder holder)
	{
	}

	public void ShowDetails(DLCShowViewItemModel model)
	{
		nameText.SetLocalText(model.name);
		descText.SetLocalText(model.content);
	}

	private void ShowDefault()
	{
		if (dlcParent.childCount > 0)
		{
			dlcParent.GetChild(0).GetOrAddComponent<PointerInOutClickComponnet>();
		}
	}

	private void ShowDlcs()
	{
		for (int i = 0; i < num; i++)
		{
			GameObject obj = Object.Instantiate(dlcPrefab, dlcParent);
			obj.SetActivate(active: true);
			int index = i;
			obj.GetOrAddComponent<Button>().onClick.AddListener(delegate
			{
				OnClickDlc(index);
			});
			obj.transform.Find("Image").GetComponent<Image>();
			obj.transform.Find("name").GetComponent<TextMeshProUGUI>();
			Transform child = obj.transform.Find("had");
			obj.transform.Find("select");
			child.GetOrAddComponent<Button>().onClick.AddListener(delegate
			{
			});
		}
	}

	private void OnPointerClick(PointerEventData eventData)
	{
	}

	private void OnClickDlc(int index)
	{
		txt_had.SetLocalText(LocalString.noevenown);
	}

	public override void Close()
	{
		base.Close();
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
	}
}
