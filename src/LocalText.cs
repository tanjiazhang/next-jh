using System;
using System.Text.RegularExpressions;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalText : MonoBehaviour
{
	public int id;

	[HideInInspector]
	public object[] param;

	public bool useKey = true;

	[HideInInspector]
	public string defaultVaule;

	private TextMeshProUGUI m_TextMeshPro;

	private SuperTextMesh SuperTextMesh;

	private Text Text;

	private float characterSpacing;

	private float fontSize;

	private float fontSizeMin;

	private float fontSizeMax;

	private void Awake()
	{
		m_TextMeshPro = GetComponent<TextMeshProUGUI>();
		SuperTextMesh = GetComponent<SuperTextMesh>();
		Text = GetComponent<Text>();
		AddPointer();
		if (m_TextMeshPro != null)
		{
			characterSpacing = m_TextMeshPro.characterSpacing;
			fontSize = m_TextMeshPro.fontSize;
			fontSizeMin = m_TextMeshPro.fontSizeMin;
			fontSizeMax = m_TextMeshPro.fontSizeMax;
		}
	}

	private void AddPointer()
	{
		if (!(m_TextMeshPro != null) || m_TextMeshPro.overflowMode != TextOverflowModes.Ellipsis)
		{
			return;
		}
		PointerInOutComponnetEx orAddComponent = base.transform.GetOrAddComponent<PointerInOutComponnetEx>();
		orAddComponent.On_MouseIn = delegate
		{
			if (IsOverFlowing())
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(m_TextMeshPro.text);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.m_TextMeshLinkTip.HideTip();
				commonTipView.HideQuestRewardItem();
			}
		};
	}

	private bool IsOverFlowing()
	{
		if (m_TextMeshPro.enableWordWrapping)
		{
			return m_TextMeshPro.isTextOverflowing;
		}
		return m_TextMeshPro.preferredWidth > m_TextMeshPro.rectTransform.rect.width;
	}

	private string RemoveRichTextTags(string input)
	{
		return Regex.Replace(input, "<.*?>", string.Empty);
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
		}
		UpdateText();
		UpdateTextSpacing();
		UpdateTextSize();
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.SwitchLanguage)
		{
			UpdateText();
			UpdateTextSpacing();
		}
		else if (args.Type == MPETypes.SettingsChanged)
		{
			UpdateTextSize();
		}
		return true;
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
		}
	}

	private void UpdateTextSpacing()
	{
		if (m_TextMeshPro != null)
		{
			m_TextMeshPro.characterSpacing = ((Singleton<LocalMgr>.Instance.curLanguage == Language.zh_TC || Singleton<LocalMgr>.Instance.curLanguage == Language.zh_CN) ? characterSpacing : (characterSpacing + 3f));
		}
	}

	private void UpdateTextSize()
	{
		if (m_TextMeshPro != null)
		{
			if (m_TextMeshPro.enableAutoSizing)
			{
				m_TextMeshPro.fontSizeMin = fontSizeMin * (float)GameSaving.Instance.fontSize / 100f;
				m_TextMeshPro.fontSizeMax = fontSizeMax * (float)GameSaving.Instance.fontSize / 100f;
			}
			else
			{
				m_TextMeshPro.fontSize = fontSize * (float)GameSaving.Instance.fontSize / 100f;
			}
		}
	}

	private void UpdateText()
	{
		if (useKey && id != 0)
		{
			if (m_TextMeshPro != null)
			{
				m_TextMeshPro.SetLocalText(id, defaultVaule, param);
			}
			else if (Text != null)
			{
				Text.SetLocalText(id, defaultVaule, param);
			}
		}
	}
}
