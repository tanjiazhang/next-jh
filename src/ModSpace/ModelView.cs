using System.Collections;
using System.Collections.Generic;
using Excalibur;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ModelView : MonoSingleton<ModelView>
{
	[SerializeField]
	private RectTransform[] _PanelArray;

	public Button btn_close;

	public Button btn_look;

	public Button btn_save;

	public ModelListView _ListView;

	public SetInfoPanel _SetView;

	public EditScenePanel _EditScene;

	public ModelViewType _ViewType;

	public ModelSetType _DataType;

	public UIModItemGrid buttonEntryGrid;

	public UIItemData TargetReflectObject { get; set; }

	protected override void Awake()
	{
		base.Awake();
		List<UIItemData> list = new List<UIItemData>();
		list.Add(new ModelEntryButtonData(ModelSetType.Quest));
		list.Add(new ModelEntryButtonData(ModelSetType.Dialogue));
		list.Add(new ModelEntryButtonData(ModelSetType.Shop));
		list.Add(new ModelEntryButtonData(ModelSetType.Npc));
		list.Add(new ModelEntryButtonData(ModelSetType.Item));
		list.Add(new ModelEntryButtonData(ModelSetType.LootItem));
		list.Add(new ModelEntryButtonData(ModelSetType.WordEntryItem));
		list.Add(new ModelEntryButtonData(ModelSetType.YedScript));
		list.Add(new ModelEntryButtonData(ModelSetType.AreaTrigger));
		buttonEntryGrid.DataProvider = list;
		btn_close.onClick.AddListener(Close);
		btn_look.onClick.AddListener(LookScene);
		btn_save.onClick.AddListener(delegate
		{
			Singleton<DataMgr>.Instance.SaveDB();
		});
		EnterDefaultPanel();
	}

	public void CloseScene()
	{
		_PanelArray[(int)_ViewType].gameObject.SetActive(value: true);
	}

	public void LookScene()
	{
		_PanelArray[(int)_ViewType].gameObject.SetActive(value: false);
		_EditScene.LookScene();
	}

	private void Close()
	{
		TipForm.Instance.MessageBox.OpenBox(LocalString.savechange, delegate
		{
			Singleton<DataMgr>.Instance.SaveDB();
			MonoSingleton<FormMgr>.Instance.CloseAllForm();
			MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEditView");
		}, delegate
		{
			MonoSingleton<FormMgr>.Instance.CloseAllForm();
			MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEditView");
		}, LocalString.save, LocalString.nosave);
	}

	public void EnterDefaultPanel()
	{
		_ViewType = ModelViewType.Default;
		SwitchPanel();
	}

	public void EnterGroupPanel(ModelViewType title, ModelSetType item)
	{
		_ViewType = title;
		SwitchPanel();
		_DataType = item;
		_ListView.OnInit();
	}

	public void BackTitlePanel()
	{
		_ViewType = ModelViewType.Title;
		SwitchPanel();
		_ListView.OnInit();
	}

	public void EnterSetDataPanel(UIItemData data)
	{
		_ViewType = ModelViewType.Set;
		SwitchPanel();
		_SetView.OnInit(data);
	}

	public void SwitchPanel()
	{
		for (int i = 0; i < _PanelArray.Length; i++)
		{
			_PanelArray[i].gameObject.SetActive(value: false);
		}
		int viewType = (int)_ViewType;
		_PanelArray[viewType].gameObject.SetActive(value: true);
		_EditScene.CloseScene();
	}

	public void RefreshRectTransform(RectTransform _content)
	{
		StartCoroutine(RefreshContent(_content));
	}

	public IEnumerator RefreshContent(RectTransform _content)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
	}
}
