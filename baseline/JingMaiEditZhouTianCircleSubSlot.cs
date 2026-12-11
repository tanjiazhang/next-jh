using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiEditZhouTianCircleSubSlot : UIItemSlot
{
	public JingMaiEditZhouTianCircleSubItemData itemData;

	public Image icon;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiEditZhouTianCircleSubItemData>();
		if (itemData == null)
		{
			return;
		}
		JingMai_node_pos infoById = JingMai_node_pos.GetInfoById(itemData.nodeGroupId);
		string text = "";
		switch ((JingMaiType)infoById.jingmaiType)
		{
		case JingMaiType.JMT_RenMai:
			text = "renmai_";
			break;
		case JingMaiType.JMT_DuMai:
			text = "dumai_";
			break;
		case JingMaiType.JMT_DaiMai:
			text = "daimai_";
			break;
		case JingMaiType.JMT_ChongMai:
			text = "chongmai_";
			break;
		case JingMaiType.JMT_YangWei:
			text = "yangwei_";
			break;
		case JingMaiType.JMT_YinWei:
			text = "yinwei_";
			break;
		case JingMaiType.JMT_YangQiao:
			text = "yangqiao_";
			break;
		case JingMaiType.JMT_YinQiao:
			text = "yinqiao_";
			break;
		}
		JingMai_node_pos infoById2 = JingMai_node_pos.GetInfoById(itemData.nodeGroupId);
		if (infoById2 == null)
		{
			return;
		}
		Tile tileBySerialNum = NormalGridMap.Instance.GetTileBySerialNum(new Vector2Int(infoById2.tileX, infoById2.tileY));
		if (tileBySerialNum == null)
		{
			return;
		}
		bool flag = false;
		Tile clickTile = WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.clickTile;
		List<Vector2Int> zhouTianContainClickTile = WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.GetZhouTianContainClickTile();
		if (zhouTianContainClickTile.Count > 0)
		{
			if (zhouTianContainClickTile.Contains(tileBySerialNum.tileSerialNum))
			{
				flag = true;
			}
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.pathSphereTile.Contains(tileBySerialNum))
		{
			flag = true;
		}
		if (clickTile != null && clickTile.tileSerialNum == tileBySerialNum.tileSerialNum)
		{
			flag = true;
		}
		if (flag)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, text + infoById.nodeType + "_liang");
		}
		else
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, text + infoById.nodeType + "_hui");
		}
	}
}
