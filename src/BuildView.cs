using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class BuildView : Form
{
	private static BuildView _instance;

	public Button btn_Close;

	public Button btn_Check;

	public Button btn_Cancel;

	public Button btn_BigMouse;

	public BuildAdapter m_Adapter;

	public BuildPrototype _SelectData;

	public BuildInfoPanel _InfoPanel;

	public int _CurGroupIndex;

	public XToggle XToggle;

	public Texture2D _MouseCursor;

	public RectTransform buildInfoRect;

	public RectTransform buildRootRect;

	public Button btn_CancelBuild;

	public Button btn_RemoveBuild;

	public Button btn_OkBuild;

	public Button btn_RotateBuild;

	public float rotateStep = 10f;

	public GameObject mask;

	private BuildEntity SelectedEntity;

	private bool isNew;

	private float m_PrefabAngleY;

	public static BuildView Instance => _instance;

	private new void Awake()
	{
		mask = base.transform.GetChild(0).gameObject;
		_instance = this;
		btn_Check.onClick.AddListener(OnCheckClick);
		btn_Close.onClick.AddListener(OnClickExit);
		btn_Cancel.onClick.AddListener(OnClickCancel);
		btn_BigMouse.onClick.AddListener(OnMouseClick);
		btn_Cancel.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			btn_CancelBuild.onClick.AddListener(OnCancel);
			btn_RemoveBuild.onClick.AddListener(OnClickRemove);
			btn_OkBuild.onClick.AddListener(OnOk);
			btn_RotateBuild.onClick.AddListener(OnRotate);
		}
		Show(isShow: true);
	}

	public void Show(bool isShow)
	{
		buildInfoRect.SetActivate(isShow);
		buildRootRect.SetActivate(!isShow);
	}

	public new void OnOpen()
	{
		if (MenPaiView.Instance.CreateBuildData == null)
		{
			XToggle.SetActivate(active: true);
			string[] names = Enum.GetNames(typeof(BuildGroup));
			XToggle.HandlerExeFunc[] array = new XToggle.HandlerExeFunc[names.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = OnFilterClick;
			}
			XToggle.Init(names, array, 0, XToggleSwapType.切换);
		}
		else
		{
			XToggle.SetActivate(active: false);
		}
		Refresh();
	}

	public bool OnFilterClick(int _index)
	{
		Singleton<BuildManager>.Instance.ChangeDelModeState(isDelMode: false);
		if (_CurGroupIndex != _index)
		{
			_CurGroupIndex = _index;
			OnClickCancel();
		}
		Refresh();
		return true;
	}

	public void Refresh()
	{
		_InfoPanel.OnHide();
		List<BuildPrototype> list = new List<BuildPrototype>();
		if (MenPaiView.Instance.CreateBuildData != null)
		{
			list.Add(MenPaiView.Instance.CreateBuildData);
		}
		else
		{
			list = BuildPrototype.GetInfoByGroup(_CurGroupIndex);
		}
		List<BuildAdapterModle> items = (from e in list
			where e.type != 9
			select new BuildAdapterModle(e)).ToList();
		m_Adapter.SetItems(items);
	}

	public void OnClickCancel()
	{
		Singleton<BuildManager>.Instance.CancelModel();
		btn_Cancel.SetActivate(active: false);
		SelectedEntity = null;
		if (AppGame.Instance.m_MobileTest)
		{
			Show(isShow: true);
		}
		Singleton<BuildManager>.Instance.isMobileCreate = false;
	}

	public void OnClickRemove()
	{
		if (SelectedEntity == null)
		{
			return;
		}
		BuildPrototype buildPrototype = SelectedEntity.GetBuildPrototype();
		if (buildPrototype != null && buildPrototype.group == 1 && buildPrototype.type == 8)
		{
			MessageBox.Instance.Show(LocalString.chaichu, delegate
			{
				WorldManager.Instance.m_PlayerEntity.RemoveAllBuildEntity();
				Singleton<BuildManager>.Instance._MenPai.ClearBuildEntity();
				OnClickCancel();
				MenPaiView.Instance.OnZongMenJiShiRemove();
			});
		}
		else
		{
			Singleton<BuildManager>.Instance._MenPai.RemoveBuildEntity(SelectedEntity);
			WorldManager.Instance.m_PlayerEntity.RemoveBuild(SelectedEntity);
			OnClickCancel();
			Refresh();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.BuildView);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.BuildView);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public void SetEntity(BuildEntity entity, bool isNew)
	{
		SelectedEntity = entity;
		this.isNew = isNew;
		if (AppGame.Instance.m_MobileTest)
		{
			Show(isShow: false);
			btn_RemoveBuild.SetActivate(!isNew);
		}
	}

	private void OnCancel()
	{
		if (SelectedEntity != null)
		{
			if (isNew)
			{
				Singleton<BuildManager>.Instance._MenPai.RemoveBuildEntity(SelectedEntity);
				WorldManager.Instance.m_PlayerEntity.RemoveBuild(SelectedEntity);
			}
			else
			{
				SelectedEntity._Info.DelRayCast(red: false);
			}
		}
		OnClickCancel();
		Refresh();
		Singleton<BuildManager>.Instance.isMobileCreate = false;
	}

	private void OnOk()
	{
		if (SelectedEntity == null)
		{
			return;
		}
		bool flag = false;
		if (isNew)
		{
			if (SelectedEntity.infoId == 2008)
			{
				flag = true;
			}
			SelectedEntity._Info.DelRayCast(red: false);
			if (Singleton<BuildManager>.Instance.CanCreate(SelectedEntity.GetBuildPrototype()))
			{
				WorldManager.Instance.m_PlayerEntity.AddBuildEntity(SelectedEntity);
				Singleton<BuildManager>.Instance._MenPai.AddBuildEntity(SelectedEntity);
				Singleton<BuildManager>.Instance.ReduceMaterials();
				Refresh();
			}
		}
		SelectedEntity._Info.DelRayCast(red: false);
		SelectedEntity.saveAngleY = m_PrefabAngleY;
		OnClickCancel();
		Singleton<BuildManager>.Instance.isMobileCreate = false;
		if (flag)
		{
			MenPaiView.Instance.OnZongMenJiShiBuild();
		}
	}

	private void OnRotate()
	{
		if (SelectedEntity != null)
		{
			Transform obj = SelectedEntity.m_UnitController.gameObject.transform;
			float y = obj.eulerAngles.y;
			y += rotateStep;
			obj.DOLocalRotate(new Vector3(0f, y, 0f), 0.5f);
		}
	}

	public void OnMouseClick()
	{
		Singleton<BuildManager>.Instance.CheckCreate();
		m_Adapter.RefreshAllVH();
	}

	public void OnCheckClick()
	{
		Singleton<BuildManager>.Instance._CheckVirtual = !Singleton<BuildManager>.Instance._CheckVirtual;
	}

	public override void Close()
	{
		OnClickExit();
	}

	public void OnClickClose()
	{
		base.Close();
	}

	public void OnClickExit()
	{
		Singleton<BuildManager>.Instance.ExitBuildView();
	}

	public void OnClickBuildPrefab(BuildPrefab _prefab)
	{
		_SelectData = _prefab.data;
		_InfoPanel.OnShow(_SelectData);
	}

	public void OnClickCreate()
	{
		if (_SelectData != null)
		{
			Singleton<BuildManager>.Instance.ChangeDelModeState(isDelMode: false);
			Singleton<BuildManager>.Instance.SetModel(_SelectData);
			Singleton<BuildManager>.Instance.isMobileCreate = true;
			btn_Cancel.SetActivate(active: true);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_BUILDVIEW;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.BuildModeSwitch && Singleton<BuildManager>.Instance._DelModel)
		{
			if (_InfoPanel.gameObject.activeInHierarchy)
			{
				_InfoPanel.OnHide();
			}
			if (btn_Cancel.gameObject.activeInHierarchy)
			{
				btn_Cancel.SetActivate(active: false);
			}
		}
		return base.OnMPEventHandler(args);
	}
}
