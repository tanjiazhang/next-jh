using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class DaZaoCuilianView : MonoBehaviour
{
	public DaZaoViewNew m_daZaoViewNew;

	public Image bgImage;

	public Image sliderImage;

	public GameObject gbSuccess;

	public Transform curDesc;

	public Transform curSpellName;

	public Transform newDesc;

	public Transform newSpellName;

	private float valuePosCur;

	private float valuePosA;

	private float valuePosB;

	private float timeTotal = 15f;

	private float timeCur;

	private float timeBottom;

	private float timeMiddle;

	private float timeTop;

	private float addSpeed = 0.3f;

	private float deSpeedMax = -0.3f;

	private float deSpeedMin = -0.15f;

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
		valuePosA = 0.5f;
		valuePosB = 0.66f;
		ItemEquip equip = m_daZaoViewNew.curJinglianWeaponItem.GetEquip();
		if (equip != null && equip.partTypeId == 1)
		{
			switch ((ItemEquip.EQUIP_SUBTYPE)equip.subTypeId)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_jian1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_jian2");
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_dao1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_dao2");
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_qiang1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_qiang2");
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_boji1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_boji2");
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_anqi1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_anqi2");
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV:
				bgImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_yinlv1");
				sliderImage.sprite = Tools.GetIconSprite(IconType.IT_GAME_NEW, "cuilian_yinlv2");
				break;
			}
			bgImage.SetNativeSize();
			sliderImage.SetNativeSize();
		}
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
		if (m_state == State.None)
		{
			return;
		}
		ItemEquip equip = m_daZaoViewNew.curJinglianWeaponItem.GetEquip();
		if (equip == null)
		{
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(equip.equipId);
		if (itemPrototype == null)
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
		}
		if (timeCur < timeTotal)
		{
			timeCur += Time.deltaTime;
			if (PosCur < valuePosA)
			{
				timeBottom += Time.deltaTime;
			}
			else if (PosCur > valuePosB)
			{
				timeTop += Time.deltaTime;
			}
			else
			{
				timeMiddle += Time.deltaTime;
			}
			return;
		}
		m_state = State.None;
		if (timeMiddle / timeTotal >= ((float)itemPrototype.quality + 1f) / 14f)
		{
			ShowSuccess(mbShow: true);
			return;
		}
		MPEventArgs e = new MPEventArgs(MPETypes.DAZAO_RESULT);
		e.Params.Add(2);
		e.Params.Add(0);
		MPEventManager.Instance.AddNewEvent(e);
		m_daZaoViewNew.CloseRoutine();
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
		gbSuccess.SetActive(mbShow);
		m_daZaoViewNew.OnShowScreenSuccess(mbShow, gbSuccess.transform);
		if (mbShow)
		{
			RefreshJinglianDesc();
		}
	}

	private void RefreshJinglianDesc()
	{
	}

	public void OnClickBtnSure()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.DAZAO_RESULT);
		e.Params.Add(2);
		e.Params.Add(1);
		MPEventManager.Instance.AddNewEvent(e);
		m_daZaoViewNew.CloseRoutine();
	}
}
