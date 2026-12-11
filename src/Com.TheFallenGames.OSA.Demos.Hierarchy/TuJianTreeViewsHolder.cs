using System;
using Com.TheFallenGames.OSA.Core;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Com.TheFallenGames.OSA.Demos.Hierarchy;

public class TuJianTreeViewsHolder : BaseItemViewsHolder, IHierarchyNodeViewsHolder
{
	private RectTransform _PanelRT;

	private RectTransform m_PanelRoot;

	private Button m_RootFoldOutButton;

	private RectTransform m_RootFoldOutButtonArrowImg;

	private TextMeshProUGUI m_RootItemTitle;

	private RectTransform m_PanelDirectory;

	private Button m_DirectoryFoldOutButton;

	private RectTransform m_DirectoryFoldOutButtonArrowImg;

	private TextMeshProUGUI m_DirectoryItemTitle;

	private RectTransform m_PanelChild;

	private RectTransform m_Selected;

	private Button m_ChildFoldOutButton;

	private TextMeshProUGUI m_ChildItemTitle;

	private RectTransform m_Di;

	private Action<IHierarchyNodeViewsHolder> m_OnFouldOutToggled;

	private VerticalLayoutGroup _RootLayoutGroup;

	private UnityEngine.UI.ContentSizeFitter _RootCSF;

	private TuJianItemModel m_Data;

	public TuJianTreeListAdapter _adapter;

	private Image m_PanelRootImg;

