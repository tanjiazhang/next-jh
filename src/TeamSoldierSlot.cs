using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class TeamSoldierSlot : MonoBehaviour
{
	private bool m_IsActive;

	public Button btn;

	public MenPaiEntity m_MenPai;

	public long m_MainNpcId;

	public bool IsActive => m_IsActive;

	private void Awake()
	{
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(OnSlotClick);
	}

	public void InitSlot(MenPaiEntity menPai, long mainNpcId, bool interactable = true)
	{
		base.gameObject.SetActive(value: true);
		m_MenPai = menPai;
		m_MainNpcId = mainNpcId;
		base.transform.Find("Select").SetActivate(active: false);
		ColorUtility.TryParseHtmlString(MapAreaShiLiPrototype.GetColor(m_MenPai.MainMenPaiId), out var color);
		base.transform.Find("Frame").GetComponent<Image>().color = color;
		if (WorldManager.Instance.GetEntity(m_MainNpcId) is NpcEntity npcEntity)
		{
			base.transform.Find("mask").Find("icon").GetComponent<Image>()
				.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
		}
		base.transform.SetAsLastSibling();
		m_IsActive = true;
		btn.interactable = interactable;
	}

	private void OnSlotClick()
	{
		GetComponentInParent<WarInfoPanel>()?.SelectSlot(this);
		OnSelected();
	}

	public void OnSelected()
	{
		base.transform.Find("Select").SetActivate(active: true);
	}

	public void UnSelected()
	{
		base.transform.Find("Select").SetActivate(active: false);
	}

	public void HideSlot()
	{
		m_IsActive = false;
		m_MenPai = null;
		m_MainNpcId = -1L;
		UnSelected();
		base.gameObject.SetActive(value: false);
	}
}
