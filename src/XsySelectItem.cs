using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XsySelectItem : MonoBehaviour
{
	[SerializeField]
	private XsySelectItemView m_view;

	[SerializeField]
	public Image m_select;

	[SerializeField]
	private Image m_icon;

	[SerializeField]
	private Image m_quality;

	[SerializeField]
	private Image m_type;

	[SerializeField]
	private TextMeshProUGUI m_name;

	[SerializeField]
	private TextMeshProUGUI m_count;

	[SerializeField]
	private TextMeshProUGUI m_ratio;

	[SerializeField]
	private Button m_button;

	public Item m_item;

	public int m_group;

	private void Awake()
	{
		m_select.enabled = false;
		m_button.onClick.AddListener(OnSelect);
		m_ratio.gameObject.SetActive(value: false);
	}

	public void SetRatio(int value)
	{
		m_ratio.gameObject.SetActive(value: true);
		m_ratio.SetLocalText($"{value}%");
	}

	public void OnRefresh(Item item)
	{
		m_item = item;
		m_ratio.gameObject.SetActive(value: false);
		m_icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_item.Proto_NOS().icon);
		m_quality.sprite = Tools.GetIconByQua(m_item.m_Quality);
		if (m_item.IsEquip_NOS)
		{
			m_type.sprite = m_item.WeaponTypeIcon_NOS();
		}
		else
		{
			m_type.sprite = m_item.ItemTypeIcon_NOS();
		}
		m_name.SetLocalText(m_item.NameDesWithIntensify_NOS + "(" + m_item.LevelDes_NOS + ")");
		m_count.SetLocalText($"x {m_item.Amount_NOS}");
	}

	public void OnSelect()
	{
		m_view.OnItemClick(m_item);
		m_select.enabled = true;
	}
}
