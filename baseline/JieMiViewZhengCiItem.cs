using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieMiViewZhengCiItem : MonoBehaviour
{
	public Image m_Bg;

	public TextMeshProUGUI m_Title;

	public TextMeshProUGUI m_Des;

	public QuestJieMi m_QuestJieMi;

	private void Awake()
	{
		Button orAddComponent = this.GetOrAddComponent<Button>();
		orAddComponent.onClick.RemoveAllListeners();
		orAddComponent.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		JieMiView.Instance.SelectZhengCi(this);
		AudioController.PlayBtn("system_jiemidian");
	}

	public void Select()
	{
		m_Bg.sprite = JieMiView.Instance.m_ZhengCiItemSprites[0];
		m_Title.color = new Color(4f / 51f, 0.07450981f, 0.07450981f, 1f);
		m_Des.color = new Color(0.2784314f, 14f / 51f, 14f / 51f, 1f);
	}

	public void UnSelect()
	{
		m_Bg.sprite = JieMiView.Instance.m_ZhengCiItemSprites[1];
		m_Title.color = new Color(0.9411765f, 0.9411765f, 0.9411765f, 1f);
		m_Des.color = new Color(0.6156863f, 0.6156863f, 0.6156863f, 1f);
	}

	public void SetData(QuestJieMi questJieMi)
	{
		m_QuestJieMi = questJieMi;
		m_Title.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		m_Des.SetLocalText(Stringlang.GetStr(questJieMi.descId));
		UnSelect();
	}
}
