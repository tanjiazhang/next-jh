using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.QuestViewNew;

public class QuestRewardItemTip : MonoBehaviour
{
	public TextMeshProUGUI m_ItemName;

	public TextMeshProUGUI m_ItemTextDes;

	public TextMeshProUGUI m_ItemTextQuality;

	public TextMeshProUGUI m_ItemTextLevel;

	public Image m_ItemIcon;

	public Image m_ItemBg;

	private RectTransform m_Rect;

	public CanvasScaler m_CanvasScaler;

	private void Awake()
	{
		base.gameObject.SetActive(value: false);
	}

	public void ShowItemTip(Item item, bool mbFromDaTing = false, bool equipRefresh = false)
	{
		base.gameObject.SetActive(value: true);
		m_Rect = GetComponent<RectTransform>();
		if (item.Proto_NOS().type == 1 && !equipRefresh)
		{
			m_ItemTextQuality.SetLocalText(LocalString.quality3);
			m_ItemTextLevel.SetLocalText(LocalString.level7);
			m_ItemName.SetLocalText(Stringlang.GetStr(item.Proto_NOS().nameId));
			m_ItemBg.sprite = Tools.GetItemBgByQua(0);
			if (mbFromDaTing)
			{
				BaseProbability info = BaseProbability.GetInfo(item.Proto_NOS().levelPro);
				if (info != null && info.probability != null)
				{
					int key = info.probability.First().Key;
					int key2 = info.probability.Last().Key;
					if (key == key2)
					{
						m_ItemTextLevel.SetLocalText(LocalString.level8, Tools.NumberToChinese(key2 + 1));
					}
					else
					{
						m_ItemTextLevel.SetLocalText(LocalString.level9, Tools.NumberToChinese(key + 1), Tools.NumberToChinese(key2 + 1));
					}
				}
			}
		}
		else
		{
			m_ItemTextQuality.SetLocalText(LocalString.quality2, item.QualityDes_NOS);
			m_ItemTextLevel.SetLocalText(LocalString.level6, Tools.GetLevelDes(item.m_Level, item.Proto_NOS().type == 1));
			m_ItemName.SetLocalText(item.NameDes_NOS);
			m_ItemBg.sprite = Tools.GetItemBgByQua(item.m_Quality);
		}
		m_ItemIcon.sprite = item.Icon_NOS();
		m_ItemTextDes.SetLocalText(item.Description_NOS);
		SetMouseFollow();
	}

	public void HideItemTip()
	{
		base.gameObject.SetActive(value: false);
	}

	private void SetMouseFollow()
	{
		Vector2 vector = Input.mousePosition;
		float num = m_CanvasScaler.referenceResolution.x / (float)Screen.width;
		float num2 = m_CanvasScaler.referenceResolution.y / (float)Screen.height;
		m_Rect.anchoredPosition = vector * ((num > num2) ? num : num2) - m_CanvasScaler.referenceResolution / 2f + m_Rect.rect.max * 0.5f;
		Tools.SetUIInScreen(GetComponent<RectTransform>());
	}
}
