using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ShowDbDataForm : Form
{
	public InputGroupType _Type;

	[SerializeField]
	private Button btn_Sure;

	[SerializeField]
	private Button btn_Hide;

	[SerializeField]
	private ReflectListObjectGrid _Grid;

	[SerializeField]
	private DataShowAdapter _Adapter;

	public bool _Single;

	public List<UIItemData> _SelectList = new List<UIItemData>();

	public Action<UIItemData> CallBack;

	[SerializeField]
	private TMP_InputField _TMP_InputField;

	public List<UIItemData> dataList = new List<UIItemData>();

	public bool isMode = true;

	[SerializeField]
	private Toggle _Toggle;

	[SerializeField]
	private Color[] textColor;

	[SerializeField]
	private TextMeshProUGUI[] textArray;

	public long modBeginId;

	private new void Awake()
	{
		btn_Hide.onClick.AddListener(OnHide);
		btn_Sure.onClick.AddListener(OnSure);
		_TMP_InputField.onValueChanged.AddListener(InpuFeildChance);
		_Toggle.onValueChanged.AddListener(ToggleChance);
	}

	public void OnShow()
	{
		base.gameObject.SetActive(value: true);
	}

	private void Refresh()
	{
		List<DataShowAdapterModle> list = dataList.Select((UIItemData e) => new DataShowAdapterModle(e)).ToList();
		if (_TMP_InputField.text != "")
		{
			string str = _TMP_InputField.text;
			list = list.Where((DataShowAdapterModle e) => e._Data.GetName().Contains(str) || e._Data.GetId().ToString().Contains(str)).ToList();
		}
		_Adapter.SetItems(list);
	}

	public bool CheckId(long id)
	{
		if (!isMode)
		{
			return id < modBeginId;
		}
		return id >= modBeginId;
	}

	public void Init(InputGroupType type, List<UIItemData> _dataList, Action<UIItemData> callback, bool Single)
	{
		dataList = _dataList;
		CallBack = callback;
		_SelectList.Clear();
		_Type = type;
		_Single = Single;
		Refresh();
	}

	public void Init(InputGroupType _type, Action<UIItemData> callback = null)
	{
		dataList.Clear();
		switch (_type)
		{
		case InputGroupType.StringLang:
			_Single = false;
			dataList = ((IEnumerable<KeyValuePair<long, Stringlang>>)Stringlang.mTemplateList).Select((Func<KeyValuePair<long, Stringlang>, UIItemData>)((KeyValuePair<long, Stringlang> e) => e.Value)).ToList();
			modBeginId = 1300000000L;
			break;
		case InputGroupType.QuestionPreGroup:
			dataList = ((IEnumerable<QuestPrototype>)Singleton<DataMgr>.Instance.EndQuests[0].Values).Select((Func<QuestPrototype, UIItemData>)((QuestPrototype e) => e)).ToList();
			modBeginId = 10000000L;
			break;
		case InputGroupType.QuestionNextGroup:
			dataList = ((IEnumerable<QuestPrototype>)Singleton<DataMgr>.Instance.BeginQuests[0].Values).Select((Func<QuestPrototype, UIItemData>)((QuestPrototype e) => e)).ToList();
			modBeginId = 10000000L;
			break;
		case InputGroupType.QuestionGroup:
			dataList = ((IEnumerable<KeyValuePair<long, QuestPrototype>>)QuestPrototype.mTemplateList).Select((Func<KeyValuePair<long, QuestPrototype>, UIItemData>)((KeyValuePair<long, QuestPrototype> e) => e.Value)).ToList();
			modBeginId = 10000000L;
			break;
		case InputGroupType.ItemGroup:
			dataList = ((IEnumerable<KeyValuePair<long, ItemPrototype>>)ItemPrototype.mTemplateList).Select((Func<KeyValuePair<long, ItemPrototype>, UIItemData>)((KeyValuePair<long, ItemPrototype> e) => e.Value)).ToList();
			modBeginId = 10000000L;
			break;
		case InputGroupType.NpcGroup:
			dataList = ((IEnumerable<KeyValuePair<long, NpcPrototype>>)NpcPrototype.mTemplateList).Select((Func<KeyValuePair<long, NpcPrototype>, UIItemData>)((KeyValuePair<long, NpcPrototype> e) => e.Value)).ToList();
			modBeginId = 1000000L;
			break;
		case InputGroupType.SpellProtoGroup:
			dataList = new List<UIItemData>();
			foreach (KeyValuePair<long, SpellPrototype> mTemplate in SpellPrototype.mTemplateList)
			{
				if (!Singleton<DataMgr>.Instance.IsModReserve(mTemplate.Value))
				{
					dataList.Add(mTemplate.Value);
				}
			}
			modBeginId = 50000000L;
			break;
		case InputGroupType.SpellEffectGroup:
			dataList = ((IEnumerable<KeyValuePair<long, SpellEffect>>)SpellEffect.mTemplateList).Select((Func<KeyValuePair<long, SpellEffect>, UIItemData>)((KeyValuePair<long, SpellEffect> e) => e.Value)).ToList();
			break;
		case InputGroupType.WordEntryTypeGroup:
			dataList = ((IEnumerable<KeyValuePair<int, WordEntryType>>)WordEntryType.mTemplateList).Select((Func<KeyValuePair<int, WordEntryType>, UIItemData>)((KeyValuePair<int, WordEntryType> e) => e.Value)).ToList();
			modBeginId = 300000000L;
			break;
		case InputGroupType.WordEntryGroup:
			dataList = ((IEnumerable<KeyValuePair<long, WordEntryGroup>>)WordEntry.mTemplateGroupList).Select((Func<KeyValuePair<long, WordEntryGroup>, UIItemData>)((KeyValuePair<long, WordEntryGroup> e) => e.Value)).ToList();
			modBeginId = 300000L;
			break;
		case InputGroupType.ShopGroupGroup:
			dataList = ((IEnumerable<KeyValuePair<long, ShopProtoGroup>>)ShopProto.mTemplateGroupList).Select((Func<KeyValuePair<long, ShopProtoGroup>, UIItemData>)((KeyValuePair<long, ShopProtoGroup> e) => e.Value)).ToList();
			modBeginId = 300000L;
			break;
		case InputGroupType.LootItemGroupGroup:
			dataList = ((IEnumerable<KeyValuePair<long, LootItemGroup>>)LootItem.mTemplateGroupList).Select((Func<KeyValuePair<long, LootItemGroup>, UIItemData>)((KeyValuePair<long, LootItemGroup> e) => e.Value)).ToList();
			modBeginId = 300000L;
			break;
		case InputGroupType.YedGroup:
			dataList = ((IEnumerable<KeyValuePair<long, YedScript>>)YedScript.mTemplateList).Select((Func<KeyValuePair<long, YedScript>, UIItemData>)((KeyValuePair<long, YedScript> e) => e.Value)).ToList();
			modBeginId = 10000000L;
			break;
		}
		dataList = dataList.Where((UIItemData e) => CheckId(e.GetId())).ToList();
		Init(_type, dataList, callback, Single: false);
	}

	public void OnHide()
	{
		Close();
	}

	public void OnDeselect(DBDataSlot _slot)
	{
		if (_SelectList.Contains(_slot._Data))
		{
			_SelectList.Remove(_slot._Data);
		}
	}

	public void OnSelect(DBDataSlot _slot)
	{
		if (_Single)
		{
			if (_SelectList.Count == 0)
			{
				_SelectList.Add(_slot._Data);
			}
			else if (!_SelectList.Contains(_slot._Data))
			{
				_SelectList[0] = _slot._Data;
			}
			else
			{
				_SelectList.Remove(_slot._Data);
			}
		}
		else if (!_SelectList.Contains(_slot._Data))
		{
			_SelectList.Add(_slot._Data);
		}
		else
		{
			_SelectList.Remove(_slot._Data);
		}
	}

	public bool IsSelected(DBDataSlot _slot)
	{
		return _SelectList.Contains(_slot._Data);
	}

	public void OnSure()
	{
		Close();
		if (CallBack != null && _SelectList.Count > 0)
		{
			CallBack(_SelectList[0]);
		}
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			SweetPotato.Tools.MsgBox(LocalString.inputillegle, null, confirmBtnOnly: true);
			_TMP_InputField.text = "";
		}
		else
		{
			Refresh();
		}
	}

	private void ToggleChance(bool value)
	{
		isMode = value;
		textArray[0].color = textColor[(!isMode) ? 1u : 0u];
		textArray[1].color = textColor[isMode ? 1 : 0];
		_SelectList.Clear();
		Init(_Type, CallBack);
	}
}
