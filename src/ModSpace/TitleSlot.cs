using System;
using System.Collections.Generic;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class TitleSlot : UIModItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private Button btn_Select;

	[SerializeField]
	private RectTransform _Content;

	[SerializeField]
	private TitleChildPrefab _Prefab;

	[SerializeField]
	private RectTransform _PoolRoot;

	private Queue<TitleChildPrefab> _Queue = new Queue<TitleChildPrefab>();

	private UIItemData data;

	public void OnPool()
	{
		for (int num = _Content.childCount - 1; num >= 0; num--)
		{
			TitleChildPrefab component = _Content.GetChild(num).GetComponent<TitleChildPrefab>();
			component.gameObject.SetActive(value: false);
			OnEnQueueItem(component);
		}
	}

	public void OnEnQueueItem(TitleChildPrefab prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(_PoolRoot, worldPositionStays: false);
		_Queue.Enqueue(prefab);
	}

	public TitleChildPrefab OnDeQueueItem()
	{
		return _Queue.Dequeue();
	}

	private TitleChildPrefab CreatePrefab()
	{
		GameObject gameObject = ((_Queue.Count == 0) ? UnityEngine.Object.Instantiate(_Prefab.gameObject, _Content) : OnDeQueueItem().gameObject);
		gameObject.gameObject.SetActive(value: true);
		gameObject.transform.SetParent(_Content);
		return gameObject.GetComponent<TitleChildPrefab>();
	}

	private new void Awake()
	{
		btn_Select.onClick.AddListener(OnSelect);
		_Prefab.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.ModNameChanged)
		{
			txt_Title.SetLocalText(GetItemData<UIItemData>().GetName());
		}
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		data = GetItemData<UIItemData>();
		txt_Title.SetLocalText(GetItemData<UIItemData>().GetName());
		if (MonoSingleton<ModelView>.Instance._SetView.RightSelectData == null)
		{
			MonoSingleton<ModelView>.Instance._SetView.RefreshRightData(GetItemData<UIItemData>());
		}
	}

	private void RefreshData()
	{
		_Content.gameObject.SetActive(value: true);
		OnPool();
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
		{
			QuestPrototype quest = GetItemData<QuestPrototype>();
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(quest.finish_condition_groupid);
			for (int i = 0; i < infoListByGroup.Count; i++)
			{
				TitleChildPrefab titleChildPrefab = CreatePrefab();
				ConditionPrototype _data = infoListByGroup[i];
				titleChildPrefab.Init(_data.GetName(), _data, delegate
				{
					MonoSingleton<ModelView>.Instance._SetView.RefreshRightData(_data);
				});
			}
			CreatePrefab().Init(_action: delegate
			{
				ConditionPrototype.CreateConditonPrototype(quest.Id);
				RefreshData();
				MonoSingleton<ModelView>.Instance.RefreshRectTransform(mItemGrid.transform as RectTransform);
			}, _title: LocalString.addtarget, _data: null);
			break;
		}
		case ModelSetType.Npc:
		case ModelSetType.Item:
		case ModelSetType.Dialogue:
			break;
		}
	}

	public void Expend()
	{
		if (_Content.gameObject.activeInHierarchy)
		{
			_Content.gameObject.SetActive(value: false);
		}
		else
		{
			RefreshData();
		}
	}

	public void OnInit()
	{
		_Content.gameObject.SetActive(value: false);
	}

	public void OnSelect()
	{
		OnClickItem();
		Expend();
		MonoSingleton<ModelView>.Instance._SetView.RefreshRightData(this);
		MonoSingleton<ModelView>.Instance.RefreshRectTransform(mItemGrid.transform as RectTransform);
	}
}
