using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;

public class SystemState : Singleton<SystemState>
{
	public enum SystemStateType
	{
		MainView_ShuoMing,
		TypeEnd
	}

	private Dictionary<int, int> dic_State = new Dictionary<int, int>();

	public void UpdateState(int type, int state)
	{
		dic_State[type] = state;
		ChangeState();
	}

	public void ChangeState()
	{
		foreach (KeyValuePair<int, int> item in dic_State)
		{
			_ = item.Key;
		}
	}

	public void Clear()
	{
		dic_State.Clear();
		ReGenerateInstance();
	}

	public void Save(JsonWriterWrap json)
	{
		json.WritePropertyJson("dic_State", dic_State);
	}

	public void Load(JsonData json)
	{
		if (json.ContainsKey("dic_State"))
		{
			dic_State = JsonMapper.ToObject<Dictionary<int, int>>(json["dic_State"].ToString());
			ChangeState();
		}
	}
}
