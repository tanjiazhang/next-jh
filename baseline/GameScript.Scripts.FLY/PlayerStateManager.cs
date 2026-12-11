using System;
using Excalibur;
using GameScript.Scripts.FLY.PlayerState;
using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

public class PlayerStateManager
{
	private PlayerStateComponent m_StateComponent;

	private IPlayerState m_QingShenGong;

	private IPlayerState m_YanXingJue;

	private IPlayerState m_JinYanHengKong;

	private IPlayerState m_ShenXingBaiBian;

	private IPlayerState m_CaoShangFei;

	private IPlayerState m_LingKongTaXu;

	private IPlayerState m_XiaoYaoYou;

	private IPlayerState m_ShuiShangPiao;

	private IPlayerState m_TaLangXingBo;

	private IPlayerState m_YunLong;

	private IPlayerState m_YouQiangShu;

	private IPlayerState m_FeiYanZouBi;

	private IPlayerState m_TaXue;

	private IPlayerState m_Fall;

	private IPlayerState m_Jump;

	private IPlayerState m_NormalGroundMove;

	private IPlayerState m_Swim;

	private IPlayerState m_LockedMove;

	private IPlayerState m_CallMa;

	private IPlayerState m_MaMove;

	private IPlayerState m_StandOnEagle;

	private IPlayerState m_QianXing;

	public bool jumpClicked;

	public RaycastHit jumpHit;

	public int walkWallClicked;

	public Vector3 targetPos = Vector3.zero;

	public Vector3 startPos = Vector3.zero;

	public Vector3 fallStartPos;

	public Vector3 slopeSlideVelocity;

	public Vector3 lastPosition;

	public float stateTime;

	public bool canPaQianginFall;

	public bool hasMoveVector;

	public bool fallJumped = true;

	public bool isFrontQiang;

	private float m_WalkWallFrontClickedTime;

	public Vector3 idleMoveVector = new Vector3(0f, -4f, 0f);

	public long sfx_trail_bip001 = -1L;

	public bool playAnim = true;

	public bool isGrounded;

	public PlayerStateManager(PlayerStateComponent stateComponent)
	{
		m_StateComponent = stateComponent;
		InitState();
	}

	private void InitState()
	{
		m_QingShenGong = new QingShenGongState(m_StateComponent, this);
		m_YanXingJue = new YanXingJueState(m_StateComponent, this);
		m_JinYanHengKong = new JinYanHengKongState(m_StateComponent, this);
		m_ShenXingBaiBian = new ShenXingBaiBianState(m_StateComponent, this);
		m_CaoShangFei = new CaoShangFeiState(m_StateComponent, this);
		m_LingKongTaXu = new LingKongTaXuState(m_StateComponent, this);
		m_XiaoYaoYou = new XiaoYaoYouState(m_StateComponent, this);
		m_ShuiShangPiao = new ShuiShangPiaoState(m_StateComponent, this);
		m_TaLangXingBo = new TaLangXingBoState(m_StateComponent, this);
		m_YunLong = new YunLongState(m_StateComponent, this);
		m_YouQiangShu = new YouQiangShuState(m_StateComponent, this);
		m_FeiYanZouBi = new FeiYanZouBiState(m_StateComponent, this);
		m_TaXue = new TaXueState(m_StateComponent, this);
		m_Fall = new FallState(m_StateComponent, this);
		m_Jump = new JumpState(m_StateComponent, this);
		m_NormalGroundMove = new NormalGroundMoveState(m_StateComponent, this);
		m_Swim = new SwimState(m_StateComponent, this);
		m_LockedMove = new LockedMoveState(m_StateComponent, this);
		m_CallMa = new CallMaState(m_StateComponent, this);
		m_MaMove = new MaMoveState(m_StateComponent, this);
		m_StandOnEagle = new StandOnEagleState(m_StateComponent, this);
		m_QianXing = new QianXingState(m_StateComponent, this);
	}

