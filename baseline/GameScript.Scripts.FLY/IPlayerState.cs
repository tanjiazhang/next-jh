using SweetPotato;

namespace GameScript.Scripts.FLY;

public abstract class IPlayerState
{
	public ItemPrototype.Miscvalue1Type qingGongType;

	protected string animName = string.Empty;

	protected PlayerStateComponent stateComponent;

	protected PlayerStateManager stateManager;

	protected PlayerController playerCon => PlayerController.Instance;

	public IPlayerState(PlayerStateComponent playerState, PlayerStateManager stateManager)
	{
		stateComponent = playerState;
		this.stateManager = stateManager;
	}

	public abstract void DoBeforeEnterState();

	public abstract void DoBeforeExitState();

	public abstract void UpdateState();
}
