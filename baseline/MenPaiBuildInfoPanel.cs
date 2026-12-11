using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiBuildInfoPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[SerializeField]
	private TextMeshProUGUI txt_EnterTip;

	[SerializeField]
	private Button btn_Enter;

	[SerializeField]
	private GameObject go_OutputInfo;

	[SerializeField]
	private TextMeshProUGUI txt_Output;

	[SerializeField]
	private GameObject go_HallInfo;

	[SerializeField]
	private Transform prefab_ConditionItem;

	[SerializeField]
	private Button btn_Upgrade;

	[SerializeField]
	private Button btn_Enter2;

	private MenPaiView BaseView;

	private BuildPrototype m_BuildProto;

	private MenPaiBuildType m_BuildType;

	private bool m_CanUpgrade;

	private List<MenPaiBuildUpgradeConditionItem> m_ConditionItemList = new List<MenPaiBuildUpgradeConditionItem>();

	private static string[] CONDITION_STR_COLOR = new string[2] { "#D85151", "#D9B678" };

	private void Awake()
	{
		prefab_ConditionItem.SetActivate(active: false);
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		btn_Upgrade.onClick.AddListener(OnButtonUpgradeClick);
		btn_Enter.onClick.AddListener(OnButtonEnterClick);
		btn_Enter2.onClick.AddListener(OnButtonEnter2Click);
	}

	public void OpenPanel(BuildPrototype buildProto)
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		m_BuildProto = buildProto;
		txt_Name.SetLocalText(Stringlang.GetStr(m_BuildProto.name));
		string str = Stringlang.GetStr(m_BuildProto.desc);
		str = str.Replace("color=", "color=#");
		txt_Des.SetLocalText(str);
		go_HallInfo.SetActivate(active: false);
		go_OutputInfo.SetActivate(active: false);
		txt_EnterTip.SetActivate(active: false);
		btn_Enter.SetActivate(active: false);
		btn_Enter.interactable = true;
		btn_Upgrade.SetActivate(active: false);
		btn_Enter2.SetActivate(active: false);
		if (m_BuildProto.panelindex == 0)
		{
			ShowHallInfo();
		}
		else if (m_BuildProto.panelindex == 1)
		{
			if (!BaseView.IsZhangMen && m_BuildProto.id != 2008)
			{
				txt_EnterTip.SetActivate(active: true);
				btn_Enter.interactable = false;
			}
			btn_Enter.SetActivate(active: true);
		}
		else
		{
			ShowOutputInfo();
		}
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	private void ShowOutputInfo()
	{
		go_OutputInfo.SetActivate(active: true);
		if (m_BuildProto.ouputtype == 2)
		{
			txt_Output.SetLocalText(string.Format(LocalString.tendays, m_BuildProto.misvalue2, LocalStringArray.menpaiAttriTypes[m_BuildProto.misvalue1]));
		}
		else
		{
			txt_Output.SetLocalText(string.Format(LocalString.tendays, m_BuildProto.misvalue2, ItemPrototype.GetNameStr(m_BuildProto.misvalue1)));
		}
	}

	private void ShowHallInfo()
	{
		m_BuildType = (MenPaiBuildType)m_BuildProto.type;
		RefreshHallInfo();
	}

	private void RefreshHallInfo()
	{
		MenPaiBuildProtype buildInfo = BaseView.GetBuildInfo(m_BuildType);
		txt_Name.SetLocalText(string.Format(LocalString.level5, Stringlang.GetStr(m_BuildProto.name), buildInfo.level));
		txt_Des.SetLocalText(Stringlang.GetStr(buildInfo.description));
		MenPaiBuildProtype buildInfo2 = BaseView.GetBuildInfo(m_BuildType);
		btn_Upgrade.SetActivate(buildInfo2 != null && !IsMaxLevel());
		btn_Enter2.SetActivate(m_BuildType == MenPaiBuildType.藏宝阁);
		foreach (MenPaiBuildUpgradeConditionItem conditionItem in m_ConditionItemList)
		{
			conditionItem.HideItem();
		}
		if (buildInfo2 == null)
		{
			go_HallInfo.SetActivate(active: false);
			return;
		}
		go_HallInfo.SetActivate(active: true);
		ShowCondition(buildInfo);
	}

	private void ShowCondition(MenPaiBuildProtype buildProto)
	{
		m_CanUpgrade = true;
		ShowAttriCondition(buildProto.attri);
		ShowBuildCondition(buildProto.build);
		ShowWorkerCondition(buildProto.work);
		ShowCostCondition(buildProto.use);
	}

	private void ShowAttriCondition(string conditionStr)
	{
		if (!Tools.IsStrAvailable(conditionStr))
		{
			return;
		}
		string[] array = conditionStr.Split(";");
		string empty = string.Empty;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			bool isMatch = true;
			string[] array3 = obj.Split("|");
			int num = int.Parse(array3[0]);
			int num2 = int.Parse(array3[1]);
			int curAttri = MenPaiView.Instance.GetCurAttri((MenPaiAttriType)num);
			if (curAttri < num2)
			{
				isMatch = false;
				m_CanUpgrade = false;
			}
			empty = $"<color={GetConditionColor(isMatch)}>{curAttri}</color>/{num2}";
			ShowConditionItem(LocalStringArray.menpaiAttriTypes[num], empty, isMatch);
		}
	}

	private void ShowBuildCondition(string conditionStr)
	{
		if (!Tools.IsStrAvailable(conditionStr))
		{
			return;
		}
		string[] array = conditionStr.Split(";");
		string empty = string.Empty;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			bool isMatch = true;
			string[] array3 = obj.Split("|");
			int num = int.Parse(array3[0]);
			int num2 = int.Parse(array3[1]);
			int buildLevelByType = MenPaiView.MenPaiEntity.GetBuildLevelByType((MenPaiBuildType)num);
			if (buildLevelByType < num2)
			{
				isMatch = false;
				m_CanUpgrade = false;
			}
			empty = "<color=" + GetConditionColor(buildLevelByType >= num2) + ">" + string.Format(LocalString.level4, buildLevelByType) + "</color>/" + string.Format(LocalString.level4, num2);
			ShowConditionItem(LocalStringArray.menpaiBuildTypes[num], empty, isMatch);
		}
	}

	private void ShowWorkerCondition(string conditionStr)
	{
		if (!Tools.IsStrAvailable(conditionStr))
		{
			return;
		}
		string[] array = conditionStr.Split(";");
		int num = 0;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			bool isMatch = true;
			string[] array3 = obj.Split("|");
			int num2 = int.Parse(array3[0]);
			int num3 = int.Parse(array3[1]);
			empty = LocalStringArray.menpaiWorkTypes[num2];
			if (num2 > 13)
			{
				switch (num2)
				{
				case 14:
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.左护法);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.右护法);
					empty = LocalString.hufa;
					break;
				case 15:
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.大长老);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.二长老);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.三长老);
					empty = LocalString.zhanglao;
					break;
				case 16:
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.礼堂堂主);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.卫堂堂主);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.财堂堂主);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.贤堂堂主);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.藏宝阁堂主);
					num += BaseView.GetNpcCountByWorkType(MenPaiWorkType.坊堂堂主);
					empty = LocalString.tangzhu;
					break;
				}
			}
			else
			{
				num = BaseView.GetNpcCountByWorkType((MenPaiWorkType)num2);
			}
			if (num < num3)
			{
				isMatch = false;
				m_CanUpgrade = false;
			}
			empty2 = "<color=" + GetConditionColor(num >= num3) + ">" + string.Format(LocalString.mingci, num) + "</color>/" + string.Format(LocalString.mingci, num3);
			ShowConditionItem(empty, empty2, isMatch);
		}
	}

	private void ShowCostCondition(string conditionStr)
	{
		if (!Tools.IsStrAvailable(conditionStr))
		{
			return;
		}
		string[] array = conditionStr.Split(";");
		string nameStr = string.Empty;
		string empty = string.Empty;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			bool isMatch = true;
			string[] array3 = obj.Split("|");
			int num = int.Parse(array3[0]);
			long num2 = long.Parse(array3[1]);
			int num3 = int.Parse(array3[2]);
			int num4 = 0;
			switch (num)
			{
			case 0:
				nameStr = LocalStringArray.menpaiAttriTypes[(int)num2];
				num4 = MenPaiView.Instance.GetCurAttri((MenPaiAttriType)num2);
				break;
			case 1:
				nameStr = Stringlang.GetStr(ItemPrototype.GetItemPrototype(num2).nameId);
				num4 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num2);
				break;
			}
			if (num4 < num3)
			{
				isMatch = false;
				m_CanUpgrade = false;
			}
			empty = $"<color={GetConditionColor(num4 >= num3)}>{num4}</color>/{num3}";
			ShowConditionItem(nameStr, empty, isMatch);
		}
	}

	private string GetConditionColor(bool isMatch)
	{
		return CONDITION_STR_COLOR[isMatch ? 1 : 0];
	}

	private void ShowConditionItem(string nameStr, string conditionStr, bool isMatch)
	{
		MenPaiBuildUpgradeConditionItem menPaiBuildUpgradeConditionItem = null;
		if (m_ConditionItemList.Count > 0)
		{
			menPaiBuildUpgradeConditionItem = m_ConditionItemList[0];
			if (!menPaiBuildUpgradeConditionItem.IsItemShow)
			{
				m_ConditionItemList.RemoveAt(0);
			}
			else
			{
				menPaiBuildUpgradeConditionItem = null;
			}
		}
		if (menPaiBuildUpgradeConditionItem == null)
		{
			menPaiBuildUpgradeConditionItem = Object.Instantiate(prefab_ConditionItem, prefab_ConditionItem.parent).GetComponent<MenPaiBuildUpgradeConditionItem>();
		}
		menPaiBuildUpgradeConditionItem.InitItem(nameStr, conditionStr, isMatch);
		m_ConditionItemList.Add(menPaiBuildUpgradeConditionItem);
	}

	private void OnButtonUpgradeClick()
	{
		if (!m_CanUpgrade)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied);
		}
		else if (!IsMaxLevel())
		{
			OnBuildUpgrade();
			MenPaiView.MenPaiEntity.UpBuildLevel(m_BuildType);
			RefreshHallInfo();
		}
	}

	private bool IsMaxLevel()
	{
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(m_BuildType);
		if (MenPaiView.MenPaiEntity.GetBuildLevelByType(m_BuildType) >= infoListByType.Count)
		{
			return true;
		}
		return false;
	}

	private void OnBuildUpgrade()
	{
		MenPaiBuildProtype buildInfo = BaseView.GetBuildInfo(m_BuildType);
		if (!Tools.IsStrAvailable(buildInfo.use))
		{
			return;
		}
		string[] array = buildInfo.use.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			int num = int.Parse(array2[0]);
			long num2 = long.Parse(array2[1]);
			int num3 = int.Parse(array2[2]);
			switch (num)
			{
			case 0:
				BaseView.ModAttri((MenPaiAttriType)num2, -num3);
				break;
			case 1:
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(num2, num3);
				break;
			}
		}
	}

	private void OnButtonEnterClick()
	{
		ClosePanel();
		BaseView.OnEnterBuild();
	}

	private void OnButtonEnter2Click()
	{
		ClosePanel();
		BaseView.OnEnterBuild();
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	public bool ProcessEscKey()
	{
		OnButtonCloseClick();
		return true;
	}
}
