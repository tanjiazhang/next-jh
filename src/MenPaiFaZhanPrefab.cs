using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiFaZhanPrefab : MonoBehaviour
{
	[SerializeField]
	private MenPaiFaZhanPanel m_Panel;

	[SerializeField]
	private GameObject go_Select;

	[SerializeField]
	private TextMeshProUGUI txt_Value;

	[SerializeField]
	private Button btn;

	public int dataID;

	public MenPaiQuestProtype data => MenPaiQuestProtype.GetInfoByID(dataID);

	private void Awake()
	{
		go_Select.SetActivate(active: false);
		btn.onClick.AddListener(OnClick);
	}

	public void OnClick()
	{
		m_Panel.OnSelect(dataID);
	}

	public void Init(int _DataID)
	{
		dataID = _DataID;
		Refresh();
	}

	public void Refresh()
	{
		txt_Value.SetLocalText(data.GetValue().ToString());
		go_Select.SetActivate(m_Panel.IsSelect(dataID));
	}
}
