using UnityEngine;
using UnityEngine.UI;

public class DaZaoDuanzaoView : MonoBehaviour
{
	public Slider naijiuSlider;

	public Slider wanchengSlider;

	public Image tempLimitImage;

	private float naijiuTotalValue = 1f;

	private float curNaijiuValue;

	private int wanchengTotalCount = 10;

	private int curWanchengCount;

	private int nandu = 60;

	public DaZaoViewNew m_daZaoViewNew;

	public Image iconNormal;

	public Image sliderImage;

	public GameObject gbSuccess;

	public Image iconSuccess;

	public Transform hp;

	public Transform liLiang;

	public Transform shenFa;

	public Transform genGu;

	public Transform neiLi;

	public Transform weiliMin;

	public Transform weiliMax;

	public Transform weili;

	public Transform combineName;

	public Transform spellName;

	private float valuePosCur;

	private float valuePosA;

	private float valuePosB;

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

	private float CurNaijiu
	{
		get
		{
			return curNaijiuValue;
		}
		set
		{
			if (curNaijiuValue == value)
			{
				return;
			}
			curNaijiuValue = value;
			if (value >= 0.08f)
			{
				naijiuSlider.value = Mathf.Min(Mathf.Max(value, 0.08f), 1f);
				return;
			}
			curNaijiuValue = 0f;
			naijiuSlider.value = 0f;
			MPEventArgs e = new MPEventArgs(MPETypes.DAZAO_RESULT);
			e.Params.Add(1);
			e.Params.Add(0);
			MPEventManager.Instance.AddNewEvent(e);
			if (Debuger.EnableLog)
			{
				Debuger.Log("2222222");
			}
			m_daZaoViewNew.CloseRoutine();
		}
	}

	private int CurWancheng
	{
		get
		{
			return curWanchengCount;
		}
		set
		{
			curWanchengCount = value;
			if (value >= 1)
			{
				wanchengSlider.value = Mathf.Min(Mathf.Max((float)value / (float)wanchengTotalCount, 0.08f), 1f);
				if (value >= wanchengTotalCount)
				{
					ShowSuccess(mbShow: true);
				}
			}
			else
			{
				wanchengSlider.value = 0f;
			}
		}
	}

	public void OnOpen()
	{
		ResetData();
		valuePosA = 0.215f + 0.0055999993f * (float)nandu;
		valuePosB = 0.775f;
		tempLimitImage.GetComponent<RectTransform>().sizeDelta = new Vector2(tempLimitImage.GetComponent<RectTransform>().sizeDelta.x, 258f - 2.58f * (float)nandu);
	}

	public void OnClose()
	{
		base.gameObject.SetActive(value: false);
	}

	private void ResetData()
	{
	}

	private void Update()
	{
		if (m_state == State.None)
		{
			return;
		}
		switch (m_state)
		{
		case State.Run:
		case State.Top:
		{
			float num = CurSpeed;
			float num2 = ((CurSpeed > 0f) ? deSpeedMax : deSpeedMin);
			if (CurSpeed < -0.3f)
			{
				PosCur += CurSpeed * Time.deltaTime;
			}
			else
			{
				CurSpeed += num2 * Time.deltaTime;
				float num3 = CurSpeed;
				PosCur += (num3 * num3 - num * num) / (2f * num2);
			}
			if (PosCur <= 0f)
			{
				m_state = State.Bottom;
				CurSpeed = 0f;
			}
			else if (PosCur >= 0.992f)
			{
				m_state = State.Top;
			}
			else
			{
				m_state = State.Run;
			}
			break;
		}
		case State.Bottom:
			break;
		}
	}

	public void OnClickLuHuo()
	{
		if (m_state != State.Top)
		{
			m_state = State.Run;
			CurSpeed += addSpeed;
		}
	}

	public void OnClickDaTie()
	{
	}

	private void ShowSuccess(bool mbShow)
	{
	}

	public void OnClickBtnSure()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.DAZAO_RESULT);
		e.Params.Add(1);
		e.Params.Add(1);
		int result = 0;
		int.TryParse(weili.Find("value").GetComponent<Text>().text, out result);
		e.Params.Add(result);
		MPEventManager.Instance.AddNewEvent(e);
		m_daZaoViewNew.CloseRoutine();
	}
}
