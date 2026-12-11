using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QingJiaoView : Form
{
	public RectTransform bgMask;

	public Button m_CloseBtn;

	public List<Toggle> m_Toggles = new List<Toggle>();

	public TextMeshProUGUI m_QingFenZhiText;

	public RectTransform m_Content;

	public RectTransform m_ContentPrefab;

	public Sprite m_HaoGanBgActive;

	public Sprite m_HaoGanBgUnActive;

	public Sprite m_ShuXingBtnActive;

	public Sprite m_ShuXingBtnUnActive;

	public Sprite m_ShuXingBtnLock;

	public Sprite m_ShenFenLevelBgActive;

	public Sprite m_ShenFenLevelBgUnActive;

	public Sprite m_ShenFenLevelBgLock;

	public RectTransform m_LearnSkillProgressPanel;

	public NpcEntity m_NpcEntity;

	private List<RectTransform> m_CreatedContentPrefab = new List<RectTransform>();

	private List<string> m_TypeOfToggleName;

	private int m_IsOnToggleIndex;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	protected override void Awake()
	{
		base.Awake();
		m_TypeOfToggleName = new List<string>
		{
			LocalString.qingjiao,
			LocalString.yazheng,
			LocalString.bidou,
			LocalString.skill
		};
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(OnClickClose);
		m_ContentPrefab.SetActivate(active: false);
		m_LearnSkillProgressPanel.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_Toggles[0].gameObject.SetActive(value: false);
		m_IsOnToggleIndex = 1;
	}

	private void RefreshToggles()
	{
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			Toggle toggle = m_Toggles[i];
			toggle.SetIsOnWithoutNotify(value: false);
			toggle.onValueChanged.RemoveAllListeners();
			TextMeshProUGUI text = toggle.transform.FindChildCustom<TextMeshProUGUI>("Label");
			toggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleClick(ison, text);
			});
			text.SetLocalText(m_TypeOfToggleName[i]);
		}
		if (m_Toggles[0].gameObject.activeInHierarchy)
		{
			m_Toggles[0].isOn = true;
		}
	}

	public void Refresh()
	{
		m_QingFenZhiText.SetLocalText($"{RelationShipManager.Instance.GetQingFenValue(m_NpcEntity.guid)}");
		List<QingJiaoPrototype> list = (from e in QingJiaoPrototype.mTemplateList
			where e.Value.type == m_IsOnToggleIndex + 1
			select e.Value).ToList();
		list.Sort(delegate(QingJiaoPrototype v1, QingJiaoPrototype v2)
		{
			if (v1.haoganLevel < v2.haoganLevel)
			{
				return -1;
			}
			return (v1.haoganLevel > v2.haoganLevel) ? 1 : 0;
		});
		HideAllContentPrefab();
		Dictionary<int, List<QingJiaoPrototype>> dictionary = new Dictionary<int, List<QingJiaoPrototype>>();
		foreach (QingJiaoPrototype item in list)
		{
			if (!dictionary.ContainsKey(item.haoganLevel))
			{
				dictionary[item.haoganLevel] = new List<QingJiaoPrototype>();
			}
			dictionary[item.haoganLevel].Add(item);
		}
		foreach (KeyValuePair<int, List<QingJiaoPrototype>> item2 in dictionary)
		{
			int key = item2.Key;
			List<QingJiaoPrototype> value = item2.Value;
			RectTransform orCreatedOneContentPrefab = GetOrCreatedOneContentPrefab();
			SetContentPrefab(orCreatedOneContentPrefab, key, value);
		}
		if (!RelationShipManager.Instance.IsArchiveHaoGanLevel(1, m_NpcEntity.guid))
		{
			m_Toggles[3].enabled = false;
			TextMeshProUGUI textMeshProUGUI = m_Toggles[3].transform.FindChildCustom<TextMeshProUGUI>("Label");
			ColorUtility.TryParseHtmlString("#5d5d5d", out var color);
			textMeshProUGUI.color = color;
			return;
		}
		bool flag = false;
		List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(WorldManager.Instance.m_PlayerEntity.guid, RELATION_TYPE.RT_SHIFU);
		if (relationShipByNpcId.Count > 0 && relationShipByNpcId.Contains((uint)m_NpcEntity.guid))
		{
			flag = true;
		}
		if (m_NpcEntity.GetCanStealLearnSpellList().Count <= 0 || !flag)
		{
			m_Toggles[3].enabled = false;
			TextMeshProUGUI textMeshProUGUI2 = m_Toggles[3].transform.FindChildCustom<TextMeshProUGUI>("Label");
			ColorUtility.TryParseHtmlString("#5d5d5d", out var color2);
			textMeshProUGUI2.color = color2;
		}
		else
		{
			TextMeshProUGUI textMeshProUGUI3 = m_Toggles[3].transform.FindChildCustom<TextMeshProUGUI>("Label");
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color3);
			textMeshProUGUI3.color = color3;
			m_Toggles[3].enabled = true;
		}
	}

	public void SetContentPrefab(RectTransform contentPrefab, int haoganLevel, List<QingJiaoPrototype> qingJiaoPrototypes)
	{
		Image image = contentPrefab.FindChildCustom<Image>("haoganlevelbg");
		TextMeshProUGUI textMeshProUGUI = contentPrefab.FindChildCustom<TextMeshProUGUI>("haoganlevelname");
		Image component = contentPrefab.FindChildCustom<Image>("lock");
		RectTransform rectTransform = contentPrefab.FindChildCustom<RectTransform>("type123group");
		RectTransform rectTransform2 = contentPrefab.FindChildCustom<RectTransform>("type4group");
		string haoGanDescriptionByHaoGanLevel = RelationShipManager.Instance.GetHaoGanDescriptionByHaoGanLevel(haoganLevel);
		bool flag = RelationShipManager.Instance.IsArchiveHaoGanLevel(haoganLevel, m_NpcEntity.guid);
		textMeshProUGUI.SetLocalText(haoGanDescriptionByHaoGanLevel);
		if (flag)
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
			textMeshProUGUI.color = color;
		}
		else
		{
			ColorUtility.TryParseHtmlString("#919191", out var color2);
			textMeshProUGUI.color = color2;
		}
		component.SetActivate(!flag);
		image.sprite = (flag ? m_HaoGanBgActive : m_HaoGanBgUnActive);
		QingJiaoPrototype qingJiaoPrototype = qingJiaoPrototypes.First();
		rectTransform.SetActivate(qingJiaoPrototype.type >= 1 && qingJiaoPrototype.type <= 3);
		rectTransform2.SetActivate(qingJiaoPrototype.type == 4);
		if (qingJiaoPrototype.type >= 1 && qingJiaoPrototype.type <= 3)
		{
			float num = 0f;
			if (rectTransform.childCount >= 1)
			{
				RemoveChilds(rectTransform);
				rectTransform.GetChild(0).SetActivate(active: true);
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
				rectTransform.GetComponent<ContentSizeFitter>().SetLayoutVertical();
				num = rectTransform.sizeDelta.y;
				rectTransform.GetChild(0).SetActivate(active: false);
			}
			foreach (QingJiaoPrototype qingJiaoPrototype2 in qingJiaoPrototypes)
			{
				int attriResult = m_NpcEntity.m_AttriManager.GetAttriResult((AttriType)qingJiaoPrototype2.attritype);
				int shenfenLevel = Tools.GetSkillLevel(attriResult);
				if (!qingJiaoPrototype2.shenfenLevels.Contains(shenfenLevel))
				{
					continue;
				}
				RectTransform component2 = UnityEngine.Object.Instantiate(rectTransform.GetChild(0), rectTransform).GetComponent<RectTransform>();
				component2.SetActivate(active: true);
				Image shenfenlevelbg = component2.FindChildCustom<Image>("shenfenlevelbg");
				TextMeshProUGUI shenfenlevelname = component2.FindChildCustom<TextMeshProUGUI>("shenfenlevelname");
				Image attriprefabBg = component2.GetComponent<Image>();
				TextMeshProUGUI name = component2.FindChildCustom<TextMeshProUGUI>("name");
				Button button = component2.FindChildCustom<Button>("Button");
				button.onClick.RemoveAllListeners();
				Color tempColor = Color.white;
				if (flag)
				{
					button.onClick.AddListener(delegate
					{
						OnQingJiaoBtnClick(qingJiaoPrototype2);
					});
					ColorUtility.TryParseHtmlString("#E5E4E4", out tempColor);
				}
				else
				{
					ColorUtility.TryParseHtmlString("#747373", out tempColor);
				}
				name.color = tempColor;
				name.SetLocalText(LocalStringArray.m_AttrName[qingJiaoPrototype2.attritype]);
				IdentityPrototype identityPrototype = (from e in IdentityPrototype.mTemplateList
					where e.Value.type == qingJiaoPrototype2.attritype && e.Value.level == shenfenLevel + 1
					select e.Value).FirstOrDefault();
				if (identityPrototype != null)
				{
					shenfenlevelname.SetLocalText(Stringlang.GetStr(identityPrototype.levelName));
					ColorUtility.TryParseHtmlString("#969595", out tempColor);
					shenfenlevelname.color = tempColor;
					Vector2 preferredValues = shenfenlevelname.GetPreferredValues(Stringlang.GetStr(identityPrototype.levelName), 0f, 0f);
					shenfenlevelbg.rectTransform.sizeDelta = new Vector2(preferredValues.x + 5f, shenfenlevelbg.rectTransform.sizeDelta.y);
				}
				if (flag)
				{
					shenfenlevelbg.sprite = m_ShenFenLevelBgUnActive;
					attriprefabBg.sprite = m_ShuXingBtnUnActive;
					PointerInOutClickComponnet orAddComponent = component2.GetOrAddComponent<PointerInOutClickComponnet>();
					orAddComponent.On_MouseIn = delegate
					{
						ColorUtility.TryParseHtmlString("#0b0b0b", out tempColor);
						name.color = tempColor;
						shenfenlevelbg.sprite = m_ShenFenLevelBgActive;
						ColorUtility.TryParseHtmlString("#d9ce79", out tempColor);
						shenfenlevelname.color = tempColor;
						attriprefabBg.sprite = m_ShuXingBtnActive;
					};
					orAddComponent.On_MouseOut = delegate
					{
						ColorUtility.TryParseHtmlString("#E5E4E4", out tempColor);
						name.color = tempColor;
						shenfenlevelbg.sprite = m_ShenFenLevelBgUnActive;
						ColorUtility.TryParseHtmlString("#969595", out tempColor);
						shenfenlevelname.color = tempColor;
						attriprefabBg.sprite = m_ShuXingBtnUnActive;
					};
				}
				else
				{
					ColorUtility.TryParseHtmlString("#49494c", out tempColor);
					shenfenlevelname.color = tempColor;
					attriprefabBg.sprite = m_ShuXingBtnLock;
					shenfenlevelbg.sprite = m_ShenFenLevelBgLock;
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			rectTransform.GetComponent<ContentSizeFitter>().SetLayoutVertical();
			contentPrefab.sizeDelta = new Vector2(contentPrefab.sizeDelta.x, (rectTransform.sizeDelta.y >= num) ? rectTransform.sizeDelta.y : num);
		}
		else
		{
			if (qingJiaoPrototype.type != 4)
			{
				return;
			}
			float num2 = 0f;
			if (rectTransform2.childCount >= 1)
			{
				RemoveChilds(rectTransform2);
				rectTransform2.GetChild(0).SetActivate(active: true);
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform2);
				rectTransform2.GetComponent<ContentSizeFitter>().SetLayoutVertical();
				num2 = rectTransform2.sizeDelta.y;
				rectTransform2.GetChild(0).SetActivate(active: false);
			}
			foreach (QingJiaoPrototype qingJiaoPrototype3 in qingJiaoPrototypes)
			{
				foreach (long canStealLearnSpell in m_NpcEntity.GetCanStealLearnSpellList())
				{
					SpellPrototype spellPrototype = SpellPrototype.GetSpellProtype(canStealLearnSpell);
					if (spellPrototype == null || !qingJiaoPrototype3.skillQualitys.Contains(spellPrototype.m_Quality))
					{
						continue;
					}
					RectTransform component3 = UnityEngine.Object.Instantiate(rectTransform2.GetChild(0), rectTransform2).GetComponent<RectTransform>();
					component3.SetActivate(active: true);
					TextMeshProUGUI text = component3.FindChildCustom<TextMeshProUGUI>("name");
					Image image2 = component3.FindChildCustom<Image>("skillicon");
					Button button2 = component3.FindChildCustom<Button>("Button");
					Image select = component3.FindChildCustom<Image>("select");
					Image component4 = component3.FindChildCustom<Image>("learned");
					Image component5 = component3.FindChildCustom<Image>("mask");
					button2.onClick.RemoveAllListeners();
					PointerInOutClickComponnet orAddComponent2 = button2.GetOrAddComponent<PointerInOutClickComponnet>();
					image2.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
					text.SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id));
					select.SetActivate(active: false);
					if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(spellPrototype.id))
					{
						orAddComponent2.On_MouseIn = delegate
						{
							AudioController.PlayBtn("system_renwudian", mbOverlap: true);
						};
						orAddComponent2.On_MouseOut = delegate
						{
						};
						component4.SetActivate(active: true);
						component5.SetActivate(active: true);
						continue;
					}
					button2.onClick.AddListener(delegate
					{
						OnSkillBtnClick(qingJiaoPrototype3, spellPrototype);
					});
					orAddComponent2.On_MouseIn = delegate
					{
						AudioController.PlayBtn("system_renwudian", mbOverlap: true);
						select.SetActivate(active: true);
					};
					orAddComponent2.On_MouseOut = delegate
					{
						select.SetActivate(active: false);
					};
					component4.SetActivate(active: false);
					component5.SetActivate(active: false);
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform2);
			rectTransform2.GetComponent<ContentSizeFitter>().SetLayoutVertical();
			contentPrefab.sizeDelta = new Vector2(contentPrefab.sizeDelta.x, (rectTransform2.sizeDelta.y >= num2) ? rectTransform2.sizeDelta.y : num2);
		}
	}

	private void OnQingJiaoBtnClick(QingJiaoPrototype qingJiaoPrototype)
	{
		AudioController.PlayBtn("system_renwudian");
		if (RelationShipManager.Instance.GetQingFenValue(m_NpcEntity.guid) < qingJiaoPrototype.costQingfen)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noqingfen);
			return;
		}
		OnClickClose();
		RelationShipManager.Instance.ModifyQingFenValue(m_NpcEntity.guid, -qingJiaoPrototype.costQingfen);
		if (qingJiaoPrototype.type == 1)
		{
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Consult, (AttriType)qingJiaoPrototype.attritype, m_NpcEntity);
		}
		else if (qingJiaoPrototype.type == 2)
		{
			Singleton<ArtistrySystem>.Instance.OpenArtistryPreach(ArtistryLearnType.Preach, (AttriType)qingJiaoPrototype.attritype, qingJiaoPrototype.zhidianGroup, m_NpcEntity);
		}
		else if (qingJiaoPrototype.type == 3)
		{
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Compare, (AttriType)qingJiaoPrototype.attritype, m_NpcEntity);
		}
	}

	private void OnSkillBtnClick(QingJiaoPrototype qingJiaoPrototype, SpellPrototype spellPrototype)
	{
		AudioController.PlayBtn("system_renwudian");
		if (RelationShipManager.Instance.GetQingFenValue(m_NpcEntity.guid) < qingJiaoPrototype.costQingfen)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noqingfen);
			return;
		}
		List<int> list = new List<int> { 5001101, 5001102, 5001103 };
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], m_NpcEntity.guid, showInteract: false, useNpcName: true);
		obj.OnDialogClose = delegate
		{
			ShowLeanSkillProgress(delegate
			{
				MiJiPage.CreateVirtualMiJiPage(spellPrototype.id);
				if (SpellPrototype.IsVirtualSpell(spellPrototype.id) && m_NpcEntity.m_SpellManager != null)
				{
					VirtualSpell virtualSpellById = m_NpcEntity.m_SpellManager.GetVirtualSpellById(spellPrototype.id);
					WorldManager.Instance.m_PlayerEntity.m_SpellManager.AddVirtualSpellPlayerSteal(virtualSpellById);
				}
				RelationShipManager.Instance.ModifyQingFenValue(m_NpcEntity.guid, -qingJiaoPrototype.costQingfen);
				OnClickClose();
			});
		};
	}

	private void ShowLeanSkillProgress(Action callBack)
	{
		m_LearnSkillProgressPanel.SetActivate(active: true);
		m_LearnSkillProgressPanel.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		RectTransform parent = m_LearnSkillProgressPanel.FindChildCustom<RectTransform>("resultBg");
		TypeWriterEffect descResult = parent.FindChildCustom<TypeWriterEffect>("descResult");
		descResult.SetActivate(active: true);
		descResult.StartEffect();
		RectTransform gbProgress = m_LearnSkillProgressPanel.FindChildCustom<RectTransform>("gbProgress");
		gbProgress.SetActivate(active: true);
		gbProgress.FindChildCustom<Animator>("animtor").Play("mail", 0);
		Image progress = gbProgress.FindChildCustom<Image>("progress");
		progress.fillAmount = 0f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => progress.fillAmount, delegate(float v)
		{
			progress.fillAmount = v;
		}, 1f, 5f))
			.OnComplete(delegate
			{
				gbProgress.SetActivate(active: false);
				descResult.SetActivate(active: false);
				RectTransform rectTransform = m_LearnSkillProgressPanel.FindChildCustom<RectTransform>("gbSuccess");
				rectTransform.SetActivate(active: true);
				rectTransform.localScale = Vector3.zero;
				DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(rectTransform.DOScale(1f, 0.5f))
					.AppendInterval(1.5f)
					.OnComplete(delegate
					{
						m_LearnSkillProgressPanel.GetOrAddComponent<CanvasGroup>().DOFade(0f, 0.5f).OnComplete(delegate
						{
							callBack?.Invoke();
						});
					});
			});
	}

	private void RemoveChilds(RectTransform rectTransform)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 1; i < rectTransform.childCount; i++)
		{
			list.Add(rectTransform.GetChild(i).gameObject);
		}
		foreach (GameObject item in list)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
	}

	public void HideAllContentPrefab()
	{
		foreach (RectTransform item in m_CreatedContentPrefab)
		{
			item.SetActivate(active: false);
		}
	}

	public RectTransform GetOrCreatedOneContentPrefab()
	{
		RectTransform rectTransform = m_CreatedContentPrefab.Where((RectTransform e) => !e.gameObject.activeSelf).FirstOrDefault();
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_ContentPrefab, m_Content);
			m_CreatedContentPrefab.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		return rectTransform;
	}

	private void OnToggleClick(bool isOn, TextMeshProUGUI text)
	{
		ColorUtility.TryParseHtmlString(isOn ? "#141313" : "#f0f0f0", out var color);
		text.color = color;
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				m_IsOnToggleIndex = i;
				switch (i)
				{
				case 0:
					AudioController.PlayBtn("system_jiaohubidou", mbOverlap: true);
					break;
				case 1:
					AudioController.PlayBtn("system_jiaohubidou", mbOverlap: true);
					break;
				case 2:
					AudioController.PlayBtn("system_jiaohubidou", mbOverlap: true);
					break;
				case 3:
					AudioController.PlayBtn("system_jiaohubidou", mbOverlap: true);
					break;
				}
			}
		}
		Refresh();
	}

	public void SetTargetNpc(NpcEntity npcEntity)
	{
		m_NpcEntity = npcEntity;
		(m_NpcEntity.m_UnitController as NpcController)?.EnterChat();
		Refresh();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QING_JIAO_VIEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		RefreshToggles();
	}

	protected override void OnClose()
	{
		OnClickClose();
	}

	public void OnClickClose()
	{
		AudioController.PlayBtn("system_tongyongguan");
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
		(m_NpcEntity.m_UnitController as NpcController)?.LeaveChat();
		base.OnClose();
	}
}
