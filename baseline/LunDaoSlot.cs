using SweetPotato;
using UnityEngine;

public class LunDaoSlot : MonoBehaviour
{
	[SerializeField]
	private LunDaoMainView mainView;

	[SerializeField]
	public LunDaoSetView setView;

	public int slotID;

	public Item prop_item;

	public LunDaoCard card;

	public bool isSelect;

	private void Awake()
	{
		card = GetComponent<LunDaoCard>();
	}

	public void Refresh()
	{
		if (prop_item != null)
		{
			_ = new string[0];
			_ = new string[0];
			string[] array;
			if (prop_item.m_pProtoId > 68005)
			{
				array = prop_item.Proto_NOS().miscvalue3.Split("|");
				prop_item.Proto_NOS().miscvalue1.Split('|');
				prop_item.Proto_NOS().miscvalue2.Split('|');
			}
			else
			{
				array = prop_item.m_cardInfo.Split("|");
				prop_item.m_cardSkill1.Split('|');
				prop_item.m_cardSkill2.Split('|');
			}
			int itemMiscvalue2Int = Tools.GetItemMiscvalue2Int(array[0]);
			WorldManager.Instance.GetEntity(itemMiscvalue2Int);
			card.OnInit(prop_item);
			card.SetMaskState(isSelect, close: false, CardColor.ConfigSelect);
		}
	}
}