	public void EnterState(PlayerStateComponent.MoveState state, bool playAnim = true)
	{
		stateTime = 0f;
		this.playAnim = playAnim;
		switch (state)
		{
		case PlayerStateComponent.MoveState.MS_IDLE:
		case PlayerStateComponent.MoveState.MS_RUN:
		case PlayerStateComponent.MoveState.MS_IDLE1:
			m_NormalGroundMove.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN2:
			m_CaoShangFei.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_TAXUE:
			m_TaXue.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FALL:
			m_Fall.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY1:
			m_Jump.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY2:
		case PlayerStateComponent.MoveState.MS_FLY3:
			m_LingKongTaXu.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY4:
			m_XiaoYaoYou.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY4_HOLD:
			m_XiaoYaoYou.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_ONGROUND:
			m_NormalGroundMove.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_WATER:
			m_TaLangXingBo.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE:
			m_YanXingJue.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_SWIM:
		case PlayerStateComponent.MoveState.MS_SWIMIDLE:
		case PlayerStateComponent.MoveState.MS_shangan:
			m_Swim.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_WATER1:
		case PlayerStateComponent.MoveState.MS_FLY_WATER2:
		case PlayerStateComponent.MoveState.MS_FLY_WATER3:
			m_ShuiShangPiao.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_WATER2:
			m_YunLong.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_PASHU1:
		case PlayerStateComponent.MoveState.MS_FLY_PASHU2:
		case PlayerStateComponent.MoveState.MS_FLY_PASHU3:
			m_YanXingJue.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_AIR_TREE_FLY:
			m_JinYanHengKong.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG1:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG2:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG3:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG4:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG5:
			m_YouQiangShu.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_WAll_WALK:
			m_FeiYanZouBi.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_STAND_IN_LAOYING:
			m_StandOnEagle.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_DASH_FRONT:
		case PlayerStateComponent.MoveState.MS_DASH_RIGHT:
		case PlayerStateComponent.MoveState.MS_DASH_LEFT:
		case PlayerStateComponent.MoveState.MS_DASH_BACK:
			m_QingShenGong.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_LEFT:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_RIGHT:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_BACK:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK:
			m_LockedMove.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_CALL_MA:
		case PlayerStateComponent.MoveState.MS_CALL_SHANG_MA:
		case PlayerStateComponent.MoveState.MS_CALL_XIA_MA:
			m_CallMa.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_MA_IDLE:
		case PlayerStateComponent.MoveState.MS_MA_RUN:
		case PlayerStateComponent.MoveState.MS_MA_FALL:
		case PlayerStateComponent.MoveState.MS_MA_JUMP:
		case PlayerStateComponent.MoveState.MS_MA_ONGROUND:
			m_MaMove.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_qianjingzhui:
			m_ShenXingBaiBian.DoBeforeEnterState();
			break;
		case PlayerStateComponent.MoveState.MS_QIANXING:
			m_QianXing.DoBeforeEnterState();
			break;
		}
	}

	public void ExitState(PlayerStateComponent.MoveState state, PlayerStateComponent.MoveState newState)
	{
		if (newState == PlayerStateComponent.MoveState.MS_FALL && (state == PlayerStateComponent.MoveState.MS_WAll_WALK || state == PlayerStateComponent.MoveState.MS_FLY_WATER1 || state == PlayerStateComponent.MoveState.MS_FLY_WATER2 || state == PlayerStateComponent.MoveState.MS_FLY_WATER3 || state == PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE))
		{
			fallJumped = false;
		}
		switch (state)
		{
		case PlayerStateComponent.MoveState.MS_MA_RUN:
			m_MaMove.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN:
			m_NormalGroundMove.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_WAll_WALK:
			m_FeiYanZouBi.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY4:
		case PlayerStateComponent.MoveState.MS_FLY4_HOLD:
			m_XiaoYaoYou.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_WATER:
			m_TaLangXingBo.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_QIANXING:
			m_QianXing.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_DASH_FRONT:
		case PlayerStateComponent.MoveState.MS_DASH_RIGHT:
		case PlayerStateComponent.MoveState.MS_DASH_LEFT:
		case PlayerStateComponent.MoveState.MS_DASH_BACK:
			m_QingShenGong.DoBeforeExitState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN2:
			m_CaoShangFei.DoBeforeExitState();
			break;
		}
	}

