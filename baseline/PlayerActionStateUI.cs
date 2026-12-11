using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerActionStateUI : MonoSingleton<PlayerActionStateUI>
{
	[SerializeField]
	private GameObject go_Qinggong;

	[SerializeField]
	private GameObject go_QingShen;

	[SerializeField]
	private Image img_Fill;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private CanvasGroup cg_Qinggong;

	[SerializeField]
	private CanvasGroup cg_QingShen;

	[SerializeField]
	private TextMeshProUGUI txt_CD;

	[SerializeField]
	private Image img_QingShenFill;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Sprite[] sp_Icons;

	private const float delayTime = 1.5f;

	private const float fadeTime = 0.75f;

	private float delayTimer;

	private float fadeTimer;

	private bool delayToHide;

	private bool fading;

	private bool qingshenShow;

	private int qinggongID;

	protected override void Awake()
	{
		base.Awake();
		go_QingShen.SetActivate(fading);
		go_Qinggong.SetActive(value: false);
	}

	private void Update()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		if (delayToHide)
		{
			cg_Qinggong.alpha = 1f;
			delayTimer += Time.unscaledDeltaTime;
			if (delayTimer > 1.5f)
			{
				delayToHide = false;
				fadeTimer = 0.75f;
				fading = true;
			}
		}
		if (fading)
		{
			fadeTimer -= Time.unscaledDeltaTime;
			cg_Qinggong.alpha = fadeTimer / 0.75f;
			if (fadeTimer < 0f)
			{
				fading = false;
				go_Qinggong.SetActive(value: false);
			}
		}
		if (qingshenShow)
		{
			float qingShenCD = PlayerController.Instance.m_Entity.m_QingGongGraphMgr.GetQingShenCD(qinggongID);
			txt_CD.SetLocalText(qingShenCD.ToString("0.0"));
			if (qingShenCD <= 0.3f)
			{
				HideQingShen();
			}
		}
	}

	private void ShowQingShen()
	{
		go_QingShen.SetActivate(active: true);
		qingshenShow = true;
		cg_QingShen.transform.localPosition = Vector3.zero;
		cg_QingShen.alpha = 0f;
		cg_QingShen.DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
		cg_QingShen.transform.DOLocalMoveX(-150f, 0.3f).SetUpdate(isIndependentUpdate: true);
	}

	private void HideQingShen()
	{
		qingshenShow = false;
		cg_QingShen.DOFade(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
		cg_QingShen.transform.DOLocalMoveX(-300f, 0.3f).SetUpdate(isIndependentUpdate: true);
	}

	public void UpdateQinggong(int qingongNameID, int qingGongId)
	{
		string str = Stringlang.GetStr(qingongNameID);
		if (!go_Qinggong.activeSelf)
		{
			go_Qinggong.SetActive(value: true);
		}
		delayTimer = 0f;
		delayToHide = true;
		fading = false;
		txt_Name.SetLocalText(str);
		img_Fill.fillAmount = (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) / (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
		if (str.Contains(LocalString.qinggong))
		{
			qinggongID = qingGongId;
			ShowQingShen();
			go_Qinggong.SetActive(value: false);
			img_QingShenFill.fillAmount = (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) / (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
		}
		else if (str.Contains(LocalString.youqiang) || str.Contains(LocalString.feiyan))
		{
			img_Icon.sprite = sp_Icons[1];
		}
		else if (str.Contains(LocalString.caofei) || str.Contains(LocalString.taxu))
		{
			img_Icon.sprite = sp_Icons[2];
		}
		else if (str.Contains(LocalString.shuipiao) || str.Contains(LocalString.talang))
		{
			img_Icon.sprite = sp_Icons[3];
		}
		else if (str.Contains(LocalString.yanxing) || str.Contains(LocalString.jinyan))
		{
			img_Icon.sprite = sp_Icons[4];
		}
	}
}
