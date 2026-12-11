namespace SweetPotato;

public class MainUILayer : UILayerStack
{
	private static MainUILayer mInstance;

	public static MainUILayer Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	private void Destory()
	{
		mInstance = null;
	}

	private MainUILayer()
	{
	}

	public override void PushForm(Form f)
	{
		if (!(f == null))
		{
			f.IsMainLayerForm = true;
			base.PushForm(f);
			CheckShouBingLayer();
		}
	}

	public static bool IsMainSmallTipView(FormType form)
	{
		if (form != FormType.FORM_TYPE_MAINVIEW && form != FormType.FORM_TYPE_BATTLETIP && form != FormType.FORM_TYPE_UNITICON2D && form != FormType.FORM_TYPE_COMMON_TIP_VIEW && form != FormType.FORM_TYPE_NPCBUBBLECHAT && form != FormType.FORM_TYPE_BUBBLINGBOXONLYONE && form != FormType.FORM_TYPE_HEADTIP && form != FormType.FORM_TYPE_MEESAGEBOX1 && form != FormType.FORM_TYPE_SPELL_TIP && form != FormType.FORM_TYPE_MEESAGEBOXTOGGLE && form != FormType.FORM_TYPE_NPCBUBBLINGBOX && form != FormType.FORM_TYPE_WAITINGBOX && form != FormType.FORM_TYPE_NPC_AUTO_CHAT && form != FormType.FORM_TYPE_QUESTREWARDVIEW)
		{
			return form == FormType.Form_Type_MapAreaTipView;
		}
		return true;
	}

	public override Form PopForm()
	{
		Form result = base.PopForm();
		CheckShouBingLayer();
		return result;
	}

	public void CheckShouBingLayer()
	{
		if (TopForm() != null)
		{
			if ((!MainView.instance || !MainView.instance.Setting.gameObject.activeInHierarchy) && IsMainSmallTipView(TopForm().GetFormType()))
			{
				WorldManager.Instance.LockUI(isEnable: false);
			}
			else
			{
				WorldManager.Instance.LockUI(isEnable: true);
			}
		}
	}
}
