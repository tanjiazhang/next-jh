namespace SweetPotato;

public class CustomState<T> : ICustomState where T : IStorage
{
	protected string name;

	protected T owner;

	protected HierarchicalStateMachine hsm;

	public string Name => name;

	public string HierachicalName => Name;

	public string OwnerName => owner.GetType().Name;

	public CustomState(T owner, HierarchicalStateMachine hsm)
	{
		this.owner = owner;
		this.hsm = hsm;
		name = GetType().Name;
	}

	public CustomState(T owner, HierarchicalStateMachine hsm, string name)
	{
		this.owner = owner;
		this.hsm = hsm;
		this.name = name;
	}

	public override string ToString()
	{
		return name;
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	public void OnStateChange(string newState)
	{
	}
}
