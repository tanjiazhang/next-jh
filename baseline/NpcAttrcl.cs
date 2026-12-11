using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcAttrcl : MonoBehaviour
{
	public Text m_HpText;

	public Text m_MpText;

	public Text m_YinText;

	public Text m_RouText;

	public Text m_YangText;

	public Text m_GangText;

	public Text m_DuText;

	public UIItemGrid xinfagrid;

	public UIItemGrid Talentgrid;

	public void GetARR()
	{
		m_HpText.text = Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp)) + "/" + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		m_MpText.text = Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp)) + "/" + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
		m_GangText.text = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Gang).ToString();
		m_YinText.text = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Yin).ToString();
		m_YangText.text = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Yang).ToString();
		m_RouText.text = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Rou).ToString();
		m_DuText.text = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Du).ToString();
	}

	public void GetXinFa()
	{
	}

	public void GetTianFu()
	{
	}
}
