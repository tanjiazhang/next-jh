using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingJiePartTiaoJianItem : MonoBehaviour
{
	public JingJiePartView m_JingJiePartView;

	public Image m_TiaoJianIcon;

	public TextMeshProUGUI m_TiaoJianText;

	public TextMeshProUGUI m_ManZuText;

	public List<Sprite> conditionSprites;

	private JingJiePartTiaoJianItemType _jingJiePartTiaoJianItemType;

	private string m_Title;

	private string m_ActiveDes;

	private bool isManZu;

	public void SetData(JingJiePartTiaoJianItemType type, bool isManZu, string title, string activeDes)
	{
		_jingJiePartTiaoJianItemType = type;
		m_Title = title;
		m_ActiveDes = activeDes;
		this.isManZu = isManZu;
		Reset();
	}

	public void Reset()
	{
		m_TiaoJianText.SetLocalText(m_Title);
		m_ManZuText.SetLocalText(m_ActiveDes);
		List<Sprite> list = ((conditionSprites != null) ? conditionSprites : m_JingJiePartView.m_TiaoJianIconSprites);
		if (_jingJiePartTiaoJianItemType >= JingJiePartTiaoJianItemType.JingMai && (int)_jingJiePartTiaoJianItemType < list.Count)
		{
			m_TiaoJianIcon.SetActivate(!AppGame.Instance.m_MobileTest);
			m_TiaoJianIcon.sprite = list[(int)_jingJiePartTiaoJianItemType];
		}
		else
		{
			m_TiaoJianIcon.SetActivate(active: false);
		}
	}
}
