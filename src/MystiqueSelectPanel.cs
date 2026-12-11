using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MystiqueSelectPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_Title;

	[SerializeField]
	private Button maskBtn;

	[SerializeField]
	private UIItemGrid grid1;

	public UIItemGrid grid2;

	public TextMeshProUGUI title;

	public TextMeshProUGUI title2;

	public TextMeshProUGUI text;

	public TextMeshProUGUI text2;

	public GameObject bgGo;

	public GameObject citiaoItemPrefab;

	public Button btn_Select;

	public Action<long> OnChooseItemCallBack;

	public bool isOpen;

	private MystiqueItemSlot slot;

	private void Awake()
	{
		isOpen = false;
		citiaoItemPrefab.SetActivate(active: false);
		btn_Select.onClick.AddListener(OnClickSelect);
	}

	private void Start()
	{
	}

	public void OpenPanel(List<UIItemData> mystiques, bool isMiShu)
	{
		txt_Title.SetLocalText(isMiShu ? LocalString.mishuselect : LocalString.mifaselect);
		base.gameObject.SetActivate(active: true);
		isOpen = true;
		bgGo.SetActivate(active: false);
		grid1.AutoSelect = true;
		grid1.DataProvider = mystiques;
		OnChooseItemCallBack = null;
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
		isOpen = false;
	}

	public void OnChooseItem(MystiqueItemSlot item)
	{
		slot = item;
	}

	private void OnClickSelect()
	{
		if (OnChooseItemCallBack != null)
		{
			OnChooseItemCallBack(slot.itemData.itemid);
		}
		Close();
	}

	public void RefreshDetails(Mystique info)
	{
		if (info == null)
		{
			return;
		}
		Mystique.MystiqueType type = (Mystique.MystiqueType)info.type;
		new List<UIItemData>();
		this.text.transform.parent.SetActivate(active: false);
		grid2.transform.parent.parent.SetActivate(active: false);
		switch (type)
		{
		case Mystique.MystiqueType.Mishu:
			title.SetLocalText(LocalString.mishutip);
			this.text.transform.parent.SetActivate(active: true);
			title2.SetLocalText(LocalString.mishueffect);
			break;
		case Mystique.MystiqueType.Mifa:
		{
			title2.SetLocalText("");
			title.SetLocalText(LocalString.mifatip);
			this.text.transform.parent.SetActivate(active: true);
			grid2.transform.parent.parent.SetActivate(active: true);
			int[] array = Mystique.ParseMifaEffect(info);
			List<WordEntryItem> list = new List<WordEntryItem>();
			if (array.Length != 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					WordEntry wordEntry = WordEntry.GetWordEntry(array[i]);
					if (wordEntry != null)
					{
						WordEntryItem item = new WordEntryItem(array[i], UnityEngine.Random.Range(wordEntry.min, wordEntry.max + 1));
						list.Add(item);
					}
				}
			}
			grid2.DataProvider = ((IEnumerable<WordEntryItem>)list).Select((Func<WordEntryItem, UIItemData>)((WordEntryItem e) => e)).ToList();
			break;
		}
		case Mystique.MystiqueType.TG_TeJi:
			title.SetLocalText(LocalString.tejitip);
			this.text.transform.parent.SetActivate(active: true);
			break;
		}
		switch (type)
		{
		case Mystique.MystiqueType.Mishu:
		case Mystique.MystiqueType.Mifa:
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.AppendFormat(LocalString.usedto, LocalStringArray.livingTypeDes[info.subtype.ToString()]);
			if (info.type == 1)
			{
				stringBuilder.Clear();
				stringBuilder.Append(Stringlang.GetStr(info.des));
				StringBuilder stringBuilder2 = new StringBuilder(128);
				Mystique info2 = Mystique.GetInfo(int.Parse(info.useEffect));
				Mystique.ParseMishuEffect(info2);
				string mishuEffectResultString = Mystique.GetMishuEffectResultString(info2);
				stringBuilder2.Append(mishuEffectResultString);
				text2.SetLocalText(stringBuilder2.ToString());
			}
			else if (info.type == 2)
			{
				text2.SetLocalText("");
				stringBuilder.Append("，" + Stringlang.GetStr(info.des));
				if (!string.IsNullOrEmpty(info.useEffect2) && int.TryParse(info.useEffect2, out var result))
				{
					string mishuEffectResultString2 = Mystique.GetMishuEffectResultString(Mystique.GetInfo(result));
					stringBuilder.Append(LocalString.andget + mishuEffectResultString2);
				}
			}
			string text = stringBuilder.ToString();
			if (FabricationView.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
			{
				text = text.Replace("{curjidian}", WorldManager.Instance.m_PlayerEntity.GetMystiqueEffectPoint(info.id).ToString());
				text = text.Replace("{maxjidian}", 5.ToString());
			}
			this.text.SetLocalText(text);
			break;
		}
		case Mystique.MystiqueType.TG_TeJi:
			this.text.SetLocalText(Stringlang.GetStr(info.des));
			break;
		}
		bgGo.SetActivate(active: true);
	}
}
