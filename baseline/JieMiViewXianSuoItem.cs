using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieMiViewXianSuoItem : MonoBehaviour
{
	public Image m_Bg;

	public TextMeshProUGUI m_Title;

	public QuestJieMi m_QuestJieMi;

	private void Awake()
	{
		Button orAddComponent = this.GetOrAddComponent<Button>();
		orAddComponent.onClick.RemoveAllListeners();
		orAddComponent.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		JieMiView.Instance.SelectXianSuo(this);
	}

	public void Select()
	{
		m_Bg.sprite = JieMiView.Instance.m_XianSuoItemSprites[0];
		m_Title.color = new Color(4f / 51f, 0.07450981f, 0.07450981f, 1f);
	}

	public void UnSelect()
	{
		m_Bg.sprite = JieMiView.Instance.m_XianSuoItemSprites[1];
		m_Title.color = new Color(0.9411765f, 0.9411765f, 0.9411765f, 1f);
	}

	public void SetData(QuestJieMi questJieMi)
	{
		m_QuestJieMi = questJieMi;
		m_Title.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		UnSelect();
	}
}
