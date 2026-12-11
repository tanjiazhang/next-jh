using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class SetInfoPanel : MonoBehaviour
{
	[SerializeField]
	private TitleGrid _LeftTitleGrid;

	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private Button btn_Create;

	[SerializeField]
	private Button btn_Edit;

	[SerializeField]
	private TextMeshProUGUI link;

	[SerializeField]
	private Button btn_Del;

	[SerializeField]
	private SetDataInfoPrefab _Prefab;

	[SerializeField]
	private RectTransform _Content;

	[SerializeField]
	private RectTransform _PoolRoot;

	[SerializeField]
	private TMP_Text text;

	public TitleListGrid titleGrid;

	public Button btn_look;

	private Queue<SetDataInfoPrefab> _Queue = new Queue<SetDataInfoPrefab>();

	private UIItemData FirstData;

	private UIItemData editorData;

	public TitleChildPrefab selectedSlot;

	public UIItemData RightSelectData { get; set; }

	private void Awake()
	{
		_Prefab.gameObject.SetActive(value: false);
		btn_Back.onClick.AddListener(OnClickBack);
		btn_Create.onClick.AddListener(OnCreateClick);
		btn_Edit.onClick.AddListener(OnClickEdit);
		link.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			Application.OpenURL("https://www.yworks.com/products/yed/download#download");
		};
		btn_Del.onClick.AddListener(OnClickDel);
		btn_look.onClick.AddListener(MonoSingleton<ModelView>.Instance.LookScene);
	}

	public void OnPool()
	{
		for (int num = _Content.childCount - 1; num >= 0; num--)
		{
			SetDataInfoPrefab component = _Content.GetChild(num).GetComponent<SetDataInfoPrefab>();
			component.gameObject.SetActive(value: false);
			OnEnQueueItem(component);
		}
	}

	public void OnEnQueueItem(SetDataInfoPrefab prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(_PoolRoot, worldPositionStays: false);
		_Queue.Enqueue(prefab);
	}

	public SetDataInfoPrefab OnDeQueueItem()
	{
		return _Queue.Dequeue();
	}

	private SetDataInfoPrefab CreatePrefab()
	{
		GameObject gameObject = ((_Queue.Count == 0) ? UnityEngine.Object.Instantiate(_Prefab.gameObject, _Content) : OnDeQueueItem().gameObject);
		gameObject.gameObject.SetActive(value: true);
		gameObject.transform.SetParent(_Content);
		return gameObject.GetComponent<SetDataInfoPrefab>();
	}

	public void OnInit(UIItemData data)
	{
		btn_Edit.SetActivate(MonoSingleton<ModelView>.Instance._DataType == ModelSetType.YedScript);
		link.SetActivate(MonoSingleton<ModelView>.Instance._DataType == ModelSetType.YedScript);
		btn_Create.SetActivate(MonoSingleton<ModelView>.Instance._DataType == ModelSetType.Dialogue || MonoSingleton<ModelView>.Instance._DataType == ModelSetType.Shop || MonoSingleton<ModelView>.Instance._DataType == ModelSetType.LootItem || MonoSingleton<ModelView>.Instance._DataType == ModelSetType.Quest || MonoSingleton<ModelView>.Instance._DataType == ModelSetType.WordEntryItem || MonoSingleton<ModelView>.Instance._DataType == ModelSetType.YedScript);
		btn_Create.GetComponentInChildren<TMP_Text>().text = LocalString.modadd;
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Dialogue:
			text.SetLocalText(LocalString.modtalkgroup + (data as Dialoguelist).groupId);
			break;
		case ModelSetType.Shop:
			text.SetLocalText(LocalString.modshopgroup + (data as ShopProto).groupId);
			break;
		case ModelSetType.Npc:
			text.SetLocalText(LocalString.modnpcgroup + (data as NpcPrototype).id);
			break;
		case ModelSetType.LootItem:
			text.SetLocalText(LocalString.modlootgroup + (data as LootItem).groupId);
			break;
		case ModelSetType.WordEntryItem:
			text.SetLocalText(LocalString.modwordgroup + (data as WordEntry).groupId);
			break;
		case ModelSetType.Quest:
			text.SetLocalText(LocalString.modtaskgroup + (data as QuestPrototype).Id);
			break;
		case ModelSetType.Item:
			text.SetLocalText(LocalString.moditemgroup + (data as ItemPrototype).itemId);
			break;
		case ModelSetType.YedScript:
			text.SetLocalText(LocalString.modscriptgroup + (data as YedScript).m_nScriptId);
			break;
		case ModelSetType.AreaTrigger:
			text.SetLocalText(LocalString.modtriggergroup + data.GetId());
			break;
		}
		editorData = data;
		RefreshTitleList();
		RefreshLeftList();
	}

	public void RefreshTitleList()
	{
		List<UIItemData> list = new List<UIItemData>();
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
		{
			for (int i = 0; i < Singleton<DataMgr>.Instance.BeginQuestLine.Count; i++)
			{
				list.Add(Singleton<DataMgr>.Instance.BeginQuestLine[i]);
			}
			break;
		}
		case ModelSetType.Dialogue:
			foreach (KeyValuePair<long, List<Dialoguelist>> mTemplateGroup in Dialoguelist.mTemplateGroupList)
			{
				if (mTemplateGroup.Value.Count > 0)
				{
					list.Add(mTemplateGroup.Value[0]);
				}
			}
			break;
		case ModelSetType.Npc:
			foreach (KeyValuePair<long, NpcPrototype> mTemplate in NpcPrototype.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate.Value))
				{
					list.Add(mTemplate.Value);
				}
			}
			break;
		case ModelSetType.Item:
			foreach (KeyValuePair<long, ItemPrototype> mTemplate2 in ItemPrototype.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate2.Value))
				{
					list.Add(mTemplate2.Value);
				}
			}
			break;
		case ModelSetType.YedScript:
			foreach (KeyValuePair<long, YedScript> mTemplate3 in YedScript.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate3.Value))
				{
					list.Add(mTemplate3.Value);
				}
			}
			break;
		case ModelSetType.Shop:
			foreach (KeyValuePair<long, ShopProtoGroup> mTemplateGroup2 in ShopProto.mTemplateGroupList)
			{
				if (mTemplateGroup2.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup2.Value.list[0]);
				}
			}
			break;
		case ModelSetType.LootItem:
			foreach (KeyValuePair<long, LootItemGroup> mTemplateGroup3 in LootItem.mTemplateGroupList)
			{
				if (mTemplateGroup3.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup3.Value.list[0]);
				}
			}
			break;
		case ModelSetType.WordEntryItem:
			foreach (KeyValuePair<long, WordEntryGroup> mTemplateGroup4 in WordEntry.mTemplateGroupList)
			{
				if (mTemplateGroup4.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup4.Value.list[0]);
				}
			}
			break;
		case ModelSetType.AreaTrigger:
			foreach (KeyValuePair<long, Areatrigger> mTemplate4 in Areatrigger.mTemplateList)
			{
				list.Add(mTemplate4.Value);
			}
			break;
		}
		List<UIItemData> list2 = ((IEnumerable<UIItemData>)list).Select((Func<UIItemData, UIItemData>)((UIItemData e) => new TitleListAdapterModle(e))).ToList();
		list2.Add(new UIItemData());
		titleGrid.DataProvider = list2;
	}

	public void RefreshLeftList()
	{
		_LeftTitleGrid.Refresh(editorData);
		if (_LeftTitleGrid.DataProvider.Count > 0)
		{
			FirstData = _LeftTitleGrid.DataProvider[0];
		}
	}

	public void RefreshContent()
	{
		MonoSingleton<ModelView>.Instance.RefreshRectTransform(_LeftTitleGrid.transform as RectTransform);
	}

	public void SetSelectedSlot(TitleChildPrefab slot)
	{
		if (!(selectedSlot == slot))
		{
			if (selectedSlot != null)
			{
				selectedSlot.SetSelected(_select: false);
			}
			selectedSlot = slot;
		}
	}

	public void RefreshRightData(TitleSlot _slot)
	{
		OnPool();
		if (_slot != null)
		{
			RefreshRightData(_slot.GetItemData<UIItemData>());
		}
		else
		{
			RefreshRightData((UIItemData)null);
		}
	}

	public void RefreshRightData(UIItemData _data)
	{
		OnPool();
		RightSelectData = _data;
		if (_data != null)
		{
			CreatePrefab().OnInit(LocalString.baseinfo, _data);
		}
		MonoSingleton<ModelView>.Instance.RefreshRectTransform(_Content);
	}

	private void OnClickEdit()
	{
		string strScriptFileName = (FirstData as YedScript).m_strScriptFileName;
		if (!string.IsNullOrEmpty(strScriptFileName))
		{
			YedScript.OpenFile(strScriptFileName);
		}
	}

	public void OnCreateClick()
	{
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			if (RightSelectData != null && RightSelectData == _LeftTitleGrid.DataProvider[_LeftTitleGrid.DataProvider.Count - 1])
			{
				Singleton<DataMgr>.Instance.CreateQuestPrototype(RightSelectData as QuestPrototype);
			}
			break;
		case ModelSetType.Dialogue:
			Dialoguelist.CreatePrototype((FirstData as Dialoguelist).groupId);
			break;
		case ModelSetType.Shop:
			ShopProto.CreatePrototype((FirstData as ShopProto).groupId);
			break;
		case ModelSetType.LootItem:
			LootItem.CreatePrototype((FirstData as LootItem).groupId);
			break;
		case ModelSetType.WordEntryItem:
			WordEntry.CreatePrototype((FirstData as WordEntry).groupId);
			break;
		case ModelSetType.YedScript:
			YedScript.CreatePrototype();
			break;
		}
		RefreshLeftList();
	}

	public void OnClickBack()
	{
		MonoSingleton<ModelView>.Instance.BackTitlePanel();
	}

	public void OnClickDel()
	{
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				QuestPrototype quest = RightSelectData as QuestPrototype;
				if (quest != null)
				{
					QuestPrototype.mTemplateList.TryGetValue(quest.preQuestId, out var value);
					QuestPrototype.mTemplateList.TryGetValue(quest.next_quest_id, out var value2);
					if (value != null)
					{
						value.next_quest_id = value2?.Id ?? 0;
					}
					if (value2 != null)
					{
						value2.preQuestId = value?.Id ?? 0;
					}
					QuestPrototype.mTemplateList.Remove(quest.Id);
					quest = Singleton<DataMgr>.Instance.BeginQuestLine.Find((QuestPrototype q) => q.Id == quest.Id);
					Singleton<DataMgr>.Instance.BeginQuestLine.Remove(quest);
					if (value == null && value2 == null)
					{
						OnClickBack();
					}
					else
					{
						RefreshLeftList();
					}
				}
				else
				{
					ConditionPrototype conditionPrototype = RightSelectData as ConditionPrototype;
					ConditionPrototype.mTemplateList.Remove(conditionPrototype.id);
					if (ConditionPrototype.QuestConditionProtoGroups.ContainsKey(conditionPrototype.groupid))
					{
						ConditionPrototype.QuestConditionProtoGroups[conditionPrototype.groupid].Remove(conditionPrototype);
					}
					RefreshLeftList();
				}
			});
			break;
		case ModelSetType.Dialogue:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				Dialoguelist dialoguelist = RightSelectData as Dialoguelist;
				Dialoguelist.mTemplateList.Remove(dialoguelist.id);
				if (Dialoguelist.mTemplateGroupList.TryGetValue(dialoguelist.groupId, out var value))
				{
					value.Remove(dialoguelist);
					if (value.Count == 0)
					{
						OnClickBack();
						return;
					}
				}
				RefreshLeftList();
			});
			break;
		case ModelSetType.Npc:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				NpcPrototype npcPrototype = RightSelectData as NpcPrototype;
				NpcPrototype.mTemplateList.Remove(npcPrototype.id);
				OnClickBack();
			});
			break;
		case ModelSetType.Shop:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				ShopProto shopProto = RightSelectData as ShopProto;
				ShopProto.mTemplateList.Remove(shopProto.id);
				if (ShopProto.mTemplateGroupList.TryGetValue(shopProto.groupId, out var value))
				{
					value.list.Remove(shopProto);
					if (value.list.Count == 0)
					{
						OnClickBack();
						return;
					}
				}
				RefreshLeftList();
			});
			break;
		case ModelSetType.LootItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				LootItem lootItem = RightSelectData as LootItem;
				LootItem.mTemplateList.Remove(lootItem.id);
				if (LootItem.mTemplateGroupList.TryGetValue(lootItem.groupId, out var value))
				{
					value.list.Remove(lootItem);
					if (value.list.Count == 0)
					{
						OnClickBack();
						return;
					}
				}
				RefreshLeftList();
			});
			break;
		case ModelSetType.WordEntryItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				WordEntry wordEntry = RightSelectData as WordEntry;
				WordEntry.mTemplateList.Remove(wordEntry.id);
				if (WordEntry.mTemplateGroupList.TryGetValue(wordEntry.groupId, out var value))
				{
					value.list.Remove(wordEntry);
					if (value.list.Count == 0)
					{
						OnClickBack();
						return;
					}
				}
				RefreshLeftList();
			});
			break;
		case ModelSetType.YedScript:
			TipForm.Instance.MessageBox.OpenBox(LocalString.delete, delegate
			{
				YedScript yedScript = RightSelectData as YedScript;
				yedScript.RemoveFile();
				YedScript.mTemplateList.Remove(yedScript.GetId());
				OnClickBack();
			});
			break;
		case ModelSetType.Item:
			break;
		}
	}
}
