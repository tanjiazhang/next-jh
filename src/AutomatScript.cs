using System;
using System.Collections.Generic;
using System.Text;
using SweetPotato;
using UnityEngine;

public class AutomatScript : IEquatable<AutomatScript>
{
	public enum ScriptType
	{
		ST_NONE,
		ST_NPC_CHAT,
		ST_TRIGGER,
		ST_BATTLE,
		ST_AI,
		ST_DIALOG,
		ST_MAPPOST,
		ST_FUNCTION,
		ST_SUB_SCRIPT,
		ST_CONDITION,
		ST_QUEST,
		ST_NPC_INTREACT,
		ST_COUNT
	}

	public long m_nScriptID;

	public ScriptType m_ScriptType;

	public bool m_bLoadFailed;

	public UnitEntity m_holder;

	private List<Automat> m_auAutomatData = new List<Automat>();

	private List<AutomatToken> paramStack = new List<AutomatToken>();

	public long[] m_iCounter = new long[32];

	public int[] m_iCounterType = new int[32];

	public TimerData[] m_Timer = new TimerData[32];

	public Dictionary<int, List<int>> m_ListDic;

	public float timerCount;

	public UnitEntity entity;

	public static AutomatManager m_AutomatManager = new AutomatManager();

	[HideInInspector]
	public bool m_bUpdateable;

	public AutomatScript m_pParentScript;

	[HideInInspector]
	public int nCountNum;

	[HideInInspector]
	public bool bEnableCount;

	private CallFunc _callFunc = new CallFunc();

	public long scriptNpcId;

	[HideInInspector]
	private float m_fHeartBeat = 0.5f;

	public bool m_Loaded;

	private bool _Exit;

	public Action onExitAction;

	private string laststatename = "";

	private List<string> lastStateStack = new List<string>();

	public float freezeTime;

	public bool m_RunNextSuc;

	public int m_nRunAutomatStackCount;

	public bool m_IsExecuteCondition;

	private AutomatToken returnValue0 = new AutomatToken(AutomatToken.Token.INVALID);

	private AutomatToken returnValue2 = new AutomatToken(AutomatToken.Token.INVALID);

	private AutomatToken returnValue1 = new AutomatToken(AutomatToken.Token.INVALID);

	public int ModId => DataMgr.GetModId(m_nScriptID);

	public ConditionPrototype ConditionProto { get; set; }

	public Dialoguelist DialogList { get; set; }

	public bool Exit
	{
		get
		{
			return _Exit;
		}
		set
		{
			if (_Exit != value && value)
			{
				_Exit = value;
				if (onExitAction != null)
				{
					onExitAction();
				}
			}
			_Exit = value;
		}
	}

	public void EnableCount()
	{
		bEnableCount = true;
		nCountNum = 0;
	}

	public void DisableCount()
	{
		bEnableCount = false;
		nCountNum = 0;
	}

	public int CountNum()
	{
		return nCountNum;
	}

	public override int GetHashCode()
	{
		return m_nScriptID.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		AutomatScript other = obj as AutomatScript;
		return Equals(other);
	}

	public bool Equals(AutomatScript other)
	{
		if (other == null)
		{
			return base.Equals(other);
		}
		return m_nScriptID == other.m_nScriptID;
	}

	public static void Bind_All_Func()
	{
	}

	public void UnloadAutomat(bool saveFirst)
	{
		int num = 0;
		if (saveFirst)
		{
			num = 1;
		}
		while (m_auAutomatData.Count > num)
		{
			m_auAutomatData.RemoveAt(m_auAutomatData.Count - 1);
		}
		m_Loaded = false;
	}

	public void UnloadAutomat()
	{
		UnloadAutomat(saveFirst: false);
	}

	public void LoadAutomat(long nScriptId, bool unload, bool saveFirst)
	{
		if (nScriptId == 0L)
		{
			return;
		}
		if (unload)
		{
			UnloadAutomat(saveFirst);
		}
		for (int i = 0; i < m_iCounter.Length; i++)
		{
			m_iCounter[i] = 0L;
			m_iCounterType[i] = 0;
		}
		for (int j = 0; j < m_Timer.Length; j++)
		{
			if (m_Timer[j] == null)
			{
				m_Timer[j] = new TimerData();
			}
			else
			{
				m_Timer[j].Reset();
			}
		}
		Automat automat = new Automat(this);
		automat.Load(nScriptId);
		m_auAutomatData.Add(automat);
		Exit = false;
		m_Loaded = true;
	}

