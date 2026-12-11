using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class DaZaoMedicineView : MonoBehaviour
{
	public DaZaoViewNew m_daZaoViewNew;

	public Image sliderImage;

	public GameObject gbSuccess;

	public Image medIcon;

	public Text descText;

	public Text nameText;

	public UIItemGrid gridEffect;

	private float valuePosCur;

	private float valuePosA;

	private float valuePosB;

	private float timeTotal = 15f;

	private float timeCur;

	private float timeBottom;

	private float timeMiddle;

	private float timeTop;

	private float addSpeed = 0.6f;

	private float deSpeedMax = -0.6f;

	private float deSpeedMin = -0.3f;

	private float curSpeed;

	private State m_state;

	private float PosCur
	{
		get
		{
			return valuePosCur;
		}
		set
		{
			valuePosCur = Mathf.Clamp(value, 0f, 0.992f);
			sliderImage.fillAmount = valuePosCur;
		}
	}

	private float CurSpeed
	{
		get
		{
			return curSpeed;
		}
		set
		{
			curSpeed = Mathf.Min(value, 1f);
		}
	}

	public void OnOpen()
	{
		ResetData();
		valuePosA = 0.34f;
		valuePosB = 0.67f;
	}

	public void OnClose()
	{
		base.gameObject.SetActive(value: false);
	}

	private void ResetData()
	{
		m_state = State.None;
		PosCur = 0f;
		timeCur = 0f;
		timeBottom = 0f;
		timeMiddle = 0f;
		timeTop = 0f;
		CurSpeed = 0f;
		ShowSuccess(mbShow: false);
		base.gameObject.SetActive(value: true);
	}

	private void Update()
	{
	}

	public void OnClickLuHuo()
	{
		if (m_state != State.Top)
		{
			m_state = State.Run;
			CurSpeed += addSpeed;
		}
	}

	private void ShowSuccess(bool mbShow)
	{
	}

	public void OnClickBtnSure()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.DAZAO_RESULT);
		e.Params.Add(3);
		e.Params.Add(1);
		MPEventManager.Instance.AddNewEvent(e);
		m_daZaoViewNew.CloseRoutine();
	}

	private IEnumerator OnShowItemSpellDetail(int spellId)
	{
		gridEffect.gameObject.SetActive(value: false);
		SpellPrototype.GetSpellProtype(spellId);
		yield break;
	}
}
