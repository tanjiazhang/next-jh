using Excalibur;
using TMPro;
using UnityEngine.UI;

namespace ModSpace;

public class ModelEntryButtonSlot : UIModItemSlot
{
	public TMP_Text text;

	public Button button;

	public ModelEntryButtonData data;

	protected override void Awake()
	{
		base.Awake();
		button.onClick.AddListener(OnClickItem);
	}

	public override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ModelEntryButtonData>();
		switch (data.modelSetType)
		{
		case ModelSetType.Shop:
			text.SetLocalText(LocalString.modshop);
			break;
		case ModelSetType.Item:
			text.SetLocalText(LocalString.moditem);
			break;
		case ModelSetType.Npc:
			text.SetLocalText(LocalString.modnpc);
			break;
		case ModelSetType.LootItem:
			text.SetLocalText(LocalString.modloot);
			break;
		case ModelSetType.WordEntryItem:
			text.SetLocalText(LocalString.modword);
			break;
		case ModelSetType.Quest:
			text.SetLocalText(LocalString.modtask);
			break;
		case ModelSetType.Dialogue:
			text.SetLocalText(LocalString.modtalk);
			break;
		case ModelSetType.YedScript:
			text.SetLocalText(LocalString.modscript);
			break;
		case ModelSetType.AreaTrigger:
			text.SetLocalText(LocalString.modtrigger);
			break;
		}
	}

	public override void OnClickItem()
	{
		MonoSingleton<ModelView>.Instance.EnterGroupPanel(ModelViewType.Title, data.modelSetType);
	}
}
