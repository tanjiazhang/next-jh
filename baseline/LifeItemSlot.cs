using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LifeItemSlot : UIItemSlot
{
	public LifeView m_LifeView;

	private LifeView.LifeItem lifeItem;

	public GameObject leftmode;

	public GameObject rightmode;

	public GameObject timedotLeft;

	public GameObject timedotLeftStart;

	public GameObject timedotRight;

	public TextMeshProUGUI lefttime;

	public TextMeshProUGUI lefttimeStart;

	public TextMeshProUGUI righttime;

	public GameObject conditionLeft;

	public GameObject conditionRight;

	public GameObject mainquestLeft;

	public GameObject mainquestRight;

	public GameObject qiyuquestLeft;

	public GameObject qiyuquestRight;

	public GameObject jiemiquestLeft;

	public GameObject jiemiquestRight;

	public GameObject jiemidetailLeft;

	public GameObject jiemidetailRight;

	public MainDetailPanel mainDetailpanel;

	public JiemiDetailPanel jiemiDetailPanel;

	public JiemiSearch jiemiSearch;

	private bool isHaveMainQuest;

	public UIItemGrid gridCondLeft;

	public UIItemGrid gridCondRight;

	protected override void OnReset()
	{
		base.OnReset();
		leftmode.SetActive(value: false);
		rightmode.SetActive(value: false);
		timedotLeft.SetActive(value: false);
		timedotLeftStart.SetActive(value: false);
		timedotRight.SetActive(value: false);
		conditionLeft.SetActive(value: false);
		conditionRight.SetActive(value: false);
		mainquestLeft.SetActive(value: false);
		mainquestRight.SetActive(value: false);
		qiyuquestLeft.SetActive(value: false);
		qiyuquestRight.SetActive(value: false);
		jiemiquestLeft.SetActive(value: false);
		jiemiquestRight.SetActive(value: false);
		jiemidetailLeft.SetActive(value: false);
		jiemidetailRight.SetActive(value: false);
		jiemiDetailPanel.Close();
		jiemiSearch.Close();
		lifeItem = GetItemData<LifeView.LifeItem>();
		if (lifeItem == null)
		{
			return;
		}
		isHaveMainQuest = (lifeItem.fristlog != null && lifeItem.fristlog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN) || (lifeItem.seclog != null && lifeItem.seclog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN);
		if (lifeItem.isleft)
		{
			leftmode.SetActive(value: true);
			rightmode.SetActive(value: false);
			if (nIndex == 0)
			{
				timedotLeftStart.SetActive(value: true);
				timedotLeft.SetActive(value: false);
			}
			else
			{
				timedotLeftStart.SetActive(value: false);
				timedotLeft.SetActive(value: true);
				lefttime.SetLocalText(Tools.GetGameTimeDate(lifeItem.starttime));
			}
		}
		else
		{
			leftmode.SetActive(value: false);
			rightmode.SetActive(value: true);
			timedotRight.SetActive(value: true);
			righttime.SetLocalText(Tools.GetGameTimeDate(lifeItem.starttime));
		}
		if (lifeItem.fristlog != null)
		{
			switch (lifeItem.fristlog.m_questPro.questType)
			{
			case QUEST_TYPE.QUEST_TYPE_MAIN:
				if (lifeItem.isleft)
				{
					mainquestLeft.SetActive(value: true);
					conditionLeft.SetActive(value: true);
					Button component11 = mainquestLeft.transform.Find("mainquestTemp").GetComponent<Button>();
					component11.onClick.RemoveAllListeners();
					component11.onClick.AddListener(delegate
					{
						mainDetailpanel.Open(lifeItem.fristlog);
					});
				}
				else
				{
					mainquestRight.SetActive(value: true);
					conditionRight.SetActive(value: true);
					Button component12 = mainquestRight.transform.Find("mainquestTemp").GetComponent<Button>();
					component12.onClick.RemoveAllListeners();
					component12.onClick.AddListener(delegate
					{
						mainDetailpanel.Open(lifeItem.fristlog);
					});
				}
				break;
			case QUEST_TYPE.QUEST_TYPE_BRANCH:
				if (lifeItem.isleft)
				{
					qiyuquestLeft.SetActive(value: true);
					conditionLeft.SetActive(value: true);
				}
				else
				{
					qiyuquestRight.SetActive(value: true);
					conditionRight.SetActive(value: true);
				}
				break;
			case QUEST_TYPE.QUEST_TYPE_JIEMI:
			{
				if (lifeItem.isleft)
				{
					jiemiquestLeft.SetActive(value: true);
					conditionLeft.SetActive(value: true);
					if (lifeItem.fristlog.mbPendingJieMi)
					{
						Button component = jiemiquestLeft.transform.Find("jiemiquestTempUnactive").GetComponent<Button>();
						component.onClick.RemoveAllListeners();
						component.onClick.AddListener(delegate
						{
							jiemidetailLeft.SetActive(value: true);
						});
						jiemiquestLeft.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: true);
						jiemiquestLeft.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: false);
						Button component2 = jiemidetailLeft.transform.Find("searchBtn").GetComponent<Button>();
						component2.onClick.RemoveAllListeners();
						component2.onClick.AddListener(delegate
						{
							jiemiSearch.Open(this, lifeItem.fristlog, _mbfirstLog: true);
						});
						jiemidetailLeft.transform.Find("searchBtn").gameObject.SetActive(value: true);
					}
					else
					{
						Button component3 = jiemiquestLeft.transform.Find("jiemiquestTempActive").GetComponent<Button>();
						component3.onClick.RemoveAllListeners();
						component3.onClick.AddListener(delegate
						{
							jiemidetailLeft.SetActive(value: true);
						});
						jiemiquestLeft.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: true);
						jiemiquestLeft.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: false);
						jiemidetailLeft.transform.Find("searchBtn").gameObject.SetActive(value: false);
					}
					Button component4 = jiemidetailLeft.transform.Find("chakanBtn").GetComponent<Button>();
					component4.onClick.RemoveAllListeners();
					component4.onClick.AddListener(delegate
					{
						jiemiDetailPanel.Open(lifeItem.fristlog);
					});
					Button component5 = jiemidetailLeft.transform.Find("closeBtn").GetComponent<Button>();
					component5.onClick.RemoveAllListeners();
					component5.onClick.AddListener(delegate
					{
						jiemidetailLeft.SetActive(value: false);
					});
					break;
				}
				jiemiquestRight.SetActive(value: true);
				conditionRight.SetActive(value: true);
				if (lifeItem.fristlog.mbPendingJieMi)
				{
					Button component6 = jiemiquestRight.transform.Find("jiemiquestTempUnactive").GetComponent<Button>();
					component6.onClick.RemoveAllListeners();
					component6.onClick.AddListener(delegate
					{
						jiemidetailRight.SetActive(value: true);
					});
					jiemiquestRight.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: true);
					jiemiquestRight.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: false);
					Button component7 = jiemidetailRight.transform.Find("searchBtn").GetComponent<Button>();
					component7.onClick.RemoveAllListeners();
					component7.onClick.AddListener(delegate
					{
						jiemiSearch.Open(this, lifeItem.fristlog, _mbfirstLog: true);
					});
					jiemidetailRight.transform.Find("searchBtn").gameObject.SetActive(value: true);
				}
				else
				{
					Button component8 = jiemiquestRight.transform.Find("jiemiquestTempActive").GetComponent<Button>();
					component8.onClick.RemoveAllListeners();
					component8.onClick.AddListener(delegate
					{
						jiemidetailRight.SetActive(value: true);
					});
					jiemiquestRight.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: true);
					jiemiquestRight.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: false);
					jiemidetailRight.transform.Find("searchBtn").gameObject.SetActive(value: false);
				}
				Button component9 = jiemidetailRight.transform.Find("chakanBtn").GetComponent<Button>();
				component9.onClick.RemoveAllListeners();
				component9.onClick.AddListener(delegate
				{
					jiemiDetailPanel.Open(lifeItem.fristlog);
				});
				Button component10 = jiemidetailRight.transform.Find("closeBtn").GetComponent<Button>();
				component10.onClick.RemoveAllListeners();
				component10.onClick.AddListener(delegate
				{
					jiemidetailRight.SetActive(value: false);
				});
				break;
			}
			}
			if (lifeItem.fristlog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_JIEMI)
			{
				gridCondRight.gameObject.SetActive(value: false);
				gridCondLeft.gameObject.SetActive(value: false);
			}
			else
			{
				gridCondRight.gameObject.SetActive(value: true);
				gridCondLeft.gameObject.SetActive(value: true);
				List<UIItemData> list = new List<UIItemData>();
				if (ConditionPrototype.QuestConditionProtoGroups.ContainsKey(lifeItem.fristlog.m_questPro.finish_condition_groupid))
				{
					foreach (ConditionPrototype item in ConditionPrototype.QuestConditionProtoGroups[lifeItem.fristlog.m_questPro.finish_condition_groupid])
					{
						if ((item.necessary || ConditionPrototype.achievedconditions.Contains(item.id)) && item.IsActive())
						{
							LifeItemCondition lifeItemCondition = new LifeItemCondition();
							lifeItemCondition.desc = Stringlang.GetStr(item.desc);
							lifeItemCondition.questType = lifeItem.fristlog.m_questPro.questType;
							list.Add(lifeItemCondition);
						}
					}
				}
				if (lifeItem.isleft)
				{
					gridCondLeft.DataProvider = list;
				}
				else
				{
					gridCondRight.DataProvider = list;
				}
			}
		}
		if (lifeItem.seclog == null)
		{
			return;
		}
		switch (lifeItem.seclog.m_questPro.questType)
		{
		case QUEST_TYPE.QUEST_TYPE_MAIN:
			if (lifeItem.isleft)
			{
				mainquestRight.SetActive(value: true);
				conditionRight.SetActive(value: true);
				Button component23 = mainquestRight.transform.Find("mainquestTemp").GetComponent<Button>();
				component23.onClick.RemoveAllListeners();
				component23.onClick.AddListener(delegate
				{
					mainDetailpanel.Open(lifeItem.seclog);
				});
			}
			else
			{
				mainquestLeft.SetActive(value: true);
				conditionLeft.SetActive(value: true);
				Button component24 = mainquestLeft.transform.Find("mainquestTemp").GetComponent<Button>();
				component24.onClick.RemoveAllListeners();
				component24.onClick.AddListener(delegate
				{
					mainDetailpanel.Open(lifeItem.seclog);
				});
			}
			break;
		case QUEST_TYPE.QUEST_TYPE_BRANCH:
			if (lifeItem.isleft)
			{
				qiyuquestRight.SetActive(value: true);
				conditionRight.SetActive(value: true);
			}
			else
			{
				qiyuquestLeft.SetActive(value: true);
				conditionLeft.SetActive(value: true);
			}
			break;
		case QUEST_TYPE.QUEST_TYPE_JIEMI:
		{
			if (lifeItem.isleft)
			{
				jiemiquestRight.SetActive(value: true);
				conditionRight.SetActive(value: true);
				if (lifeItem.seclog.mbPendingJieMi)
				{
					Button component13 = jiemiquestRight.transform.Find("jiemiquestTempUnactive").GetComponent<Button>();
					component13.onClick.RemoveAllListeners();
					component13.onClick.AddListener(delegate
					{
						jiemidetailRight.SetActive(value: true);
					});
					jiemiquestRight.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: true);
					jiemiquestRight.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: false);
					Button component14 = jiemidetailRight.transform.Find("searchBtn").GetComponent<Button>();
					component14.onClick.RemoveAllListeners();
					component14.onClick.AddListener(delegate
					{
						jiemiSearch.Open(this, lifeItem.seclog, _mbfirstLog: false);
					});
					jiemidetailRight.transform.Find("searchBtn").gameObject.SetActive(value: true);
				}
				else
				{
					Button component15 = jiemiquestRight.transform.Find("jiemiquestTempActive").GetComponent<Button>();
					component15.onClick.RemoveAllListeners();
					component15.onClick.AddListener(delegate
					{
						jiemidetailRight.SetActive(value: true);
					});
					jiemiquestRight.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: true);
					jiemiquestRight.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: false);
					jiemidetailRight.transform.Find("searchBtn").gameObject.SetActive(value: false);
				}
				Button component16 = jiemidetailRight.transform.Find("chakanBtn").GetComponent<Button>();
				component16.onClick.RemoveAllListeners();
				component16.onClick.AddListener(delegate
				{
					jiemiDetailPanel.Open(lifeItem.seclog);
				});
				Button component17 = jiemidetailRight.transform.Find("closeBtn").GetComponent<Button>();
				component17.onClick.RemoveAllListeners();
				component17.onClick.AddListener(delegate
				{
					jiemidetailRight.SetActive(value: false);
				});
				break;
			}
			jiemiquestLeft.SetActive(value: true);
			conditionLeft.SetActive(value: true);
			if (lifeItem.seclog.mbPendingJieMi)
			{
				Button component18 = jiemiquestLeft.transform.Find("jiemiquestTempUnactive").GetComponent<Button>();
				component18.onClick.RemoveAllListeners();
				component18.onClick.AddListener(delegate
				{
					jiemidetailLeft.SetActive(value: true);
				});
				jiemiquestLeft.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: true);
				jiemiquestLeft.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: false);
				Button component19 = jiemidetailLeft.transform.Find("searchBtn").GetComponent<Button>();
				component19.onClick.RemoveAllListeners();
				component19.onClick.AddListener(delegate
				{
					jiemiSearch.Open(this, lifeItem.seclog, _mbfirstLog: false);
				});
				jiemidetailLeft.transform.Find("searchBtn").gameObject.SetActive(value: true);
			}
			else
			{
				Button component20 = jiemiquestLeft.transform.Find("jiemiquestTempActive").GetComponent<Button>();
				component20.onClick.RemoveAllListeners();
				component20.onClick.AddListener(delegate
				{
					jiemidetailLeft.SetActive(value: true);
				});
				jiemiquestLeft.transform.Find("jiemiquestTempActive").gameObject.SetActive(value: true);
				jiemiquestLeft.transform.Find("jiemiquestTempUnactive").gameObject.SetActive(value: false);
				jiemidetailLeft.transform.Find("searchBtn").gameObject.SetActive(value: false);
			}
			Button component21 = jiemidetailLeft.transform.Find("chakanBtn").GetComponent<Button>();
			component21.onClick.RemoveAllListeners();
			component21.onClick.AddListener(delegate
			{
				jiemiDetailPanel.Open(lifeItem.seclog);
			});
			Button component22 = jiemidetailLeft.transform.Find("closeBtn").GetComponent<Button>();
			component22.onClick.RemoveAllListeners();
			component22.onClick.AddListener(delegate
			{
				jiemidetailLeft.SetActive(value: false);
			});
			break;
		}
		}
		if (lifeItem.seclog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_JIEMI)
		{
			gridCondRight.gameObject.SetActive(value: false);
			gridCondLeft.gameObject.SetActive(value: false);
			return;
		}
		gridCondRight.gameObject.SetActive(value: true);
		gridCondLeft.gameObject.SetActive(value: true);
		List<UIItemData> list2 = new List<UIItemData>();
		if (ConditionPrototype.QuestConditionProtoGroups.ContainsKey(lifeItem.seclog.m_questPro.finish_condition_groupid))
		{
			foreach (ConditionPrototype item2 in ConditionPrototype.QuestConditionProtoGroups[lifeItem.seclog.m_questPro.finish_condition_groupid])
			{
				if ((item2.necessary || ConditionPrototype.achievedconditions.Contains(item2.id)) && item2.IsActive())
				{
					LifeItemCondition lifeItemCondition2 = new LifeItemCondition();
					lifeItemCondition2.desc = Stringlang.GetStr(item2.desc);
					lifeItemCondition2.questType = lifeItem.seclog.m_questPro.questType;
					list2.Add(lifeItemCondition2);
				}
			}
		}
		if (lifeItem.isleft)
		{
			gridCondRight.DataProvider = list2;
		}
		else
		{
			gridCondLeft.DataProvider = list2;
		}
	}

	public void ActiveJieMiQuest(bool mbfirstLog)
	{
		if (mbfirstLog)
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(lifeItem.fristlog.m_questPro.Id, isForceFinish: true);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(lifeItem.seclog.m_questPro.Id, isForceFinish: true);
		}
		if (m_LifeView != null && !m_LifeView.SafeClose())
		{
			m_LifeView.Close();
		}
	}
}
