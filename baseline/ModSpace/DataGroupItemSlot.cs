using System.Collections.Generic;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class DataGroupItemSlot : MonoBehaviour
{
	public TextMeshProUGUI txt_Title;

	[HideInInspector]
	private UIItemData _Data;

	public Button btn_Set;

	[SerializeField]
	private Button btn_Del;

	public Button btn_Rename;

	private void Awake()
	{
		btn_Set.onClick.AddListener(SetDataInfo);
		btn_Del.onClick.AddListener(DeleteData);
		btn_Rename.onClick.AddListener(Rename);
	}

	private void Rename()
	{
		InputStrPanel inputStrPanel = MonoSingleton<FormMgr>.Instance.CreateAndPushForm("InputStrPanel") as InputStrPanel;
		QuestPrototype quest = _Data as QuestPrototype;
		if (quest != null)
		{
			inputStrPanel.OnShow(LocalString.inputcontent, quest.GetGroupName(), delegate(string x)
			{
				quest.SetGroupName(x);
				Refresh();
			}, fromRename: true);
		}
		else
		{
			inputStrPanel.OnShow(LocalString.inputcontent, _Data.GetName(), delegate(string x)
			{
				_Data.SetName(x);
				Refresh();
			}, fromRename: true);
		}
	}

	public void Init(UIItemData _data)
	{
		_Data = _data;
		Refresh();
	}

	public void Refresh()
	{
		if (_Data is QuestPrototype questPrototype)
		{
			txt_Title.SetLocalText(questPrototype.GetGroupName());
		}
		else
		{
			txt_Title.SetLocalText(_Data.GetName());
		}
		btn_Rename.SetActivate(MonoSingleton<ModelView>.Instance._DataType != ModelSetType.YedScript);
	}

	public void SetDataInfo()
	{
		MonoSingleton<ModelView>.Instance.EnterSetDataPanel(_Data);
	}

	public void OnDelete()
	{
		MonoSingleton<ModelListView>.Instance.Refresh();
	}

	private void RefreshAfterDeleting()
	{
		MonoSingleton<ModelListView>.Instance.Refresh();
		MonoSingleton<ModelView>.Instance._ListView.Refresh();
	}

	public void DeleteData()
	{
		long id = _Data.GetId();
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetask, delegate
			{
				QuestPrototype questProto = _Data as QuestPrototype;
				QuestPrototype item = Singleton<DataMgr>.Instance.BeginQuestLine.Find((QuestPrototype q) => q.Id == questProto.Id);
				Singleton<DataMgr>.Instance.BeginQuestLine.Remove(item);
				while (questProto != null)
				{
					long next_quest_id = questProto.next_quest_id;
					QuestPrototype.mTemplateList.Remove(questProto.Id);
					QuestPrototype.mTemplateList.TryGetValue(next_quest_id, out questProto);
				}
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.Dialogue:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetalk, delegate
			{
				int groupId = (_Data as Dialoguelist).groupId;
				if (Dialoguelist.mTemplateGroupList.TryGetValue(groupId, out var value))
				{
					foreach (Dialoguelist item2 in value)
					{
						Dialoguelist.mTemplateList.Remove(item2.GetId());
					}
				}
				Dialoguelist.mTemplateGroupList.Remove(groupId);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.Npc:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletenpc, delegate
			{
				NpcPrototype.mTemplateList.Remove(id);
				NpcFight.mTemplateList.Remove(id);
				foreach (KeyValuePair<long, NpcAttriDynamic> mTemplate in NpcAttriDynamic.mTemplateList)
				{
					if (mTemplate.Value.npcProtoId == id)
					{
						NpcAttriDynamic.mTemplateList.Remove(mTemplate.Key);
						break;
					}
				}
				if (NpcInteract.mTemplateListOfKeyNpcId.TryGetValue(id, out var value))
				{
					foreach (NpcInteract item3 in value)
					{
						NpcInteract.mTemplateList.Remove(item3.id);
					}
				}
				NpcInteract.mTemplateListOfKeyNpcId.Remove(id);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.Shop:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteshop, delegate
			{
				long groupId = (_Data as ShopProto).groupId;
				if (ShopProto.mTemplateGroupList.TryGetValue(groupId, out var value))
				{
					foreach (ShopProto item4 in value.list)
					{
						ShopProto.mTemplateList.Remove(item4.GetId());
					}
				}
				ShopProto.mTemplateGroupList.Remove(groupId);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.LootItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteloot, delegate
			{
				long groupId = (_Data as LootItem).groupId;
				if (LootItem.mTemplateGroupList.TryGetValue(groupId, out var value))
				{
					foreach (LootItem item5 in value.list)
					{
						LootItem.mTemplateList.Remove(item5.GetId());
					}
				}
				LootItem.mTemplateGroupList.Remove(groupId);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.Item:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteitem, delegate
			{
				ItemPrototype.mTemplateList.Remove(id);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.WordEntryItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteitem, delegate
			{
				long groupId = (_Data as WordEntry).groupId;
				if (WordEntry.mTemplateGroupList.TryGetValue(groupId, out var value))
				{
					foreach (WordEntry item6 in value.list)
					{
						WordEntry.mTemplateList.Remove(item6.GetId());
					}
				}
				WordEntry.mTemplateGroupList.Remove(groupId);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.YedScript:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletescript, delegate
			{
				(_Data as YedScript).RemoveFile();
				YedScript.mTemplateList.Remove(id);
				RefreshAfterDeleting();
			});
			break;
		case ModelSetType.AreaTrigger:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetrigger, delegate
			{
				Areatrigger.mTemplateList.Remove(id);
				RefreshAfterDeleting();
			});
			break;
		}
	}
}
