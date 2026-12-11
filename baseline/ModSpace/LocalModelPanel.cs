using System;
using System.Collections.Generic;
using System.Diagnostics;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class LocalModelPanel : MonoBehaviour
{
	public ModelAdapter modelAdapter;

	public RectTransform noHaveRect;

	public TextMeshProUGUI pathText;

	public RawImage icon;

	public TextMeshProUGUI infoText;

	public Button btn_sub;

	private ModelSlot selectedSlot;

	private bool isLocalTest;

	private void Awake()
	{
		btn_sub.onClick.AddListener(delegate
		{
			GameSaving.ModID modID = new GameSaving.ModID
			{
				platformModId = selectedSlot.data.id,
				isNative = selectedSlot.data.isNative
			};
			if (GameSaving.Instance.useModels.Contains(modID))
			{
				GameSaving.Instance.useModels.Remove(modID);
			}
			if (!modID.isNative)
			{
				Singleton<WorksShopManager>.Instance.UnsubscribeItem(selectedSlot.data.id);
				Singleton<WorksShopManager>.Instance.QueryUserItem();
			}
		});
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.LocalModelQuerySuccess)
		{
			List<ModelData> list = new List<ModelData>();
			foreach (KeyValuePair<ulong, ModelData> localModel in Singleton<WorksShopManager>.Instance.localModels)
			{
				list.Add(localModel.Value);
			}
			SetItems(list);
		}
		return true;
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	public void Open()
	{
		base.gameObject.SetActivate(active: true);
		if (isLocalTest)
		{
			SetItems(new List<ModelData>
			{
				new ModelData()
			});
			return;
		}
		RefreshDetails(null);
		Singleton<WorksShopManager>.Instance.QueryUserItem();
		Singleton<WorksShopManager>.Instance.Init();
		List<ModelData> list = new List<ModelData>();
		foreach (KeyValuePair<ulong, ModelData> localModel in Singleton<WorksShopManager>.Instance.localModels)
		{
			list.Add(localModel.Value);
		}
		SetItems(list);
	}

	public void SetItems(List<ModelData> datas)
	{
		modelAdapter.SetItems(datas);
		modelAdapter.SetNormalizedPosition(1.0);
		if (datas.Count > 0)
		{
			modelAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
		else
		{
			RefreshDetails(null);
		}
		noHaveRect.SetActivate(datas.Count <= 0);
	}

	public void RefreshDetails(ModelSlot slot)
	{
		selectedSlot = slot;
		pathText.SetLocalText("");
		if (slot == null)
		{
			icon.texture = null;
			icon.color = Color.black;
			infoText.SetLocalText("");
			btn_sub.SetActivate(active: false);
			return;
		}
		PointerInOutClickComponnet orAddComponent = pathText.GetOrAddComponent<PointerInOutClickComponnet>();
		if (slot.data.isNative)
		{
			btn_sub.SetActivate(active: false);
			icon.texture = null;
			icon.color = Color.black;
		}
		else
		{
			btn_sub.SetActivate(active: true);
			WorksShopManager.SetRawImage(selectedSlot.data.modelIcon, icon, 594, 356);
			icon.color = Color.white;
		}
		string realPath = slot.data.path;
		pathText.SetLocalText(string.Format(LocalString.modpath, realPath));
		orAddComponent.On_MouseClick = delegate
		{
			Process.Start("explorer.exe", realPath.Replace("/workshop.json", "").Replace("/", "\\"));
		};
		infoText.SetLocalText(slot.data.modelDesc);
		LayoutRebuilder.ForceRebuildLayoutImmediate(infoText.transform.parent.GetComponent<RectTransform>());
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
	}
}
