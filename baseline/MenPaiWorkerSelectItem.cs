using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiWorkerSelectItem : MonoBehaviour
{
	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_JobTitle;

	[SerializeField]
	private Image img_Select;

	private long m_NpcId;

	private MenPaiWorkerSelectPanel BasePanel;

	private NpcEntity m_Npc;

	public NpcEntity Npc
	{
		get
		{
			if (m_Npc == null || m_Npc.guid != m_NpcId)
			{
				m_Npc = WorldManager.Instance.GetEntity(m_NpcId) as NpcEntity;
			}
			return m_Npc;
		}
	}

	public long NpcId => m_NpcId;

	public MenPaiWorkType WorkType { get; private set; }

	private void Awake()
	{
		btn_Self.onClick.AddListener(OnButtonSelfClick);
	}

	public void InitItem()
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiWorkerSelectPanel>();
		}
	}

	public void RefreshItem(long npcId)
	{
		m_NpcId = npcId;
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, Npc.GetHeadIcon().ToString());
		txt_Name.SetLocalText(Npc.GetNpcName());
		img_Select.SetActivate(active: false);
		RefreshJobTitle();
	}

	public void RefreshJobTitle()
	{
		txt_JobTitle.SetActivate(BasePanel.ShowJobTitle);
		if (BasePanel.ShowJobTitle)
		{
			WorkType = MenPaiView.MenPaiEntity.GetNpcWorkType(m_NpcId);
			string text = string.Empty;
			if (WorkType != MenPaiWorkType.未分配)
			{
				text = LocalStringArray.menpaiWorkTypes[(int)WorkType];
			}
			txt_JobTitle.SetLocalText(text);
		}
	}

	private void OnButtonSelfClick()
	{
		BasePanel.OnItemClick(this);
	}

	public void ChangeItemSelectState(bool isSelect)
	{
		img_Select.SetActivate(isSelect);
	}
}
