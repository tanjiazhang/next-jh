using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagItemUI : MonoBehaviour
{
	[SerializeField]
	private GameObject go_Select;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Amount;

	[SerializeField]
	private TextMeshProUGUI txt_Level;

	[SerializeField]
	private TextMeshProUGUI txt_Quality;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_Quality;

	[SerializeField]
	private Image img_weaponTypeIcon;

	[SerializeField]
	private GameObject go_Equip;

	[SerializeField]
	private Button btn_This;

	public Item item;

	[SerializeField]
	private bool useNewUI;

	private BagRegulator parent;

	public Button Button => btn_This;

	public bool Selected { get; set; }

	public bool SetSelect
	{
		set
		{
			if (go_Select != null)
			{
				go_Select.SetActive(value);
			}
		}
	}

	private void Awake()
	{
		if (parent == null)
		{
			parent = GetComponentInParent<BagRegulator>();
		}
		if (go_Select == null)
		{
			go_Select = base.transform.FindChildGameObjectRecursively("Select");
		}
		if (txt_Name == null)
		{
			txt_Name = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
		}
		if (txt_Amount == null)
		{
			txt_Amount = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("amount");
		}
		if (img_weaponTypeIcon == null)
		{
			img_weaponTypeIcon = base.transform.GetChildComponentRecursively<Image>("type");
		}
		if (img_Quality == null)
		{
			img_Quality = base.transform.GetChildComponentRecursively<Image>("quality");
		}
		if (img_Icon == null)
		{
			img_Icon = base.transform.GetChildComponentRecursively<Image>("icon");
		}
		if (go_Equip == null)
		{
			go_Equip = base.transform.FindChildGameObjectRecursively("equip");
		}
		if (go_Select != null)
		{
			go_Select.SetActive(value: false);
		}
		if (btn_This == null)
		{
			btn_This = GetComponent<Button>();
		}
		btn_This.onClick.RemoveListener(OnClicked);
		btn_This.onClick.AddListener(OnClicked);
	}

	private void OnDisable()
	{
	}

	public void Refresh(UIItemData data)
	{
		if (data == null)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		base.gameObject.SetActive(value: true);
		item = data as Item;
		if (go_Select != null)
		{
			Selected = item == parent.selectedItem;
			go_Select.SetActive(Selected);
		}
		if (txt_Name != null)
		{
			if (useNewUI)
			{
				txt_Name.SetLocalText($"{item.NameDesWithIntensify_NOS}  ({item.LevelDes_NOS})");
			}
			else
			{
				txt_Name.SetLocalText(item.NameDesWithIntensify_NOS);
			}
		}
		if (txt_Amount != null)
		{
			txt_Amount.SetLocalText(item.Amount_NOS.ToString());
		}
		if (txt_Level != null)
		{
			txt_Level.SetLocalText(item.LevelDes_NOS);
		}
		if (txt_Quality != null)
		{
			txt_Quality.SetLocalText(item.QualityDes_NOS);
		}
		if (img_Icon != null)
		{
			img_Icon.sprite = item.Icon_NOS();
		}
		if (img_Quality != null)
		{
			if (txt_Quality != null)
			{
				txt_Quality.gameObject.SetActive(value: false);
			}
			if (!useNewUI)
			{
				img_Quality.sprite = item.QualityIcon_NOS();
			}
			else
			{
				img_Quality.sprite = item.IconBGNotEquip_NOS();
			}
		}
		Sprite sprite = item.WeaponTypeIcon_NOS();
		if (txt_Amount != null && !useNewUI)
		{
			txt_Amount.transform.parent.gameObject.SetActive(sprite == null);
		}
		if (img_weaponTypeIcon != null)
		{
			img_weaponTypeIcon.gameObject.SetActive(sprite != null);
			if (sprite != null)
			{
				img_weaponTypeIcon.sprite = sprite;
			}
		}
		if (go_Equip != null)
		{
			go_Equip.SetActive(item.IsEquiped_NOS);
		}
	}

	private void OnClicked()
	{
		AudioController.Play("jiemian_dianji");
		if (useNewUI && parent != null)
		{
			parent.OnItemClicked(item);
		}
		else
		{
			BagRegulator.Instance?.OnItemClicked(item);
		}
		SetSelect = Selected;
	}
}
