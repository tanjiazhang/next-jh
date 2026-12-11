using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiYunGongEffectItem : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Des;

	private RectTransform m_rect;

	private void Awake()
	{
		m_rect = GetComponent<RectTransform>();
	}

	public void InitItem(long effectId)
	{
		base.gameObject.SetActive(value: true);
		txt_Name.SetLocalText(SpellEffect.GetNameStr(effectId));
		txt_Des.SetLocalText(SpellEffect.GetDescStr(effectId));
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rect);
	}
}
