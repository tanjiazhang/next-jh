using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JueYingLouView : Form
{
	public RectTransform bg;

	public RectTransform xuanzejiemianPanel;

	public RectTransform xuanzepaichurenPanel;

	public RectTransform chourenPanel;

	public Button closeBtn;

	public Button backBtn;

	public Button laofanBtn;

	public Button mingbaiBtn;

	public RectTransform paichuimage;

	public RectTransform zhongzhiimage;

	public Button tianBtn;

	public Button diBtn;

	public Button renBtn;

	public Image shashoutitleicon;

	public List<Sprite> shashoutitleiconSPS;

	public RectTransform shashouListContent;

	public RectTransform shashouListItemPrefab;

	private List<RectTransform> createdShashouListItemPrefabs = new List<RectTransform>();

	public RectTransform chourenScrollView;

	public RectTransform chourenContent;

	public RectTransform chourenItemPrefab;

	private List<RectTransform> createdChouRenListItemPrefabs = new List<RectTransform>();

	public TextMeshProUGUI xiaohaotitile;

	public TextMeshProUGUI longjiaolingtext;

	public Image longjiaolingicon;

	public TextMeshProUGUI longjiaolingcounttext;

	public TextMeshProUGUI tongqiancounttext;

	public Image wuchourenimg;

	public List<Sprite> courenXuanZHongSp = new List<Sprite>();

	private int curBusu;

	private ShaShouType selectShaShouType;

	private JueYingLouPrototype selectJueYingLouPrototype;

	private List<JueYingLouPrototype> curShowShashouPrototypes = new List<JueYingLouPrototype>();

	private List<long> curChourenIds = new List<long>();

	private long curSelectChourenId;

	private Vector2 paichuimageOriginPos;

	private Dictionary<ShaShouType, int> moneyCost = new Dictionary<ShaShouType, int>
	{
		{
			ShaShouType.天,
			1000
		},
		{
			ShaShouType.地,
			500
		},
		{
			ShaShouType.人,
			300
		}
	};

	private Dictionary<ShaShouType, int> ljlCost = new Dictionary<ShaShouType, int>
	{
		{
			ShaShouType.天,
			50
		},
		{
			ShaShouType.地,
			20
		},
		{
			ShaShouType.人,
			10
		}
	};

	protected override void Awake()
	{
		base.Awake();
		curBusu = 0;
		paichuimage.SetActivate(active: false);
		zhongzhiimage.SetActivate(active: false);
		closeBtn.onClick.AddListener(OnCloseClick);
		backBtn.onClick.AddListener(OnBackClick);
		laofanBtn.onClick.AddListener(OnNextClick);
		mingbaiBtn.onClick.AddListener(OnNextClick);
		tianBtn.onClick.AddListener(delegate
		{
			selectShaShouType = ShaShouType.天;
			OnNextClick();
		});
		diBtn.onClick.AddListener(delegate
		{
			selectShaShouType = ShaShouType.地;
			OnNextClick();
		});
		renBtn.onClick.AddListener(delegate
		{
			selectShaShouType = ShaShouType.人;
			OnNextClick();
		});
		shashouListItemPrefab.SetActivate(active: false);
		chourenItemPrefab.SetActivate(active: false);
		paichuimageOriginPos = paichuimage.anchoredPosition;
		DoCurBuSu();
	}

	private new void OnDisable()
	{
	}

	private new void OnEnable()
	{
	}

	private void OnNextClick()
	{
		curBusu++;
		DoCurBuSu();
	}

	private void OnBackClick()
	{
		curBusu--;
		DoCurBuSu();
	}

	private void DoCurBuSu()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		switch (curBusu)
		{
		case 0:
		{
			xuanzejiemianPanel.SetActivate(active: true);
			xuanzepaichurenPanel.SetActivate(active: false);
			chourenPanel.SetActivate(active: false);
			backBtn.SetActivate(active: false);
			laofanBtn.SetActivate(active: false);
			mingbaiBtn.SetActivate(active: false);
			Image tianBtnselectImg = tianBtn.transform.parent.FindChildCustom<Image>("selectImg");
			tianBtnselectImg.SetActivate(active: false);
			PointerInOutComponnet orAddComponent = tianBtn.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				tianBtnselectImg.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				tianBtnselectImg.SetActivate(active: false);
			};
			Image diBtnselectImg = diBtn.transform.parent.FindChildCustom<Image>("selectImg");
			diBtnselectImg.SetActivate(active: false);
			PointerInOutComponnet orAddComponent2 = diBtn.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent2.On_MouseIn = delegate
			{
				diBtnselectImg.SetActivate(active: true);
			};
			orAddComponent2.On_MouseOut = delegate
			{
				diBtnselectImg.SetActivate(active: false);
			};
			Image renBtnselectImg = renBtn.transform.parent.FindChildCustom<Image>("selectImg");
			renBtnselectImg.SetActivate(active: false);
			PointerInOutComponnet orAddComponent3 = renBtn.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent3.On_MouseIn = delegate
			{
				renBtnselectImg.SetActivate(active: true);
			};
			orAddComponent3.On_MouseOut = delegate
			{
				renBtnselectImg.SetActivate(active: false);
			};
			StartCoroutine(ShowDialogue(943644, 45858));
			break;
		}
		case 1:
		{
			xuanzejiemianPanel.SetActivate(active: false);
			xuanzepaichurenPanel.SetActivate(active: true);
			chourenPanel.SetActivate(active: false);
			backBtn.SetActivate(active: true);
			laofanBtn.SetActivate(active: true);
			mingbaiBtn.SetActivate(active: false);
			selectJueYingLouPrototype = null;
			List<JueYingLouPrototype> list = new List<JueYingLouPrototype>();
			List<JueYingLouPrototype> list2 = new List<JueYingLouPrototype>();
			switch (selectShaShouType)
			{
			case ShaShouType.天:
				shashoutitleicon.sprite = shashoutitleiconSPS[0];
				list2 = (from e in JueYingLouPrototype.mTemplateList
					select e.Value into e
					where e.shashoutype == 1
					select e).ToList();
				StartCoroutine(ShowDialogue(943624, 45858));
				break;
			case ShaShouType.地:
				shashoutitleicon.sprite = shashoutitleiconSPS[1];
				list2 = (from e in JueYingLouPrototype.mTemplateList
					select e.Value into e
					where e.shashoutype == 2
					select e).ToList();
				StartCoroutine(ShowDialogue(943632, 45858));
				break;
			case ShaShouType.人:
				shashoutitleicon.sprite = shashoutitleiconSPS[2];
				list2 = (from e in JueYingLouPrototype.mTemplateList
					select e.Value into e
					where e.shashoutype == 3
					select e).ToList();
				StartCoroutine(ShowDialogue(943640, 45858));
				break;
			}
			foreach (JueYingLouPrototype item4 in list2)
			{
				if (item4.npcid > 0)
				{
					if (WorldManager.Instance.GetEntity(item4.npcid) != null)
					{
						list.Add(item4);
					}
				}
				else
				{
					list.Add(item4);
				}
			}
			curShowShashouPrototypes = list;
			if (createdShashouListItemPrefabs.Count < list.Count)
			{
				for (int num = createdShashouListItemPrefabs.Count; num <= list.Count; num++)
				{
					RectTransform item = Object.Instantiate(shashouListItemPrefab, shashouListContent);
					createdShashouListItemPrefabs.Add(item);
				}
			}
			foreach (RectTransform createdShashouListItemPrefab in createdShashouListItemPrefabs)
			{
				createdShashouListItemPrefab.SetActivate(active: false);
			}
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				JueYingLouPrototype jueYingLouPrototype = list[num2];
				RectTransform rectTransform = createdShashouListItemPrefabs[num2];
				rectTransform.SetActivate(active: true);
				PointerInOutClickComponnet orAddComponent4 = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
				Image image = rectTransform.FindChildCustom<Image>("icon");
				Image component = rectTransform.FindChildCustom<Image>("select");
				Image hilight = rectTransform.FindChildCustom<Image>("hilight");
				TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("name");
				if (jueYingLouPrototype.npcid > 0)
				{
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(jueYingLouPrototype.npcid) as NpcEntity;
					image.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
					text.SetLocalText(npcEntity.GetNpcName());
				}
				else
				{
					text.SetLocalText(Stringlang.GetStr(jueYingLouPrototype.name));
					image.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, jueYingLouPrototype.headicon);
				}
				image.SetNativeSize();
				if (selectJueYingLouPrototype == jueYingLouPrototype)
				{
					component.SetActivate(active: true);
				}
				else
				{
					component.SetActivate(active: false);
				}
				orAddComponent4.On_MouseClick = delegate
				{
					selectJueYingLouPrototype = jueYingLouPrototype;
					RefreshSelectShashou();
				};
				hilight.SetActivate(active: false);
				orAddComponent4.On_MouseIn = delegate
				{
					hilight.SetActivate(active: true);
				};
				orAddComponent4.On_MouseOut = delegate
				{
					hilight.SetActivate(active: false);
				};
			}
			break;
		}
		case 2:
		{
			if (selectJueYingLouPrototype == null)
			{
				curBusu--;
				MessageBox.Instance.Show(LocalString.selectkiller, null);
				break;
			}
			xuanzejiemianPanel.SetActivate(active: false);
			xuanzepaichurenPanel.SetActivate(active: false);
			chourenPanel.SetActivate(active: true);
			backBtn.SetActivate(active: true);
			laofanBtn.SetActivate(active: false);
			mingbaiBtn.SetActivate(active: true);
			curSelectChourenId = 0L;
			switch (selectShaShouType)
			{
			case ShaShouType.天:
				xiaohaotitile.SetLocalText(LocalString.tiankiller);
				break;
			case ShaShouType.地:
				xiaohaotitile.SetLocalText(LocalString.dikiller);
				break;
			case ShaShouType.人:
				xiaohaotitile.SetLocalText(LocalString.renkiller);
				break;
			}
			foreach (long item5 in RelationShipManager.Instance.GetPositiveOrNegativeRealRelation(WorldManager.Instance.m_PlayerEntity.guid, positive: false))
			{
				if (WorldManager.Instance.GetEntity(item5) is NpcEntity npcEntity2 && npcEntity2.IsRandomNpc())
				{
					curChourenIds.Add(item5);
				}
			}
			if (curChourenIds.Count <= 0)
			{
				chourenScrollView.SetActivate(active: false);
				wuchourenimg.SetActivate(active: true);
			}
			else
			{
				curSelectChourenId = curChourenIds.First();
				chourenScrollView.SetActivate(active: true);
				wuchourenimg.SetActivate(active: false);
			}
			if (createdChouRenListItemPrefabs.Count < curChourenIds.Count)
			{
				for (int num3 = createdChouRenListItemPrefabs.Count; num3 <= curChourenIds.Count; num3++)
				{
					RectTransform item2 = Object.Instantiate(chourenItemPrefab, chourenContent);
					createdChouRenListItemPrefabs.Add(item2);
				}
			}
			foreach (RectTransform createdChouRenListItemPrefab in createdChouRenListItemPrefabs)
			{
				createdChouRenListItemPrefab.SetActivate(active: false);
			}
			for (int num4 = 0; num4 < curChourenIds.Count; num4++)
			{
				long chourenId = curChourenIds[num4];
				RectTransform one = createdChouRenListItemPrefabs[num4];
				if (!(WorldManager.Instance.GetEntity(chourenId) is NpcEntity npcEntity3) || !npcEntity3.IsRandomNpc())
				{
					continue;
				}
				one.SetActivate(active: true);
				PointerInOutClickComponnet orAddComponent5 = one.GetOrAddComponent<PointerInOutClickComponnet>();
				Image image2 = one.FindChildCustom<Image>("bg");
				Image image3 = one.FindChildCustom<Image>("icon");
				TextMeshProUGUI text2 = one.FindChildCustom<TextMeshProUGUI>("name");
				TextMeshProUGUI text3 = one.FindChildCustom<TextMeshProUGUI>("menpai");
				TextMeshProUGUI text4 = one.FindChildCustom<TextMeshProUGUI>("haoganfu");
				if (AppGame.Instance.m_MobileTest)
				{
					one.FindChildCustom<Image>("select").SetActivate(curSelectChourenId == chourenId);
				}
				else if (curSelectChourenId == chourenId)
				{
					image2.sprite = courenXuanZHongSp[1];
				}
				else
				{
					image2.sprite = courenXuanZHongSp[0];
				}
				image3.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity3.GetHeadIcon().ToString());
				image3.SetNativeSize();
				text2.SetLocalText(npcEntity3.GetNpcName());
				text3.SetLocalText(Singleton<MenPaiManager>.Instance.GetNpcMenPaiName(npcEntity3.guid));
				int haoganValue = RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, chourenId);
				text4.SetLocalText(LocalString.haogandu + haoganValue);
				orAddComponent5.On_MouseClick = delegate
				{
					curSelectChourenId = chourenId;
					for (int i = 0; i < curChourenIds.Count; i++)
					{
						_ = curChourenIds[i];
						Image image4 = createdChouRenListItemPrefabs[i].FindChildCustom<Image>("bg");
						if (AppGame.Instance.m_MobileTest)
						{
							one.FindChildCustom<Image>("select").SetActivate(curSelectChourenId == chourenId);
						}
						else if (curSelectChourenId == chourenId)
						{
							image4.sprite = courenXuanZHongSp[1];
						}
						else
						{
							image4.sprite = courenXuanZHongSp[0];
						}
					}
				};
			}
			Item item3 = new Item();
			item3.Create(ItemPrototype.GetItemPrototype(BuYeJingManager.m_LongJiaoLingItemId));
			longjiaolingtext.SetLocalText(item3.NameDes_NOS);
			longjiaolingicon.sprite = item3.Icon_NOS();
			int num5 = ljlCost[selectShaShouType];
			int num6 = moneyCost[selectShaShouType];
			int itemCount2 = playerEntity.m_itemStorage.GetItemCount(BuYeJingManager.m_LongJiaoLingItemId);
			int attriResult = playerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			if (itemCount2 < num5)
			{
				longjiaolingcounttext.SetLocalText($"<color=#d45b5b>{itemCount2}</color>/{num5}");
			}
			else
			{
				longjiaolingcounttext.SetLocalText($"{itemCount2}/{num5}");
			}
			if (attriResult < num6)
			{
				tongqiancounttext.SetLocalText($"<color=#d45b5b>{attriResult}</color>/{num6}");
			}
			else
			{
				tongqiancounttext.SetLocalText($"{attriResult}/{num6}");
			}
			break;
		}
		case 3:
		{
			if (curChourenIds.Count <= 0 || curSelectChourenId == 0L)
			{
				StartCoroutine(Show中断Anim());
				break;
			}
			int needLJLCount = ljlCost[selectShaShouType];
			int needMoney = moneyCost[selectShaShouType];
			int itemCount = playerEntity.m_itemStorage.GetItemCount(BuYeJingManager.m_LongJiaoLingItemId);
			if (playerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < needMoney)
			{
				MessageBox.Instance.Show(LocalString.moneyunsatisfied, delegate
				{
					StartCoroutine(Show中断Anim(943625));
				}, confirmBtnOnly: true);
				break;
			}
			if (itemCount < needLJLCount)
			{
				MessageBox.Instance.Show(LocalString.nolongjiao, delegate
				{
					StartCoroutine(Show中断Anim(943625));
				}, confirmBtnOnly: true);
				break;
			}
			MessageBox.Instance.Show(LocalString.payforkillman, delegate
			{
				playerEntity.m_AttriManager.ModAttriField(AttriType.Money, -needMoney);
				playerEntity.m_itemStorage.RemoveItem(BuYeJingManager.m_LongJiaoLingItemId, needLJLCount);
				NpcEntity npcEntity4 = WorldManager.Instance.GetEntity(curSelectChourenId) as NpcEntity;
				bool flag = false;
				switch (selectShaShouType)
				{
				case ShaShouType.天:
					if (npcEntity4.jingjieGangLevel < 10)
					{
						flag = true;
						NpcEntity npcEntity5 = WorldManager.Instance.GetEntity(selectJueYingLouPrototype.npcid) as NpcEntity;
						if ((npcEntity5 != null && npcEntity4.jingjieGangLevel == 10) || npcEntity4.jingjieGangLevel == 11)
						{
							if (Stringlang.GetStr(selectJueYingLouPrototype.name) == LocalString.youying)
							{
								int attriResult2 = npcEntity5.m_AttriManager.GetAttriResult(AttriType.Yin);
								int attriResult3 = npcEntity4.m_AttriManager.GetAttriResult(AttriType.Rou);
								if (attriResult2 < attriResult3)
								{
									flag = false;
								}
							}
							else if (Stringlang.GetStr(selectJueYingLouPrototype.name) == LocalString.chongren)
							{
								int attriResult4 = npcEntity5.m_AttriManager.GetAttriResult(AttriType.Gang);
								int attriResult5 = npcEntity4.m_AttriManager.GetAttriResult(AttriType.Du);
								if (attriResult4 < attriResult5)
								{
									flag = false;
								}
							}
							else if (Stringlang.GetStr(selectJueYingLouPrototype.name) == LocalString.xiuluo)
							{
								int attriResult6 = npcEntity5.m_AttriManager.GetAttriResult(AttriType.Du);
								int attriResult7 = npcEntity4.m_AttriManager.GetAttriResult(AttriType.Yang);
								if (attriResult6 < attriResult7)
								{
									flag = false;
								}
							}
							else if (Stringlang.GetStr(selectJueYingLouPrototype.name) == LocalString.yueming)
							{
								int attriResult8 = npcEntity5.m_AttriManager.GetAttriResult(AttriType.Rou);
								int attriResult9 = npcEntity4.m_AttriManager.GetAttriResult(AttriType.Gang);
								if (attriResult8 < attriResult9)
								{
									flag = false;
								}
							}
							else if (Stringlang.GetStr(selectJueYingLouPrototype.name) == LocalString.tianyan)
							{
								int attriResult10 = npcEntity5.m_AttriManager.GetAttriResult(AttriType.Yang);
								int attriResult11 = npcEntity4.m_AttriManager.GetAttriResult(AttriType.Yin);
								if (attriResult10 < attriResult11)
								{
									flag = false;
								}
							}
						}
					}
					break;
				case ShaShouType.地:
					if (npcEntity4.jingjieGangLevel < 7)
					{
						flag = true;
					}
					if (selectJueYingLouPrototype.jingjielevel > 0)
					{
						flag = ((npcEntity4.jingjieGangLevel < selectJueYingLouPrototype.jingjielevel) ? true : false);
					}
					break;
				case ShaShouType.人:
					if (npcEntity4.jingjieGangLevel < 3)
					{
						flag = true;
					}
					break;
				}
				if (flag)
				{
					playerEntity.m_MailManager.AddMail(45858L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_绝影楼杀人杀完了, -1, string.Format(LocalString.jueyingtaskcomplete, npcEntity4.guid, npcEntity4.GetNpcName()), 0, 5f, null, new List<long> { -1126L });
				}
				else
				{
					playerEntity.m_MailManager.AddMail(45858L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_绝影楼杀人杀完了, -1, LocalString.reselect, 0, 5f, null, new List<long> { -1127L });
				}
				StartCoroutine(ShowPaiChuAnim());
			}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
			{
				curBusu--;
			});
			break;
		}
		}
	}

	private IEnumerator ShowDialogue(int dialogueId, int npcId)
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView)?.OnClickClose();
		yield return null;
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.SetFiniseNotClose(notClose: false, null, notShowLeft: true, notHideAnim: true, notCloseHideBg: false);
		obj.ShowNpcTalk(dialogueId, npcId, showInteract: false, useNpcName: true);
	}

	private IEnumerator Show中断Anim(int dialogueId = 943610)
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView)?.OnClickClose(isFinishNotClose: true);
		yield return null;
		xuanzejiemianPanel.SetActivate(active: false);
		xuanzepaichurenPanel.SetActivate(active: false);
		chourenPanel.SetActivate(active: false);
		closeBtn.SetActivate(active: false);
		backBtn.SetActivate(active: false);
		laofanBtn.SetActivate(active: false);
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.SetFiniseNotClose(notClose: true, null, notShowLeft: true, notHideAnim: true, notCloseHideBg: false);
		obj.ShowNpcTalk(dialogueId, 45858L, showInteract: false, useNpcName: true);
		bg.SetActivate(active: false);
		zhongzhiimage.SetActivate(active: true);
		CanvasGroup canvasGroup = zhongzhiimage.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		Vector2 endValue = paichuimageOriginPos - new Vector2(Screen.width / 2, 0f);
		zhongzhiimage.anchoredPosition = paichuimageOriginPos + new Vector2(Screen.width / 2, 0f);
		DOTween.Sequence().Append(DOTween.To(() => canvasGroup.alpha, delegate(float alpha)
		{
			canvasGroup.alpha = alpha;
		}, 1f, 1f)).Join(zhongzhiimage.DOAnchorPos(paichuimageOriginPos, 1f))
			.AppendInterval(1f)
			.Append(DOTween.To(() => canvasGroup.alpha, delegate(float alpha)
			{
				canvasGroup.alpha = alpha;
			}, 0f, 1f))
			.Join(zhongzhiimage.DOAnchorPos(endValue, 1f))
			.OnComplete(delegate
			{
				OnCloseClick();
			});
	}

	private IEnumerator ShowPaiChuAnim()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView)?.OnClickClose(isFinishNotClose: true);
		yield return null;
		xuanzejiemianPanel.SetActivate(active: false);
		xuanzepaichurenPanel.SetActivate(active: false);
		chourenPanel.SetActivate(active: false);
		closeBtn.SetActivate(active: false);
		backBtn.SetActivate(active: false);
		laofanBtn.SetActivate(active: false);
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.SetFiniseNotClose(notClose: true, null, notShowLeft: true, notHideAnim: true, notCloseHideBg: false);
		obj.ShowNpcTalk(943609L, 45858L, showInteract: false, useNpcName: true);
		bg.SetActivate(active: false);
		paichuimage.SetActivate(active: true);
		CanvasGroup canvasGroup = paichuimage.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		Vector2 endValue = paichuimageOriginPos - new Vector2(Screen.width / 2, 0f);
		paichuimage.anchoredPosition = paichuimageOriginPos + new Vector2(Screen.width / 2, 0f);
		DOTween.Sequence().Append(DOTween.To(() => canvasGroup.alpha, delegate(float alpha)
		{
			canvasGroup.alpha = alpha;
		}, 1f, 1f)).Join(paichuimage.DOAnchorPos(paichuimageOriginPos, 1f))
			.AppendInterval(1f)
			.Append(DOTween.To(() => canvasGroup.alpha, delegate(float alpha)
			{
				canvasGroup.alpha = alpha;
			}, 0f, 1f))
			.Join(paichuimage.DOAnchorPos(endValue, 1f))
			.OnComplete(delegate
			{
				OnCloseClick();
			});
	}

	private void RefreshSelectShashou()
	{
		for (int i = 0; i < curShowShashouPrototypes.Count; i++)
		{
			JueYingLouPrototype jueYingLouPrototype = curShowShashouPrototypes[i];
			RectTransform rectTransform = createdShashouListItemPrefabs[i];
			rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			rectTransform.FindChildCustom<Image>("icon");
			Image component = rectTransform.FindChildCustom<Image>("select");
			rectTransform.FindChildCustom<Image>("hilight");
			rectTransform.FindChildCustom<TextMeshProUGUI>("name");
			if (selectJueYingLouPrototype == jueYingLouPrototype)
			{
				component.SetActivate(active: true);
			}
			else
			{
				component.SetActivate(active: false);
			}
		}
	}

	private void OnCloseClick()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView)?.OnClickClose(isFinishNotClose: true);
		if (!SafeClose())
		{
			Close();
		}
	}
}
