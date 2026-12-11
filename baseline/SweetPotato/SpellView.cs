using System;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class SpellView : Form
{
	public UIItemGrid m_uiItemGrid;

	public static KeyCode[] keyCodes = new KeyCode[6]
	{
		KeyCode.Alpha1,
		KeyCode.Alpha2,
		KeyCode.Alpha3,
		KeyCode.Alpha4,
		KeyCode.Alpha5,
		KeyCode.Alpha6
	};

	public Text[] keys;

	private SpellItemSlot[] spellSlots;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void Update()
	{
		base.Update();
		for (int i = 0; i < spellSlots.Length; i++)
		{
			if (Input.GetKeyDown(keyCodes[i]))
			{
				if (spellSlots[i] == null || spellSlots[i].itemData == null)
				{
					break;
				}
				m_uiItemGrid._OnSelect(spellSlots[i]);
			}
		}
	}

	private void OnSkillSelect(UIItemSlot selected)
	{
		if (selected != null)
		{
			SpellItemSlot spellItemSlot = selected as SpellItemSlot;
			if (!(spellItemSlot == null) && spellItemSlot.itemData != null)
			{
				spellItemSlot.ClickSkill();
			}
		}
	}

	[Obsolete]
	public void ChooseFirst()
	{
		_ = (bool)PlayerController.Instance;
	}
}
