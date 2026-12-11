using SweetPotato;

public class ShopAdapter : UIItemGridOSA<ShopStoreViewItemModel, ShopHolder>
{
	public ShopViewNew shopViewNew;

	public void SetPiLiang(bool piliang)
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			shopStoreViewItemModel.m_PiLiang = piliang;
			if (piliang)
			{
				shopStoreViewItemModel.Selected = false;
				shopStoreViewItemModel.selectedNum = 0;
			}
		}
		RefreshAllVH();
	}

	public void SetAllSelect(bool all)
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			if (all)
			{
				shopStoreViewItemModel.Selected = true;
				shopStoreViewItemModel.selectedNum = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			else
			{
				shopStoreViewItemModel.Selected = false;
				shopStoreViewItemModel.selectedNum = 0;
			}
		}
		RefreshAllVH();
	}

	public void SetAllBookSelect()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			if (IsLearnt(shopStoreViewItemModel.m_Item))
			{
				shopStoreViewItemModel.Selected = true;
				shopStoreViewItemModel.selectedNum = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			else
			{
				shopStoreViewItemModel.Selected = false;
				shopStoreViewItemModel.selectedNum = 0;
			}
		}
		RefreshAllVH();
	}

	public void SetAllUnSelect()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			shopStoreViewItemModel.Selected = false;
			shopStoreViewItemModel.selectedNum = 0;
		}
		RefreshAllVH();
	}

	public new void RefreshAllVH()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopHolder cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(i);
			ShopStoreViewItemModel model = base.Data[i];
			cellViewsHolderIfVisible?.UpdateFromModel(model);
		}
	}

	private bool IsLearnt(Item item)
	{
		if (item == null)
		{
			return false;
		}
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

	public void SetCanvasOrder()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			_ = base.Data[i];
			ForceUpdateViewsHolderIfVisible(i);
		}
	}
}
