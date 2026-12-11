using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XiaoxiView : Form
{
	public RectTransform bgMask;

	public RectTransform itemPrefab;

	public RectTransform content;

	public RectTransform viewport;

	public ScrollRect scrollView;

	public Button closeBtn;

	public Button shoushuoBtn;

	public TMP_InputField shoushuoInput;

	public GameObject toggleContent;

	public RectTransform panel;

	private Vector2 panelOriginSize;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private List<Toggle> toggles = new List<Toggle>();

	private List<XiaoxiItem> m_XiaoxiItems = new List<XiaoxiItem>();

	private int lastToggleOnIndex;

	public Color[] colors;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.XiaoXi);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.XiaoXi);
	}

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < toggleContent.transform.childCount; i++)
		{
			Toggle component = toggleContent.transform.GetChild(i).GetComponent<Toggle>();
			toggles.Add(component);
		}
		panelOriginSize = panel.sizeDelta;
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(OnClickClose);
		itemPrefab.gameObject.SetActive(value: false);
		shoushuoBtn.onClick.RemoveAllListeners();
		shoushuoBtn.onClick.AddListener(delegate
		{
			OnClickShouShuo();
		});
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		shoushuoInput.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				Tools.MsgBox(LocalString.illegelremark, null, confirmBtnOnly: true);
				shoushuoInput.text = "";
			}
		});
		AudioController.PlayBtn("system_xiaoxikai");
	}

	private void OnRefreshToggleColor()
	{
		foreach (Toggle toggle in toggles)
		{
			TextMeshProUGUI componentInChildren = toggle.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.color = colors[toggle.isOn ? 1 : 0];
				if (!AppGame.Instance.m_MobileTest)
				{
					componentInChildren.alignment = (toggle.isOn ? TextAlignmentOptions.Center : TextAlignmentOptions.Right);
					componentInChildren.fontSize = (toggle.isOn ? 44 : 34);
				}
			}
		}
	}

	private void OnClickShouShuo()
	{
		if (string.IsNullOrEmpty(shoushuoInput.text.Trim()))
		{
			RefreshToggle();
			if (!toggles[lastToggleOnIndex].isOn)
			{
				toggles[lastToggleOnIndex].isOn = true;
			}
			else
			{
				toggles[lastToggleOnIndex].onValueChanged.Invoke(arg0: true);
			}
			return;
		}
		foreach (Toggle toggle in toggles)
		{
			if (toggle.isOn)
			{
				lastToggleOnIndex = toggles.IndexOf(toggle);
			}
			toggle.gameObject.SetActive(value: false);
		}
		RefreshXiaoxi(0, shoushuoInput.text.Trim());
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_XIAOXI;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		AudioController.PlayBtn("system_xiansuoxx");
		RefreshToggle();
		PlayerController.Instance.FinishMove();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.QUEST_XIAOXI)
			{
				RefreshToggle();
				RefreshXiaoxi(GetIsOnToggleIndex() + 1);
				Singleton<XiaoxiManager>.Instance.OnQuestLogQiyuXiaoxiRead();
			}
			return true;
		}
		return false;
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
	}

	public void RefreshToggle(string searchKey = "")
	{
		foreach (Toggle toggle in toggles)
		{
			toggle.onValueChanged.RemoveAllListeners();
			toggle.isOn = false;
			toggle.gameObject.SetActive(value: false);
		}
		List<QuestLog> qiyuShowQuestLog = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQiyuShowQuestLog();
		for (int i = 0; i < toggles.Count; i++)
		{
			if (i == 0)
			{
				toggles[i].gameObject.SetActive(value: true);
				Dictionary<long, QuestLog> dictionary = WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[3];
				if (dictionary.Count <= 0)
				{
					dictionary = WorldManager.Instance.m_PlayerEntity.m_Quest.m_QuestFinish.Where((QuestLog e) => e.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_QIYU).ToDictionary((QuestLog e) => e.m_questPro.Id, (QuestLog e) => e);
				}
				QuestLog questLog = (from e in dictionary
					where e.Value.m_questPro.qiyuRegionId - 1 == i
					select e.Value).FirstOrDefault();
				if (questLog == null)
				{
					continue;
				}
				toggles[i].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(questLog.m_questPro.qiyuRegionStringId));
				toggles[i].onValueChanged.AddListener(delegate(bool ison)
				{
					OnRefreshToggleColor();
					if (ison)
					{
						OnToggleClick(1);
					}
				});
				toggles[i].isOn = true;
				continue;
			}
			QuestLog questLog2 = qiyuShowQuestLog.Where((QuestLog e) => e.m_questPro.qiyuRegionId - 1 == i).FirstOrDefault();
			if (questLog2 != null)
			{
				toggles[i].gameObject.SetActive(value: true);
				toggles[i].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(questLog2.m_questPro.qiyuRegionStringId));
				toggles[i].onValueChanged.AddListener(delegate(bool ison)
				{
					OnRefreshToggleColor();
					if (ison)
					{
						OnToggleClick(questLog2.m_questPro.qiyuRegionId);
					}
				});
			}
			else
			{
				toggles[i].gameObject.SetActive(value: false);
			}
		}
		Singleton<XiaoxiManager>.Instance.OnQuestLogQiyuXiaoxiRead();
	}

	public void OnToggleClick(int qiyuRegionId)
	{
		RefreshXiaoxi(qiyuRegionId);
		AudioController.PlayBtn("system_xiaoxiqie");
	}

	private int GetIsOnToggleIndex()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				return i;
			}
		}
		return 0;
	}

	public void RefreshXiaoxi(int regionId = 0, string serchKey = "")
	{
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		List<QuestLog> list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQiyuShowQuestLog();
		if (regionId != 0)
		{
			list = list.Where((QuestLog e) => e.m_questPro.qiyuRegionId == regionId).ToList();
		}
		if (!string.IsNullOrEmpty(serchKey.Trim()))
		{
			list = list.Where((QuestLog e) => e.CheckHaveOneConditionDesContansKey(serchKey.Trim())).ToList();
		}
		list.Sort(delegate(QuestLog v1, QuestLog v2)
		{
			List<ConditionPrototype> finishGroupConditions = v1.GetFinishGroupConditions();
			List<ConditionPrototype> finishGroupConditions2 = v2.GetFinishGroupConditions();
			double firstFinishConditionTime = GetFirstFinishConditionTime(finishGroupConditions);
			double firstFinishConditionTime2 = GetFirstFinishConditionTime(finishGroupConditions2);
			if (firstFinishConditionTime > firstFinishConditionTime2)
			{
				return 1;
			}
			return (firstFinishConditionTime < firstFinishConditionTime2) ? (-1) : 0;
		});
		List<QuestLog> list2 = new List<QuestLog>();
		List<QuestLog> list3 = new List<QuestLog>();
		foreach (QuestLog item in list)
		{
			if (IsQuestConditionFinishAll(item) || IsQuestConditionFinishOneOrManyGroup(item))
			{
				list3.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		list.Clear();
		list.AddRange(list2);
		list.AddRange(list3);
		foreach (XiaoxiItem xiaoxiItem in m_XiaoxiItems)
		{
			xiaoxiItem.gameObject.SetActive(value: false);
		}
		for (int num = 0; num < list.Count; num++)
		{
			QuestLog data = list[num];
			if (num >= m_XiaoxiItems.Count)
			{
				XiaoxiItem component = Object.Instantiate(itemPrefab, content, worldPositionStays: false).GetComponent<XiaoxiItem>();
				component.xiaoxiView = this;
				m_XiaoxiItems.Add(component);
			}
			m_XiaoxiItems[num].gameObject.SetActive(value: true);
			m_XiaoxiItems[num].SetData(data);
			m_XiaoxiItems[num].transform.SetSiblingIndex(num);
		}
		if (string.IsNullOrEmpty(serchKey))
		{
			shoushuoInput.gameObject.SetActive(list.Count > 0);
			shoushuoBtn.gameObject.SetActive(list.Count > 0);
		}
	}

	public double GetFirstFinishConditionTime(List<ConditionPrototype> conditionPrototypes)
	{
		Dictionary<long, double> conditionArchivedTIme = WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme;
		double num = 3.4028234663852886E+38;
		foreach (ConditionPrototype conditionPrototype in conditionPrototypes)
		{
			if (conditionArchivedTIme.ContainsKey(conditionPrototype.id) && conditionArchivedTIme[conditionPrototype.id] < num)
			{
				num = conditionArchivedTIme[conditionPrototype.id];
			}
		}
		if (num == 3.4028234663852886E+38)
		{
			num = 0.0;
		}
		return num;
	}

	public double GetLastFinishConditionTime(List<ConditionPrototype> conditionPrototypes)
	{
		Dictionary<long, double> conditionArchivedTIme = WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme;
		double num = -3.4028234663852886E+38;
		foreach (ConditionPrototype conditionPrototype in conditionPrototypes)
		{
			if (conditionArchivedTIme.ContainsKey(conditionPrototype.id) && conditionArchivedTIme[conditionPrototype.id] > num)
			{
				num = conditionArchivedTIme[conditionPrototype.id];
			}
		}
		return num;
	}

	public bool IsQuestConditionFinishAll(QuestLog questLog)
	{
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		bool result = true;
		foreach (ConditionPrototype item in finishGroupConditions)
		{
			if (!quest.IsQiYuConditionFinished(item.id))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool IsQuestConditionFinishOneOrManyGroup(QuestLog questLog)
	{
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		bool flag = true;
		int num = 0;
		foreach (ConditionPrototype item in finishGroupConditions)
		{
			if (quest.IsQiYuConditionFinished(item.id))
			{
				num++;
			}
			else if (HasLastConditionFinished(item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return num > 0;
		}
		return false;
	}

	private bool HasLastConditionFinished(ConditionPrototype conditionPrototype)
	{
		if (conditionPrototype.lastCondIdList.Count == 0)
		{
			return false;
		}
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		bool flag = false;
		foreach (long lastCondId in conditionPrototype.lastCondIdList)
		{
			if (quest.IsQiYuConditionFinished(lastCondId))
			{
				flag = true;
				break;
			}
			ConditionPrototype conditionPrototype2 = ConditionPrototype.mTemplateList[lastCondId];
			flag = HasLastConditionFinished(conditionPrototype2);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	public override void Close()
	{
		base.Close();
		AudioController.PlayBtn("system_tongyongguan");
	}
}
