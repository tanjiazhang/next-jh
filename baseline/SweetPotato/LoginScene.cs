using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SweetPotato;

public class LoginScene : MonoBehaviour
{
	public Button m_StartGame;

	public TMP_Dropdown m_FenBianLv;

	public TMP_Dropdown m_Quality;

	public Toggle m_FullScrenn;

	private List<string> m_QualityList;

	private List<string> m_FenBianLvList = new List<string> { "1024 x 768", "1280 x 720", "1366 x 768", "1600 x 900", "1920 x 1080", "2560 x 1440" };

	public void Awake()
	{
		m_StartGame.onClick.RemoveAllListeners();
		m_StartGame.onClick.AddListener(delegate
		{
			OnStartGameClick();
		});
		m_QualityList = QualitySettings.names.ToList();
		m_FullScrenn.SetIsOnWithoutNotify(value: true);
		m_Quality.ClearOptions();
		List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
		foreach (string quality in m_QualityList)
		{
			TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
			optionData.text = quality;
			list.Add(optionData);
		}
		m_Quality.AddOptions(list);
		list.Clear();
		foreach (string fenBianLv in m_FenBianLvList)
		{
			TMP_Dropdown.OptionData optionData2 = new TMP_Dropdown.OptionData();
			optionData2.text = fenBianLv;
			list.Add(optionData2);
		}
		m_FenBianLv.AddOptions(list);
	}

	private void OnStartGameClick()
	{
		int width = int.Parse(m_FenBianLv.captionText.text.Split("x")[0].Trim());
		int height = int.Parse(m_FenBianLv.captionText.text.Split("x")[1].Trim());
		bool isOn = m_FullScrenn.isOn;
		Screen.SetResolution(width, height, isOn);
		QualitySettings.SetQualityLevel(m_Quality.value, applyExpensiveChanges: true);
		SceneManager.LoadScene("GameStart", LoadSceneMode.Single);
	}
}
