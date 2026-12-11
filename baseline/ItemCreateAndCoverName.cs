using System.Text.RegularExpressions;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemCreateAndCoverName : MonoBehaviour
{
	public TMP_InputField m_InputField;

	public Button btn_OK;

	public Button btn_Cancel;

	private ItemCoverNameType m_type;

	private long m_ID;

	private bool used;

	private void Awake()
	{
		btn_OK.onClick.AddListener(OnClickOK);
		btn_Cancel.onClick.AddListener(delegate
		{
			OnClickCancel(byButton: true);
		});
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onSelect.AddListener(delegate
		{
			MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		});
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			m_InputField.text = "";
		}
	}

	private void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		PlayerController.Instance.m_AllowPlayerAction = false;
	}

	private void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		PlayerController.Instance.m_AllowPlayerAction = true;
		if (!used)
		{
			OnClickCancel();
		}
	}

	public void OnInit(long ItemID, ItemCoverNameType type)
	{
		used = false;
		base.gameObject.SetActive(value: true);
		m_ID = ItemID;
		m_InputField.text = "";
		m_type = type;
		CommonTipView.Instance.ShowGbScreen(isShow: true, canRaycast: false);
	}

	private bool CheckDesResult()
	{
		bool result = true;
		char[] array = m_InputField.text.ToCharArray();
		foreach (char c in array)
		{
			if (!Regex.IsMatch(c.ToString(), "[一-鿿]"))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.inputchinese);
				result = false;
				break;
			}
		}
		if (m_InputField.text.Length <= 0 || m_InputField.text.Length > 9)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.wordnum1to9);
			result = false;
		}
		if (!KeywordFilter.CanPass(m_InputField.text))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.hasillegelword);
			result = false;
		}
		return result;
	}

	private void OnClickCancel(bool byButton = false)
	{
		switch (m_type)
		{
		case ItemCoverNameType.Draw:
		{
			int huaDaoSkillPoint = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_ID, 1).m_Quality + 1;
			AddHuaDaoSkillPoint(huaDaoSkillPoint);
			break;
		}
		case ItemCoverNameType.Text:
		{
			int shuFaSkillPoint = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_ID, 1).m_Quality + 1;
			AddShuFaSkillPoint(shuFaSkillPoint);
			break;
		}
		case ItemCoverNameType.NpcName:
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_ID) as NpcEntity;
			if (npcEntity != null && byButton)
			{
				npcEntity.SetNpcName(string.Empty);
				npcEntity.m_UnitController.m_UnitHead.ShowName(mbShow: true);
			}
			break;
		}
		}
		OnClose();
	}

	private void OnClickOK()
	{
		if (CheckDesResult())
		{
			switch (m_type)
			{
			case ItemCoverNameType.Draw:
			{
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_ID, 1);
				string text2 = "";
				text2 = "图";
				item2.m_CoverName = m_InputField.text + text2;
				int huaDaoSkillPoint = item2.m_Quality + 1;
				AddHuaDaoSkillPoint(huaDaoSkillPoint);
				break;
			}
			case ItemCoverNameType.Text:
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_ID, 1);
				string text = "";
				text = "帖";
				item.m_CoverName = m_InputField.text + text;
				int shuFaSkillPoint = item.m_Quality + 1;
				AddShuFaSkillPoint(shuFaSkillPoint);
				break;
			}
			case ItemCoverNameType.NpcName:
			{
				NpcEntity obj = WorldManager.Instance.GetEntity(m_ID) as NpcEntity;
				obj.SetNpcName(m_InputField.text);
				obj.m_UnitController.m_UnitHead.ShowName(mbShow: true);
				break;
			}
			}
			used = true;
			OnClose();
		}
	}

	private void OnClose()
	{
		base.gameObject.SetActive(value: false);
	}

	private void AddHuaDaoSkillPoint(int huaDaoSkillPoint)
	{
		huaDaoSkillPoint = Mathf.Clamp(huaDaoSkillPoint, 1, 5);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.HuaDao, huaDaoSkillPoint);
	}

	private void AddShuFaSkillPoint(int shuFaSkillPoint)
	{
		shuFaSkillPoint = Mathf.Clamp(shuFaSkillPoint, 1, 5);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.ShuFa, shuFaSkillPoint);
	}
}
