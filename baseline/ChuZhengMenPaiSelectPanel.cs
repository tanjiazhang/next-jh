using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengMenPaiSelectPanel : MonoBehaviour
{
	[SerializeField]
	private ChuZhengMenPaiSelectAdapter adapter;

	[SerializeField]
	private Button btn_OK;

	[SerializeField]
	private Button btn_Back;

	private MenPaiChuZhengPanel BasePanel;

	private int m_MenPaiId;

	public int SelectMenPaiId { get; private set; }

	private void Awake()
	{
		btn_OK.onClick.AddListener(OnButtonOKClick);
		btn_Back.onClick.AddListener(OnButtonBackClick);
	}

	public void OpenPanel()
	{
		base.gameObject.SetActivate(active: true);
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiChuZhengPanel>();
		}
		List<int> allMenPai = BasePanel.GetAllMenPai();
		int menPaiId = (SelectMenPaiId = allMenPai[0]);
		m_MenPaiId = menPaiId;
		List<ChuZhengMenPaiSelectAdapterModle> list = new List<ChuZhengMenPaiSelectAdapterModle>();
		foreach (int item in allMenPai)
		{
			list.Add(new ChuZhengMenPaiSelectAdapterModle(item));
		}
		adapter.SetItems(list);
		adapter.AutoSelectFirst();
	}

	public void ClosePanel(bool byEsc = false)
	{
		base.gameObject.SetActivate(active: false);
		if (byEsc)
		{
			BasePanel.OnMenPaiSelect(m_MenPaiId);
		}
	}

	private void OnButtonOKClick()
	{
		ClosePanel();
		BasePanel.OnMenPaiSelect(SelectMenPaiId);
	}

	private void OnButtonBackClick()
	{
		ClosePanel();
		BasePanel.OnMenPaiSelect(m_MenPaiId);
	}

	public void OnMenPaiSelect(int menPaiId)
	{
		if (menPaiId != SelectMenPaiId)
		{
			SelectMenPaiId = menPaiId;
			adapter.RefreshAllVH();
		}
	}
}
