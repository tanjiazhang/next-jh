using System;
using System.Collections.Generic;

namespace SweetPotato;

public class HierarchicalStateMachine
{
	public bool enableDebug;

	public IStorage owner;

	private ICustomState currentState;

	private ICustomState previousState;

	private Dictionary<string, ICustomState> nameDictionary;

	private string pendingStateChange;

	private bool currentOverwriteFlag;

	public ICustomState CurrentState => currentState;

	public ICustomState PreviousState => previousState;

	public string CurrentStateName => currentState.HierachicalName;

	public string PreviousStateName => previousState.HierachicalName;

	public event Action<string, string> StateChanged;

	public HierarchicalStateMachine(bool enableDebug, IStorage owner)
	{
		this.enableDebug = enableDebug;
		this.owner = owner;
		currentOverwriteFlag = true;
	}

	public void Init(List<ICustomState> states, string defaultState)
	{
		nameDictionary = new Dictionary<string, ICustomState>();
		for (int i = 0; i < states.Count; i++)
		{
			nameDictionary.Add(states[i].Name, states[i]);
		}
		DoChangeState(defaultState);
	}

	public void Update()
	{
		if (pendingStateChange != null)
		{
			DoChangeState(pendingStateChange);
			pendingStateChange = null;
		}
		currentOverwriteFlag = true;
		currentState.Update();
	}

	public void FixedUpdate()
	{
		currentState?.FixedUpdate();
	}

	private void DoChangeState(string stateName)
	{
		previousState = currentState;
		string[] array = stateName.Split(new string[1] { "::" }, StringSplitOptions.RemoveEmptyEntries);
		switch (array.Length)
		{
		case 1:
		{
			if (currentState != null)
			{
				currentState.OnExit();
			}
			ICustomState stateByName2 = GetStateByName(stateName);
			if (stateByName2 == null)
			{
				DebugManager.ExDebugLogError("Invalid state name: " + stateName);
			}
			if (enableDebug)
			{
				DebugManager.ExDebugLog($"{owner} Change state from {currentState} to {stateByName2}");
			}
			currentState = stateByName2;
			currentState.OnEnter();
			break;
		}
		case 2:
		{
			string text = array[0];
			ICustomState stateByName = GetStateByName(text);
			if (stateByName == null)
			{
				DebugManager.ExDebugLogError("Invalid state name: " + text);
			}
			if (stateByName != currentState)
			{
				currentState.OnExit();
				DebugManager.ExDebugLogWarning("Transfer to internal state " + currentState.Name);
			}
			string newState = array[1];
			stateByName.OnStateChange(newState);
			break;
		}
		default:
			DebugManager.ExDebugLogError($"{owner} Invalid state name: {stateName}");
			break;
		}
		if (this.StateChanged != null)
		{
			this.StateChanged(previousState.HierachicalName, currentState.HierachicalName);
		}
		DebugManager.ExDebugLogWarning(currentState.OwnerName + ":" + currentState.Name);
	}

	public void CleanPendingState()
	{
		pendingStateChange = null;
		currentOverwriteFlag = true;
	}

	public void ForceChangeState(string stateName)
	{
		DoChangeState(stateName);
		pendingStateChange = null;
		currentOverwriteFlag = true;
	}

	public void ChangeState(string stateName, bool overwriteFlag = true)
	{
		if (currentOverwriteFlag)
		{
			if (pendingStateChange != null && enableDebug)
			{
				DebugManager.ExDebugLogWarning($"{owner} ChangeState will replace state {pendingStateChange} with {stateName}");
			}
			pendingStateChange = stateName;
		}
		else
		{
			if (pendingStateChange != null)
			{
				if (enableDebug)
				{
					DebugManager.ExDebugLogWarning($"{owner} Reject state changing from {pendingStateChange} to {stateName}");
				}
				return;
			}
			pendingStateChange = stateName;
		}
		currentOverwriteFlag = overwriteFlag;
	}

	public ICustomState GetStateByName(string stateName)
	{
		ICustomState value = null;
		nameDictionary.TryGetValue(stateName, out value);
		return value;
	}

	public bool In(params string[] stateNames)
	{
		for (int i = 0; i < stateNames.Length; i++)
		{
			if (currentState.Name == stateNames[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool In(string stateName)
	{
		return currentState.Name == stateName;
	}

	public bool In(string stateNameA, string stateNameB)
	{
		if (currentState.Name == stateNameA)
		{
			return true;
		}
		return currentState.Name == stateNameB;
	}

	public bool In(string stateNameA, string stateNameB, string stateNameC)
	{
		if (currentState.Name == stateNameA)
		{
			return true;
		}
		if (currentState.Name == stateNameB)
		{
			return true;
		}
		return currentState.Name == stateNameC;
	}

	public bool In(string stateNameA, string stateNameB, string stateNameC, string stateNameD)
	{
		if (currentState.Name == stateNameA)
		{
			return true;
		}
		if (currentState.Name == stateNameB)
		{
			return true;
		}
		if (currentState.Name == stateNameC)
		{
			return true;
		}
		return currentState.Name == stateNameD;
	}

	public bool In(string stateNameA, string stateNameB, string stateNameC, string stateNameD, string stateNameE)
	{
		if (currentState.Name == stateNameA)
		{
			return true;
		}
		if (currentState.Name == stateNameB)
		{
			return true;
		}
		if (currentState.Name == stateNameC)
		{
			return true;
		}
		if (currentState.Name == stateNameD)
		{
			return true;
		}
		return currentState.Name == stateNameE;
	}
}
