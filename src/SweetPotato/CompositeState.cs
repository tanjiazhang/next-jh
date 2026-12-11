using System.Collections.Generic;

namespace SweetPotato;

public class CompositeState<T> : ICustomState where T : IStorage
{
	protected string name;

	protected T owner;

	protected HierarchicalStateMachine hsm;

	protected Dictionary<string, ICustomState> nameDictionary;

	protected string defaultState;

	protected ICustomState currentState;

	public ICustomState CurrentState => currentState;

	public bool IsCompositeState => true;

	public string Name => name;

	public string HierachicalName
	{
		get
		{
			if (currentState == null)
			{
				return Name;
			}
			return Name + "::" + currentState.HierachicalName;
		}
	}

	public string OwnerName => owner.GetType().Name;

	public CompositeState(T owner, HierarchicalStateMachine hsm)
	{
		this.owner = owner;
		this.hsm = hsm;
		name = GetType().Name;
	}

	public CompositeState(T owner, HierarchicalStateMachine hsm, string name)
	{
		this.owner = owner;
		this.hsm = hsm;
		this.name = name;
	}

	public override string ToString()
	{
		return HierachicalName;
	}

	protected void Init(List<ICustomState> states, string defaultState)
	{
		nameDictionary = new Dictionary<string, ICustomState>();
		for (int i = 0; i < states.Count; i++)
		{
			nameDictionary.Add(states[i].Name, states[i]);
		}
		this.defaultState = defaultState;
	}

	public ICustomState GetStateByName(string stateName)
	{
		ICustomState value = null;
		nameDictionary.TryGetValue(stateName, out value);
		return value;
	}

	public virtual void OnEnter()
	{
		currentState = GetStateByName(defaultState);
		if (currentState == null)
		{
			DebugManager.ExDebugLogError("Invalid state name: " + defaultState);
		}
		if (hsm.enableDebug)
		{
			DebugManager.ExDebugLog($"{hsm.owner} CompositeState::OnEnter {currentState}");
		}
		currentState.OnEnter();
	}

	public virtual void OnExit()
	{
		currentState.OnExit();
		if (hsm.enableDebug)
		{
			DebugManager.ExDebugLog($"{hsm.owner}CompositeState::OnExit {currentState}");
		}
		currentState = null;
	}

	public void OnStateChange(string stateName)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		ICustomState stateByName = GetStateByName(stateName);
		if (stateByName == null)
		{
			DebugManager.ExDebugLogError("Invalid state name: " + stateName);
		}
		if (hsm.enableDebug)
		{
			DebugManager.ExDebugLog($"{hsm.owner} Change sub state from {currentState} to {stateByName}");
		}
		currentState = stateByName;
		currentState.OnEnter();
	}

	public virtual void Update()
	{
		if (currentState != null)
		{
			currentState.Update();
		}
	}

	public virtual void FixedUpdate()
	{
		if (currentState != null)
		{
			currentState.FixedUpdate();
		}
	}
}
