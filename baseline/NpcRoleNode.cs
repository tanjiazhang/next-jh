using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcRoleNode : NpcBaseNode
{
	public Text hpText;

	public Text mpText;

	public Transform contentTrans;

	private AttriManager _npcAttriManager;

	private static readonly int MaxShengMing = 0;

	private static readonly int MaxZhenQi = 1;

	private static readonly int CurShengMing = 2;

	private static readonly int CurZhenQi = 3;

	private static readonly int[] OtherAttris = new int[13]
	{
		28, 29, 30, 31, 32, 20, 21, 22, 23, 24,
		25, 26, 27
	};

	[SerializeField]
	private Text[] txts_Attri;

	protected override void Show()
	{
		base.Show();
		if (_npcAttriManager == null)
		{
			_npcAttriManager = base._NpcEntity.m_AttriManager;
		}
		ShowNpcAttribute();
		ShowNpcMiJi();
		ShowNpcTalent();
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		_npcAttriManager = null;
	}

	private void ShowNpcAttribute()
	{
		string text = $"{_npcAttriManager.GetAttriResult((AttriType)CurShengMing)}/{_npcAttriManager.GetAttriResult((AttriType)MaxShengMing)}";
		hpText.text = text;
		text = $"{_npcAttriManager.GetAttriResult((AttriType)CurZhenQi)}/{_npcAttriManager.GetAttriResult((AttriType)MaxZhenQi)}";
		mpText.text = text;
		for (int i = 0; i < OtherAttris.Length; i++)
		{
			SetAttriContent((AttriType)OtherAttris[i], i);
		}
	}

	private void SetAttriContent(AttriType attriType, int i)
	{
		txts_Attri[i].text = _npcAttriManager.GetAttriResult(attriType).ToString();
	}

	private void ShowNpcMiJi()
	{
	}

	private void ShowNpcTalent()
	{
	}
}
