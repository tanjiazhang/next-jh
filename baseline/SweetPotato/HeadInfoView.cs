using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class HeadInfoView : MonoBehaviour
{
	public Image headIcon;

	public Text roleName;

	public Image fightIcon;

	public Slider hpSlider;

	public Slider mpSlider;

	public UIItemGrid gridHeadBuff;

	public Transform info;

	public Transform enhanceScrollView;

	public EnhanceItemSlot infoAttri;

	public Text[] valuePianxiang = new Text[5];

	public Text hp;

	public Text hpValue;

	public Text mp;

	public Text mpValue;

	public Text wuxing;

	public Text wuxingValue;

	public Text gengu;

	public Text genguValue;

	public Text neili;

	public Text neiliValue;

	public Text liliang;

	public Text liliangValue;

	public Text shenfa;

	public Text shenfaValue;

	public Text jingjue;

	public Text jingjueValue;

	public Text zhijue;

	public Text zhijueValue;

	public Text jian;

	public Text jianValue;

	public Text dao;

	public Text daoValue;

	public Text qianggun;

	public Text qianggunValue;

	public Text boji;

	public Text bojiValue;

	public Text yinlv;

	public Text yinlvValue;

	public Text anqi;

	public Text anqiValue;

	public Button btnBagAttri;

	public EnhanceItemSlot infoSkill;

	public Button btnBagSkill;

	public EnhanceItemSlot infoTalent;

	public UIItemGrid gridHeadTalent;

	public Button btnBagTalent;

	public HeadBuffDetailView m_HeadBuffDetailView;

	private bool isFriendHead;

	private int guid;

	public int Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public bool IsFriendHead
	{
		get
		{
			return isFriendHead;
		}
		set
		{
			isFriendHead = value;
		}
	}

	private void Awake()
	{
		info.gameObject.SetActive(value: false);
		m_HeadBuffDetailView.OnClose();
		base.gameObject.SetActive(value: false);
	}

	public void OnOpen()
	{
		info.gameObject.SetActive(value: false);
		m_HeadBuffDetailView.OnClose();
		base.gameObject.SetActive(value: true);
	}

	public void OnClose()
	{
		info.gameObject.SetActive(value: false);
		m_HeadBuffDetailView.OnClose();
		base.gameObject.SetActive(value: false);
	}

	public void OnUpdateHeadInfo()
	{
		if (WorldManager.Instance.GetEntity(Guid) is NpcEntity npcEntity && !(npcEntity.m_UnitController == null))
		{
			bool active = false;
			if (npcEntity.m_itemStorage != null)
			{
				active = npcEntity.m_itemStorage.GetAllItems(IncEqu: false).Count != 0;
			}
			if (btnBagAttri != null)
			{
				btnBagAttri.gameObject.SetActive(active);
			}
			if (btnBagSkill != null)
			{
				btnBagSkill.gameObject.SetActive(active);
			}
			if (btnBagTalent != null)
			{
				btnBagTalent.gameObject.SetActive(active);
			}
			new List<UIItemData>();
			List<EnhanceItemSlot> list = new List<EnhanceItemSlot>();
			list.Add(infoAttri);
			list.Add(infoTalent);
			list.Add(infoSkill);
			StartCoroutine(enhanceScrollView.GetComponent<EnhanceScrollView>().Init(list.ToArray()));
		}
	}

	public void OnShowHeadInfo()
	{
		if (info.gameObject.activeSelf)
		{
			SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
			if (spellTip != null && !spellTip.IsClosed())
			{
				SpellTip.Instance.OnClickClose();
			}
			info.gameObject.SetActive(value: false);
		}
		else
		{
			OnUpdateHeadInfo();
			info.gameObject.SetActive(value: true);
		}
	}

	public void OnCloseHeadInfo()
	{
		info.gameObject.SetActive(value: false);
	}

	public void OnCloseBuffDetail()
	{
		m_HeadBuffDetailView.OnClose();
	}

	public void OnUpdateHead(bool mbUpdateBuff)
	{
		if (WorldManager.Instance.GetEntity(Guid) is NpcEntity npcEntity)
		{
			WorldManager.Instance.IsPlayer(Guid);
			if (npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax) != 0)
			{
				hpSlider.GetComponent<Slider>().value = (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp) / (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			}
			else
			{
				hpSlider.GetComponent<Slider>().value = 0f;
			}
			if (npcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax) != 0)
			{
				mpSlider.GetComponent<Slider>().value = (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp) / (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
			}
			else
			{
				mpSlider.GetComponent<Slider>().value = 0f;
			}
			if (mbUpdateBuff)
			{
				OnUpdateHeadBuff();
			}
			base.gameObject.SetActive(value: true);
		}
	}

	public void OnUpdateHeadBuff()
	{
	}

	public void OnOpenNpcCharacterView()
	{
		NpcController npcController = WorldManager.Instance.GetUnit(Guid) as NpcController;
		if (npcController != null)
		{
			NpcCharacterView obj = MainUILayer.Instance.PushForm("NpcCharacterView") as NpcCharacterView;
			obj.CurNpc = npcController;
			obj.OnShowView();
		}
	}

	public void ShowAllBuffDetails()
	{
	}
}
