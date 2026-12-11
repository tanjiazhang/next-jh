using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiWorkerItem : MonoBehaviour
{
	[SerializeField]
	public MenPaiWorkType type;

	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private GameObject go_Icon;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_WorkType;

	[SerializeField]
	private Image img_Select;

	private long m_NpcId = -1L;

	private MenPaiWorkerPanel BasePanel;

	public MenPaiWorkType ItemType => type;

	public bool HasNpc => m_NpcId > 0;

	public long NpcId => m_NpcId;

	public Vector3 IconPos => img_Icon.transform.position;

	private void Awake()
	{
		btn_Self.onClick.AddListener(OnButtonClick);
	}

	public void InitItem(MenPaiWorkType itemType = MenPaiWorkType.未分配)
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiWorkerPanel>();
		}
		ChangeSelectState(isSelect: false);
		if (itemType != MenPaiWorkType.未分配)
		{
			type = itemType;
		}
		if (!MenPaiEntity.IsSingleJob(type))
		{
			txt_WorkType.SetActivate(active: false);
		}
		else
		{
			txt_WorkType.SetLocalText(LocalStringArray.menpaiWorkTypes[(int)type]);
		}
		go_Icon.SetActivate(active: false);
		txt_Name.SetLocalText(string.Empty);
		if (type == MenPaiWorkType.掌门)
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			go_Icon.SetActivate(active: true);
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, playerEntity.guid.ToString());
			txt_Name.SetLocalText(playerEntity.GetNpcName());
			btn_Self.interactable = false;
		}
	}

	public void RefreshItem(long npcId, bool clearSelectState = false)
	{
		if (clearSelectState)
		{
			ChangeSelectState(isSelect: false);
		}
		if (m_NpcId != npcId)
		{
			m_NpcId = npcId;
			go_Icon.SetActivate(HasNpc);
			string text = string.Empty;
			if (HasNpc)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_NpcId) as NpcEntity;
				img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
				text = npcEntity.GetNpcName();
			}
			txt_Name.SetLocalText(text);
		}
	}

	public void ResetItem()
	{
		m_NpcId = -1L;
		ChangeSelectState(isSelect: false);
		go_Icon.SetActivate(active: false);
		txt_Name.SetLocalText(string.Empty);
	}

	public void ChangeSelectState(bool isSelect)
	{
		img_Select.SetActivate(isSelect);
	}

	private void OnButtonClick()
	{
		BasePanel.OnSelectItemClick(this);
	}
}
