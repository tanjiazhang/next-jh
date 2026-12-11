using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZhongMenDaBiView : Form
{
	public TextMeshProUGUI titleText;

	public Button m_helpbtn;

	public Button m_closebtn;

	public Button m_startbutton;

	public RectTransform dangqianchangcibg;

	public Image dangqianchangciImage;

	public TextMeshProUGUI dangqianchangcitext;

	public List<Sprite> dangqianchangciImageSP = new List<Sprite>();

	public RectTransform changcikuang;

	public TextMeshProUGUI m_changcitext;

	public RectTransform duishoujieweibg;

	public Image duishoujieweiImage;

	public TextMeshProUGUI duishoujieweiText;

	public List<Sprite> duishoujieweiImageSP = new List<Sprite>();

	public List<Sprite> m_DuiShouJieWeiSP;

	public List<Sprite> m_WeaponTypeSP;

	public List<Sprite> m_ShuXingTypeSP;

	public List<Sprite> m16rankgroupKuangSP;

	public List<Sprite> m8and4rankgroupKuangSP;

	private RectTransform m16rankgroup;

	private RectTransform m8and4rankgroup;

	private RectTransform m2rankgroup;

	private List<RectTransform> m_16RankGos = new List<RectTransform>();

	private List<RectTransform> m_8And4RankGos = new List<RectTransform>();

	private RectTransform m_jiangmouseexitrect;

	private RectTransform m_jiang1;

	private RectTransform m_jiang2;

	private RectTransform m_jiang3;

	private RectTransform m_jianglistbg;

	private RectTransform m_jianglistbg_itemPrefab;

	private List<RectTransform> m_CreatedItemPrefabs = new List<RectTransform>();

	public RectTransform jianglibg;

	public RectTransform huoshengjianglibg;

	public RectTransform huoshengjianglibgContent;

	public RectTransform huoshengjianglibgItemPrefab;

	private List<RectTransform> m_CreatedHuoShengJiangliItemPrefabs = new List<RectTransform>();

	public Image title;

	public Sprite zhongmendabiTitleSP;

	public Sprite yiwuhuiyouTitleSP;

	public Sprite dengmentiaozhanTitleSP;

	public Image juezhanimg;

	public Sprite juezhanimgSP;

	public Sprite duizhanimgSP;

	public Button jianglibtn;

	public RectTransform jianglipanel;

	public RectTransform jiangli1;

	public RectTransform jiangli2;

	public RectTransform jiangli3;

	public RectTransform jiangliPrefab;

	private Image m_Quan1;

	private Image m_Quan2;

	private Image m_Quan3;

	private Sequence m_S1;

	private Sequence m_S2;

	private Sequence m_S3;

	private bool m_ShowEffect;

	public Action m_TaoPao;

	public Action m_JiXu;

	private bool m_Init;

	protected override void Awake()
	{
		base.Awake();
		Init();
		m_DisableEscClose = true;
	}

	public void Init()
	{
		if (!m_Init)
		{
			m_Init = true;
			m_closebtn.onClick.AddListener(delegate
			{
				OnClickClose();
			});
			m_startbutton.onClick.AddListener(delegate
			{
				OnClickStart();
			});
			m16rankgroup = base.transform.FindChildCustom<RectTransform>("16rankgroup");
			for (int num = 0; num < m16rankgroup.childCount; num++)
			{
				m_16RankGos.Add(m16rankgroup.GetChild(num).GetComponent<RectTransform>());
			}
			m8and4rankgroup = base.transform.FindChildCustom<RectTransform>("8and4rankgroup");
			for (int num2 = 0; num2 < m8and4rankgroup.childCount; num2++)
			{
				m_8And4RankGos.Add(m8and4rankgroup.GetChild(num2).GetComponent<RectTransform>());
			}
			m2rankgroup = base.transform.FindChildCustom<RectTransform>("2rankgroup");
			m_closebtn.onClick.AddListener(delegate
			{
				OnClickClose();
			});
			m_Quan1 = base.transform.FindChildCustom<Image>("m_Quan1");
			m_Quan2 = base.transform.FindChildCustom<Image>("m_Quan2");
			m_Quan3 = base.transform.FindChildCustom<Image>("m_Quan3");
			PointerInOutClickComponnet orAddComponent = m_startbutton.transform.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				ShowEffect(show: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				ShowEffect(show: true);
			};
			m_jiangmouseexitrect = base.transform.FindChildCustom<RectTransform>("jiangmouseexitrect");
			m_jiangmouseexitrect.SetActivate(active: false);
			m_jiang1 = base.transform.FindChildCustom<RectTransform>("jiang1");
			m_jiang2 = base.transform.FindChildCustom<RectTransform>("jiang2");
			m_jiang3 = base.transform.FindChildCustom<RectTransform>("jiang3");
			m_jianglistbg = base.transform.FindChildCustom<RectTransform>("jianglistbg");
			m_jianglistbg.SetActivate(active: false);
			m_jianglistbg_itemPrefab = m_jianglistbg.FindChildCustom<RectTransform>("itemPrefab");
			m_jianglistbg_itemPrefab.SetActivate(active: false);
			jianglibg.SetActivate(active: false);
			jianglibtn.SetActivate(active: false);
			huoshengjianglibg.SetActivate(active: false);
			huoshengjianglibgItemPrefab.SetActivate(active: false);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (m_ShowEffect)
		{
			if (m_S1 == null)
			{
				CanvasGroup cg = m_Quan1.GetOrAddComponent<CanvasGroup>();
				m_S1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan1.rectTransform.DOScale(1.5f, 0.5f))
					.Join(cg.DOFade(0f, 0.5f))
					.OnComplete(delegate
					{
						m_Quan1.rectTransform.localScale = Vector3.one;
						cg.alpha = 1f;
						m_S1 = null;
					});
			}
			if (m_S2 == null)
			{
				CanvasGroup cg2 = m_Quan2.GetOrAddComponent<CanvasGroup>();
				m_S2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan2.rectTransform.DOScale(1.5f, 0.5f))
					.Join(cg2.DOFade(0f, 0.5f))
					.OnComplete(delegate
					{
						m_Quan2.rectTransform.localScale = Vector3.one;
						cg2.alpha = 1f;
						m_S2 = null;
					});
			}
			if (m_S3 == null)
			{
				CanvasGroup cg3 = m_Quan3.GetOrAddComponent<CanvasGroup>();
				m_S3 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan3.rectTransform.DOScale(1.5f, 0.5f))
					.Join(cg3.DOFade(0f, 0.5f))
					.OnComplete(delegate
					{
						m_Quan3.rectTransform.localScale = Vector3.one;
						cg3.alpha = 1f;
						m_S3 = null;
					});
			}
		}
		if (m_jiangmouseexitrect.gameObject.activeSelf && !RectTransformUtility.RectangleContainsScreenPoint(m_jiangmouseexitrect, Input.mousePosition, AppGame.Instance.uiCamera) && !RectTransformUtility.RectangleContainsScreenPoint(m_jiang1, Input.mousePosition, AppGame.Instance.uiCamera) && !RectTransformUtility.RectangleContainsScreenPoint(m_jiang2, Input.mousePosition, AppGame.Instance.uiCamera) && !RectTransformUtility.RectangleContainsScreenPoint(m_jiang3, Input.mousePosition, AppGame.Instance.uiCamera))
		{
			m_jianglistbg.SetActivate(active: false);
			m_jiangmouseexitrect.SetActivate(active: false);
		}
	}

	public void ResetUI()
	{
		Init();
		dangqianchangcibg.SetActivate(active: true);
		changcikuang.SetActivate(active: true);
		duishoujieweibg.SetActivate(active: false);
		m_jianglistbg.SetActivate(active: false);
		jianglibg.SetActivate(!AppGame.Instance.m_MobileTest);
		jianglibtn.SetActivate(active: true);
		huoshengjianglibg.SetActivate(active: false);
		title.sprite = zhongmendabiTitleSP;
		juezhanimg.sprite = juezhanimgSP;
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		ZhongMenDaBiInfo currentDoingDaBi = Singleton<MenPaiZhongMenDaBiManager>.Instance.m_CurrentDoingDaBi;
		Dictionary<int, List<Item>> rewardItems = Singleton<MenPaiZhongMenDaBiManager>.Instance.GetRewardItems();
		switch (currentDoingDaBi.currentRound)
		{
		case 1:
		{
			m16rankgroup.SetActivate(active: true);
			m8and4rankgroup.SetActivate(active: false);
			m2rankgroup.SetActivate(active: false);
			m_changcitext.SetLocalText(LocalString.changcititle);
			dangqianchangciImage.sprite = dangqianchangciImageSP[0];
			if (dangqianchangcitext != null)
			{
				dangqianchangcitext.SetLocalText(LocalStringArray.zhongmenchangcis[0]);
			}
			long npcId = currentDoingDaBi.duiZhanZu[playerEntity.guid];
			SetOneRankUI(playerEntity.guid, m_16RankGos[0], 0);
			SetOneRankUI(npcId, m_16RankGos[0], 1);
			int num = 0;
			foreach (KeyValuePair<long, long> item in currentDoingDaBi.duiZhanZu)
			{
				if (item.Key != playerEntity.guid)
				{
					num++;
					long key = item.Key;
					long value = item.Value;
					SetOneRankUI(key, m_16RankGos[num], 0);
					SetOneRankUI(value, m_16RankGos[num], 1);
				}
			}
			break;
		}
		case 2:
		{
			m16rankgroup.SetActivate(active: false);
			m8and4rankgroup.SetActivate(active: true);
			m2rankgroup.SetActivate(active: false);
			m_changcitext.SetLocalText(LocalString.changcititle2);
			dangqianchangciImage.sprite = dangqianchangciImageSP[1];
			if (dangqianchangcitext != null)
			{
				dangqianchangcitext.SetLocalText(LocalStringArray.zhongmenchangcis[1]);
			}
			long npcId3 = currentDoingDaBi.duiZhanZu[playerEntity.guid];
			SetOneRankUI(playerEntity.guid, m_8And4RankGos[0], 0);
			SetOneRankUI(npcId3, m_8And4RankGos[0], 1);
			int num4 = 0;
			foreach (KeyValuePair<long, long> item2 in currentDoingDaBi.duiZhanZu)
			{
				if (item2.Key != playerEntity.guid)
				{
					num4++;
					long key3 = item2.Key;
					long value3 = item2.Value;
					SetOneRankUI(key3, m_8And4RankGos[num4], 0);
					SetOneRankUI(value3, m_8And4RankGos[num4], 1);
				}
			}
			break;
		}
		case 3:
		{
			m16rankgroup.SetActivate(active: false);
			m8and4rankgroup.SetActivate(active: true);
			m2rankgroup.SetActivate(active: false);
			m_changcitext.SetLocalText(LocalString.changcititle3);
			dangqianchangciImage.sprite = dangqianchangciImageSP[2];
			if (dangqianchangcitext != null)
			{
				dangqianchangcitext.SetLocalText(LocalStringArray.zhongmenchangcis[2]);
			}
			long npcId2 = currentDoingDaBi.duiZhanZu[playerEntity.guid];
			SetOneRankUI(playerEntity.guid, m_8And4RankGos[0], 0);
			SetOneRankUI(npcId2, m_8And4RankGos[0], 1);
			int num2 = 0;
			foreach (KeyValuePair<long, long> item3 in currentDoingDaBi.duiZhanZu)
			{
				if (item3.Key != playerEntity.guid)
				{
					num2++;
					long key2 = item3.Key;
					long value2 = item3.Value;
					m_8And4RankGos[num2].SetActivate(active: true);
					SetOneRankUI(key2, m_8And4RankGos[num2], 0);
					SetOneRankUI(value2, m_8And4RankGos[num2], 1);
				}
			}
			for (int num3 = currentDoingDaBi.duiZhanZu.Count; num3 < m_8And4RankGos.Count; num3++)
			{
				m_8And4RankGos[num3].SetActivate(active: false);
			}
			break;
		}
		case 4:
		{
			m16rankgroup.SetActivate(active: false);
			m8and4rankgroup.SetActivate(active: false);
			m2rankgroup.SetActivate(active: true);
			m_changcitext.SetLocalText(LocalString.changcititle4);
			dangqianchangciImage.sprite = dangqianchangciImageSP[3];
			if (dangqianchangcitext != null)
			{
				dangqianchangcitext.SetLocalText(LocalStringArray.zhongmenchangcis[3]);
			}
			if (currentDoingDaBi.is34bi)
			{
				dangqianchangciImage.sprite = dangqianchangciImageSP[4];
				m_changcitext.SetLocalText(LocalString.changci_jiasai);
				if (dangqianchangcitext != null)
				{
					dangqianchangcitext.SetLocalText(LocalStringArray.zhongmenchangcis[4]);
				}
			}
			long guid = currentDoingDaBi.duiZhanZu[playerEntity.guid];
			NpcEntity targetNpcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
			Image image = m2rankgroup.FindChildCustom<Image>("playerIcon");
			TextMeshProUGUI text = m2rankgroup.FindChildCustom<RectTransform>("playernamebg").FindChildCustom<TextMeshProUGUI>("nametext");
			Image image2 = m2rankgroup.FindChildCustom<Image>("playerwuqiimg");
			Image image3 = m2rankgroup.FindChildCustom<Image>("playershuxing");
			image.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
			image.SetNativeSize();
			text.SetLocalText(playerEntity.GetNpcName());
			Item equipedWeapon = playerEntity.m_itemStorage.GetEquipedWeapon();
			if (equipedWeapon != null)
			{
				ItemEquip equip = equipedWeapon.GetEquip();
				if (equip.subTypeId == 0)
				{
					image2.sprite = m_WeaponTypeSP[0];
				}
				else if (equip.subTypeId == 1)
				{
					image2.sprite = m_WeaponTypeSP[1];
				}
				else if (equip.subTypeId == 2)
				{
					image2.sprite = m_WeaponTypeSP[2];
				}
				else if (equip.subTypeId == 3)
				{
					image2.sprite = m_WeaponTypeSP[3];
				}
			}
			else
			{
				image2.sprite = m_WeaponTypeSP[3];
			}
			switch (playerEntity.GetMaxPianXiangState())
			{
			case PIANXIANG_STATE.PV_YIN:
				image3.sprite = m_ShuXingTypeSP[0];
				break;
			case PIANXIANG_STATE.PV_YANG:
				image3.sprite = m_ShuXingTypeSP[1];
				break;
			case PIANXIANG_STATE.PV_GANG:
				image3.sprite = m_ShuXingTypeSP[2];
				break;
			case PIANXIANG_STATE.PV_ROU:
				image3.sprite = m_ShuXingTypeSP[3];
				break;
			case PIANXIANG_STATE.PV_DU:
				image3.sprite = m_ShuXingTypeSP[4];
				break;
			}
			Image image4 = m2rankgroup.FindChildCustom<Image>("targetIcon");
			TextMeshProUGUI text2 = m2rankgroup.FindChildCustom<RectTransform>("targetnamebg").FindChildCustom<TextMeshProUGUI>("nametext");
			Image image5 = m2rankgroup.FindChildCustom<Image>("targetwuqiimg");
			Image image6 = m2rankgroup.FindChildCustom<Image>("targetshuxing");
			Image targetselectbtn = m2rankgroup.FindChildCustom<Image>("targetselectbtn");
			image4.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, targetNpcEntity.GetHeadIcon().ToString());
			image4.SetNativeSize();
			text2.SetLocalText(targetNpcEntity.GetNpcName());
			equipedWeapon = playerEntity.m_itemStorage.GetEquipedWeapon();
			if (equipedWeapon != null)
			{
				ItemEquip equip2 = equipedWeapon.GetEquip();
				if (equip2.subTypeId == 0)
				{
					image5.sprite = m_WeaponTypeSP[0];
				}
				else if (equip2.subTypeId == 1)
				{
					image5.sprite = m_WeaponTypeSP[1];
				}
				else if (equip2.subTypeId == 2)
				{
					image5.sprite = m_WeaponTypeSP[2];
				}
				else if (equip2.subTypeId == 3)
				{
					image5.sprite = m_WeaponTypeSP[3];
				}
			}
			else
			{
				image5.sprite = m_WeaponTypeSP[3];
			}
			switch (targetNpcEntity.GetMaxPianXiangState())
			{
			case PIANXIANG_STATE.PV_YIN:
				image6.sprite = m_ShuXingTypeSP[0];
				break;
			case PIANXIANG_STATE.PV_YANG:
				image6.sprite = m_ShuXingTypeSP[1];
				break;
			case PIANXIANG_STATE.PV_GANG:
				image6.sprite = m_ShuXingTypeSP[2];
				break;
			case PIANXIANG_STATE.PV_ROU:
				image6.sprite = m_ShuXingTypeSP[3];
				break;
			case PIANXIANG_STATE.PV_DU:
				image6.sprite = m_ShuXingTypeSP[4];
				break;
			}
			targetselectbtn.SetActivate(active: true);
			targetselectbtn.color = new Color(1f, 1f, 1f, 0f);
			PointerInOutClickComponnet orAddComponent = targetselectbtn.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				targetselectbtn.color = new Color(1f, 1f, 1f, 1f);
			};
			orAddComponent.On_MouseOut = delegate
			{
				targetselectbtn.color = new Color(1f, 1f, 1f, 0f);
			};
			orAddComponent.On_MouseClick = delegate
			{
				Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(targetNpcEntity);
			};
			break;
		}
		}
		PointerInOutClickComponnet orAddComponent2 = m_jiang1.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseIn = delegate
		{
			ShowJiangLiList(rewardItems[1]);
		};
		orAddComponent2.On_MouseOut = delegate
		{
			if (!RectTransformUtility.RectangleContainsScreenPoint(m_jiangmouseexitrect, Input.mousePosition, AppGame.Instance.uiCamera))
			{
				m_jianglistbg.SetActivate(active: false);
				m_jiangmouseexitrect.SetActivate(active: false);
			}
		};
		PointerInOutClickComponnet orAddComponent3 = m_jiang2.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent3.On_MouseIn = delegate
		{
			ShowJiangLiList(rewardItems[2]);
		};
		orAddComponent3.On_MouseOut = delegate
		{
			if (!RectTransformUtility.RectangleContainsScreenPoint(m_jiangmouseexitrect, Input.mousePosition, AppGame.Instance.uiCamera))
			{
				m_jianglistbg.SetActivate(active: false);
				m_jiangmouseexitrect.SetActivate(active: false);
			}
		};
		PointerInOutClickComponnet orAddComponent4 = m_jiang3.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent4.On_MouseIn = delegate
		{
			ShowJiangLiList(rewardItems[3]);
		};
		orAddComponent4.On_MouseOut = delegate
		{
			if (!RectTransformUtility.RectangleContainsScreenPoint(m_jiangmouseexitrect, Input.mousePosition, AppGame.Instance.uiCamera))
			{
				m_jianglistbg.SetActivate(active: false);
				m_jiangmouseexitrect.SetActivate(active: false);
			}
		};
		if (jianglibtn != null)
		{
			jianglibtn.onClick.RemoveAllListeners();
			jianglibtn.onClick.AddListener(delegate
			{
				jianglipanel.SetActivate(active: true);
				RefreshJiangli(jiangli1, rewardItems[1]);
				RefreshJiangli(jiangli2, rewardItems[2]);
				RefreshJiangli(jiangli3, rewardItems[3]);
			});
		}
	}

	public void ResetUIQieCuoUI(MenPaiEntity menPaiEntity, bool isTiaoZhan = false)
	{
		Init();
		dangqianchangcibg.SetActivate(active: false);
		changcikuang.SetActivate(active: false);
		duishoujieweibg.SetActivate(active: true);
		m_jianglistbg.SetActivate(active: false);
		jianglibg.SetActivate(active: false);
		jianglibtn.SetActivate(active: false);
		huoshengjianglibg.SetActivate(active: true);
		title.sprite = yiwuhuiyouTitleSP;
		if (isTiaoZhan)
		{
			title.sprite = dengmentiaozhanTitleSP;
		}
		juezhanimg.sprite = duizhanimgSP;
		m16rankgroup.SetActivate(active: false);
		m8and4rankgroup.SetActivate(active: false);
		m2rankgroup.SetActivate(active: true);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		long guid = menPaiEntity.GetCurrentQieCuoNpcId();
		if (isTiaoZhan)
		{
			guid = menPaiEntity.GetCurrentTiaoZhanNpc();
		}
		NpcEntity targetNpcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		MenPaiMenType npcMenPaiMenType = menPaiEntity.GetNpcMenPaiMenType(guid);
		switch (npcMenPaiMenType)
		{
		case MenPaiMenType.外门:
			duishoujieweiImage.sprite = m_DuiShouJieWeiSP[0];
			break;
		case MenPaiMenType.内门:
			duishoujieweiImage.sprite = m_DuiShouJieWeiSP[1];
			break;
		case MenPaiMenType.关门:
			duishoujieweiImage.sprite = m_DuiShouJieWeiSP[2];
			break;
		case MenPaiMenType.亲传:
			duishoujieweiImage.sprite = m_DuiShouJieWeiSP[3];
			break;
		}
		if (duishoujieweiText != null)
		{
			duishoujieweiText.SetLocalText(LocalStringArray.zhongmenlevels[(int)(npcMenPaiMenType - 1)]);
		}
		foreach (RectTransform createdItemPrefab in m_CreatedItemPrefabs)
		{
			createdItemPrefab.SetActivate(active: false);
		}
		List<Item> list = menPaiEntity.GetQieCuoRewardItemList();
		if (isTiaoZhan)
		{
			list = menPaiEntity.GetTiaoZhanRewardItemList();
		}
		while (list.Count > m_CreatedHuoShengJiangliItemPrefabs.Count)
		{
			RectTransform item = UnityEngine.Object.Instantiate(huoshengjianglibgItemPrefab, huoshengjianglibgItemPrefab.parent);
			m_CreatedHuoShengJiangliItemPrefabs.Add(item);
		}
		for (int i = 0; i < list.Count; i++)
		{
			Item item2 = list[i];
			item2.GetItemPro();
			RectTransform rectTransform = m_CreatedHuoShengJiangliItemPrefabs[i];
			rectTransform.SetActivate(active: true);
			Image component = rectTransform.GetComponent<Image>();
			Image image = rectTransform.FindChildCustom<Image>("icon");
			TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("nametext");
			TextMeshProUGUI text2 = rectTransform.FindChildCustom<TextMeshProUGUI>("counttext");
			component.sprite = Tools.GetIconByQua(item2.m_Quality);
			image.sprite = item2.Icon_NOS();
			text.SetLocalText(item2.NameDes_NOS);
			text2.SetLocalText(item2.GetOverlap().ToString());
			PointerInOutClickComponnet orAddComponent = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item2);
				};
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item2);
			};
			orAddComponent.On_MouseOut = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
			};
		}
		Image image2 = m2rankgroup.FindChildCustom<Image>("playerIcon");
		TextMeshProUGUI text3 = m2rankgroup.FindChildCustom<RectTransform>("playernamebg").FindChildCustom<TextMeshProUGUI>("nametext");
		Image image3 = m2rankgroup.FindChildCustom<Image>("playerwuqiimg");
		Image image4 = m2rankgroup.FindChildCustom<Image>("playershuxing");
		image2.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
		image2.SetNativeSize();
		text3.SetLocalText(playerEntity.GetNpcName());
		Item equipedWeapon = playerEntity.m_itemStorage.GetEquipedWeapon();
		if (equipedWeapon != null)
		{
			ItemEquip equip = equipedWeapon.GetEquip();
			if (equip.subTypeId == 0)
			{
				image3.sprite = m_WeaponTypeSP[0];
			}
			else if (equip.subTypeId == 1)
			{
				image3.sprite = m_WeaponTypeSP[1];
			}
			else if (equip.subTypeId == 2)
			{
				image3.sprite = m_WeaponTypeSP[2];
			}
			else if (equip.subTypeId == 3)
			{
				image3.sprite = m_WeaponTypeSP[3];
			}
		}
		else
		{
			image3.sprite = m_WeaponTypeSP[3];
		}
		switch (playerEntity.GetMaxPianXiangState())
		{
		case PIANXIANG_STATE.PV_YIN:
			image4.sprite = m_ShuXingTypeSP[0];
			break;
		case PIANXIANG_STATE.PV_YANG:
			image4.sprite = m_ShuXingTypeSP[1];
			break;
		case PIANXIANG_STATE.PV_GANG:
			image4.sprite = m_ShuXingTypeSP[2];
			break;
		case PIANXIANG_STATE.PV_ROU:
			image4.sprite = m_ShuXingTypeSP[3];
			break;
		case PIANXIANG_STATE.PV_DU:
			image4.sprite = m_ShuXingTypeSP[4];
			break;
		}
		Image image5 = m2rankgroup.FindChildCustom<Image>("targetIcon");
		TextMeshProUGUI text4 = m2rankgroup.FindChildCustom<RectTransform>("targetnamebg").FindChildCustom<TextMeshProUGUI>("nametext");
		Image image6 = m2rankgroup.FindChildCustom<Image>("targetwuqiimg");
		Image image7 = m2rankgroup.FindChildCustom<Image>("targetshuxing");
		Image targetselectbtn = m2rankgroup.FindChildCustom<Image>("targetselectbtn");
		image5.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, targetNpcEntity.GetHeadIcon().ToString());
		image5.SetNativeSize();
		text4.SetLocalText(targetNpcEntity.GetNpcName());
		equipedWeapon = playerEntity.m_itemStorage.GetEquipedWeapon();
		if (equipedWeapon != null)
		{
			ItemEquip equip2 = equipedWeapon.GetEquip();
			if (equip2.subTypeId == 0)
			{
				image6.sprite = m_WeaponTypeSP[0];
			}
			else if (equip2.subTypeId == 1)
			{
				image6.sprite = m_WeaponTypeSP[1];
			}
			else if (equip2.subTypeId == 2)
			{
				image6.sprite = m_WeaponTypeSP[2];
			}
			else if (equip2.subTypeId == 3)
			{
				image6.sprite = m_WeaponTypeSP[3];
			}
		}
		else
		{
			image6.sprite = m_WeaponTypeSP[3];
		}
		switch (targetNpcEntity.GetMaxPianXiangState())
		{
		case PIANXIANG_STATE.PV_YIN:
			image7.sprite = m_ShuXingTypeSP[0];
			break;
		case PIANXIANG_STATE.PV_YANG:
			image7.sprite = m_ShuXingTypeSP[1];
			break;
		case PIANXIANG_STATE.PV_GANG:
			image7.sprite = m_ShuXingTypeSP[2];
			break;
		case PIANXIANG_STATE.PV_ROU:
			image7.sprite = m_ShuXingTypeSP[3];
			break;
		case PIANXIANG_STATE.PV_DU:
			image7.sprite = m_ShuXingTypeSP[4];
			break;
		}
		targetselectbtn.SetActivate(active: true);
		targetselectbtn.color = new Color(1f, 1f, 1f, 0f);
		PointerInOutClickComponnet orAddComponent2 = targetselectbtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseIn = delegate
		{
			targetselectbtn.color = new Color(1f, 1f, 1f, 1f);
		};
		orAddComponent2.On_MouseOut = delegate
		{
			targetselectbtn.color = new Color(1f, 1f, 1f, 0f);
		};
		orAddComponent2.On_MouseClick = delegate
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(targetNpcEntity);
		};
	}

	private void RefreshJiangli(RectTransform content, List<Item> rewardItems)
	{
		while (rewardItems.Count > content.childCount)
		{
			UnityEngine.Object.Instantiate(jiangliPrefab, content);
		}
		for (int i = 0; i < rewardItems.Count; i++)
		{
			Item item = rewardItems[i];
			item.GetItemPro();
			RectTransform obj = content.GetChild(i) as RectTransform;
			obj.SetActivate(active: true);
			Image component = obj.GetComponent<Image>();
			Image image = obj.FindChildCustom<Image>("icon");
			TextMeshProUGUI text = obj.FindChildCustom<TextMeshProUGUI>("nametext");
			TextMeshProUGUI text2 = obj.FindChildCustom<TextMeshProUGUI>("counttext");
			component.sprite = Tools.GetIconByQua(item.m_Quality);
			image.sprite = item.Icon_NOS();
			text.SetLocalText(item.NameDes_NOS);
			text2.SetLocalText(item.GetOverlap().ToString());
			PointerInOutClickComponnet orAddComponent = obj.GetOrAddComponent<PointerInOutClickComponnet>();
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
				};
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
			};
			orAddComponent.On_MouseOut = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
			};
		}
		for (int num = rewardItems.Count; num < content.childCount; num++)
		{
			content.GetChild(num).SetActivate(active: false);
		}
	}

	private void ShowJiangLiList(List<Item> rewardItems)
	{
		foreach (RectTransform createdItemPrefab in m_CreatedItemPrefabs)
		{
			createdItemPrefab.SetActivate(active: false);
		}
		while (rewardItems.Count > m_CreatedItemPrefabs.Count)
		{
			RectTransform item = UnityEngine.Object.Instantiate(m_jianglistbg_itemPrefab, m_jianglistbg_itemPrefab.parent);
			m_CreatedItemPrefabs.Add(item);
		}
		for (int i = 0; i < rewardItems.Count; i++)
		{
			Item item2 = rewardItems[i];
			item2.GetItemPro();
			RectTransform rectTransform = m_CreatedItemPrefabs[i];
			rectTransform.SetActivate(active: true);
			Image component = rectTransform.GetComponent<Image>();
			Image image = rectTransform.FindChildCustom<Image>("icon");
			TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("nametext");
			TextMeshProUGUI text2 = rectTransform.FindChildCustom<TextMeshProUGUI>("counttext");
			component.sprite = Tools.GetIconByQua(item2.m_Quality);
			image.sprite = item2.Icon_NOS();
			text.SetLocalText(item2.NameDes_NOS);
			text2.SetLocalText(item2.GetOverlap().ToString());
			PointerInOutClickComponnet orAddComponent = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item2);
				};
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item2);
			};
			orAddComponent.On_MouseOut = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
			};
		}
		m_jianglistbg.SetActivate(active: true);
		m_jiangmouseexitrect.SetActivate(active: true);
	}

	private void SetOneRankUI(long npcId, RectTransform rectTransform, int index)
	{
		RectTransform rectTransform2 = null;
		switch (index)
		{
		case 0:
			rectTransform2 = rectTransform.FindChildCustom<RectTransform>("npckuang1");
			break;
		case 1:
			rectTransform2 = rectTransform.FindChildCustom<RectTransform>("npckuang1 (1)");
			break;
		}
		Image component = rectTransform2.GetComponent<Image>();
		Image image = rectTransform2.FindChildCustom<Image>("npcIcon");
		Image image2 = rectTransform2.FindChildCustom<Image>("wuqi");
		Image selectbtn = rectTransform2.FindChildCustom<Image>("selectbtn");
		Image image3 = rectTransform2.FindChildCustom<Image>("shuxing");
		TextMeshProUGUI textMeshProUGUI = rectTransform2.FindChildCustom<TextMeshProUGUI>("npcnametext");
		if (m_16RankGos.Contains(rectTransform))
		{
			if (WorldManager.Instance.IsPlayer(npcId))
			{
				component.sprite = m16rankgroupKuangSP[0];
			}
			else
			{
				component.sprite = m16rankgroupKuangSP[1];
			}
		}
		else if (m_8And4RankGos.Contains(rectTransform))
		{
			if (WorldManager.Instance.IsPlayer(npcId))
			{
				component.sprite = m8and4rankgroupKuangSP[0];
			}
			else
			{
				component.sprite = m8and4rankgroupKuangSP[1];
			}
		}
		if (AppGame.Instance.m_MobileTest && ColorUtility.TryParseHtmlString(WorldManager.Instance.IsPlayer(npcId) ? "#e4d5a2" : "#f0f0f0", out var color))
		{
			textMeshProUGUI.color = color;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		if (WorldManager.Instance.IsPlayer(npcEntity.guid))
		{
			image.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
		}
		else
		{
			image.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
		}
		image.SetNativeSize();
		Item equipedWeapon = npcEntity.m_itemStorage.GetEquipedWeapon();
		if (equipedWeapon != null)
		{
			ItemEquip equip = equipedWeapon.GetEquip();
			if (equip.subTypeId == 0)
			{
				image2.sprite = m_WeaponTypeSP[0];
			}
			else if (equip.subTypeId == 1)
			{
				image2.sprite = m_WeaponTypeSP[1];
			}
			else if (equip.subTypeId == 2)
			{
				image2.sprite = m_WeaponTypeSP[2];
			}
			else if (equip.subTypeId == 3)
			{
				image2.sprite = m_WeaponTypeSP[3];
			}
		}
		else
		{
			image2.sprite = m_WeaponTypeSP[3];
		}
		switch (npcEntity.GetMaxPianXiangState())
		{
		case PIANXIANG_STATE.PV_YIN:
			image3.sprite = m_ShuXingTypeSP[0];
			break;
		case PIANXIANG_STATE.PV_YANG:
			image3.sprite = m_ShuXingTypeSP[1];
			break;
		case PIANXIANG_STATE.PV_GANG:
			image3.sprite = m_ShuXingTypeSP[2];
			break;
		case PIANXIANG_STATE.PV_ROU:
			image3.sprite = m_ShuXingTypeSP[3];
			break;
		case PIANXIANG_STATE.PV_DU:
			image3.sprite = m_ShuXingTypeSP[4];
			break;
		}
		textMeshProUGUI.SetLocalText(npcEntity.GetNpcName());
		if (WorldManager.Instance.IsPlayer(npcId))
		{
			selectbtn.SetActivate(active: false);
			return;
		}
		selectbtn.SetActivate(active: true);
		selectbtn.color = new Color(1f, 1f, 1f, 0f);
		PointerInOutClickComponnet orAddComponent = selectbtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			selectbtn.color = new Color(1f, 1f, 1f, 1f);
		};
		orAddComponent.On_MouseOut = delegate
		{
			selectbtn.color = new Color(1f, 1f, 1f, 0f);
		};
		orAddComponent.On_MouseClick = delegate
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npcEntity);
		};
	}

	private void ShowEffect(bool show)
	{
		m_ShowEffect = show;
		if (!show)
		{
			m_S1?.Kill();
			m_S2?.Kill();
			m_S3?.Kill();
			m_S1 = null;
			m_S2 = null;
			m_S3 = null;
			m_Quan1.rectTransform.localScale = Vector3.one;
			m_Quan2.rectTransform.localScale = Vector3.one;
			m_Quan3.rectTransform.localScale = Vector3.one;
		}
		else if (base.gameObject.activeSelf)
		{
			StartCoroutine(DoEffect());
		}
	}

	private IEnumerator DoEffect()
	{
		if (m_S1 == null)
		{
			CanvasGroup cg = m_Quan1.GetOrAddComponent<CanvasGroup>();
			cg.alpha = 1f;
			m_S1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan1.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan1.rectTransform.localScale = Vector3.one;
					cg.alpha = 1f;
					m_S1 = null;
				});
		}
		yield return new WaitForSeconds(0.25f);
		if (m_S2 == null)
		{
			CanvasGroup cg2 = m_Quan2.GetOrAddComponent<CanvasGroup>();
			cg2.alpha = 1f;
			m_S2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan2.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg2.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan2.rectTransform.localScale = Vector3.one;
					cg2.alpha = 1f;
					m_S2 = null;
				});
		}
		yield return new WaitForSeconds(0.25f);
		if (m_S3 == null)
		{
			CanvasGroup cg3 = m_Quan3.GetOrAddComponent<CanvasGroup>();
			cg3.alpha = 1f;
			m_S3 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan3.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg3.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan3.rectTransform.localScale = Vector3.one;
					cg3.alpha = 1f;
					m_S3 = null;
				});
		}
	}

	public void OnClickStart()
	{
		m_JiXu?.Invoke();
		if (!SafeClose())
		{
			Close();
		}
	}

	public void OnClickClose()
	{
		MessageBox.Instance.Show(LocalString.runaway2, delegate
		{
			m_TaoPao?.Invoke();
			if (!SafeClose())
			{
				base.Close();
			}
		});
	}

	public override bool ProcessEscKey()
	{
		MessageBox.Instance.Show(LocalString.runaway2, delegate
		{
			m_TaoPao?.Invoke();
			if (!SafeClose())
			{
				base.Close();
				base.ProcessEscKey();
			}
		});
		return true;
	}

	public override FormType GetFormType()
	{
		return FormType.ZhongMenDaBiView;
	}
}