	public void UpdateState()
	{
		lastPosition = PlayerController.Instance.transform.position;
		stateTime += Time.deltaTime;
		switch (m_StateComponent.m_MoveState)
		{
		case PlayerStateComponent.MoveState.MS_IDLE:
		case PlayerStateComponent.MoveState.MS_RUN:
			m_NormalGroundMove.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN2:
			m_CaoShangFei.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_TAXUE:
			m_TaXue.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FALL:
			m_Fall.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY1:
			m_Jump.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY2:
		case PlayerStateComponent.MoveState.MS_FLY3:
			m_LingKongTaXu.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY4:
		case PlayerStateComponent.MoveState.MS_FLY4_HOLD:
			m_XiaoYaoYou.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE:
			m_YanXingJue.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_WATER:
		case PlayerStateComponent.MoveState.MS_RUN_WATER_END:
			m_TaLangXingBo.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_SWIM:
		case PlayerStateComponent.MoveState.MS_SWIMIDLE:
		case PlayerStateComponent.MoveState.MS_shangan:
			m_Swim.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_ONGROUND:
			m_NormalGroundMove.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_PASHU1:
		case PlayerStateComponent.MoveState.MS_FLY_PASHU2:
		case PlayerStateComponent.MoveState.MS_FLY_PASHU3:
			m_YanXingJue.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_AIR_TREE_FLY:
			m_JinYanHengKong.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG1:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG2:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG3:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG4:
		case PlayerStateComponent.MoveState.MS_FLY_PAQIANG5:
			m_YouQiangShu.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_WAll_WALK:
			m_FeiYanZouBi.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_FLY_WATER1:
		case PlayerStateComponent.MoveState.MS_FLY_WATER2:
		case PlayerStateComponent.MoveState.MS_FLY_WATER3:
			m_ShuiShangPiao.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_RUN_WATER2:
			m_YunLong.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_STAND_IN_LAOYING:
			m_StandOnEagle.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_DASH_FRONT:
		case PlayerStateComponent.MoveState.MS_DASH_RIGHT:
		case PlayerStateComponent.MoveState.MS_DASH_LEFT:
		case PlayerStateComponent.MoveState.MS_DASH_BACK:
			m_QingShenGong.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_LEFT:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_RIGHT:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK_BACK:
		case PlayerStateComponent.MoveState.MS_MOVE_LOCK:
			m_LockedMove.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_CALL_MA:
		case PlayerStateComponent.MoveState.MS_CALL_SHANG_MA:
		case PlayerStateComponent.MoveState.MS_CALL_XIA_MA:
			m_CallMa.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_MA_IDLE:
		case PlayerStateComponent.MoveState.MS_MA_RUN:
		case PlayerStateComponent.MoveState.MS_MA_FALL:
		case PlayerStateComponent.MoveState.MS_MA_JUMP:
		case PlayerStateComponent.MoveState.MS_MA_ONGROUND:
			m_MaMove.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_qianjingzhui:
			m_ShenXingBaiBian.UpdateState();
			break;
		case PlayerStateComponent.MoveState.MS_QIANXING:
			m_QianXing.UpdateState();
			break;
		}
	}

