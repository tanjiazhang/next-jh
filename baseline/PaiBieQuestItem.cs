using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PaiBieQuestItem : Form
{
	public Toggle mToggle;

	public TextMeshProUGUI mQuestTitle;

	public TextMeshProUGUI mQuestBriefIntro;

	public Image mPaiBieImage;

	public TextMeshProUGUI mPaiBieName;

	private XuanShangQuest _questData;

	public Color mPaiBieOneNameColor;

	public Color mPaiBieTwoNameColor;

	public Color mRandomNameColor;

	public Sprite mPaiBieOneImage;

	public Sprite mPaiBieTwoImage;

	public Image mFinished;

	protected override void Start()
	{
		if (mToggle != null)
		{
			mToggle.onValueChanged.AddListener(delegate
			{
				OnToggleValueChanged(mToggle);
			});
		}
	}

	private new void OnEnable()
	{
	}

	public void SetData(XuanShangQuest questData)
	{
		if (questData == null)
		{
			Clear();
			return;
		}
		_questData = questData;
		if (mQuestTitle != null)
		{
			mQuestTitle.SetLocalText(Stringlang.GetStr(questData.Prototype.name));
		}
		if (mQuestBriefIntro != null)
		{
			DataManager.m_ReplaceNStr = questData.m_CommonTargetCount.ToString();
			mQuestBriefIntro.SetLocalText(DataManager.ParseString(null, questData.Prototype.GetDes(), null, questData));
			DataManager.m_ReplaceNStr = "";
		}
		MenPaiPaiBie value;
		bool flag = MenPaiPaiBie.m_MenPaiPaiBieTable.TryGetValue(questData.m_PaiBieId, out value);
		if (mPaiBieName != null)
		{
			mPaiBieName.SetLocalText(flag ? Stringlang.GetStr(value.name) : LocalString.random2);
			mPaiBieName.color = ((!flag) ? mRandomNameColor : ((value.paiBie == 1) ? mPaiBieOneNameColor : mPaiBieTwoNameColor));
		}
		if (mPaiBieImage != null)
		{
			mPaiBieImage.gameObject.SetActive(flag);
			if (flag)
			{
				mPaiBieImage.sprite = ((value.paiBie == 1) ? mPaiBieOneImage : mPaiBieTwoImage);
			}
		}
		if (mToggle != null)
		{
			bool flag2 = questData.m_FinishTime <= 0.0;
			mToggle.interactable = flag2;
			mFinished.gameObject.SetActive(!flag2);
		}
	}

	private void Clear()
	{
		mQuestTitle.SetLocalText("");
		mQuestBriefIntro.SetLocalText("");
		mPaiBieName.SetLocalText("");
	}

	private void OnToggleValueChanged(Toggle toggle)
	{
		if (toggle.isOn)
		{
			OnClickQuest(_questData);
		}
	}

	private void OnClickQuest(XuanShangQuest questData)
	{
		if (Singleton<XuanShangManager>.Instance.IsFinished(questData))
		{
			return;
		}
		if (Singleton<XuanShangManager>.Instance.IsAccepted(questData))
		{
			if (questData.m_FinishTime > 0.0)
			{
				questData.DoFail();
				AppGame.Instance.StartCoroutine(XuanShangBangView.Instance.WaitForRefresh());
			}
			else if (questData.CanFinish(isAutoCheck: false))
			{
				MessageBox.Instance.Show(LocalString.completexuanshang, delegate
				{
					questData.DoFinish();
					MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XUANSHANGBANG);
					if (mToggle != null)
					{
						mToggle.isOn = false;
						bool flag = questData.m_FinishTime <= 0.0;
						mToggle.interactable = flag;
						mFinished.gameObject.SetActive(!flag);
					}
				});
			}
			else
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(LocalString.conditionunsatisfied4);
			}
		}
		else
		{
			if (questData == null || Singleton<XuanShangManager>.Instance.IsAccepted(questData))
			{
				return;
			}
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QUEST_ACCEPT_VIEW, "QuestAcceptView") as QuestAcceptView).OnQuestLogSelect(new QuestViewWTXSListAdapterModle
			{
				m_XuanShangQuest = questData
			}, delegate
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("接取悬赏:{0} {1}", questData.m_ProtoId, questData.m_UniqueId);
				}
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.acceptxuanshang, Stringlang.GetStr(questData.Prototype.name)));
				Singleton<XuanShangManager>.Instance.AcceptXuanShangQuest(questData.m_NpcId, questData.m_UniqueId);
			});
		}
	}
}
