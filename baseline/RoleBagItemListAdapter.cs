using System.Collections.Generic;
using SweetPotato;
using SweetPotato.ExcaliburView.ExcaliburSystem.LearnViewNew;
using UnityEngine;

public class RoleBagItemListAdapter : UIItemGridOSA<RoleBagItemListModel, RoleBagItemListHolder>
{
	public RoleBag m_RoleBag;

	public List<Sprite> m_GouXuanSprite;

	public override void SetItems(List<RoleBagItemListModel> items)
	{
		int num = items?.Count ?? 0;
		if (num < 20)
		{
			for (int i = 0; i < 20 - num; i++)
			{
				items.Add(new RoleBagItemListModel
				{
					m_Item = null
				});
			}
		}
		base.Data.ResetItems(items);
	}

	public void SetAllIsNotNewAdd()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			RoleBagItemListModel roleBagItemListModel = base.Data[i];
			if (roleBagItemListModel.m_Item != null)
			{
				roleBagItemListModel.m_Item.isNewAdd = false;
			}
		}
	}

	public void SetPiLiang(bool piliang)
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			RoleBagItemListModel roleBagItemListModel = base.Data[i];
			if (roleBagItemListModel.m_Item != null && CanDiscard(roleBagItemListModel.m_Item))
			{
				roleBagItemListModel.m_PiLiang = piliang;
			}
			if (piliang)
			{
				roleBagItemListModel.Selected = false;
			}
		}
		RefreshAllVH();
	}

	public void SetAllSelect(bool all)
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			RoleBagItemListModel roleBagItemListModel = base.Data[i];
			bool flag = roleBagItemListModel.m_Item != null && CanDiscard(roleBagItemListModel.m_Item);
			if (all && flag)
			{
				roleBagItemListModel.Selected = true;
			}
			else
			{
				roleBagItemListModel.Selected = false;
			}
		}
		RefreshAllVH();
	}

	public void SetAllSelectBook()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			RoleBagItemListModel roleBagItemListModel = base.Data[i];
			if (roleBagItemListModel.m_Item != null && IsLearnt(roleBagItemListModel.m_Item))
			{
				roleBagItemListModel.Selected = true;
			}
			else
			{
				roleBagItemListModel.Selected = false;
			}
		}
		RefreshAllVH();
	}

	private bool CanDiscard(Item item)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro.type == 1 && item.IsEquiped_NOS)
		{
			return false;
		}
		return itemPro.type != 2;
	}

	private bool IsLearnt(Item item)
	{
		if ((item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 7) || (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 21) || (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 8))
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null)
			{
				if (LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount() != null && LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount().ContainsKey(item.m_pProtoId))
				{
					return true;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId))
			{
				return true;
			}
		}
		else if (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 15)
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null && LearnViewNew.Instance.npcEntity.m_MiJiMgr != null)
			{
				if (LearnViewNew.Instance.npcEntity.m_MiJiMgr.HaveMiJi(item.m_pProtoId))
				{
					return true;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.HaveMiJi(item.m_pProtoId))
			{
				return true;
			}
		}
		else if (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 20)
		{
			int.TryParse(item.Proto_NOS().miscvalue1, out var result);
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null && LearnViewNew.Instance.npcEntity.m_SpellManager != null)
			{
				if (LearnViewNew.Instance.npcEntity.m_SpellManager.IsLearntSpell(result))
				{
					return true;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(result))
			{
				return true;
			}
		}
		if (Tools.IsStrAvailable(item.Proto_NOS().miscvalue2) && (long)item.Proto_NOS().type == 4 && (long)item.Proto_NOS().subType == 17)
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			int item2 = int.Parse(item.Proto_NOS().miscvalue2);
			if (playerEntity.GetMystiques() != null && playerEntity.GetMystiques().Contains(item2))
			{
				return true;
			}
		}
		return false;
	}
}