	public void LoadAutomat(long nScriptId)
	{
		LoadAutomat(nScriptId, unload: true, saveFirst: true);
		m_nScriptID = nScriptId;
	}

	public void OnDestroy()
	{
		m_auAutomatData.Clear();
		paramStack.Clear();
		m_holder = (entity = null);
	}

	~AutomatScript()
	{
	}

	public AutomatScript(UnitEntity tobject)
	{
		entity = tobject;
		m_holder = tobject;
		m_fHeartBeat = UnityEngine.Random.Range(0f, 0.5f);
		m_bUpdateable = true;
		if (m_nScriptID != 0L)
		{
			LoadAutomat(m_nScriptID);
		}
	}

	public void ResetEnterLeave()
	{
	}

	public void Update()
	{
		if (m_bUpdateable && m_auAutomatData.Count > 0)
		{
			if (m_pParentScript != null && !m_pParentScript.m_bUpdateable)
			{
				return;
			}
			while (m_auAutomatData.Count > 0)
			{
				m_nRunAutomatStackCount = 0;
				switch (RunAutomat(m_auAutomatData[m_auAutomatData.Count - 1]))
				{
				case 1:
					m_auAutomatData.RemoveAt(m_auAutomatData.Count - 1);
					continue;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
		}
		ResetEnterLeave();
	}

	public bool IsSciptExecuting(float time)
	{
		if (m_auAutomatData.Count == 0)
		{
			return false;
		}
		if (freezeTime < time)
		{
			return true;
		}
		return false;
	}

	public string GetCurrentStateName()
	{
		Automat automat = m_auAutomatData[m_auAutomatData.Count - 1];
		if (automat.m_pState == null)
		{
			if (automat.m_pNextState != null)
			{
				return automat.m_pNextState.m_strName;
			}
			return "Entry";
		}
		return automat.m_pState.m_strName;
	}

	public bool JumpState(string stateName)
	{
		if (Tools.IsStrAvailable(stateName))
		{
			Automat automat = m_auAutomatData[m_auAutomatData.Count - 1];
			foreach (AutomatState arrayState in automat.m_pData.m_arrayStates)
			{
				if (arrayState != null && Tools.IsStrAvailable(arrayState.m_strName) && arrayState.m_strName.Contains(stateName))
				{
					automat.m_pState = arrayState;
					automat.m_pNextState = null;
					return true;
				}
			}
		}
		return false;
	}

	public int RunAutomat(Automat automat)
	{
		m_nRunAutomatStackCount++;
		if (m_nRunAutomatStackCount > 10)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("RunAutomat stack overflow:" + automat.m_pState.m_strName + " m_nScriptID:" + m_nScriptID);
			}
			return 0;
		}
		if (m_nRunAutomatStackCount > 7 && Debuger.EnableLog)
		{
			Debuger.Log("RunAutomat stack overflow:" + automat.m_pState.m_strName + " m_nScriptID:" + m_nScriptID);
		}
		if (automat.m_pState == null)
		{
			freezeTime = 0f;
		}
		else if (laststatename != automat.m_pState.m_strName)
		{
			laststatename = automat.m_pState.m_strName;
			freezeTime = 0f;
			lastStateStack.Add(laststatename);
			if (lastStateStack.Count > 10)
			{
				lastStateStack.RemoveAt(0);
			}
		}
		else
		{
			freezeTime += Time.deltaTime;
		}
		if (automat.m_pNextState != null)
		{
			UpdateState(automat.m_pState, AutomatCommon.UpdateMode.STATE_DTOR);
			ExecuteInstructions(automat.m_pNextState);
			automat.m_pState = automat.m_pNextState;
			automat.m_pNextState = null;
			UpdateState(automat.m_pState, AutomatCommon.UpdateMode.STATE_CTOR);
		}
		if (automat != m_auAutomatData[m_auAutomatData.Count - 1])
		{
			return -1;
		}
		UpdateState(automat.m_pState, AutomatCommon.UpdateMode.STATE_UPDATE);
		AutomatState automatState = (automat.m_pNextState = CheckTransitions(automat.m_pState));
		if (automatState != null)
		{
			m_RunNextSuc = true;
			if (automatState != automat.m_pState)
			{
				return RunAutomat(automat);
			}
		}
		return 0;
	}

