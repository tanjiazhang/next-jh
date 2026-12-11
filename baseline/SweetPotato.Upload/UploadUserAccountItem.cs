using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.Upload;

public class UploadUserAccountItem : MonoBehaviour
{
	public Button btn_Select;

	public TextMeshProUGUI txt_Name;

	public Button btn_Remove;

	public UploadUserAccountPanel userPanel;

	private string m_AccountName;

	private void Awake()
	{
		btn_Select.onClick.AddListener(OnBtnSelectClick);
		btn_Remove.onClick.AddListener(OnBtnRemoveClick);
	}

	public void InitItem(string name)
	{
		txt_Name.SetLocalText(name);
		m_AccountName = name;
	}

	private void OnBtnSelectClick()
	{
		userPanel.OnUserAccountClick(m_AccountName);
	}

	private void OnBtnRemoveClick()
	{
		userPanel.DeleteUserAccount(m_AccountName, this);
	}

	public void HideItem()
	{
		base.gameObject.SetActivate(active: false);
	}
}
