using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiNaXianNpcPrefab : MonoBehaviour
{
	public MenPaiNaXianPanel m_Panel;

	[SerializeField]
	private Image m_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	public Button btn;

	[SerializeField]
	private Image img_Selected;

	[SerializeField]
	private TextMeshProUGUI txt_Attri;

	[SerializeField]
	private TextMeshProUGUI txt_AttriTitle;

	public bool isTargetNpc;

	public long guid;

	public bool isSelect => m_Panel.IsSelect(guid);

	public NpcEntity m_NpcEntity => WorldManager.Instance.GetEntity(guid) as NpcEntity;

	private void Awake()
	{
		img_Selected.SetActivate(active: false);
	}

	public void OnInit(long _guid, bool _isTargetNpc)
	{
		guid = _guid;
		isTargetNpc = _isTargetNpc;
		OnRefresh();
	}

	public void UnSelect()
	{
		m_Panel.UnSelectNpc(isTargetNpc);
		OnRefresh();
	}

	public void OnClick()
	{
		m_Panel.OnSelectNpc(guid, isTargetNpc);
		OnRefresh();
	}

	public void OnRefresh()
	{
		m_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, m_NpcEntity.GetHeadIcon().ToString());
		txt_Name.SetLocalText(m_NpcEntity.GetNpcName());
		img_Selected.SetActivate(isSelect);
		if (m_Panel.isActiveAndEnabled)
		{
			txt_AttriTitle.SetLocalText(LocalString.renge);
			txt_Attri.SetLocalText($"{m_NpcEntity.m_AttriManager.GetRenGeAttri() / 24}");
		}
		else
		{
			MenPaiAttriType faZhanQuestType = MenPaiView.Instance.FaZhanQuestType;
			txt_AttriTitle.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)faZhanQuestType]);
			txt_Attri.SetLocalText($"{m_NpcEntity.m_AttriManager.GetMenPaiAttri(faZhanQuestType) / 60}");
		}
	}

	public void OnSelected()
	{
		img_Selected.SetActivate(isSelect);
	}
}
