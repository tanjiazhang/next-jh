using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiNaXianPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_TargetNpcName;

	[SerializeField]
	private TextMeshProUGUI txt_TargetNpcAttri;

	[SerializeField]
	private TextMeshProUGUI txt_TargetNpcFengLu;

	[SerializeField]
	private TextMeshProUGUI txt_TargetNpcMenPai;

	[SerializeField]
	private TextMeshProUGUI txt_TargetNpcShiLi;

	[SerializeField]
	private MenPaiNaXianAdapter m_Adapter_Target;

	[Space]
	[SerializeField]
	private TextMeshProUGUI txt_SelfNpcName;

	[SerializeField]
	private TextMeshProUGUI txt_SelfNpcAttri;

	[SerializeField]
	private TextMeshProUGUI txt_SelfNpcTime;

	[SerializeField]
	private TextMeshProUGUI txt_SelfNpcGongJi;

	[SerializeField]
	private TextMeshProUGUI txt_SelfNpcMenPai;

	[SerializeField]
	private MenPaiNaXianAdapter m_Adapter_Self;

	[Space]
	[SerializeField]
	private Image img_PlayerIcon;

	[SerializeField]
	private TextMeshProUGUI txt_PlayerName;

	[SerializeField]
	private TextMeshProUGUI txt_TalkDes;

	[SerializeField]
	private Button btn_Cancel;

	[SerializeField]
	private Button btn_Sure;

	public static long m_SelfNpcId;

	public long m_TargetNpcId;

	public int m_CurViewIndex;

	public string[] strDes;

	private MenPaiView BaseView;

	public NpcEntity m_SelfNpc => WorldManager.Instance.GetEntity(m_SelfNpcId) as NpcEntity;

	public NpcEntity m_TargetNpc => WorldManager.Instance.GetEntity(m_TargetNpcId) as NpcEntity;

	public MenPaiEntity m_MenPaiEntity => MenPaiView.MenPaiEntity;

	private void Awake()
	{
		btn_Sure.onClick.AddListener(AddQuest);
		btn_Cancel.onClick.AddListener(OnButtonCloseClick);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		m_SelfNpcId = 0L;
		base.gameObject.SetActivate(active: true);
		EnterNpcPanel();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	public bool ProcessEscKey()
	{
		OnButtonCloseClick();
		return true;
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	private void EnterNpcPanel()
	{
		m_SelfNpcId = 0L;
		m_TargetNpcId = 0L;
		if (Singleton<MenPaiWarManager>.Instance.m_RandomMenPai.GetAllNpc().Count == 0)
		{
			Singleton<MenPaiWarManager>.Instance.m_RandomMenPai.CreateNpc(3);
		}
		List<MenPaiNaXianAdapterModle> list = (from e in Singleton<MenPaiWarManager>.Instance.m_RandomMenPai.GetAllNpc()
			select new MenPaiNaXianAdapterModle(e)).ToList();
		m_Adapter_Target.SetItems(list);
		if (list.Count > 0)
		{
			m_Adapter_Target.AutoSelectFirst();
		}
		list = (from e in m_MenPaiEntity.GetAllNpc()
			select new MenPaiNaXianAdapterModle(e)).ToList();
		m_Adapter_Self.SetItems(list);
		if (list.Count > 0)
		{
			m_Adapter_Self.AutoSelectFirst();
		}
		img_PlayerIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, PlayerController.Instance.guid.ToString());
		txt_PlayerName.SetLocalText(PlayerController.Instance.m_PlayerEntity.m_name);
	}

	public bool IsSelect(long guid)
	{
		bool result = false;
		if (guid != 0L)
		{
			result = m_SelfNpcId == guid || m_TargetNpcId == guid;
		}
		return result;
	}

	public void UnSelectNpc(bool _isTarget)
	{
		if (_isTarget)
		{
			m_TargetNpcId = 0L;
		}
		else
		{
			m_SelfNpcId = 0L;
		}
	}

	public void OnSelectNpc(long _guid, bool _isTarget = true)
	{
		if (_isTarget)
		{
			m_TargetNpcId = _guid;
		}
		else
		{
			m_SelfNpcId = _guid;
		}
		if (!MenPaiView.Instance.RefreshFaZhanPanelInfo())
		{
			RefreshTargetInfo();
			RefreshSelfInfo();
			RefreshPlayerTalk();
		}
	}

	private float GetCompareResult()
	{
		return Mathf.Pow((0.42f + (float)m_SelfNpc.m_AttriManager.GetRenGeAttri() / 1200f) * 1.2f, 2.8f * (float)(m_SelfNpc.jingjieGangLevel - m_TargetNpc.jingjieGangLevel - 1) + (float)m_SelfNpc.m_AttriManager.GetRenGeAttri() / 1200f);
	}

	private string GetStr()
	{
		if (m_SelfNpc == null || m_TargetNpc == null)
		{
			return LocalString.thinking;
		}
		float compareResult = GetCompareResult();
		int num = ((!(compareResult >= 0.7f)) ? ((compareResult >= 0.25f) ? 1 : 2) : 0);
		string result = "";
		string npcName = m_SelfNpc.GetNpcName();
		switch (num)
		{
		case 0:
		{
			string[] array3 = new string[3]
			{
				string.Format(LocalString.naxian_1, npcName),
				string.Format(LocalString.naxian_2, npcName),
				string.Format(LocalString.naxian_3, npcName)
			};
			result = array3[Random.Range(0, array3.Length)];
			break;
		}
		case 1:
		{
			string[] array2 = new string[3]
			{
				string.Format(LocalString.naxian_4, npcName),
				LocalString.naxian_5,
				LocalString.naxian_6
			};
			result = array2[Random.Range(0, array2.Length)];
			break;
		}
		case 2:
		{
			string[] array = new string[3]
			{
				LocalString.naxian_7,
				LocalString.naxian_8,
				LocalString.naxian_9
			};
			result = array[Random.Range(0, array.Length)];
			break;
		}
		}
		return result;
	}

	public void RefreshPlayerTalk()
	{
		txt_TalkDes.SetLocalText(GetStr());
	}

	public void RefreshSelfInfo()
	{
		if (m_SelfNpc == null)
		{
			txt_SelfNpcName.SetLocalText(LocalString.WU);
			txt_SelfNpcTime.SetLocalText(LocalString.WU);
			txt_SelfNpcAttri.SetLocalText(LocalString.WU);
			txt_SelfNpcMenPai.SetLocalText(LocalString.WU);
			txt_SelfNpcGongJi.SetLocalText(LocalString.WU);
		}
		else
		{
			txt_SelfNpcName.SetLocalText(m_SelfNpc.GetNpcName());
			txt_SelfNpcTime.SetLocalText($"{Tools.GetGameTimeDay(MenPaiQuestProtype.GetInfoByID(20001).finishTime)}日后");
			txt_SelfNpcAttri.SetLocalText($"{m_SelfNpc.m_AttriManager.GetRenGeAttri() / 24}");
			txt_SelfNpcMenPai.SetLocalText(m_SelfNpc.GetMenPai().m_MenPaiProptype.name);
			txt_SelfNpcGongJi.SetLocalText(LocalString.daiding);
		}
	}

	public void RefreshTargetInfo()
	{
		if (m_TargetNpc == null)
		{
			txt_TargetNpcName.SetLocalText(LocalString.WU);
			txt_TargetNpcMenPai.SetLocalText(LocalString.WU);
			txt_TargetNpcShiLi.SetLocalText(LocalString.WU);
			txt_TargetNpcFengLu.SetLocalText(LocalString.WU);
			txt_TargetNpcAttri.SetLocalText(LocalString.WU);
			return;
		}
		txt_TargetNpcName.SetLocalText(m_TargetNpc.GetNpcName());
		MenPaiEntity menPai = m_TargetNpc.GetMenPai();
		if (menPai.BaseMainMenPaiId == -1)
		{
			txt_TargetNpcMenPai.SetLocalText(LocalString.unknown2);
			txt_TargetNpcShiLi.SetLocalText(LocalString.unknown2);
		}
		else
		{
			txt_TargetNpcMenPai.SetLocalText(menPai.m_MenPaiProptype.name);
			txt_TargetNpcShiLi.SetLocalText(menPai.MainMenPai.m_MenPaiProptype.name);
		}
		txt_TargetNpcFengLu.SetLocalText(LocalString.daiding);
		txt_TargetNpcAttri.SetLocalText(LocalString.daiding);
	}

	public void AddQuest()
	{
		if (!m_MenPaiEntity.QuestManager.CheckCanAddQuest())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.limittask);
			return;
		}
		if (m_SelfNpcId == 0L || m_TargetNpcId == 0L)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.selectmenren2);
			return;
		}
		MenPaiQuest menPaiQuest = new MenPaiQuest();
		menPaiQuest.protypeId = 20001;
		menPaiQuest.npcId = m_SelfNpcId;
		menPaiQuest.targetNpcId = m_TargetNpcId;
		menPaiQuest.rewards2 = new int[1] { 2 };
		menPaiQuest.StartNaXian();
		m_MenPaiEntity.QuestManager.AddQuest(MenPaiQuestGroupType.纳贤, menPaiQuest);
		EnterNpcPanel();
	}
}
