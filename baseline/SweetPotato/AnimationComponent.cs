using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class AnimationComponent : MonoBehaviour
{
	public struct AnimationData
	{
		public string animName;

		public float time;

		public AnimationData(string name, float time)
		{
			this.time = time;
			animName = name;
		}
	}

	public class StateData
	{
		public string primName;

		public string secName;

		public float blendTime;

		public bool canMove;

		public string spellAnimId;

		public int spellEffectId;

		public StateData(string prName, string scName, float bTime, bool cMove)
		{
			primName = prName;
			secName = scName;
			blendTime = bTime;
			canMove = cMove;
		}

		public StateData(string prName, string scName)
		{
			primName = prName;
			secName = scName;
			blendTime = 0.2f;
			canMove = false;
		}

		public virtual bool CanTransition(STATE_ID state, AnimationComponent animationComponent)
		{
			return !animationComponent.IsStateLevelBlocked();
		}
	}

	public class StateDataDead : StateData
	{
		public StateDataDead(string prName, string scName, float bTime, bool cMove)
			: base(prName, scName, bTime, cMove)
		{
		}

		public StateDataDead(string prName, string scName)
			: base(prName, scName)
		{
		}
	}

	public class StateDataRun : StateData
	{
		public StateDataRun(string prName, string scName, float bTime, bool cMove)
			: base(prName, scName, bTime, cMove)
		{
		}

		public StateDataRun(string prName, string scName)
			: base(prName, scName)
		{
		}
	}

	public class StateDataSpell : StateData
	{
		public StateDataSpell(string prName, string scName, float bTime, bool cMove)
			: base(prName, scName, bTime, cMove)
		{
		}

		public StateDataSpell(string prName, string scName)
			: base(prName, scName)
		{
		}
	}

	public delegate void AnimEventHandler(GameObject sender, string curAnim, string eventName);

	public class AnimationClipWrap
	{
		public AnimationClip animationClip;

		public string path;

		public AnimationClipWrap(AnimationClip animationClip, string name)
		{
			this.animationClip = animationClip;
			path = name;
		}
	}

	public enum ESpellState
	{
		None,
		SpellGo,
		SpellChant,
		SpellCharge,
		SpellCombo
	}

	public Animator[] m_animators;

	public AnimatorPlayable[] animatorPlayables;

	public Dictionary<STATE_ID, StateData> m_StateData = new Dictionary<STATE_ID, StateData>();

	public STATE_ID m_curState;

	[HideInInspector]
	public bool bStateBlocked;

	private bool m_AnimPlaying;

	private Queue<AnimationData> m_priAnimQueue = new Queue<AnimationData>();

	public Queue<AnimationData> m_secAnimQueue = new Queue<AnimationData>();

	private AnimationData m_curAnim;

	[HideInInspector]
	public string m_curAnimString = "";

	public float m_curAnimSpeed = 1f;

	public string m_curSaveAnimString = "";

	public UnitController m_UnitController;

	public AnimEventDispatcher m_animEventDispatcher;

	public AnimEventHandler OnAnimEvent;

	private AnimationClip m_lastAnimClip;

	[HideInInspector]
	public Transform upBody;

	private bool m_partUpLowerBody;

	private ulong m_guid;

	private bool m_bSkipAnimtorMoveNewClip;

	private bool m_AnimFinishPlayIdle;

	private AnimationClipDescription animationClipDescription;

	private bool m_bAnimatorEnable = true;

	private const float combatTotalTime = 4f;

	private float combatExistTime;

	private bool mbCombatIdle;

	private float m_LastAnimTurnAngel;

	private Coroutine m_Coroutine;

	private float m_ByScriptAnimLength = -1f;

	private float m_ByScriptAnimStartTime = -1f;

	private bool m_ByScriptAnim;

	private Coroutine m_WaitResetByScriptAnimCoroutine;

	public string m_lastAnimString = "";

	private ESpellState m_SpellState;

	public static RemovableDic<string, AssetObjectRef> m_CommonAssetCache = new RemovableDic<string, AssetObjectRef>();

	public bool MbCombatIdle
	{
		get
		{
			return mbCombatIdle;
		}
		set
		{
			mbCombatIdle = value;
			combatExistTime = 0f;
		}
	}

	public ESpellState SpellState
	{
		get
		{
			return m_SpellState;
		}
		set
		{
			m_SpellState = value;
		}
	}

	private void Awake()
	{
		m_AnimFinishPlayIdle = false;
		m_animators = base.transform.GetComponentsInChildren<Animator>(includeInactive: true);
		for (int i = 0; i < m_animators.Length; i++)
		{
			m_animators[i].cullingMode = AnimatorCullingMode.AlwaysAnimate;
			m_animators[i].enabled = true;
		}
		if (m_animEventDispatcher != null)
		{
			AnimEventDispatcher animEventDispatcher = m_animEventDispatcher;
			animEventDispatcher.OnEvent = (AnimEventDispatcher.AnimEvent)Delegate.Combine(animEventDispatcher.OnEvent, new AnimEventDispatcher.AnimEvent(DispatchAnimEvent));
		}
		m_curAnim = default(AnimationData);
		m_curAnim.animName = "idle";
	}

	public void OnDestroy()
	{
		if (animatorPlayables != null && animatorPlayables.Length != 0)
		{
			animatorPlayables[0].UnGrabAnimationClip();
		}
	}

	public void InitAnimatorPlayable()
	{
		if (m_animators.Length != 0 && !(m_animators[0].runtimeAnimatorController == null))
		{
			animationClipDescription = ResourceManager.Instance.GetAnimationClipList(m_animators[0].runtimeAnimatorController);
			if (animatorPlayables != null && animatorPlayables.Length != 0)
			{
				animatorPlayables[0].UnGrabAnimationClip();
			}
			animatorPlayables = new AnimatorPlayable[m_animators.Length];
			AnimationStateProxy animationState = null;
			AnimationClipWrap animationClipWrap = null;
			LoadAnimationClip(m_animators[0], "idle", ref animationState, ref animationClipWrap);
			AnimationClipWrap animationClipWrap2 = null;
			LoadAnimationClip(m_animators[0], "walk", ref animationState, ref animationClipWrap2);
			AnimationClipWrap animationClipWrap3 = null;
			LoadAnimationClip(m_animators[0], "run", ref animationState, ref animationClipWrap3);
			for (int i = 0; i < m_animators.Length; i++)
			{
				animatorPlayables[i] = m_animators[i].gameObject.GetOrAddComponent<AnimatorPlayable>();
				animatorPlayables[i].InitWalkMixGraph(m_animators[i], animationClipWrap, animationClipWrap2, animationClipWrap3, (int)m_UnitController.guid, i);
			}
		}
	}

	public void SetEnable(bool enable)
	{
		if (enable)
		{
			Animator[] animators = m_animators;
			for (int i = 0; i < animators.Length; i++)
			{
				animators[i].enabled = true;
			}
		}
		else
		{
			Animator[] animators = m_animators;
			for (int i = 0; i < animators.Length; i++)
			{
				animators[i].enabled = false;
			}
		}
		m_bAnimatorEnable = enable;
	}

	public void ReInit(STATE_ID state = STATE_ID.ACTION_STATE_IDLE)
	{
		InitStateData();
		m_animators = (from e in base.transform.FindAllComponentsInChildren<Animator>()
			where e != null && !e.gameObject.name.Equals("Mesh") && !e.gameObject.name.Equals("taskpoint")
			select e).ToArray();
		for (int num = 0; num < m_animators.Length; num++)
		{
			m_animators[num].cullingMode = AnimatorCullingMode.AlwaysAnimate;
			m_animators[num].enabled = true;
		}
		if (m_animEventDispatcher != null)
		{
			AnimEventDispatcher animEventDispatcher = m_animEventDispatcher;
			animEventDispatcher.OnEvent = (AnimEventDispatcher.AnimEvent)Delegate.Combine(animEventDispatcher.OnEvent, new AnimEventDispatcher.AnimEvent(DispatchAnimEvent));
		}
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (animator != null)
			{
				AnimatorEvent orAddComponent = animator.GetOrAddComponent<AnimatorEvent>();
				orAddComponent.m_UnitController = m_UnitController;
				if (m_UnitController.m_AnimatorEvent == null || m_UnitController.m_AnimatorEvent.gameObject == null)
				{
					m_UnitController.m_AnimatorEvent = orAddComponent;
					orAddComponent.isRepeart = false;
				}
				else if (m_UnitController.m_AnimatorEvent != orAddComponent)
				{
					orAddComponent.isRepeart = true;
				}
			}
		}
		bool flag = false;
		for (int num3 = m_animators.Length - 1; num3 >= 0; num3--)
		{
			if (m_animators[num3] == null)
			{
				flag = true;
			}
		}
		if (flag)
		{
			m_animators = m_animators.Where((Animator e) => e != null).ToArray();
		}
		InitAnimatorPlayable();
		AppGame.Instance.WaitFrameDo(1, delegate
		{
			ReInitAnimators();
		});
		if (state != STATE_ID.STATE_ID_NONE)
		{
			EnterState(state);
		}
	}

	public void ReInitAnimators()
	{
		bool flag = false;
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (animator == null)
			{
				flag = true;
				continue;
			}
			AnimatorEvent orAddComponent = animator.GetOrAddComponent<AnimatorEvent>();
			orAddComponent.m_UnitController = m_UnitController;
			if (m_UnitController.m_AnimatorEvent == null || m_UnitController.m_AnimatorEvent.gameObject == null)
			{
				m_UnitController.m_AnimatorEvent = orAddComponent;
				orAddComponent.isRepeart = false;
			}
			else if (m_UnitController.m_AnimatorEvent != orAddComponent)
			{
				orAddComponent.isRepeart = true;
			}
		}
		if (flag)
		{
			m_animators = m_animators.Where((Animator e) => e != null).ToArray();
			InitAnimatorPlayable();
		}
	}

	public void Start()
	{
	}

	public void ResetSpeed(float time)
	{
		StartCoroutine(WaitResetSpeed(time));
	}

	public IEnumerator WaitResetSpeed(float time)
	{
		yield return new WaitForSeconds(time);
		for (int i = 0; i < m_animators.Length; i++)
		{
			if (m_animators[i] != null)
			{
				m_animators[i].speed = 1f;
			}
		}
	}

	public void SetSpeed(float speed)
	{
		for (int i = 0; i < m_animators.Length; i++)
		{
			if (m_animators[i] != null)
			{
				m_animators[i].speed = speed;
			}
		}
	}

	private void InitStateData()
	{
		m_StateData[STATE_ID.ACTION_STATE_IDLE] = new StateData("break", "idle", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_COMBATIDLE] = new StateData("break", "combatidle", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_WALK] = new StateDataRun("break", "walk", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_COMBATWALK] = new StateDataRun("break", "combatwalk", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_RUN] = new StateDataRun("break", "run", 0.1f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_COMBATRUN_BACK] = new StateData("break", "combatwalk_back", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_COMBATRUN] = new StateDataRun("break", "combatrun", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_RUN2] = new StateDataRun("break", "run02", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_TUJIN] = new StateDataRun("break", "tujin", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_ATTACK_READY] = new StateData("0", "combatidle", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_MINE] = new StateData("0", "mine", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_DEAD] = new StateData("", "dead", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_ZHEFAN] = new StateData("break", "zhefan", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_TIYUNZONG] = new StateData("break", "tiyunzong", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_HURT] = new StateData("hurt", "idle", 0.1f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_SPELL_GO_1] = new StateDataSpell("spellgo", "idle", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_DYING] = new StateDataDead("", "dead", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY] = new StateData("break", "fly", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLYEND] = new StateData("break", "fly_end", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY1] = new StateData("break", "fly_01", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY2] = new StateData("break", "fly_02", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY3] = new StateData("break", "fly_03", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLYEND] = new StateData("break", "fly_end", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FALL] = new StateData("break", "fall", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_JUMP_ON_GROUND] = new StateData("break", "jump_on_ground", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_SWIMIDLE] = new StateData("break", "swim_idle", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_SWIM] = new StateData("break", "swim_run", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_YANZI] = new StateData("break", "yanzi_san", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_LINGBO] = new StateData("break", "lingbo_san", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FEIYAN] = new StateData("break", "feiyan_san", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_TAXUE] = new StateData("break", "tanxue_san", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_YUFENG1] = new StateData("break", "lieziyufeng_1", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_YUFENG2] = new StateData("break", "lieziyufeng_2", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY4] = new StateData("break", "fly_04", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY5_1] = new StateData("break", "fly_04_1", 0.01f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY5_2] = new StateData("break", "fly_04_2", 0.01f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_FLY5_3] = new StateData("break", "fly_04_3", 0.01f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_DENGQIANG] = new StateData("break", "zhefan", 0.2f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_MA_JUMP] = new StateData("break", "jump", 0.12f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_MA_FALL] = new StateData("break", "fall", 0.12f, cMove: false);
		m_StateData[STATE_ID.ACTION_STATE_MA_ONGROUND] = new StateData("break", "jump_ground", 0.12f, cMove: false);
	}

	public STATE_ID GetCurState()
	{
		return m_curState;
	}

	public void EnterState(STATE_ID state, bool forceSetState = false)
	{
		NpcController component = GetComponent<NpcController>();
		if (component != null && component.m_NpcXiuXianAnimComponent != null)
		{
			if (state == STATE_ID.ACTION_STATE_IDLE)
			{
				if (m_curState != STATE_ID.ACTION_STATE_IDLE)
				{
					component.m_NpcXiuXianAnimComponent.EnterXiuXian();
				}
			}
			else if (m_curState == STATE_ID.ACTION_STATE_IDLE)
			{
				component.m_NpcXiuXianAnimComponent.ExitXiuXian();
			}
		}
		if (m_curState != state || forceSetState)
		{
			m_curState = state;
			if (m_StateData.TryGetValue(state, out var value))
			{
				PlayQueueAnim(value.primName, value.secName, value.blendTime, 0.05f);
			}
		}
	}

	public void PlayQueueAnim(string priAnim, string secAnim, float blendTimePri = 0f, float blendTimeSce = 0f)
	{
		if (priAnim == "break")
		{
			BreakPrimAnm();
			PlayAnim(secAnim, blendTimeSce);
		}
		else
		{
			PlayAnim(priAnim, blendTimePri);
			m_secAnimQueue.Clear();
			QueueSecAnim(secAnim, blendTimeSce);
		}
	}

	public void PlayQueueAnim(string priAnim, List<string> secAnimList, float blendTimePri = 0f, float blendTimeSce = 0f, float turnAngel = 0f)
	{
		if (priAnim == "break")
		{
			BreakPrimAnm();
			if (secAnimList.Count > 0)
			{
				PlayAnim(secAnimList[0], blendTimeSce, 0f, 1f, turnAngel);
				for (int i = 1; i < secAnimList.Count; i++)
				{
					QueueSecAnim(secAnimList[i], blendTimeSce);
				}
			}
		}
		else
		{
			PlayAnim(priAnim, blendTimePri, 0f, 1f, turnAngel);
			for (int j = 0; j < secAnimList.Count; j++)
			{
				QueueSecAnim(secAnimList[j], blendTimeSce);
			}
		}
	}

	public bool IsSpellAnim()
	{
		return m_curAnimString.Contains("spell");
	}

	public void BlockStateLevel(bool block)
	{
		bStateBlocked = block;
	}

	public bool IsStateLevelBlocked()
	{
		return bStateBlocked;
	}

	public void PlayPriAnim(string animName, float time = 0.1f)
	{
		AnimationData item = new AnimationData(animName, time);
		m_priAnimQueue.Enqueue(item);
	}

	public void QueueSecAnim(string animName, float time = 0.1f)
	{
		AnimationData item = new AnimationData(animName, time);
		m_secAnimQueue.Enqueue(item);
	}

	public void ManagedUpdate()
	{
		if (m_bSkipAnimtorMoveNewClip)
		{
			m_bSkipAnimtorMoveNewClip = false;
			return;
		}
		if (m_AnimPlaying && animatorPlayables != null && animatorPlayables[0].playableGraph.IsValid())
		{
			m_AnimPlaying = !animatorPlayables[0].IsFinishedCurAnim();
		}
		if (m_AnimPlaying)
		{
			return;
		}
		if (m_secAnimQueue.Count > 0)
		{
			m_curAnim = m_secAnimQueue.Dequeue();
			if (m_animators.Length != 0)
			{
				GetComponent<NpcController>();
				if (!(m_curAnimString == m_curAnim.animName))
				{
					PlayAnim(m_curAnim.animName, m_curAnim.time);
				}
			}
		}
		else if (m_AnimFinishPlayIdle && !m_curAnimString.Contains("dead"))
		{
			PlayAnim("idle");
			m_AnimFinishPlayIdle = false;
		}
	}

	public void SetAnimFinishPlayIdle()
	{
		m_AnimFinishPlayIdle = true;
	}

	public void PlayAnimByScript(string animName)
	{
		if (m_WaitResetByScriptAnimCoroutine != null)
		{
			StopCoroutine(m_WaitResetByScriptAnimCoroutine);
			m_WaitResetByScriptAnimCoroutine = null;
		}
		m_ByScriptAnim = false;
		if (PlayAnim(animName))
		{
			m_ByScriptAnim = true;
			m_WaitResetByScriptAnimCoroutine = StartCoroutine(WaitResetByScriptAnim());
		}
		float clipLength = GetClipLength(animName);
		clipLength = Mathf.Max(clipLength, 0.1f);
		m_ByScriptAnimStartTime = Time.time;
		m_ByScriptAnimLength = clipLength * 1.1f;
		switch (animName)
		{
		case "idle":
		case "idle_right1":
		case "idle_left1":
			m_ByScriptAnim = false;
			break;
		}
	}

	public IEnumerator WaitResetByScriptAnim()
	{
		while (!IsAnimPlayProgress(m_curAnimString, 0.99f) && IsAnimName(m_curAnimString))
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		m_ByScriptAnim = false;
	}

	private void LoadAnimationClip(Animator animator, string animClipName, ref AnimationStateProxy animationState, ref AnimationClipWrap animationClipWrap)
	{
		if (animationClipDescription == null)
		{
			return;
		}
		AnimationClipProxy animationClipProxy = null;
		animationClipDescription.GetAnimationClipPath(animClipName, ref animationState, ref animationClipProxy);
		if (animationClipProxy != null)
		{
			if (m_CommonAssetCache.TryGetValue(animationClipProxy.name, out var value))
			{
				animationClipWrap = new AnimationClipWrap((AnimationClip)value.Ref(), animationClipProxy.name);
				return;
			}
			AssetObjectRef assetObjectRef = AssetObjectRef.CreateObj(ResourceManager.Instance.GetAnimationClip(animationClipProxy.name));
			m_CommonAssetCache.Add(animationClipProxy.name, assetObjectRef);
			animationClipWrap = new AnimationClipWrap((AnimationClip)assetObjectRef.Ref(), animationClipProxy.name);
		}
	}

	public bool PlayAnim(string animName, float fadetime = 0f, float normalizedTimeOffset = 0f, float speed = 1f, float turnAngel = 0f, float percentageSpeed = -1f, AnimatorLayer layer = AnimatorLayer.BaseLayer, float layerWeiget = 1f)
	{
		if (!Tools.IsStrAvailable(animName))
		{
			return false;
		}
		if (m_ByScriptAnim)
		{
			return false;
		}
		StopSpeedCoroutine();
		if (m_UnitController.IsInSightCombat() && PlayerController.Instance.IsInSightCombat())
		{
			switch (animName)
			{
			case "idle":
				animName = m_UnitController.GetCombatIdleAnim();
				break;
			case "walk":
				animName = m_UnitController.GetCombatWalkAnim();
				break;
			case "run":
				animName = m_UnitController.GetCombatRunAnim();
				break;
			}
		}
		if (m_LastAnimTurnAngel != 0f)
		{
			base.gameObject.transform.forward = Quaternion.AngleAxis(m_LastAnimTurnAngel, Vector3.up) * base.gameObject.transform.forward;
		}
		SetCurAnim(animName, speed);
		float clipLength = GetClipLength(animName);
		if (percentageSpeed > 0f && clipLength > 0f)
		{
			float time = clipLength * percentageSpeed / Mathf.Abs(speed);
			m_Coroutine = StartCoroutine(WaitResetSpeed(time));
		}
		bool result = false;
		normalizedTimeOffset = ((speed < 0f) ? clipLength : normalizedTimeOffset);
		for (int i = 0; i < m_animators.Length; i++)
		{
			if (m_animators[i] == null)
			{
				continue;
			}
			m_animators[i].SetLayerWeight((int)layer, layerWeiget);
			if (m_animators[i] != null)
			{
				AnimationStateProxy animationState = null;
				AnimationClipWrap animationClipWrap = null;
				LoadAnimationClip(m_animators[i], animName, ref animationState, ref animationClipWrap);
				if (animationClipWrap != null)
				{
					animatorPlayables[i].PlayerAnimCustom(m_animators[i], animationState, animationClipWrap, fadetime);
				}
				else if (animName == "FreeMove_Run")
				{
					animatorPlayables[i].PlayerFreeWalk(m_animators[i], fadetime);
				}
				else
				{
					m_animators[i].speed = speed;
					m_animators[i].SetFloat("Speed", speed);
					m_animators[i].CrossFade(animName, fadetime, (int)layer, normalizedTimeOffset);
				}
				m_AnimPlaying = true;
				result = true;
				m_LastAnimTurnAngel = turnAngel;
				m_bSkipAnimtorMoveNewClip = true;
			}
		}
		return result;
	}

	public void StopSpeedCoroutine()
	{
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
			m_Coroutine = null;
		}
	}

	public bool IsInTransition()
	{
		return m_animators[0].IsInTransition(0);
	}

	public float GetClipLength(string clipName)
	{
		if (animationClipDescription == null)
		{
			return 0f;
		}
		AnimationStateProxy animationState = null;
		AnimationClipProxy animationClipProxy = null;
		animationClipDescription.GetAnimationClipPath(clipName, ref animationState, ref animationClipProxy);
		return animationClipProxy?.length ?? 0f;
	}

	public bool IsAnimPlayProgress(string animname, float targetNormalizedTime)
	{
		if (animatorPlayables == null)
		{
			return false;
		}
		if (animatorPlayables.Length != 0)
		{
			if (m_curAnimString != animname)
			{
				return false;
			}
			if (animatorPlayables[0].IsFinishedCurAnim(animname, targetNormalizedTime))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAnimName(string animname)
	{
		if (m_animators.Length != 0)
		{
			if (m_animators[0] == null)
			{
				m_animators = m_animators.Where((Animator e) => e != null).ToArray();
				InitAnimatorPlayable();
			}
			if (animatorPlayables[0].playerAnimClipWrap != null)
			{
				return animatorPlayables[0].animationState.name == animname;
			}
		}
		return false;
	}

	public bool HaveAnim(string animname)
	{
		AnimationClipProxy animationClipProxy = null;
		AnimationStateProxy animationState = null;
		if (animationClipDescription == null)
		{
			return false;
		}
		animationClipDescription.GetAnimationClipPath(animname, ref animationState, ref animationClipProxy);
		if (animationState == null)
		{
			return false;
		}
		return true;
	}

	public float GetCurNormalizedTime()
	{
		if (animatorPlayables.Length != 0)
		{
			return animatorPlayables[0].GetCurNormalizedTime();
		}
		return 0f;
	}

	public bool IsFinishedCurAnim()
	{
		if (animatorPlayables != null && animatorPlayables.Length != 0 && animatorPlayables[0] != null)
		{
			return animatorPlayables[0].IsFinishedCurAnim();
		}
		return false;
	}

	public void SetCurAnim(string anim, float speed = 1f)
	{
		m_lastAnimString = m_curAnimString;
		m_curAnimString = anim;
		m_curAnimSpeed = speed;
		m_curSaveAnimString = m_curAnimString;
	}

	public string GetSaveCurAnim()
	{
		if (m_curSaveAnimString.Contains("spell") || m_curSaveAnimString.Contains("hurt"))
		{
			return "idle";
		}
		return m_curSaveAnimString;
	}

	public string GetCurAnim()
	{
		return m_curAnimString;
	}

	public bool IsMatchCurState(STATE_ID state)
	{
		return m_curState == state;
	}

	public void ClearPrimAnm()
	{
		m_priAnimQueue.Clear();
	}

	public void ClearSecondAnm()
	{
		m_secAnimQueue.Clear();
	}

	public bool IsAllPriAnimFinish()
	{
		return m_priAnimQueue.Count == 0;
	}

	public bool IsAnimPlayProgressByScript(string animname, float targetNormalizedTime)
	{
		if (IsAnimPlayProgress(animname, targetNormalizedTime))
		{
			return true;
		}
		if (Time.time > m_ByScriptAnimStartTime + m_ByScriptAnimLength * targetNormalizedTime)
		{
			return true;
		}
		return false;
	}

	public bool IsAnimFinishedByScript(string str)
	{
		if (IsAnimPlayProgress(str, 0.99f))
		{
			return true;
		}
		if (Time.time > m_ByScriptAnimStartTime + m_ByScriptAnimLength)
		{
			return true;
		}
		return false;
	}

	public bool IsSomeOneAnimFinish(string str)
	{
		if (m_curAnimString != str)
		{
			return false;
		}
		for (int i = 0; i < animatorPlayables.Length; i++)
		{
			if (animatorPlayables[i] != null && animatorPlayables[i].IsFinishedCurAnim(str, 1f))
			{
				return true;
			}
		}
		return false;
	}

	public void BreakPrimAnm(bool clearSecondQueue = true)
	{
		m_priAnimQueue.Clear();
		m_AnimPlaying = false;
		if (clearSecondQueue)
		{
			m_secAnimQueue.Clear();
		}
	}

	private void DispatchAnimEvent(string eventName)
	{
		DebugManager.ExDebugLog("TO DO DispatchAnimEvent");
	}

	public void RePlayCurAnim(float normalizedTime = 0f)
	{
		if (!string.IsNullOrEmpty(m_curAnimString))
		{
			PlayAnim(m_curAnimString, 0f, normalizedTime);
		}
	}

	public void SetLayerWeight(AnimatorLayer layer, float weight)
	{
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (animator != null)
			{
				animator.SetLayerWeight((int)layer, weight);
			}
		}
	}

	public void CreateLockLookBlendTree()
	{
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (!(animator == null))
			{
				animator.runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("testController");
			}
		}
	}

	public void EnterBlendTree(BlendTreeType key, float hunhetime = 0f)
	{
		string animName = Enum.GetName(typeof(BlendTreeType), key);
		PlayAnim(animName, hunhetime);
	}

	public void SetAnimatorsBlendTreeBool(BlendTreeType key, bool value)
	{
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (animator != null)
			{
				animator.SetBool(Enum.GetName(typeof(BlendTreeType), key), value);
			}
		}
	}

	public void SetAnimatorsBlendTreeFloatValue(BlendTreeType key, string subKey, float value)
	{
		if (key == BlendTreeType.FreeMove_Run)
		{
			if (animatorPlayables != null)
			{
				AnimatorPlayable[] array = animatorPlayables;
				for (int i = 0; i < array.Length; i++)
				{
					array[i]?.SetWalkSpeed(value);
				}
			}
			return;
		}
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (animator != null)
			{
				string text = Enum.GetName(typeof(BlendTreeType), key) + "_" + subKey;
				animator.SetFloat(text, value);
			}
		}
	}

	public bool IsInChantSpellState()
	{
		return m_SpellState == ESpellState.SpellChant;
	}

	public static void UpdateAssetObjectRef()
	{
		m_CommonAssetCache.IsLock = true;
		foreach (KeyValuePair<string, AssetObjectRef> item in m_CommonAssetCache)
		{
			if (item.Value.TryRelease())
			{
				m_CommonAssetCache.RemoveKey(item.Key);
			}
		}
		m_CommonAssetCache.IsLock = false;
	}

	public static void RemoveAssetCache(string prefabPath)
	{
		if (m_CommonAssetCache.ContainsKey(prefabPath))
		{
			m_CommonAssetCache[prefabPath].Del();
		}
	}
}
