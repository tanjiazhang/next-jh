using System.Collections.Generic;
using System.Linq;
using Com.TheFallenGames.OSA.Core;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class TuJianListItemViewsHolder : BaseItemViewsHolder
{
	public ContentSizeFitter SizeFitter;

	public CanvasGroup m_CanvasGroup;

	public RectTransform m_PanelRoot;

	public TextMeshProUGUI m_RootItemTitle;

	public RectTransform m_PanelDirectory;

	public RectTransform m_PanelChild;

	private List<RectTransform> m_CreatedPanelDirectory = new List<RectTransform>();

	private List<RectTransform> m_CreatedPanelChild = new List<RectTransform>();

	public TuJianListAdapter _adapter;

	public TuJianListItemModel m_model;

	public override void CollectViews()
	{
		base.CollectViews();
		SizeFitter = root.GetComponent<ContentSizeFitter>();
		m_PanelRoot = root.GetComponentAtPath<RectTransform>("PanelRoot");
		m_PanelDirectory = root.GetComponentAtPath<RectTransform>("PanelDirectory");
		m_PanelChild = root.GetComponentAtPath<RectTransform>("PanelChild");
		m_RootItemTitle = root.GetComponentAtPath<TextMeshProUGUI>("PanelRoot/ItemTitle");
		m_PanelDirectory.SetActivate(active: false);
		m_PanelChild.SetActivate(active: false);
	}

	public void UpdataFromModel(TuJianListItemModel model)
	{
		m_model = model;
		m_model.VH = this;
		foreach (RectTransform item in m_CreatedPanelDirectory)
		{
			item.SetActivate(active: false);
		}
		foreach (RectTransform item2 in m_CreatedPanelChild)
		{
			item2.SetActivate(active: false);
		}
		if (model.Expanded)
		{
			CreateChilds(model);
		}
		SetOneChild(root, model);
	}

	private void CreateChilds(TuJianListItemModel model)
	{
		if (model.Children == null || model.Children.Length == 0)
		{
			return;
		}
		TuJianListItemModel[] children = model.Children;
		foreach (TuJianListItemModel tuJianListItemModel in children)
		{
			RectTransform rectTransform = null;
			if (tuJianListItemModel.Depth == 2)
			{
				rectTransform = m_CreatedPanelDirectory.Where((RectTransform e) => !e.gameObject.activeSelf).FirstOrDefault();
				if (rectTransform == null)
				{
					rectTransform = Object.Instantiate(m_PanelDirectory, root);
					m_CreatedPanelDirectory.Add(rectTransform);
				}
			}
			else if (tuJianListItemModel.Depth == 3)
			{
				rectTransform = m_CreatedPanelChild.Where((RectTransform e) => !e.gameObject.activeSelf).FirstOrDefault();
				if (rectTransform == null)
				{
					rectTransform = Object.Instantiate(m_PanelChild, root);
					m_CreatedPanelChild.Add(rectTransform);
				}
			}
			rectTransform.SetActivate(active: true);
			rectTransform.SetAsLastSibling();
			SetOneChild(rectTransform, tuJianListItemModel);
			if (tuJianListItemModel.Expanded && rectTransform != null && tuJianListItemModel.Children != null && tuJianListItemModel.Children.Length != 0)
			{
				CreateChilds(tuJianListItemModel);
			}
		}
	}

	private void SetOneChild(RectTransform childRect, TuJianListItemModel model)
	{
		TextMeshProUGUI text = childRect.FindChildCustom<TextMeshProUGUI>("ItemTitle");
		Button button = childRect.FindChildCustom<Button>("FoldOutButton");
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			OnClick(childRect, model);
		});
		if (model.Depth == 1)
		{
			childRect.FindChildCustom<RectTransform>("PanelRoot").GetComponent<Image>().sprite = TuJianViewNew.Instance.m_PanelSP[(!model.Expanded) ? 1u : 0u];
		}
		else if (model.Depth == 2)
		{
			childRect.FindChildCustom<RectTransform>("FoldOutArrowImage").localRotation = Quaternion.Euler(0f, 0f, model.Expanded ? (-180) : 0);
		}
		else if (model.Depth == 3)
		{
			childRect.FindChildCustom<Image>("Selected").SetActivate(TuJianViewNew.Instance.m_SelectedModel == model);
		}
		text.SetLocalText(model.Title);
	}

	private void OnClick(RectTransform childRect, TuJianListItemModel model)
	{
		if (model.Depth == 1)
		{
			model.Expanded = !model.Expanded;
		}
		else if (model.Depth == 2)
		{
			model.Expanded = !model.Expanded;
		}
		else if (model.Depth == 3)
		{
			TuJianViewNew.Instance.OnTuJianItemSelect(model);
		}
		_adapter.ForceUpdateViewsHolderIfVisible(ItemIndex);
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		LayoutRebuilder.ForceRebuildLayoutImmediate(root);
		if (SizeFitter != null)
		{
			SizeFitter.enabled = true;
		}
	}

	public override void UnmarkForRebuild()
	{
		if (SizeFitter != null)
		{
			SizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}
}