	public override void CollectViews()
	{
		base.CollectViews();
		_RootLayoutGroup = root.GetComponent<VerticalLayoutGroup>();
		_PanelRT = root;
		_RootCSF = root.GetComponent<UnityEngine.UI.ContentSizeFitter>();
		_PanelRT.GetComponentAtPath<RectTransform>("PanelRoot", out m_PanelRoot);
		m_PanelRoot.GetComponentAtPath<Button>("FoldOutButton", out m_RootFoldOutButton);
		m_PanelRoot.GetComponentAtPath<RectTransform>("FoldOutButton/FoldOutArrowImage", out m_RootFoldOutButtonArrowImg);
		m_PanelRoot.GetComponentAtPath<TextMeshProUGUI>("ItemTitle", out m_RootItemTitle);
		m_PanelRootImg = m_PanelRoot.GetComponent<Image>();
		_PanelRT.GetComponentAtPath<RectTransform>("PanelDirectory", out m_PanelDirectory);
		m_PanelDirectory.GetComponentAtPath<Button>("FoldOutButton", out m_DirectoryFoldOutButton);
		m_PanelDirectory.GetComponentAtPath<RectTransform>("FoldOutButton/FoldOutArrowImage", out m_DirectoryFoldOutButtonArrowImg);
		m_PanelDirectory.GetComponentAtPath<TextMeshProUGUI>("ItemTitle", out m_DirectoryItemTitle);
		_PanelRT.GetComponentAtPath<RectTransform>("PanelChild", out m_PanelChild);
		m_PanelChild.GetComponentAtPath<RectTransform>("Selected", out m_Selected);
		m_PanelChild.GetComponentAtPath<Button>("FoldOutButton", out m_ChildFoldOutButton);
		m_PanelChild.GetComponentAtPath<TextMeshProUGUI>("ItemTitle", out m_ChildItemTitle);
		root.GetComponentAtPath<RectTransform>("di", out m_Di);
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (_RootCSF != null)
		{
			_RootCSF.enabled = true;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(_PanelRT);
	}

	public override void UnmarkForRebuild()
	{
		if (_RootCSF != null)
		{
			_RootCSF.enabled = false;
		}
		base.UnmarkForRebuild();
	}

	public void UpdateViews(IHierarchyNodeModel model)
	{
		TuJianItemModel tuJianItemModel = (m_Data = model as TuJianItemModel);
		m_Data.VH = this;
		bool flag = tuJianItemModel.IsRoot();
		bool flag2 = tuJianItemModel.IsSubRoot();
		m_PanelRoot.SetActivate(flag);
		m_PanelDirectory.SetActivate(flag2);
		m_PanelChild.SetActivate(!flag && !flag2);
		_RootLayoutGroup.padding.top = 0;
		if (flag)
		{
			m_RootFoldOutButton.onClick.RemoveAllListeners();
			if (m_OnFouldOutToggled != null)
			{
				m_RootFoldOutButton.onClick.AddListener(delegate
				{
					m_OnFouldOutToggled(this);
				});
			}
			m_PanelRootImg.sprite = TuJianViewNew.Instance.m_PanelSP[(!tuJianItemModel.Expanded) ? 1u : 0u];
			m_RootItemTitle.SetLocalText(DataManager.GetOrigStringLangByStr(m_Data.Title));
			_RootLayoutGroup.padding.top = 10;
		}
		else if (flag2)
		{
			m_DirectoryFoldOutButton.onClick.RemoveAllListeners();
			if (m_OnFouldOutToggled != null)
			{
				m_DirectoryFoldOutButton.onClick.AddListener(delegate
				{
					m_OnFouldOutToggled(this);
				});
			}
			m_DirectoryFoldOutButtonArrowImg.localRotation = Quaternion.Euler(0f, 0f, tuJianItemModel.Expanded ? (-180) : 0);
			m_DirectoryItemTitle.SetLocalText(DataManager.GetOrigStringLangByStr(m_Data.Title));
		}
		else if (!flag && !flag2)
		{
			m_ChildFoldOutButton.onClick.RemoveAllListeners();
			m_ChildFoldOutButton.onClick.AddListener(delegate
			{
				_adapter.UnSelectAll();
				Select();
			});
			string text = DataManager.GetOrigStringLangByStr(m_Data.Title);
			if (!AnswerViewNew.IsMatchMultCondition(m_Data.TuJianPrototype.showCondition2, null))
			{
				text += "(未持有)";
			}
			if (!AnswerViewNew.IsMatchMultCondition(m_Data.TuJianPrototype.showCondition, null))
			{
				text = "???";
			}
			if (m_Data.TuJianPrototype.type == TuJianType.Item)
			{
				ItemPrototype.mTemplateList.TryGetValue(m_Data.TuJianPrototype.infoID, out var value);
				Item item = new Item();
				item.Create(value);
				text = string.Format(Tools.GetQualityColorStr(item.m_Quality), text);
			}
			else if (m_Data.TuJianPrototype.type == TuJianType.Assembly)
			{
				AssemblyData recipeidData = LivingAssemblyConfig.GetRecipeidData(m_Data.TuJianPrototype.infoID);
				ItemPrototype.mTemplateList.TryGetValue(recipeidData.itemId, out var value2);
				Item item2 = new Item();
				item2.Create(value2);
				text = string.Format(Tools.GetQualityColorStr(item2.m_Quality), text);
			}
			m_ChildItemTitle.SetLocalText(text);
		}
		if (flag)
		{
			UpdateDiHeight();
			return;
		}
		Vector2 sizeDelta = m_Di.sizeDelta;
		sizeDelta.y = 0f;
		m_Di.sizeDelta = sizeDelta;
		TuJianItemModel tuJianItemModel2 = m_Data.Parent as TuJianItemModel;
		while (tuJianItemModel2.Parent != null)
		{
			tuJianItemModel2 = tuJianItemModel2.Parent as TuJianItemModel;
		}
		if (tuJianItemModel2 != null && tuJianItemModel2.VH != null)
		{
			tuJianItemModel2.VH.UpdateDiHeight();
		}
	}

	public void UpdateDiHeight()
	{
		float num = 0f;
		float childHeight = GetChildHeight(m_Data);
		if (childHeight != 0f)
		{
			num += 62f + childHeight;
		}
		Vector2 sizeDelta = m_Di.sizeDelta;
		sizeDelta.y = num;
		m_Di.sizeDelta = sizeDelta;
		root.SetAsFirstSibling();
	}

	private float GetChildHeight(TuJianItemModel tuJianItemModel)
	{
		float num = 0f;
		if (tuJianItemModel.Children != null)
		{
			IHierarchyNodeModel[] children = tuJianItemModel.Children;
			for (int i = 0; i < children.Length; i++)
			{
				if (children[i] is TuJianItemModel tuJianItemModel2)
				{
					if (tuJianItemModel2.IsRoot() && tuJianItemModel2.Expanded)
					{
						num += 56f + _adapter.Parameters.ContentSpacing;
					}
					else if (tuJianItemModel2.IsSubRoot() && tuJianItemModel2.Expanded)
					{
						num += 34f + _adapter.Parameters.ContentSpacing;
					}
					else if (tuJianItemModel2.Parent != null && tuJianItemModel2.Parent.Expanded)
					{
						num += 33f + _adapter.Parameters.ContentSpacing;
					}
					num += GetChildHeight(tuJianItemModel2);
				}
			}
		}
		return num;
	}

	public void Select()
	{
		m_Selected.SetActivate(active: true);
	}

	public void UnSelect()
	{
		m_Selected.SetActivate(active: false);
	}

	public void SetOnToggleFoldoutListener(Action<IHierarchyNodeViewsHolder> onFouldOutToggled)
	{
		m_OnFouldOutToggled = onFouldOutToggled;
	}
}
