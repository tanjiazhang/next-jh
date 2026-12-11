using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JieMiQuestViewNew_XianShuoItem : MonoBehaviour
{
	private Image bg;

	public RectTransform m_Select;

	public RectTransform m_Unkonw;

	public TextMeshProUGUI m_Title;

	public RectTransform m_line;

	public RectTransform Line;

	public Image m_Icon;

	public bool m_IsTuiLiPanel;

	public RectTransform m_Hui;

	public RectTransform m_DianJiQuXiao;

	public QuestJieMi m_Data;

	public bool m_CanShow;

	public int m_Index;

	private PointerInOutClickComponnet pointerInOutClickComponnet;

	public void SetData(QuestJieMi questJieMi, int index)
	{
		m_Data = questJieMi;
		m_Index = index;
		m_CanShow = QuestJieMi.CheckStrShowCondition(questJieMi.Id);
		m_Title.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		pointerInOutClickComponnet = this.GetOrAddComponent<PointerInOutClickComponnet>();
		bg = GetComponent<Image>();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(questJieMi.roleItemId);
		m_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		if (m_CanShow)
		{
			m_Unkonw.SetActivate(active: false);
			m_Icon.SetActivate(active: true);
			pointerInOutClickComponnet.On_MouseClick = delegate
			{
				OnClick();
			};
			bg.enabled = true;
			m_line.SetActivate(active: true);
		}
		else
		{
			m_Unkonw.SetActivate(active: true);
			m_Title.SetLocalText("");
			m_Icon.SetActivate(active: false);
			pointerInOutClickComponnet.On_MouseClick = null;
			bg.enabled = false;
			m_line.SetActivate(active: false);
		}
		if (m_IsTuiLiPanel)
		{
			Line.SetActivate(active: false);
			if (!m_CanShow)
			{
				this.SetActivate(active: false);
			}
			m_Hui.SetActivate(active: false);
			if (JieMiQuestViewNew_TuiLiPanel.Instance != null)
			{
				if (JieMiQuestViewNew_TuiLiPanel.Instance.m_FinishQuestJieMiId.Contains(m_Data.Id))
				{
					m_Hui.SetActivate(active: true);
					UnSelect();
				}
				else if (JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem != null)
				{
					if (JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem is JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem)
					{
						_ = jieMiQuestViewNew_ZhengCiItem.m_Data;
					}
					else if (JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem is JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem)
					{
						_ = jieMiQuestViewNew_XianShuoItem.m_Data;
					}
				}
			}
		}
		RefreshDianJiQuXiao();
		UnSelect();
		if (JieMiQuestViewNew_TuiLiPanel.Instance != null)
		{
			if (JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem == this)
			{
				Select();
			}
			else if (JieMiQuestViewNew_TuiLiPanel.Instance.m_SecondSelectItem != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_SecondSelectItem == this)
			{
				Select();
			}
		}
	}

	private void OnClick()
	{
		if (JieMiQuestViewNew_TuiLiPanel.Instance != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_QuestLog != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_QuestLog.m_QuestIsFinised)
		{
			return;
		}
		if (m_IsTuiLiPanel)
		{
			if (!m_Hui.gameObject.activeSelf && JieMiQuestViewNew_TuiLiPanel.Instance.OnXSZCSelect(this))
			{
				Select();
			}
			return;
		}
		if (m_CanShow)
		{
			JieMiQuestViewNew.Instance.OnXianShuoItemClick(this);
		}
		else
		{
			JieMiQuestViewNew.Instance.OnXianShuoItemClick(null);
		}
		JieMiQuestViewNew.Instance.UnSelectAllXianShuo();
		Select();
	}

	public void Select()
	{
		m_Select.SetActivate(active: true);
		SetColor(isSelected: true);
	}

	public void UnSelect()
	{
		m_Select.SetActivate(active: false);
		SetColor(isSelected: false);
	}

	private void SetColor(bool isSelected)
	{
		if (ColorUtility.TryParseHtmlString(isSelected ? "#141313" : "#f0f0f0", out var color))
		{
			m_Title.color = color;
		}
	}

	public void RefreshDianJiQuXiao()
	{
		if (JieMiQuestViewNew_TuiLiPanel.Instance != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem != null && JieMiQuestViewNew_TuiLiPanel.Instance.m_FirstSelectItem == this)
		{
			m_DianJiQuXiao.SetActivate(active: true);
		}
		else
		{
			m_DianJiQuXiao.SetActivate(active: false);
		}
	}
}
