namespace SweetPotato;

public interface ICustomState
{
	string Name { get; }

	string HierachicalName { get; }

	string OwnerName { get; }

	void OnEnter();

	void OnExit();

	void OnStateChange(string newState);

	void Update();

	void FixedUpdate();
}
