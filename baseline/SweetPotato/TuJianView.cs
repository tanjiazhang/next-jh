using System;
using Excalibur;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class TuJianView : MonoBehaviour
{
	public JiangHuView m_JiangHuView;

	public Transform _TuJianDetail;

	public Transform enhanceScrollView;

	public UIItemGrid gridEnhance;

	public Transform _RoleInfo;

	public Text roleName;

	public Text roleGang;

	public Text roleDesc;

	public Text roleHaogan;

	public void OnOpen()
	{
		UIItemGrid uIItemGrid = gridEnhance;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnSlotSelect));
		_TuJianDetail.gameObject.SetActive(value: false);
		_RoleInfo.gameObject.SetActive(value: false);
		OnClickTuJian();
	}

	public void OnClose()
	{
		UIItemGrid uIItemGrid = gridEnhance;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnSlotSelect));
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}

	public void OnClickTuJian()
	{
	}

	public void OnUpdateTuJian()
	{
	}

	private void OnSlotSelect(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		TuJianEnhanceItemData itemData = selected.GetItemData<TuJianEnhanceItemData>();
		if (itemData == null || !(WorldManager.Instance.GetEntity(itemData.guid) is NpcEntity npcEntity))
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(itemData.guid))
		{
			roleName.GetComponent<Text>().text = WorldManager.Instance.m_PlayerEntity.m_name;
			roleGang.text = Singleton<SectSystem>.Instance.GetEntitySectName(itemData.guid);
			roleDesc.text = "";
		}
		else
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(itemData.guid);
			if (infoById == null)
			{
				return;
			}
			roleName.GetComponent<Text>().text = NpcPrototype.GetNameStr(infoById.id);
			roleGang.text = Singleton<SectSystem>.Instance.GetEntitySectName(infoById.id);
			roleDesc.text = DataManager.GetStringLangById(npcEntity.introduceid);
		}
		_RoleInfo.gameObject.SetActive(value: true);
	}
}
