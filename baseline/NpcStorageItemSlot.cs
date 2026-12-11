using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcStorageItemSlot : UIItemSlot
{
	public Image icon;

	public Image bg;

	public Image qualityI;

	public Image img_WeaponType;

	public TextMeshProUGUI _name;

	public TextMeshProUGUI level;

	public TextMeshProUGUI quality;

	public TextMeshProUGUI count;

	public GameObject go_Equiped;

	public Button btn_Cur;

	[SerializeField]
	private NpcItemDetail detail;

	private Item item;

	public ItemDetailView detailPanel;

	public NpcItemDetail npcItemDetail;

	protected override void Awake()
	{
		base.Awake();
		btn_Cur.onClick.AddListener(OnClickThis);
	}

	protected override void OnReset()
	{
		base.OnReset();
		item = GetItemData<Item>();
		if (item != null)
		{
			if (nIndex == 0)
			{
				detail.OnRefresh(item);
			}
			_name.SetLocalText(item.NameDesWithIntensify_NOS);
			level.SetLocalText(item.LevelDes_NOS);
			icon.sprite = item.Icon_NOS();
			if (qualityI != null)
			{
				qualityI.sprite = item.QualityIcon_NOS();
			}
			if (quality != null)
			{
				quality.SetLocalText(item.QualityDes_NOS);
			}
			Sprite sprite = item.WeaponTypeIcon_NOS();
			img_WeaponType.gameObject.SetActive(sprite != null);
			count.transform.parent.gameObject.SetActive(sprite == null);
			count.SetLocalText(item.Amount_NOS.ToString());
			if (sprite != null)
			{
				img_WeaponType.sprite = sprite;
			}
			go_Equiped.SetActive(item.IsEquiped_NOS);
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	private void OnClickThis()
	{
		OnClickItem();
		if (detailPanel != null)
		{
			detailPanel.ShowItem(item, notPlayer: true);
		}
		if (npcItemDetail != null)
		{
			npcItemDetail.OnRefresh(item);
		}
	}
}
