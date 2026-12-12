using Excalibur;
using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class QingShenGongState : IPlayerState
{
	private Vector3 m_DashDir;

	private Quaternion m_DashLockRotate;

	private float m_DashTime = 1f;

	private float m_DashTimer;

	private float m_DashSpeed;

	private bool m_IsReplaceCanYing;

	private bool m_WasFlying;

	public QingShenGongState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
		qingGongType = ItemPrototype.Miscvalue1Type.QingShenGong;
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.PlayTrail();
		PlayerController.Instance.StopHurtRecover();
		m_WasFlying = stateComponent.isFlying;
		stateComponent.m_PlayerController.m_EnableRootMove = true;
		stateComponent.m_PlayerController.m_EnableRootMoveGravity = false;
		stateComponent.m_PlayerController.InterruptMatchTarget();
		m_IsReplaceCanYing = false;
		if (stateManager.HasReplaceAnim((int)qingGongType))
		{
			stateComponent.m_PlayerController.m_AfterImageEffectsComponent.ReplaceCanYingMat("CanYing_Trail_new02");
			m_IsReplaceCanYing = true;
		}
		stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = true;
		stateComponent.m_PlayerController.m_AfterImageEffectsComponent.CreateAfterImage(force: true, 0.5f);
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		axis = ((!Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveLeft) && (!WorldManager.Instance.IsShouBing() || WorldManager.Instance.m_PlayerInputAction == null || !(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x < 0f))) ? ((!Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveRight) && (!WorldManager.Instance.IsShouBing() || WorldManager.Instance.m_PlayerInputAction == null || !(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x < 0f))) ? 0f : 1f) : (-1f));
		axis2 = ((!Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveForward) && (!WorldManager.Instance.IsShouBing() || WorldManager.Instance.m_PlayerInputAction == null || !(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y < 0f))) ? ((!Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveBehind) && (!WorldManager.Instance.IsShouBing() || WorldManager.Instance.m_PlayerInputAction == null || !(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y < 0f))) ? 0f : (-1f)) : 1f);
		if (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.Main.Move.IsPressed())
		{
			axis = WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x;
			axis2 = WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y;
		}
		// 无方向输入时默认沿角色朝向（不是相机朝向），避免零向量朝向与空动画
		bool noDirection = axis == 0f && axis2 == 0f;
		if (noDirection)
		{
			axis2 = 1f;
		}
		Vector3 forward = (noDirection ? PlayerController.Instance.transform.forward : Camera.main.transform.forward);
		Vector3 right = Camera.main.transform.right;
		forward.y = 0f;
		right.y = 0f;
		if (stateComponent.m_PlayerController.IsCastingSpell())
		{
			stateComponent.m_PlayerController.StopCharacterControllerMove();
			stateComponent.m_PlayerController.StopHurtRecover();
			stateComponent.m_PlayerController.CancelCurSpell();
			stateComponent.m_PlayerController.m_AnimationComponent.BreakPrimAnm();
		}
		m_DashLockRotate = Quaternion.LookRotation(m_DashDir = (forward.normalized * axis2 + right.normalized * axis).normalized);
		stateComponent.m_PlayerController.transform.rotation = m_DashLockRotate;
		if (axis2 > 0f)
		{
			animName = stateManager.GetRepalceAnimName((int)qingGongType, 29);
			if (animName.Equals(string.Empty))
			{
				animName = "move_front";
			}
		}
		else if (axis2 < 0f)
		{
			animName = stateManager.GetRepalceAnimName((int)qingGongType, 34);
			if (animName.Equals(string.Empty))
			{
				animName = "move_back";
			}
		}
		else if (axis > 0f)
		{
			animName = stateManager.GetRepalceAnimName((int)qingGongType, 32);
			if (animName.Equals(string.Empty))
			{
				animName = "move_right";
			}
		}
		else if (axis < 0f)
		{
			animName = stateManager.GetRepalceAnimName((int)qingGongType, 33);
			if (animName.Equals(string.Empty))
			{
				animName = "move_left";
			}
		}
		PlayerController.Instance.m_AnimationComponent.PlayAnim(animName, 0.15f);
		PlayerController.Instance.CastEffect(9980L, null, 0L);
		// dash 过程缩短到一半（0.5s -> 0.25s），配合水平位移倍率 2 倍
		m_DashTime = stateComponent.m_PlayerStateData.m_DashTime * 0.5f;
		m_DashTimer = m_DashTime;
		m_DashSpeed = stateComponent.m_PlayerStateData.m_DashSpeed;
		stateComponent.m_IsDashing = true;
	}

	public override void DoBeforeExitState()
	{
		stateComponent.m_PlayerController.m_EnableRootMoveGravity = true;
		if (m_IsReplaceCanYing)
		{
			stateComponent.m_PlayerController.m_AfterImageEffectsComponent.ReplaceCanYingMat();
		}
	}

	public override void UpdateState()
	{
		PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = true;
		stateComponent.m_PlayerController.transform.rotation = m_DashLockRotate;
		m_DashTimer -= Time.smoothDeltaTime;
		float num = m_DashSpeed * stateComponent.m_PlayerStateData.m_DashCurve.Evaluate((m_DashTime - m_DashTimer) / m_DashTime);
		if (stateComponent.m_PlayerController.m_EnableRootMove)
		{
			stateComponent.m_PlayerController.m_RootMoveSpeed = num;
		}
		else
		{
			Vector3 motion = ((m_DashDir == Vector3.zero) ? PlayerController.Instance.transform.forward : m_DashDir) * num * Time.smoothDeltaTime;
			motion.y = 0f;
			PlayerController.Instance.m_CharacterController.Move(motion);
		}
		if (m_DashTimer <= 0f)
		{
			PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = false;
			stateComponent.m_PlayerController.m_EnableRootMove = false;
			if (m_WasFlying)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
			else if (stateComponent.IsMoving)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
			}
			else
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			}
		}
	}
}
