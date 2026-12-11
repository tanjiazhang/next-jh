using ModSpace;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LunDaoBuffView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Sprite[] m_sprites;

	public Image m_buffImg;

	public TextMeshProUGUI m_buffTimeCount;

	public TextMeshProUGUI m_buffName;

	public CardSkillInfo m_buffInfo;

	public Image img_des;

	public TextMeshProUGUI txt_des;

	public TextMeshProUGUI txt_Index;

	public CanvasScaler m_CanvasScaler;

	public void OnPointerEnter(PointerEventData eventData)
	{
		img_des.gameObject.SetActive(value: true);
		_ = Stringlang.GetStr(m_buffInfo.m_des).Length;
		txt_des.SetLocalText(Stringlang.GetStr(m_buffInfo.m_des));
		if (m_buffInfo.m_buffTriggerType != CardTriggerType.CastSkill)
		{
			txt_Index.gameObject.SetActive(value: true);
			txt_Index.SetLocalText(string.Format(LocalString.cengsu, m_buffInfo.m_curInfo?.buffLevel, m_buffInfo.m_buffTriggerIndex));
		}
		else
		{
			txt_Index.gameObject.SetActive(value: false);
		}
		SetMouseFollow();
	}

	private void SetMouseFollow()
	{
		_ = (Vector2)Input.mousePosition;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		img_des.gameObject.SetActive(value: false);
	}

	public void OnInit(CardSkillInfo buffInfo)
	{
		m_buffInfo = buffInfo;
		m_buffInfo.m_curInfo.m_View = this;
		m_CanvasScaler = LunDaoMainView.Instance.m_CanvasScaler;
		img_des = LunDaoMainView.Instance.img_des;
		txt_des = LunDaoMainView.Instance.txt_des;
		txt_Index = LunDaoMainView.Instance.txt_buffIndex;
		OnRefresh();
	}

	public void OnRefresh()
	{
		m_buffTimeCount.SetLocalText(m_buffInfo.m_roundTime.ToString());
		m_buffName.SetLocalText(Stringlang.GetStr(m_buffInfo.m_name));
		m_buffImg.sprite = m_sprites[0];
		switch ((CardBuffType)m_buffInfo.m_subType)
		{
		case CardBuffType.Nomal:
			m_buffName.color = LunDaoCard.static_colors[7];
			break;
		case CardBuffType.ConduceBuff:
			m_buffName.color = LunDaoCard.static_colors[3];
			break;
		case CardBuffType.DeBuff:
			m_buffName.color = LunDaoCard.static_colors[4];
			break;
		}
	}

	public void OnRefreshTime()
	{
		m_buffTimeCount.SetLocalText(m_buffInfo.m_roundTime.ToString());
	}
}
