using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateShengFenPanel : MonoBehaviour
{
	private Button m_shuaxintianfubut;

	private TextMeshProUGUI m_ShenFenTitle;

	private Image m_XianTianFianFuBg;

	private TextMeshProUGUI m_XianTianFianFuBg_name;

	private TextMeshProUGUI m_XianTianFianFuBg_des;

	private TextMeshProUGUI m_XuanZeTianFuTipText;

	private Image m_HouTianFianFuBg;

	private Image m_HouTianFianFuBg_icon;

	private TextMeshProUGUI m_HouTianFianFuBg_name;

	private TextMeshProUGUI m_HouTianFianFuBg_des;

	private List<RectTransform> m_HouTianTianFuSlots = new List<RectTransform>();

	private Image m_Mask;

	private Image m_MaskLock;

	private PlayerPrototype m_PlayerPrototype;

	private List<int> m_ShowTanlenListIds = new List<int>();

	public Talentprotype m_SelectedTalentprotype;

	public Vector3 m_OriginScale;

	public Vector2 m_OriginArcPos;

	public int m_CurrentPosIndex;

	private Sequence m_Sequence;

	private void Awake()
	{
		GetComponent();
	}

	private void GetComponent()
	{
		if (!(m_shuaxintianfubut != null))
		{
			m_shuaxintianfubut = base.transform.FindChildCustom<Button>("shuaxintianfubut");
			m_ShenFenTitle = base.transform.FindChildCustom<TextMeshProUGUI>("ShenFenTitle");
			m_XianTianFianFuBg = base.transform.FindChildCustom<Image>("XianTianFianFuBg");
			m_XianTianFianFuBg_name = m_XianTianFianFuBg.transform.FindChildCustom<TextMeshProUGUI>("name");
			m_XianTianFianFuBg_des = m_XianTianFianFuBg.transform.FindChildCustom<TextMeshProUGUI>("des");
			m_XuanZeTianFuTipText = base.transform.FindChildCustom<TextMeshProUGUI>("XuanZeTianFuTipText");
			m_HouTianFianFuBg = base.transform.FindChildCustom<Image>("HouTianFianFuBg");
			m_HouTianFianFuBg_icon = m_HouTianFianFuBg.transform.FindChildCustom<Image>("icon");
			m_HouTianFianFuBg_name = m_HouTianFianFuBg.transform.FindChildCustom<TextMeshProUGUI>("name");
			m_HouTianFianFuBg_des = m_HouTianFianFuBg.transform.FindChildCustom<TextMeshProUGUI>("des");
			m_HouTianTianFuSlots.Add(base.transform.FindChildCustom<RectTransform>("HouTianTianFuSlot"));
			m_HouTianTianFuSlots.Add(base.transform.FindChildCustom<RectTransform>("HouTianTianFuSlot (1)"));
			m_HouTianTianFuSlots.Add(base.transform.FindChildCustom<RectTransform>("HouTianTianFuSlot (2)"));
			m_Mask = base.transform.FindChildCustom<Image>("Mask");
			m_MaskLock = base.transform.FindChildCustom<Image>("MaskLock");
			m_OriginScale = GetComponent<RectTransform>().localScale;
			m_OriginArcPos = GetComponent<RectTransform>().anchoredPosition;
			m_shuaxintianfubut.onClick.AddListener(delegate
			{
				RefreshTianFuLists();
			});
			m_CurrentPosIndex = InstantiateViewNew.Instance.m_ShengFenPanels.IndexOf(this);
			CanvasGroup orAddComponent = base.transform.GetOrAddComponent<CanvasGroup>();
			if (m_CurrentPosIndex == 1)
			{
				orAddComponent.alpha = 1f;
			}
			else
			{
				orAddComponent.alpha = 0.5f;
			}
		}
	}

	public void Refresh()
	{
		m_ShenFenTitle.SetLocalText(LocalString.identity + Stringlang.GetStr(m_PlayerPrototype.nameId));
		Talentprotype infoById = Talentprotype.GetInfoById(m_PlayerPrototype.talentIdXianTian);
		if (infoById != null)
		{
			if (infoById.quality < InstantiateViewNew.Instance.m_TalentQualitySp.Count)
			{
				m_XianTianFianFuBg.sprite = InstantiateViewNew.Instance.m_TalentQualitySp[infoById.quality];
			}
			else
			{
				m_XianTianFianFuBg.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
			}
			m_XianTianFianFuBg_name.SetLocalText(Stringlang.GetStr(infoById.name));
			m_XianTianFianFuBg_des.SetLocalText(Stringlang.GetStr(infoById.desc));
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("先天天赋为空 PlayerPrototype id:{0}", m_PlayerPrototype.id);
		}
		if (m_SelectedTalentprotype != null)
		{
			m_XuanZeTianFuTipText.SetLocalText(LocalString.talentselected);
			m_HouTianFianFuBg_icon.SetActivate(active: true);
			if (m_SelectedTalentprotype.quality < InstantiateViewNew.Instance.m_TalentQualitySp.Count)
			{
				m_HouTianFianFuBg_icon.sprite = InstantiateViewNew.Instance.m_TalentQualitySp[m_SelectedTalentprotype.quality];
			}
			else
			{
				m_HouTianFianFuBg_icon.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
			}
			m_HouTianFianFuBg_name.SetLocalText(Stringlang.GetStr(m_SelectedTalentprotype.name));
			m_HouTianFianFuBg_des.SetLocalText(Stringlang.GetStr(m_SelectedTalentprotype.desc));
		}
		else
		{
			m_XuanZeTianFuTipText.SetLocalText(LocalString.selecttalent);
			m_HouTianFianFuBg_icon.SetActivate(active: false);
			m_HouTianFianFuBg_name.SetLocalText("");
			m_HouTianFianFuBg_des.SetLocalText("");
		}
		foreach (RectTransform houTianTianFuSlot in m_HouTianTianFuSlots)
		{
			houTianTianFuSlot.GetOrAddComponent<InstantiateShengFenTianFuListItem>().Refresh();
		}
		m_MaskLock.SetActivate(m_PlayerPrototype.needLock == 1);
		m_Mask.SetActivate(active: false);
		if (!m_MaskLock.gameObject.activeSelf)
		{
			m_Mask.SetActivate(active: true);
			m_Mask.GetOrAddComponent<CanvasGroup>().alpha = 1f;
			if (m_PlayerPrototype.groupId == InstantiateViewNew.Instance.currentSelectShenFenId)
			{
				m_Mask.SetActivate(active: false);
			}
		}
	}

	public void MoveToNextPos(Action action = null)
	{
		m_CurrentPosIndex++;
		if (m_CurrentPosIndex > 2)
		{
			m_CurrentPosIndex = 0;
		}
		DoMoveAnim(action);
	}

	public void MoveToLastPos(Action action = null)
	{
		m_CurrentPosIndex--;
		if (m_CurrentPosIndex < 0)
		{
			m_CurrentPosIndex = 2;
		}
		DoMoveAnim(action);
	}

	public void DoMoveAnim(Action onAnimFinish = null)
	{
		CanvasGroup rectCanvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		InstantiateViewNew.Instance.GetShengFenPanelOriginScaleAndPos(m_CurrentPosIndex, out var originArcPos, out var originScale);
		if (m_Sequence != null)
		{
			m_Sequence.Kill();
			m_Sequence = null;
		}
		RectTransform component = GetComponent<RectTransform>();
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		if (m_CurrentPosIndex == 1)
		{
			base.transform.SetAsLastSibling();
		}
		m_Sequence.Append(component.DOAnchorPos(originArcPos, 0.5f)).Join(component.DOScale(originScale, 0.5f));
		if (m_CurrentPosIndex != 1 && !m_MaskLock.gameObject.activeSelf)
		{
			m_Mask.SetActivate(active: true);
			CanvasGroup canvasGroup = m_Mask.GetOrAddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			m_Sequence.Join(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 1f, 0.45f));
		}
		else if (m_CurrentPosIndex == 1 && !m_MaskLock.gameObject.activeSelf && m_Mask.gameObject.activeSelf)
		{
			m_Mask.SetActivate(active: true);
			CanvasGroup canvasGroup2 = m_Mask.GetOrAddComponent<CanvasGroup>();
			canvasGroup2.alpha = 1f;
			m_Sequence.Join(DOTween.To(() => canvasGroup2.alpha, delegate(float v)
			{
				canvasGroup2.alpha = v;
			}, 0f, 0.45f));
		}
		if (m_CurrentPosIndex == 1)
		{
			m_Sequence.Join(DOTween.To(() => rectCanvasGroup.alpha, delegate(float v)
			{
				rectCanvasGroup.alpha = v;
			}, 1f, 0.5f));
		}
		else
		{
			m_Sequence.Join(DOTween.To(() => rectCanvasGroup.alpha, delegate(float v)
			{
				rectCanvasGroup.alpha = v;
			}, 0.5f, 0.5f));
		}
		m_Sequence.AppendCallback(delegate
		{
			onAnimFinish?.Invoke();
			m_Sequence = null;
		});
	}

	public void SetShenFen(PlayerPrototype playerPrototype)
	{
		GetComponent();
		m_SelectedTalentprotype = null;
		m_PlayerPrototype = playerPrototype;
		RefreshTianFuLists();
		Refresh();
	}

	public void OnTianFuSelect(Talentprotype talentprotype)
	{
		m_SelectedTalentprotype = talentprotype;
		Refresh();
	}

	public void RefreshTianFuLists()
	{
		RandomTianFuList();
		for (int i = 0; i < m_HouTianTianFuSlots.Count; i++)
		{
			RectTransform rectTransform = m_HouTianTianFuSlots[i];
			InstantiateShengFenTianFuListItem orAddComponent = rectTransform.GetOrAddComponent<InstantiateShengFenTianFuListItem>();
			orAddComponent.panel = this;
			if (i >= m_ShowTanlenListIds.Count)
			{
				rectTransform.SetActivate(active: false);
				continue;
			}
			Talentprotype infoById = Talentprotype.GetInfoById(m_ShowTanlenListIds[i]);
			orAddComponent.SetData(infoById);
		}
	}

	private void RandomTianFuList()
	{
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(m_PlayerPrototype.id);
		List<Talentprotype> list = (from e in PlayerPrototype.GetPlayerTalentIds(playerInfoByGroupId.id)
			select Talentprotype.GetInfoById(e) into e
			where e != null && e.type == 0
			select e).ToList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (Talentprotype item in list)
		{
			int num = 10000;
			if (item.chance > 0)
			{
				num = item.chance;
				if (item.chanceStrDic.Count > 0 && item.chanceStrDic.TryGetValue(playerInfoByGroupId.groupId, out var value) && value > 0)
				{
					num = value;
				}
				dictionary[item.id] = num;
			}
		}
		int randCount = Mathf.Min(3, dictionary.Count);
		m_ShowTanlenListIds.Clear();
		m_ShowTanlenListIds.AddRange(Tools.RandomMuti(dictionary, randCount));
	}
}
