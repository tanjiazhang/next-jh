using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ModelEnterView : Form
{
	public Button btn_close;

	public Button btn_manager;

	public Button btn_make;

	protected override void Awake()
	{
		base.Awake();
		btn_close.onClick.AddListener(OnClickClose);
		btn_manager.onClick.AddListener(OpenManager);
		btn_make.onClick.AddListener(OpenEdit);
		PointerInOutComponnet orAddComponent = btn_manager.GetOrAddComponent<PointerInOutComponnet>();
		PointerInOutComponnet orAddComponent2 = btn_make.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			Change(btn_manager, 1.2f);
		};
		orAddComponent.On_MouseOut = delegate
		{
			Change(btn_manager, 1f);
		};
		orAddComponent2.On_MouseIn = delegate
		{
			Change(btn_make, 1.2f);
		};
		orAddComponent2.On_MouseOut = delegate
		{
			Change(btn_make, 1f);
		};
	}

	public override void Open()
	{
		base.Open();
		base.transform.SetActivate(active: true);
	}

	public void OnClickClose()
	{
		Close();
		MonoSingleton<CameraFreeController>.Instance.ExitFreeController();
		if (AppGame.Instance._ObjectRoot != null)
		{
			Transform[] componentsInChildren = AppGame.Instance._ObjectRoot.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform != AppGame.Instance._ObjectRoot.transform && transform != PlayerController.Instance.transform && transform != null)
				{
					Object.Destroy(transform.gameObject);
				}
			}
		}
		LoginViewNew.Instance.gameObject.SetActivate(active: true);
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
	}

	private void Change(Button button, float scale)
	{
		button.transform.DOScale(scale, 0.5f);
	}

	private void OpenEdit()
	{
		Close();
		MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEditView");
	}

	private void OpenManager()
	{
		Close();
		MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelManagerView");
	}

	protected override void OnClose()
	{
		base.OnClose();
	}
}
