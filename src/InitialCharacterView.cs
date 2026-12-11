using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class InitialCharacterView : Form
{
	public Transform sfxPosCenter;

	public Transform sfxPosStartGame;

	public RawImage playerImage;

	public UDragRTTView uDragRttView;

	public Transform _Tip;

	public InputField nameInputField;

	public Text hpValue;

	public Text mpValue;

	public Text wuxinValue;

	public Text jianShuValue;

	public Text daoFaValue;

	public Text qiangGunValue;

	public Text boJiValue;

	public Text anqiValue;

	public Text yinlvValue;

	public Text talentName1;

	public Text talentName2;

	public Text talentName3;

	public Text liliang;

	public Text shenfa;

	public Text gengu;

	public Text neili;

	public Text zhijue;

	public Text jingjue;

	public Text jiuYi;

	public Text qinYi;

	public Text qiYi;

	public Text gongJiang;

	public Text yiShu;

	public Text duShu;

	public Slider liliangSlider;

	public Slider shenfaSlider;

	public Slider genguSlider;

	public Slider neiliSlider;

	public Slider zhijueSlider;

	public Slider jingjueSlider;

	public Slider jiuYiSlider;

	public Slider qinYiSlider;

	public Slider qiYiSlider;

	public Slider gongJiangSlider;

	public Slider yiShuSlider;

	public Slider duShuSlider;

	public InputField tipNameInputField;

	private List<string> animNameTotalList;

	private List<string> animNameTempList;

	private List<int> tempBaseAttriList;

	private List<int> tempTaoluList;

	private List<int> tempLiuShiList;

	private List<int> tempLiuYiList;

	private List<int> tempTalentList;

	private List<int> tempLiuShiMaxList;

	private List<int> tempLiuYiMaxList;

	private GameObject rttObj;

	private List<AppGame.IphoneXAdaptInfo> iphonexAdaptList;

	public float speed = 1f;

	protected override void Awake()
	{
		base.Awake();
		animNameTotalList = new List<string>();
		animNameTempList = new List<string>();
		tempBaseAttriList = new List<int>();
		tempTaoluList = new List<int>();
		tempLiuShiList = new List<int>();
		tempLiuYiList = new List<int>();
		tempTalentList = new List<int>();
		tempLiuShiMaxList = new List<int>();
		tempLiuYiMaxList = new List<int>();
		_Tip.gameObject.SetActive(value: false);
		nameInputField.text = "沈雁弓";
		rttObj = null;
	}

	protected override void OnOpen()
	{
		rttObj = null;
		uDragRttView.SetScrollView(this);
		base.OnOpen();
		RTTManager.Instance.DrawImage(this, playerImage, 0);
		OnButtonRandomAttri();
		StartCoroutine(PlayEffect());
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_INITIALCHARACTER;
	}

	private IEnumerator PlayEffect()
	{
		while (WorldManager.Instance.m_bLoadingScene)
		{
			yield return null;
		}
		sfxPosCenter.gameObject.SetActive(value: true);
	}

	private void SetBaseAttri()
	{
	}

	private void SetTaolu()
	{
	}

	private void SetTalent()
	{
		talentName1.text = Talentprotype.GetName(tempTalentList[0]);
		talentName2.text = Talentprotype.GetName(tempTalentList[1]);
		talentName3.text = Talentprotype.GetName(tempTalentList[2]);
	}

	private void SetLiuShi()
	{
	}

	private void SetLiuYi()
	{
	}

	public void OnShowAttriDetail()
	{
		MainUILayer.Instance.PushForm("AttriDetailView");
	}

	public void OnClickReturn()
	{
		Form.SafeClose(FormType.FORM_TYPE_INITIALCHARACTER);
		MainUILayer.Instance.PushForm("LoginView");
	}

	public void OnButtonRandomAttri()
	{
	}

	public void OnButtonStartGame()
	{
		if (nameInputField.text == null || nameInputField.text == "")
		{
			_Tip.gameObject.SetActive(value: true);
			return;
		}
		if (!KeywordFilter.CanPass(nameInputField.text))
		{
			HintUILayer.Instance.PopMsgBox("姓名含敏感词汇，请重新输入");
			return;
		}
		SaveToPlayerEntity();
		Form.SafeClose(FormType.FORM_TYPE_INITIALCHARACTER);
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			AudioController.StopAll();
		}
		WorldManager.Instance.LoadScene(1);
	}

	private void SaveToPlayerEntity()
	{
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			DebugManager.ExDebugLogError("WorldManager.Instance.m_PlayerEntity is NULL!!!");
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_name = nameInputField.text;
		}
	}

	public void OnCloseTip()
	{
		nameInputField.text = tipNameInputField.text;
		_Tip.gameObject.SetActive(value: false);
	}

	public override void DrawLoadPlayerWeaponFinished(GameObject obj)
	{
		rttObj = obj;
	}

	public void OnDragRTTViewMove(Vector2 delta)
	{
		if (!(rttObj == null) && Mathf.Abs(delta.x) > 0f)
		{
			rttObj.transform.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * speed, 0f) * rttObj.transform.localRotation;
		}
	}

	public void OnDragRTTViewEnd()
	{
	}

	private Animator GetAnimator(GameObject obj)
	{
		Animator result = null;
		Animator[] componentsInChildren = obj.GetComponentsInChildren<Animator>();
		if (componentsInChildren.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && componentsInChildren[i].name.IndexOf("cloth") != -1)
			{
				result = componentsInChildren[i];
			}
		}
		return result;
	}

	private void ReStartPlaySpellAnim()
	{
		AnimationComponent component = npcModelObj[0].transform.GetChild(0).gameObject.GetComponent<AnimationComponent>();
		if (!(component == null) && component.m_animators.Length != 0 && component.IsAllPriAnimFinish())
		{
			component.ReInit();
			component.BreakPrimAnm();
			for (int i = 0; i < animNameTempList.Count; i++)
			{
				component.PlayPriAnim(animNameTempList[i]);
			}
		}
	}
}
