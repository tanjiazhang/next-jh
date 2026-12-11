using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditMateSlot : UIItemSlot
{
	public RectTransform have;

	public RectTransform noHave;

	public Image icon;

	public Image level;

	public Image taolu;

	public TextMeshProUGUI nameText;

	public Button kickBtn;

	public Image line;

	public Image add;

	public HuaShanLunJianView huashanView;

	private MateData data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<MateData>();
		Refresh();
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
		kickBtn.onClick.RemoveAllListeners();
		kickBtn.onClick.AddListener(OnClickKick);
	}

	private void Refresh()
	{
		int num = ((huashanView.mainPanel.moshiDropdown.value == 0) ? 1 : 4);
		if (data.entity != null)
		{
			noHave.SetActivate(active: false);
			have.SetActivate(active: true);
			if (icon != null)
			{
				string iconName = ((data.entity.guid == 1) ? $"{-1}_{(data.entity as PlayerEntity).modelClothesId}" : data.entity.GetHeadIcon().ToString());
				Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
				icon.sprite = iconSprite;
			}
			TAOLU_TYPE curTaoluType = data.entity.m_SpellManager.curTaoluType;
			nameText.SetLocalText(data.entity.GetNpcName() ?? "");
			int index = Math.Clamp(data.entity.jingjieGangLevel, 0, huashanView.levels.Count - 1);
			level.sprite = huashanView.levels[index];
			taolu.sprite = huashanView.taolus2[Mathf.Clamp((int)curTaoluType, 0, huashanView.taolus2.Count - 1)];
		}
		else
		{
			noHave.SetActivate(active: true);
			have.SetActivate(active: false);
			add.SetActivate(nIndex < num);
			line.SetActivate(nIndex >= num);
		}
	}

	public void OnClickKick()
	{
		huashanView.editPanel.KickMate(nIndex);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		int num = ((huashanView.mainPanel.moshiDropdown.value == 0) ? 1 : 4);
		if (data.entity != null || nIndex < num)
		{
			huashanView.editPanel.OnMouseClick(nIndex);
		}
	}
}