	public float GetTimer(int type)
	{
		return 0f;
	}

	public void UpdateState(AutomatState state, AutomatCommon.UpdateMode mode)
	{
	}

	private AutomatToken ExecuteInstructions(AutomatState state)
	{
		m_IsExecuteCondition = false;
		for (int i = 0; i < state.m_nNumInstructions; i++)
		{
			returnValue0 = Execute(state.m_arrayInstructions[i]);
		}
		return returnValue0;
	}

	public AutomatState CheckTransitions(Transition t)
	{
		m_IsExecuteCondition = true;
		AutomatToken automatToken = Execute(t.m_condition);
		if (automatToken.IsNumber() && Convert.ToInt32(automatToken.number) != 0)
		{
			return t.m_target;
		}
		if (automatToken.IsInteger() && automatToken.Integer != 0)
		{
			return t.m_target;
		}
		return null;
	}

	public AutomatState CheckTransitions(AutomatState state)
	{
		if (state == null)
		{
			return null;
		}
		if (state.m_bDecisionState)
		{
			AutomatToken automatToken = ExecuteInstructions(state);
			int num = ((!automatToken.IsValid()) ? (-1) : (automatToken.IsNumber() ? ((int)automatToken.number) : automatToken.Integer));
			for (int i = 0; i < state.m_nNumTransitions; i++)
			{
				Transition transition = state.m_arrayTransitions[i];
				AutomatToken automatToken2 = Execute(transition.m_condition);
				AutomatState automatState = null;
				int num2 = (automatToken2.IsValid() ? (automatToken2.IsNumber() ? ((int)automatToken2.number) : automatToken2.Integer) : 0);
				if (num == num2)
				{
					automatState = transition.m_target;
					if (automatState.m_bJunctionState || automatState.m_bDecisionState)
					{
						automatState = CheckTransitions(automatState);
					}
				}
				if (automatState != null)
				{
					return automatState;
				}
			}
		}
		else
		{
			for (int j = 0; j < state.m_nNumTransitions; j++)
			{
				AutomatState automatState2 = CheckTransitions(state.m_arrayTransitions[j]);
				if (automatState2 != null)
				{
					if (!automatState2.m_bJunctionState && !automatState2.m_bDecisionState)
					{
						return automatState2;
					}
					automatState2 = CheckTransitions(automatState2);
					if (automatState2 != null)
					{
						return automatState2;
					}
				}
			}
		}
		return null;
	}

	public void HandleOp(int op)
	{
		float num = PopNumber();
		float val = 0f;
		switch (op)
		{
		case 11:
			val = num;
			break;
		case 12:
			val = 0f - num;
			break;
		case 5:
			val = ((Convert.ToInt32(num) == 0) ? 1f : 0f);
			break;
		default:
		{
			float num2 = PopNumber();
			switch (op)
			{
			case 0:
				val = num + num2;
				break;
			case 1:
				val = num - num2;
				break;
			case 2:
				val = num * num2;
				break;
			case 3:
				val = num / num2;
				break;
			case 4:
				val = Convert.ToInt32(num) % Convert.ToInt32(num2);
				break;
			case 6:
				val = ((Convert.ToBoolean(num) && Convert.ToBoolean(num2)) ? 1f : 0f);
				break;
			case 7:
				val = ((Convert.ToBoolean(num) || Convert.ToBoolean(num2)) ? 1f : 0f);
				break;
			case 8:
				val = Convert.ToInt32(num) & Convert.ToInt32(num2);
				break;
			case 9:
				val = Convert.ToInt32(num) | Convert.ToInt32(num2);
				break;
			case 10:
				val = Convert.ToInt32(num) ^ Convert.ToInt32(num2);
				break;
			}
			break;
		}
		}
		PushNumber(val);
	}

