using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiQuestPrefab : MonoBehaviour
{
	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Type;

	[SerializeField]
	private TextMeshProUGUI txt_Duration;

	[SerializeField]
	private Image img_Finish;

	[SerializeField]
	private Image img_Selected;

	private MenPaiMainPanel BasePanel;

	public MenPaiQuest QuestData { get; private set; }

	private void Awake()
	{
		btn_Self.onClick.AddListener(OnButtonSelfClick);
	}

	public void InitItem()
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiMainPanel>();
		}
	}

	public void RefreshItem(MenPaiQuest data)
	{
		QuestData = data;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(QuestData.npcId) as NpcEntity;
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
		txt_Name.SetLocalText(npcEntity.GetNpcName());
		string text = LocalStringArray.menpaiQuestGroupTypes[QuestData.GetProtype().group];
		if (QuestData.GetProtype().group == 8)
		{
			text += LocalStringArray.menpaiAttriTypes[QuestData.GetProtype().type];
		}
		txt_Type.SetLocalText(text);
		txt_Duration.SetLocalText(string.Format(LocalString.afterdays1, Tools.GetGameTimeDay(QuestData.finishTime)));
		img_Finish.SetActivate(QuestData.IsFinish());
		img_Selected.SetActivate(BasePanel.SelectQuest == QuestData);
	}

	public void ChangeSelectState(bool isSelect)
	{
		img_Selected.SetActivate(isSelect);
	}

	public void OnButtonSelfClick()
	{
		BasePanel.OnQuestItemClick(this);
	}
}
