using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiQuestInfoPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_QuestType;

	[SerializeField]
	private TextMeshProUGUI txt_NpcName;

	[SerializeField]
	private TextMeshProUGUI txt_SelfShiLiName;

	[SerializeField]
	private TextMeshProUGUI txt_TargetShiLiName;

	[SerializeField]
	private TextMeshProUGUI txt_Duration;

	[SerializeField]
	private RectTransform rt_NaXian;

	[SerializeField]
	private TextMeshProUGUI txt_TargetNpc;

	[SerializeField]
	private Button btn_Operate;

	[SerializeField]
	private TextMeshProUGUI txt_OperateName;

	[SerializeField]
	private Button btn_Close;

	private MenPaiMainPanel BasePanel;

	private MenPaiQuest m_QuestData;

	private void Awake()
	{
		btn_Operate.onClick.AddListener(OnButtonOperateClick);
		btn_Close.onClick.AddListener(ClosePanel);
	}

	public void OpenPanel(MenPaiQuest data)
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiMainPanel>();
		}
		base.gameObject.SetActivate(active: true);
		m_QuestData = data;
		txt_QuestType.SetLocalText(LocalStringArray.menpaiQuestGroupTypes[m_QuestData.GetProtype().group]);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_QuestData.npcId) as NpcEntity;
		txt_NpcName.SetLocalText(npcEntity.GetNpcName());
		txt_SelfShiLiName.SetLocalText(npcEntity.GetMenPai().m_MenPaiProptype.name);
		string wU = LocalString.WU;
		bool flag = m_QuestData.GetProtype().group == 7;
		if (flag)
		{
			NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(m_QuestData.targetNpcId) as NpcEntity;
			txt_TargetNpc.SetLocalText(npcEntity2.GetNpcName());
			wU = npcEntity2.GetMenPai().m_MenPaiProptype.name;
		}
		txt_TargetShiLiName.SetLocalText(wU);
		rt_NaXian.SetActivate(flag);
		txt_Duration.SetLocalText(Tools.GetGameTimeDate(m_QuestData.initTime + (double)m_QuestData.finishTime));
		txt_OperateName.SetLocalText(m_QuestData.IsFinish() ? LocalString.complete : LocalString.quit);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private void OnButtonOperateClick()
	{
		if (m_QuestData.IsFinish())
		{
			m_QuestData.Finish();
		}
		else
		{
			m_QuestData.Over();
		}
		BasePanel.RefreshQuestInfo();
		ClosePanel();
	}
}