	public void HandleFunc(string funcName, int allargc, int fnIdx)
	{
		_callFunc.Clear();
		_callFunc.funcName = funcName;
		while (allargc != 0)
		{
			AutomatToken item = PopToken();
			if (item.type == AutomatToken.Token.PARAM)
			{
				AutomatToken item2 = PopToken();
				_callFunc.kwargc_names[_callFunc.kwargc] = item.str;
				_callFunc.kwargcs.Add(item2);
				_callFunc.kwargc++;
			}
			else
			{
				_callFunc.argcs.Add(item);
				_callFunc.argc++;
			}
			allargc--;
		}
		if (AppGame.Instance != null && m_nScriptID == AppGame.Instance.printAnimId && Debuger.EnableLog)
		{
			Debuger.LogError("autoFunc:" + funcName);
		}
		_callFunc.Execute(this);
	}

	public void HandleCmp(int cmp)
	{
		AutomatToken automatToken = PopToken();
		AutomatToken automatToken2 = PopToken();
		float val = 0f;
		if (automatToken.type == AutomatToken.Token.NUMBER && automatToken2.type == AutomatToken.Token.NUMBER)
		{
			float number = automatToken.number;
			float number2 = automatToken2.number;
			switch (cmp)
			{
			case 20:
				val = ((number == number2) ? 1f : 0f);
				break;
			case 21:
				val = ((number != number2) ? 1f : 0f);
				break;
			case 22:
				val = ((number < number2) ? 1f : 0f);
				break;
			case 24:
				val = ((number <= number2) ? 1f : 0f);
				break;
			case 23:
				val = ((number > number2) ? 1f : 0f);
				break;
			case 25:
				val = ((number >= number2) ? 1f : 0f);
				break;
			}
		}
		else if (automatToken.type == AutomatToken.Token.STRING && automatToken2.type == AutomatToken.Token.STRING)
		{
			int num = string.Compare(automatToken.str, automatToken2.str);
			switch (cmp)
			{
			case 20:
				val = ((num == 0) ? 1f : 0f);
				break;
			case 21:
				val = ((num != 0) ? 1f : 0f);
				break;
			case 22:
				val = ((num < 0) ? 1f : 0f);
				break;
			case 24:
				val = ((num <= 0) ? 1f : 0f);
				break;
			case 23:
				val = ((num > 0) ? 1f : 0f);
				break;
			case 25:
				val = ((num >= 0) ? 1f : 0f);
				break;
			}
		}
		PushNumber(val);
	}

	public float PopNumber()
	{
		return PopToken().number;
	}

	public void PushToken(AutomatToken tok)
	{
		if (bEnableCount)
		{
			nCountNum++;
		}
		paramStack.Add(tok);
	}

	public AutomatToken PopToken()
	{
		if (paramStack.Count > 0)
		{
			returnValue2 = paramStack[paramStack.Count - 1];
			paramStack.RemoveAt(paramStack.Count - 1);
		}
		return returnValue2;
	}

	public AutomatToken PushString(string val)
	{
		AutomatToken automatToken = new AutomatToken(AutomatToken.Token.INVALID);
		automatToken.type = AutomatToken.Token.STRING;
		automatToken.str = val;
		PushToken(automatToken);
		return automatToken;
	}

	public AutomatToken PushParam(string val)
	{
		AutomatToken automatToken = new AutomatToken(AutomatToken.Token.INVALID);
		automatToken.type = AutomatToken.Token.PARAM;
		automatToken.str = val;
		PushToken(automatToken);
		return automatToken;
	}

	public AutomatToken PushNumber(float val)
	{
		AutomatToken automatToken = new AutomatToken(AutomatToken.Token.INVALID);
		automatToken.type = AutomatToken.Token.NUMBER;
		automatToken.number = val;
		automatToken.Integer = (int)val;
		PushToken(automatToken);
		return automatToken;
	}

	public AutomatToken PushNumber(int val)
	{
		AutomatToken automatToken = new AutomatToken(AutomatToken.Token.INVALID);
		automatToken.type = AutomatToken.Token.NUMBER;
		automatToken.Integer = val;
		automatToken.number = val;
		PushToken(automatToken);
		return automatToken;
	}

