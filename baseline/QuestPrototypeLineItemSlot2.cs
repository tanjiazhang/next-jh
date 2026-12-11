using System.Collections.Generic;
using Excalibur;
using ModSpace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestPrototypeLineItemSlot2 : UIModItemSlot
{
	public TextMeshProUGUI txt_Title;

	[HideInInspector]
	private TitleListAdapterModle _Data;

	public Button btn_Rename;

	[SerializeField]
	private Button btn_Del;

	public Image image;

	private new void Awake()
	{
		btn_Rename.onClick.AddListener(SetDataInfo);
		btn_Del.onClick.AddListener(DeleteData);
		image.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (nIndex == mItemGrid.DataProvider.Count - 1)
			{
				CreateData();
				MonoSingleton<ModelView>.Instance._SetView.RefreshTitleList();
			}
			else
			{
				bool flag = btn_Del.IsActive();
				btn_Del.SetActivate(!flag);
				btn_Rename.SetActivate(!flag);
			}
		};
	}

	private void CreateData()
	{
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			Singleton<DataMgr>.Instance.CreateQuestPrototype();
			break;
		case ModelSetType.Dialogue:
			Dialoguelist.CreateDialogueListGroup();
			break;
		case ModelSetType.Npc:
			NpcPrototype.CreateNpcPrototype();
			break;
		case ModelSetType.Shop:
			ShopProto.CreatePrototypeGroup();
			break;
		case ModelSetType.LootItem:
			ModSpace.LootItem.CreatePrototypeGroup();
			break;
		case ModelSetType.Item:
			ModSpace.ItemPrototype.CreatePrototype();
			break;
		case ModelSetType.WordEntryItem:
			WordEntry.CreatePrototypeGroup();
			break;
		case ModelSetType.YedScript:
			YedScript.CreatePrototype();
			break;
		case ModelSetType.AreaTrigger:
			Areatrigger.CreatePrototype();
			break;
		}
		Refresh();
	}

	public override void OnReset()
	{
		base.OnReset();
		_Data = GetItemData<TitleListAdapterModle>();
		Refresh();
	}

	private void Refresh()
	{
		btn_Rename.SetActivate(active: false);
		btn_Del.SetActivate(active: false);
		if (nIndex == mItemGrid.DataProvider.Count - 1)
		{
			txt_Title.SetLocalText("+");
		}
		else if (_Data._Data is ModSpace.QuestPrototype questPrototype)
		{
			txt_Title.SetLocalText(questPrototype.GetGroupName());
		}
		else
		{
			txt_Title.SetLocalText(_Data._Data.GetName());
		}
	}

	public void SetDataInfo()
	{
		(MonoSingleton<FormMgr>.Instance.CreateAndPushForm("InputStrPanel") as InputStrPanel).OnShow(LocalString.inputcontent, _Data._Data.GetName(), delegate
		{
		});
		Refresh();
	}

	public void DeleteData()
	{
		long id = _Data._Data.GetId();
		UIItemData data = _Data._Data;
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetask, delegate
			{
				ModSpace.QuestPrototype questProto = data as ModSpace.QuestPrototype;
				ModSpace.QuestPrototype item = Singleton<DataMgr>.Instance.BeginQuestLine.Find((ModSpace.QuestPrototype q) => q.Id == questProto.Id);
				Singleton<DataMgr>.Instance.BeginQuestLine.Remove(item);
				while (questProto != null)
				{
					_ = questProto.next_quest_id;
					ModSpace.QuestPrototype.mTemplateList.Remove(questProto.Id);
					ModSpace.QuestPrototype.mTemplateList.TryGetValue(id, out questProto);
				}
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.Dialogue:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetalk, delegate
			{
				if (Dialoguelist.mTemplateGroupList.TryGetValue(id, out var value))
				{
					foreach (Dialoguelist item2 in value)
					{
						Dialoguelist.mTemplateGroupList.Remove(item2.GetId());
					}
				}
				Dialoguelist.mTemplateGroupList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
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
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.Shop:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteshop, delegate
			{
				if (ShopProto.mTemplateGroupList.TryGetValue(id, out var value))
				{
					foreach (ShopProto item4 in value.list)
					{
						ShopProto.mTemplateGroupList.Remove(item4.GetId());
					}
				}
				ShopProto.mTemplateGroupList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.LootItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteloot, delegate
			{
				if (ModSpace.LootItem.mTemplateGroupList.TryGetValue(id, out var value))
				{
					foreach (ModSpace.LootItem item5 in value.list)
					{
						ModSpace.LootItem.mTemplateGroupList.Remove(item5.GetId());
					}
				}
				ModSpace.LootItem.mTemplateGroupList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.Item:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteitem, delegate
			{
				ModSpace.ItemPrototype.mTemplateList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.WordEntryItem:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deleteword, delegate
			{
				if (WordEntry.mTemplateGroupList.TryGetValue(id, out var value))
				{
					foreach (WordEntry item6 in value.list)
					{
						WordEntry.mTemplateGroupList.Remove(item6.GetId());
					}
				}
				WordEntry.mTemplateGroupList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.YedScript:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletescript, delegate
			{
				(data as YedScript).RemoveFile();
				YedScript.mTemplateList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		case ModelSetType.AreaTrigger:
			TipForm.Instance.MessageBox.OpenBox(LocalString.deletetrigger, delegate
			{
				Areatrigger.mTemplateList.Remove(id);
				MonoSingleton<ModelListView>.Instance.Refresh();
			});
			break;
		}
		MonoSingleton<ModelView>.Instance._ListView.Refresh();
		MonoSingleton<ModelView>.Instance._SetView.RefreshTitleList();
	}
}
