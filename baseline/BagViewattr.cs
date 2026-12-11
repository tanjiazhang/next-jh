using SweetPotato;
using TMPro;
using UnityEngine;

public class BagViewattr : MonoBehaviour
{
	public TextMeshProUGUI hp;

	public TextMeshProUGUI mp;

	public TextMeshProUGUI wuxin;

	public TextMeshProUGUI qinggong;

	public TextMeshProUGUI waigong;

	public TextMeshProUGUI waifang;

	public TextMeshProUGUI neigong;

	public TextMeshProUGUI neifang;

	public TextMeshProUGUI yin;

	public TextMeshProUGUI yang;

	public TextMeshProUGUI gang;

	public TextMeshProUGUI rou;

	public TextMeshProUGUI du;

	public void Refresh()
	{
		hp.SetLocalText(Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp)) + "/" + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HpMax));
		mp.SetLocalText(Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp)) + "/" + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MpMax));
		wuxin.SetLocalText(Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WuXing)).ToString());
		qinggong.SetLocalText(Mathf.Max(0, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongPoint)).ToString());
		waigong.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WaiAttack).ToString());
		waifang.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WaiDefence).ToString());
		neigong.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NeiAttack).ToString());
		neifang.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NeiDefence).ToString());
		yin.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Yin).ToString());
		yang.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Yang).ToString());
		gang.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Gang).ToString());
		rou.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Rou).ToString());
		du.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Du).ToString());
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
