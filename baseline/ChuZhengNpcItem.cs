using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengNpcItem : MonoBehaviour
{
	[SerializeField]
	private ChuZhengNpcType m_SoldierType;

	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_BG;

	[SerializeField]
	private Image img_Title;

	[SerializeField]
	private Image img_Select;

	[SerializeField]
	private GameObject go_Info;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Realm;

	[SerializeField]
	private GameObject go_Add;

	private MenPaiChuZhengPanel BasePanel;

	private long m_NpcId;

	public ChuZhengNpcType SoldierType => m_SoldierType;

	public bool HasNpc => m_NpcId != 0;

	public long NpcId => m_NpcId;

	private void Awake()
	{
		BasePanel = GetComponentInParent<MenPaiChuZhengPanel>();
		img_Select.SetActivate(active: false);
		btn_Self.onClick.AddListener(OnButtonSelfClick);
		m_NpcId = 0L;
		RefreshInfoState();
	}

	public void SetInfo(long npcId)
	{
		if (m_NpcId != npcId)
		{
			m_NpcId = npcId;
			RefreshInfoState();
		}
	}

	public void ClearInfo()
	{
		m_NpcId = 0L;
		img_Select.SetActivate(active: false);
		RefreshInfoState();
	}

	private void RefreshInfoState()
	{
		bool flag = m_NpcId != 0;
		go_Add.SetActivate(!flag);
		go_Info.SetActivate(flag);
		float a = (flag ? 1f : 0.6f);
		img_Title.color = new Color(1f, 1f, 1f, a);
		img_BG.color = new Color(1f, 1f, 1f, a);
		if (flag)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_NpcId) as NpcEntity;
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			txt_Name.SetLocalText(npcEntity.GetNpcName());
			string text = LocalString.jingjieName_14;
			if (npcEntity.jingjieGangLevel > 0)
			{
				text = LocalStringArray.JingJieMiaoShu[npcEntity.jingjieGangLevel - 1];
			}
			txt_Realm.color = Tools.GetRealmColor(npcEntity.jingjieGangLevel);
			txt_Realm.SetLocalText(text);
		}
	}

	public void RefreshSelectState(bool isSelect)
	{
		img_Select.SetActivate(isSelect);
	}

	private void OnButtonSelfClick()
	{
		BasePanel.OnNpcItemClick(this);
	}
}
