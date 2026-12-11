using SweetPotato;
using UnityEngine;

public class DaZaoViewNew : Form
{
	public GameObject gbScreenSuccess;

	public DaZaoDuanzaoView m_DuanzaoView;

	public DaZaoCuilianView m_CuilianView;

	public DaZaoMedicineView m_MedicineView;

	private Difficulty m_diff;

	private State m_state;

	private DaZaoType m_DaZao;

	public int curTuzhiId;

	public Item curJinglianWeaponItem;

	public DaZaoType DaZao
	{
		get
		{
			return m_DaZao;
		}
		set
		{
			m_DaZao = value;
			m_DuanzaoView.OnClose();
			m_CuilianView.OnClose();
			m_MedicineView.OnClose();
			switch (DaZao)
			{
			case DaZaoType.DZT_NONE:
				break;
			case DaZaoType.DZT_DUAN_ZAO:
				m_DuanzaoView.OnOpen();
				break;
			case DaZaoType.DZT_JING_LIAN:
				m_CuilianView.OnOpen();
				break;
			case DaZaoType.DZT_MEDICINE:
				m_MedicineView.OnOpen();
				break;
			case DaZaoType.DZT_WINE:
				break;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_DAZAO_NEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void OnShowScreenSuccess(bool mbShow, Transform transParent)
	{
		gbScreenSuccess.SetActive(mbShow);
		gbScreenSuccess.transform.SetParent(transParent, worldPositionStays: true);
		gbScreenSuccess.transform.SetAsFirstSibling();
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_DAZAO_NEW);
	}

	public void CloseRoutine()
	{
		Invoke("OnClickClose", 1f);
	}
}
