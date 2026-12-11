using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiEntrustPrefab : MonoBehaviour
{
	public MenPaiEntrustPanel m_Panel;

	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Desc;

	public TextMeshProUGUI txt_Value;

	public TextMeshProUGUI txt_State;

	public Sprite[] sp_State;

	[SerializeField]
	private Button btn_Operate;

	[SerializeField]
	private TextMeshProUGUI txt_OperateName;

	public Image img_State;

	public Color[] colors;

	public MenPaiEntrustPrototype data;

	public MenPaiEntity menpai => WorldManager.Instance.m_PlayerEntity.GetMenPai();

	private void Awake()
	{
		btn_Operate.onClick.AddListener(OnButtonOperateClick);
	}

	public void OnInit(MenPaiEntrustPrototype _data)
	{
		data = _data;
		OnRefresh();
	}

	public void OnRefresh()
	{
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(data.entrust);
		if (infoById == null)
		{
			return;
		}
		EntrustInfo entrustState = GetEntrustState(data.entrust);
		string str = Stringlang.GetStr(infoById.name);
		string[] array = (str.Contains("：") ? str.Split("：") : str.Split(":"));
		str = ((array.Length > 1) ? array[1].Trim() : "");
		txt_Title.SetLocalText(str);
		txt_Desc.SetLocalText((entrustState == null) ? Stringlang.GetStr(infoById.description) : EntrustManager.GetMuBiaoDes(entrustState));
		txt_Value.SetLocalText(data.pingfen.ToString());
		txt_State.SetActivate(active: false);
		btn_Operate.SetActivate(active: false);
		img_State.SetActivate(active: false);
		string text = "";
		if (entrustState == null)
		{
			if (menpai.CheckHaveEnturst(data.entrust))
			{
				img_State.SetActivate(active: true);
				img_State.sprite = sp_State[0];
				txt_State.color = colors[1];
				text = LocalString.entrustcomplete;
			}
			else
			{
				btn_Operate.SetActivate(active: true);
				txt_OperateName.SetLocalText(LocalString.entrustaccept);
			}
		}
		else if (entrustState.m_CanFinish)
		{
			img_State.SetActivate(active: true);
			img_State.sprite = sp_State[1];
			btn_Operate.SetActivate(active: true);
			txt_OperateName.SetLocalText(LocalString.complete);
		}
		else
		{
			text = LocalString.entrustdoing;
			txt_State.color = colors[0];
		}
		if (!text.Equals(string.Empty))
		{
			txt_State.SetActivate(active: true);
			txt_State.SetLocalText(text);
		}
	}

	public EntrustInfo GetEntrustState(int _id)
	{
		return Singleton<EntrustGlobalManager>.Instance.GetEntrustState(_id);
	}

	private void OnButtonOperateClick()
	{
		EntrustInfo entrustState = GetEntrustState(data.entrust);
		if (entrustState == null)
		{
			menpai.GetEntrustEntity().m_EntrustManager.AcceptEntrust(data.entrust);
		}
		else if (WorldManager.Instance.GetEntity(entrustState.m_NpcId) is NpcEntity npcEntity)
		{
			npcEntity.m_EntrustManager.FinishEntrust(data.entrust);
			menpai.FinishEntrust(data.pingfen);
		}
		m_Panel.RefreshPanel();
	}
}