	public void EnterYouQiangShuStateCheck()
	{
		if (canPaQianginFall && WorldManager.Instance.IsClickJump() && Physics.SphereCast(new Ray(PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * 0.6f, PlayerController.Instance.transform.forward), layerMask: 1 << LayerManager.layerDefault, radius: 0.5f, hitInfo: out jumpHit, maxDistance: 0.8f))
		{
			Vector3 normalized = jumpHit.normal.normalized;
			if ((double)normalized.y < 0.6 && (double)normalized.y > -0.6 && m_StateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG2))
			{
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG2);
			}
		}
	}

	public bool CheckFeiYanZhouBiInput()
	{
		if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveLeft) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x < 0f && Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x) >= Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y)) || (AppGame.Instance.m_MobileTest && JoystickView.Instance != null && JoystickView.Instance.GetMoveDir().x < 0f && Mathf.Abs(JoystickView.Instance.GetMoveDir().x) >= Mathf.Abs(JoystickView.Instance.GetMoveDir().y)))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(20) != null)
			{
				walkWallClicked = 1;
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
				return true;
			}
		}
		else if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveRight) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x > 0f && Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x) >= Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y)) || (AppGame.Instance.m_MobileTest && JoystickView.Instance != null && JoystickView.Instance.GetMoveDir().x > 0f && Mathf.Abs(JoystickView.Instance.GetMoveDir().x) >= Mathf.Abs(JoystickView.Instance.GetMoveDir().y)))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(20) != null)
			{
				walkWallClicked = 2;
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
				return true;
			}
		}
		else if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MoveForward) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y > 0f && Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().x) < Mathf.Abs(WorldManager.Instance.m_PlayerInputAction.Main.Move.ReadValue<Vector2>().y)) || (AppGame.Instance.m_MobileTest && JoystickView.Instance != null && JoystickView.Instance.GetMoveDir().y > 0f && Mathf.Abs(JoystickView.Instance.GetMoveDir().x) < Mathf.Abs(JoystickView.Instance.GetMoveDir().y)))
		{
			if (m_StateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_WAll_WALK)
			{
				walkWallClicked = 3;
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
				return true;
			}
			if (Time.time - m_WalkWallFrontClickedTime <= 0.5f)
			{
				walkWallClicked = 3;
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
				return true;
			}
			m_WalkWallFrontClickedTime = Time.time;
		}
		return false;
	}

	public void EnterFeiYanZouBiStateCheck()
	{
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MoveLeft))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(20) != null)
			{
				walkWallClicked = 1;
				m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
			}
		}
		else if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MoveRight) && WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(20) != null)
		{
			walkWallClicked = 2;
			m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_WAll_WALK);
		}
	}

	public void CollisionBelowOnMove(Vector3 moveVector)
	{
		CollisionFlags num = PlayerController.Instance.m_CharacterController.Move(moveVector);
		PlayerController.Instance.RefreshPosition();
		Vector3 position = m_StateComponent.m_PlayerController.transform.position;
		int num2 = 0;
		if ((num & CollisionFlags.Below) == 0)
		{
			return;
		}
		num2 = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
		if (Physics.Raycast(m_StateComponent.m_PlayerController.transform.position + Vector3.up * 0.5f, Vector3.down, out var hitInfo, 0.6f, num2))
		{
			if (hitInfo.collider.gameObject.layer == LayerManager.layerWater)
			{
				position = m_StateComponent.m_PlayerController.transform.position;
				if (WorldManager.IsOnWater(position))
				{
					float num3 = position.y - WorldManager.GetWaterPos(position).y;
					if (m_StateComponent.IsMoving && m_StateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_WATER) && num3 <= 0.1f && m_StateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_qianjingzhui)
					{
						m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_WATER);
						return;
					}
					if (num3 <= -0.9f)
					{
						m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
						return;
					}
					CheckFallDamage();
					EnterRunOrGrounded();
				}
				else
				{
					CheckFallDamage();
					EnterRunOrGrounded();
				}
			}
			else
			{
				CheckFallDamage();
				EnterRunOrGrounded();
			}
		}
		else if (m_StateComponent.IsOnGround(m_StateComponent.m_PlayerController.transform.position))
		{
			CheckFallDamage();
			EnterRunOrGrounded();
		}
	}

	private void EnterRunOrGrounded()
	{
		if (m_StateComponent.IsMoving && m_StateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY1 && m_StateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN_TAXUE && m_StateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_TAXUE))
		{
			m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_TAXUE);
		}
		if (m_StateComponent.IsMoving && (m_StateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN2 || m_StateComponent.m_LastLastMoveState == PlayerStateComponent.MoveState.MS_RUN2 || m_StateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN_TAXUE || m_StateComponent.m_LastLastMoveState == PlayerStateComponent.MoveState.MS_RUN_TAXUE) && m_StateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_qianjingzhui)
		{
			m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN2);
		}
		else
		{
			m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_ONGROUND);
		}
	}

	private void CheckFallDamage()
	{
		if (m_StateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_qianjingzhui)
		{
			return;
		}
		try
		{
			if (m_StateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_FALL)
			{
				return;
			}
			Vector3 position = PlayerController.Instance.Position;
			if (!(position.y < fallStartPos.y))
			{
				return;
			}
			float num = fallStartPos.y - position.y;
			if (num < 6f)
			{
				return;
			}
			float num2 = num - 6f;
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongPoint);
			int num3 = Mathf.Max(0, attriResult - 100);
			float num4 = Mathf.Clamp(num2 * 0.15f - (float)num3 * 0.00075f, 0f, 1f);
			if (num4 != 0f)
			{
				int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
				int num5 = Mathf.RoundToInt((float)attriResult2 * num4);
				if (num5 <= 0)
				{
					num5 = 1;
				}
				Mathf.Max(1, attriResult2 - num5);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void EnterSwimCheck()
	{
		Vector3 position = m_StateComponent.m_PlayerController.transform.position;
		int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
		if (Physics.Raycast(position + Vector3.up * 1.5f, Vector3.down, out var hitInfo, 0.6f, layerMask) && hitInfo.collider.gameObject.layer == LayerManager.layerWater && WorldManager.IsOnWater(position) && position.y - WorldManager.GetWaterPos(position).y <= -0.9f)
		{
			m_StateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
		}
	}

	public string GetRepalceAnimName(int misvalue1, int moveState)
	{
		return WorldManager.Instance.GetQingGongReplaceAnim(misvalue1, moveState);
	}

	public bool HasReplaceAnim(int misvalue1)
	{
		return WorldManager.Instance.HasReplaceAnim(misvalue1);
	}
}
