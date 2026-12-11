using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class PharmacyView : TableForm
{
	public enum Difficulty
	{
		type1,
		type2,
		type3
	}

	public enum State
	{
		None,
		Accelerate,
		Decelerate,
		Stop
	}

	public GameObject a;

	public GameObject b;

	public GameObject c;

	public GameObject pos;

	public Image imagFront;

	public GameObject m_butt;

	public float acSpeed = 400f;

	public float deSpeed = 9999f;

	private float acTime;

	private float deTime;

	private float imageWidth;

	private Vector2 oldPos;

	private NpcEntity m_entity;

	private Difficulty m_diff;

	private State m_state;

	public NpcEntity Entiy
	{
		set
		{
			m_entity = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		oldPos = pos.GetComponent<RectTransform>().anchoredPosition;
		imageWidth = imagFront.rectTransform.rect.width;
		m_diff = Difficulty.type1;
		ResetData();
	}

	private void ResetData()
	{
		m_state = State.None;
		pos.GetComponent<RectTransform>().anchoredPosition = oldPos;
		acTime = 0f;
		deTime = 0f;
		acSpeed = 400f;
		deSpeed = 9999f;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_PHARMACY;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ResetData();
		acSpeed *= (float)(1 + m_diff);
		deSpeed *= 0.8f + (float)m_diff;
		m_butt.GetComponentInChildren<Text>().text = "点 火";
		imagFront.fillAmount = 1f;
	}

	protected override void Update()
	{
		base.Update();
		switch (m_state)
		{
		case State.None:
		case State.Stop:
			return;
		case State.Accelerate:
			acTime += Time.deltaTime;
			pos.GetComponent<RectTransform>().anchoredPosition = oldPos + new Vector2(0.5f * acSpeed * acTime * acTime, 0f);
			imagFront.fillAmount = 1f - (pos.transform.localPosition.x - oldPos.x) / imageWidth;
			break;
		case State.Decelerate:
		{
			deTime += Time.deltaTime;
			float x = (Mathf.Pow(acTime * acSpeed, 2f) - Mathf.Pow(acTime * acSpeed - deTime * deSpeed, 2f)) / (2f * deSpeed);
			pos.GetComponent<RectTransform>().anchoredPosition = oldPos + new Vector2(0.5f * acSpeed * acTime * acTime, 0f) + new Vector2(x, 0f);
			imagFront.fillAmount = 1f - (pos.GetComponent<RectTransform>().anchoredPosition.x - oldPos.x) / imageWidth;
			break;
		}
		}
		if (acTime * acSpeed - deTime * deSpeed <= 0f || pos.GetComponent<RectTransform>().anchoredPosition.x > c.GetComponent<RectTransform>().anchoredPosition.x + 80f)
		{
			float x2 = pos.GetComponent<RectTransform>().anchoredPosition.x;
			float x3 = a.GetComponent<RectTransform>().anchoredPosition.x;
			float x4 = b.GetComponent<RectTransform>().anchoredPosition.x;
			float x5 = c.GetComponent<RectTransform>().anchoredPosition.x;
			if (x2 < x3)
			{
				HintUILayer.Instance.PopMsgBox("欠火候");
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.StealItem(m_entity, 3);
			}
			else if (x2 < x4 && x2 > x3)
			{
				HintUILayer.Instance.PopMsgBox("凑合");
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.StealItem(m_entity, 4);
			}
			else if (x2 > x4 && x2 < x5)
			{
				HintUILayer.Instance.PopMsgBox("完美");
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.StealItem(m_entity, 5);
			}
			else
			{
				HintUILayer.Instance.PopMsgBox("过火");
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.StealItem(m_entity, 3);
			}
			m_state = State.Stop;
			Invoke("OnClickClose", 1f);
		}
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_PHARMACY);
	}

	public void OnClickBegin()
	{
		switch (m_state)
		{
		case State.None:
			m_butt.GetComponentInChildren<Text>().text = "灭 火";
			m_state = State.Accelerate;
			break;
		case State.Accelerate:
			m_state = State.Decelerate;
			m_butt.GetComponentInChildren<Text>().text = "等 待";
			break;
		}
	}
}
