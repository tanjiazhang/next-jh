using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class LanguageSlot : UIItemSlot
{
	public TextMeshProUGUI titleText;

	public Button button;

	private LanguageData languageData;

	protected override void Awake()
	{
		base.Awake();
		button.onClick.AddListener(SwitchLanguage);
	}

	protected override void OnReset()
	{
		base.OnReset();
		languageData = GetItemData<LanguageData>();
		if (languageData != null)
		{
			titleText.SetLocalText(Singleton<LocalMgr>.Instance.GetLanguageName(languageData.language));
		}
	}

	private void SwitchLanguage()
	{
		if (Singleton<LocalMgr>.Instance.SwitchLanguage(languageData.language))
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.SwitchLanguage);
		}
	}
}