	private AutomatToken Execute(Instruction ins, byte[] valueByte, int length)
	{
		bool doSwap = AutomatCommon.IsBigEndian();
		if (length == 0)
		{
			PushNumber(1);
			DebugManager.ExDebugLog("AutomatToken Execute byte length 0");
		}
		else
		{
			int num = 0;
			while (num < valueByte.Length)
			{
				int num2 = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
				num += 4;
				InstructionOp value = null;
				if (num2 >= 0 && num2 <= 12)
				{
					HandleOp(num2);
					continue;
				}
				if (num2 >= 20 && num2 <= 25)
				{
					HandleCmp(num2);
					continue;
				}
				switch (num2)
				{
				case 30:
					ins.insopMap.TryGetValue(num, out value);
					if (value == null)
					{
						value = new InstructionOp();
						int num7 = num;
						num += 4;
						value.m_argcNum = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						int num8 = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						if (num8 > 0 && valueByte[num] == 95)
						{
							num8--;
							num++;
						}
						value.m_funcName = Encoding.ASCII.GetString(valueByte, num, num8).TrimEnd('\0');
						num += num8;
						value.m_stride = num - num7;
						ins.insopMap.Add(num7, value);
					}
					else
					{
						num += value.m_stride;
					}
					HandleFunc(value.m_funcName, value.m_argcNum, -1);
					break;
				case 31:
					ins.insopMap.TryGetValue(num, out value);
					if (value == null)
					{
						value = new InstructionOp();
						int num4 = num;
						value.m_funcId = BitConverter.ToInt32(valueByte, num);
						num += 4;
						value.m_argcNum = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						int num5 = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						if (num5 > 0 && valueByte[num] == 95)
						{
							num5--;
							num++;
						}
						value.m_funcName = Encoding.ASCII.GetString(valueByte, num, num5).TrimEnd('\0');
						num += num5;
						value.m_stride = num - num4;
						ins.insopMap.Add(num4, value);
					}
					else
					{
						num += value.m_stride;
					}
					HandleFunc(value.m_funcName, value.m_argcNum, value.m_funcId);
					break;
				case 40:
				case 70:
					ins.insopMap.TryGetValue(num, out value);
					if (value != null)
					{
						PushToken(value.m_token);
					}
					else
					{
						value = new InstructionOp();
						if (num2 == 70)
						{
							value.m_token = PushNumber(AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap));
						}
						else
						{
							value.m_token = PushNumber(AutomatCommon.Swap(BitConverter.ToSingle(valueByte, num), doSwap));
						}
						value.m_stride = 4;
						ins.insopMap.Add(num, value);
					}
					num += value.m_stride;
					break;
				case 60:
					ins.insopMap.TryGetValue(num, out value);
					if (value == null)
					{
						value = new InstructionOp();
						ins.insopMap.Add(num, value);
						int num6 = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						value.m_token = PushParam(Encoding.ASCII.GetString(valueByte, num, num6).TrimEnd('\0'));
						num += num6;
						value.m_stride = 4 + num6;
					}
					else
					{
						PushToken(value.m_token);
						num += value.m_stride;
					}
					break;
				case 50:
					ins.insopMap.TryGetValue(num, out value);
					if (value == null)
					{
						value = new InstructionOp();
						ins.insopMap.Add(num, value);
						int num3 = AutomatCommon.Swap(BitConverter.ToInt32(valueByte, num), doSwap);
						num += 4;
						value.m_token = PushString(Encoding.ASCII.GetString(valueByte, num, num3).TrimEnd('\0'));
						num += num3;
						value.m_stride = 4 + num3;
					}
					else
					{
						PushToken(value.m_token);
						num += value.m_stride;
					}
					break;
				}
			}
		}
		if (paramStack.Count > 0)
		{
			returnValue1 = PopToken();
		}
		paramStack.Clear();
		return returnValue1;
	}

	private AutomatToken Execute(Instruction ins)
	{
		return Execute(ins, ins.m_strData, ins.m_nInstructionLength);
	}
}
