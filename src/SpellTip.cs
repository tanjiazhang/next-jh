using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class SpellTip : Form
{
	private struct tcUiItemDetail
	{
		public Transform bg;

		public Text textName;

		public Transform descPart;

		public Text textDesc;

		public Transform attriPart;

		public Text[] textEquipAtt;

		public Transform spellPart;

		public Text textSpellName;

		public Text textSpellEffectDesc;
	}

	private struct tcUiTalentDetail
	{
		public Text textName;

		public Text textDesc;
	}

	private struct tcUiXinfaDesc
	{
		public Text textName;

		public Text textDesc;
	}

	public static SpellTip Instance;

	private tcUiItemDetail uiItemDetail;

	private tcUiTalentDetail uiTalentDetail;

	private tcUiXinfaDesc uiXinfaDesc;

	public Transform _XinfaDetail;

	public XinfaDetailView m_xinfaDetailView;

	public Transform _XinfaDetailRole;

	public XinfaDetailView m_xinfaDetailRoleView;

	private Transform _SpellDetail;

	public SpellDetailView m_spellDetailView;

	private Transform _SpellDetailCombattle;

	public SpellDetailView m_spellDetailViewCombattle;

	private Transform _SpellDetailRole;

	public SpellDetailView m_spellDetailRoleView;

	private Transform _ItemDetail;

	private Transform _TalentDetail;

	private Transform _XinfaDesc;

	private Transform _XinfaLockDetail;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SPELL_TIP;
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		_SpellDetail = base.transform.Find("spellDetail");
		ShowObj(_SpellDetail, isShow: false);
		_SpellDetailCombattle = base.transform.Find("spellDetailCombattle");
		ShowObj(_SpellDetailCombattle, isShow: false);
		_SpellDetailRole = base.transform.Find("spellDetailRole");
		ShowObj(_SpellDetailRole, isShow: false);
		_XinfaDetail = base.transform.Find("xinfaDetail");
		ShowObj(_XinfaDetail, isShow: false);
		_XinfaDetailRole = base.transform.Find("xinfaDetailRole");
		ShowObj(_XinfaDetailRole, isShow: false);
		_ItemDetail = base.transform.Find("itemDetail");
		InitItemDetail();
		_TalentDetail = base.transform.Find("talentDetail");
		InitTalentDetail();
		_XinfaDesc = base.transform.Find("xinfaDesc");
		InitXinfaDesc();
		_XinfaLockDetail = base.transform.Find("xinfalockDetail");
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ShowObj(_SpellDetail, isShow: false);
		ShowObj(_SpellDetailCombattle, isShow: false);
		ShowObj(_SpellDetailRole, isShow: false);
		ShowObj(_XinfaDetail, isShow: false);
		ShowObj(_XinfaDetailRole, isShow: false);
		ShowObj(_TalentDetail, isShow: false);
		ShowObj(_ItemDetail, isShow: false);
		ShowObj(_XinfaDesc, isShow: false);
		ShowObj(_XinfaLockDetail, isShow: false);
	}

	private void InitItemDetail()
	{
		uiItemDetail.bg = _ItemDetail.Find("bg");
		uiItemDetail.textName = _ItemDetail.Find("name").GetComponent<Text>();
		uiItemDetail.descPart = _ItemDetail.Find("grid/descPart");
		uiItemDetail.textDesc = uiItemDetail.descPart.Find("desc").GetComponent<Text>();
		uiItemDetail.attriPart = _ItemDetail.Find("grid/attriPart");
		uiItemDetail.textEquipAtt = new Text[2];
		uiItemDetail.textEquipAtt[0] = uiItemDetail.attriPart.Find("attri0").GetComponent<Text>();
		uiItemDetail.textEquipAtt[1] = uiItemDetail.attriPart.Find("attri1").GetComponent<Text>();
		uiItemDetail.spellPart = _ItemDetail.Find("grid/spellPart");
		uiItemDetail.textSpellName = uiItemDetail.spellPart.Find("spellname").GetComponent<Text>();
		uiItemDetail.textSpellEffectDesc = uiItemDetail.spellPart.Find("spelleffectDesc").GetComponent<Text>();
		ShowObj(_ItemDetail, isShow: false);
	}

	private void InitTalentDetail()
	{
		uiTalentDetail.textName = _TalentDetail.Find("name").GetComponent<Text>();
		uiTalentDetail.textDesc = _TalentDetail.Find("desc").GetComponent<Text>();
		ShowObj(_TalentDetail, isShow: false);
	}

	private void InitXinfaDesc()
	{
		uiXinfaDesc.textName = _XinfaDesc.Find("name").GetComponent<Text>();
		uiXinfaDesc.textDesc = _XinfaDesc.Find("desc").GetComponent<Text>();
		ShowObj(_XinfaDesc, isShow: false);
	}

	public void OnShowItemDetail(Item _item, Vector3 pos, long equipedGuid = 0L)
	{
	}

	public void OnShowXinfaDetail(long guid, int xinfaId, Vector3 pos)
	{
	}

	public void ShowEye(long guid, Vector3 pos)
	{
		CloseAllTips();
		if (WorldManager.Instance.GetEntity(guid) != null)
		{
			UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
			if (unitListView != null)
			{
				unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
			}
			_XinfaDetail.position = pos;
			ShowObj(_XinfaDetail, isShow: true);
			m_xinfaDetailView.OnOpenEyeDetail(guid);
		}
	}

	public void OnShowXinfaDetailRole(int guid, int xinfaId, Vector3 pos)
	{
	}

	public void ShowEyeRole(long guid, Vector3 pos)
	{
		CloseAllTips();
		if (WorldManager.Instance.GetEntity(guid) != null)
		{
			UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
			if (unitListView != null)
			{
				unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
			}
			_XinfaDetailRole.position = pos;
			ShowObj(_XinfaDetailRole, isShow: true);
			m_xinfaDetailRoleView.OnOpenEyeDetail(guid);
		}
	}

	public void OnShowXinfaDesc(int xinfaId, Vector3 pos)
	{
		CloseAllTips();
	}

	public void OnShowXinfaLockDetail(Vector3 pos)
	{
		CloseAllTips();
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
		}
		_XinfaLockDetail.position = pos;
		ShowObj(_XinfaLockDetail, isShow: true);
	}

	public void OnShowSpellDetail(int guid, int spellId, Vector3 pos)
	{
		CloseAllTips();
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null)
		{
			UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
			if (unitListView != null)
			{
				unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
			}
			_SpellDetail.position = pos;
			ShowObj(_SpellDetail, isShow: true);
			m_spellDetailView.OnOpen(guid, spellId);
		}
	}

	public void OnShowSpellDetailCombattle(int guid, int spellId, Vector3 pos)
	{
		CloseAllTips();
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null)
		{
			UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
			if (unitListView != null)
			{
				unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
			}
			_SpellDetailCombattle.position = pos;
			ShowObj(_SpellDetailCombattle, isShow: true);
			m_spellDetailViewCombattle.OnOpen(guid, spellId);
		}
	}

	public void OnShowSpellDetailRole(int guid, int spellId, Vector3 pos)
	{
		CloseAllTips();
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null)
		{
			UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
			if (unitListView != null)
			{
				unitListView.ShowScrollViewRaycast(mbShowRaycast: false);
			}
			_SpellDetailRole.position = pos;
			ShowObj(_SpellDetailRole, isShow: true);
			m_spellDetailRoleView.OnOpen(guid, spellId);
		}
	}

	public void OnShowTalentDetail(int talentId, Vector3 pos)
	{
		CloseAllTips();
		if (Talentprotype.GetInfoById(talentId) != null)
		{
			_TalentDetail.position = pos;
			uiTalentDetail.textName.text = Talentprotype.GetName(talentId);
			uiTalentDetail.textDesc.text = Talentprotype.GetDesc(talentId);
			_TalentDetail.gameObject.SetActive(value: true);
		}
	}

	private void CloseXinfaDetail()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		if (m_xinfaDetailView != null)
		{
			m_xinfaDetailView.OnClose();
		}
		_XinfaDetail.gameObject.SetActive(value: false);
	}

	private void CloseXinfaDetailRole()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		if (m_xinfaDetailRoleView != null)
		{
			m_xinfaDetailRoleView.OnClose();
		}
		_XinfaDetailRole.gameObject.SetActive(value: false);
	}

	private void CloseSpellDetail()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		m_spellDetailView.OnClose();
		_SpellDetail.gameObject.SetActive(value: false);
	}

	private void CloseSpellDetailCombattle()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		m_spellDetailViewCombattle.OnClose();
		_SpellDetailCombattle.gameObject.SetActive(value: false);
	}

	private void CloseSpellDetailRole()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		m_spellDetailRoleView.OnClose();
		_SpellDetailRole.gameObject.SetActive(value: false);
	}

	private void CloseItemDetail()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		_ItemDetail.gameObject.SetActive(value: false);
	}

	private void CloseTalentDetail()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		_TalentDetail.gameObject.SetActive(value: false);
	}

	private void CloseXinfaDesc()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		_XinfaDesc.gameObject.SetActive(value: false);
	}

	public void CloseXinfaLockDetail()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		_XinfaLockDetail.gameObject.SetActive(value: false);
	}

	public void OnClickClose()
	{
		UnitListView unitListView = FormManager.Instance.Find("UnitListView") as UnitListView;
		if (unitListView != null)
		{
			unitListView.ShowScrollViewRaycast(mbShowRaycast: true);
		}
		Close();
	}

	private void CloseAllTips()
	{
		CloseXinfaDetail();
		CloseXinfaDetailRole();
		CloseSpellDetail();
		CloseSpellDetailCombattle();
		CloseSpellDetailRole();
		CloseItemDetail();
		CloseTalentDetail();
		CloseXinfaDesc();
		CloseXinfaLockDetail();
	}

	private string GetSpellEffectDesc(int guid, int spellId)
	{
		return null;
	}
}
