using System;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class RandomEventsStorage : IStorage
{
	private class IdleState : CustomState<RandomEventsStorage>
	{
		public IdleState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			OnChangePlayerState += RandomEventsStorageOnOnChangePlayerState;
			owner.idleTimer = 0f;
			owner.moveTimer = 0f;
			isTrigger = false;
			if (owner.eventNPC != null)
			{
				WorldManager.Instance.RemoveObject(owner.eventNPC.m_NpcEntity.m_NpcPrototype.id);
				owner.eventNPC = null;
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			OnChangePlayerState -= RandomEventsStorageOnOnChangePlayerState;
		}

		private void RandomEventsStorageOnOnChangePlayerState(PlayerState state)
		{
			if (state == PlayerState.Move)
			{
				hsm.ChangeState("MoveState");
			}
		}
	}

	private class MoveState : CustomState<RandomEventsStorage>
	{
		public MoveState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			OnChangePlayerState += RandomEventsStorageOnOnChangePlayerState;
		}

		public override void Update()
		{
			base.Update();
			owner.moveTimer += Time.deltaTime;
			if (owner.moveTimer >= owner.moveMaxTimer)
			{
				owner.moveTimer = 0f;
				hsm.ChangeState("TriggerState");
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			OnChangePlayerState -= RandomEventsStorageOnOnChangePlayerState;
		}

		private void RandomEventsStorageOnOnChangePlayerState(PlayerState state)
		{
			switch (state)
			{
			case PlayerState.Idle:
				hsm.ChangeState("PauseMoveState");
				break;
			case PlayerState.None:
			case PlayerState.Fight:
			case PlayerState.CaiJi:
				hsm.ChangeState("IdleState");
				break;
			}
		}
	}

	private class PauseMoveState : CustomState<RandomEventsStorage>
	{
		public PauseMoveState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			OnChangePlayerState += RandomEventsStorageOnOnChangePlayerState;
		}

		public override void Update()
		{
			base.Update();
			owner.idleTimer += Time.deltaTime;
			if (owner.idleTimer >= owner.idleMaxTimer)
			{
				owner.idleTimer = 0f;
				hsm.ChangeState("IdleState");
				return;
			}
			owner.moveTimer += Time.deltaTime;
			if (owner.moveTimer >= owner.moveMaxTimer)
			{
				owner.moveTimer = 0f;
				hsm.ChangeState("TriggerState");
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			OnChangePlayerState -= RandomEventsStorageOnOnChangePlayerState;
		}

		private void RandomEventsStorageOnOnChangePlayerState(PlayerState state)
		{
			switch (state)
			{
			case PlayerState.Move:
				hsm.ChangeState("MoveState");
				break;
			case PlayerState.None:
			case PlayerState.Fight:
			case PlayerState.CaiJi:
				hsm.ChangeState("IdleState");
				break;
			}
		}
	}

	private class TriggerState : CustomState<RandomEventsStorage>
	{
		private RandomEventsProtoType _protoType;

		public TriggerState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			OnAcceptRandomEvent += OnOnAcceptRandomEvent;
			isTrigger = true;
			int[] array = new int[RandomEventsProtoType.mTemplateList.Keys.Count];
			RandomEventsProtoType.mTemplateList.Keys.CopyTo(array, 0);
			int num = UnityEngine.Random.Range(0, array.Length);
			owner.data.id = array[num];
			_protoType = RandomEventsProtoType.GetProtoTypeById(owner.data.id);
			if (_protoType.hasNpc == 1)
			{
				owner.eventNPC = WorldManager.Instance.CreateNPCById(2005L, 2005L).GetComponent<NpcController>();
				owner.eventNPC.isRandomEvents = true;
				Vector3 localPosition = PlayerController.Instance.transform.localPosition;
				Vector3 localPosition2 = new Vector3(localPosition.x + (float)UnityEngine.Random.Range(-5, 5), localPosition.y, localPosition.z + (float)UnityEngine.Random.Range(-5, 5));
				owner.eventNPC.transform.localPosition = localPosition2;
				owner.data.npcPosX = (int)localPosition2.x;
				owner.data.npcPosY = (int)localPosition2.y;
				owner.data.npcPosZ = (int)localPosition2.z;
			}
			NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			if (!(npcChatView == null))
			{
				npcChatView.ShowNpcTalk(_protoType.dialogId, 0L);
				AnswerViewNew answerViewNew = MainUILayer.Instance.PushForm("AnswerViewNew") as AnswerViewNew;
				if (!(answerViewNew == null))
				{
					answerViewNew.InitAnswerOld(0, 2067103L, WorldManager.Instance.m_PlayerEntity.guid, 0, 0);
					answerViewNew.InitAnswerOld(1, 2067104L, WorldManager.Instance.m_PlayerEntity.guid, 0, 0);
				}
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			isTrigger = false;
			OnAcceptRandomEvent -= OnOnAcceptRandomEvent;
		}

		private void OnOnAcceptRandomEvent(bool isAccept)
		{
			NpcChatView npcChatView = MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
			if (npcChatView != null && !npcChatView.SafeClose())
			{
				npcChatView.Close();
			}
			hsm.ChangeState(isAccept ? "WaitCompleteState" : "IdleState");
		}
	}

	private class WaitCompleteState : CustomState<RandomEventsStorage>
	{
		private RandomEventsProtoType protoType;

		private NpcEntity targetkill;

		public WaitCompleteState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			RandomEventsStorage.OnShowDialogComplete += OnShowDialogComplete;
			RandomEventsStorage.OnCheckRandomEventState += OnCheckRandomEventState;
			owner.data.isReceive = true;
			protoType = RandomEventsProtoType.GetProtoTypeById(owner.data.id);
			if (protoType.type == 3 && owner.eventNPC != null)
			{
				targetkill = owner.eventNPC.m_NpcEntity;
			}
			DebugManager.ExDebugLogError($"接受事件，开始{protoType.type}");
		}

		public override void OnExit()
		{
			base.OnExit();
			RandomEventsStorage.OnShowDialogComplete -= OnShowDialogComplete;
			RandomEventsStorage.OnCheckRandomEventState -= OnCheckRandomEventState;
		}

		public override void Update()
		{
			base.Update();
			switch ((Random_Main_EventType)protoType.type)
			{
			case Random_Main_EventType.Delegation:
				CheckDelegation();
				break;
			case Random_Main_EventType.Fight:
				CheckFight();
				break;
			}
		}

		private void OnShowDialogComplete()
		{
			switch ((Random_Main_EventType)protoType.type)
			{
			case Random_Main_EventType.SpecialEvent:
				if (string.IsNullOrEmpty(protoType.condition))
				{
					hsm.ChangeState("CompleteState");
				}
				break;
			case Random_Main_EventType.ItemDrops:
				if (string.IsNullOrEmpty(protoType.condition))
				{
					hsm.ChangeState("CompleteState");
				}
				break;
			}
		}

		private void OnCheckRandomEventState(NpcController npc)
		{
			int result = 0;
			int.TryParse(protoType.condition, out result);
			switch ((Random_Main_EventType)protoType.type)
			{
			case Random_Main_EventType.Delegation:
				if (npc.m_NpcEntity.m_NpcPrototype.id == owner.eventNPC.m_NpcEntity.m_NpcPrototype.id)
				{
					if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(result) < protoType.targetCount)
					{
						DebugManager.ExDebugLogError("数量还没够");
						break;
					}
					owner.data.isSuccess = true;
					DebugManager.ExDebugLogError("数量足够");
					hsm.ChangeState("CompleteState");
				}
				break;
			case Random_Main_EventType.Interaction:
				if (npc.m_NpcEntity.m_NpcPrototype.id == owner.eventNPC.m_NpcEntity.m_NpcPrototype.id)
				{
					DebugManager.ExDebugLogError("交互弹对话框");
				}
				break;
			}
		}

		private void CheckDelegation()
		{
			if ((float)protoType.limittime <= AppGame.Instance.GetRealGamePassTime() - (float)owner.data.tiggerTime)
			{
				owner.data.isSuccess = false;
				hsm.ChangeState("CompleteState");
			}
		}

		private void CheckFight()
		{
			if ((float)protoType.limittime <= AppGame.Instance.GetRealGamePassTime() - (float)owner.data.tiggerTime)
			{
				owner.data.isSuccess = false;
				hsm.ChangeState("CompleteState");
			}
			else if (WorldManager.Instance.m_PlayerEntity.iskill)
			{
				owner.data.isSuccess = false;
				hsm.ChangeState("CompleteState");
			}
			else if (targetkill.iskill)
			{
				owner.data.isSuccess = true;
				hsm.ChangeState("CompleteState");
			}
		}
	}

	private class CompleteState : CustomState<RandomEventsStorage>
	{
		private bool isComplete;

		private RandomEventsProtoType _protoType;

		public CompleteState(RandomEventsStorage owner, HierarchicalStateMachine hsm)
			: base(owner, hsm)
		{
		}

		public override void OnEnter()
		{
			base.OnEnter();
			_protoType = RandomEventsProtoType.GetProtoTypeById(owner.data.id);
			isComplete = false;
		}

		public override void Update()
		{
			base.Update();
			if (!isComplete)
			{
				isComplete = true;
				ShowResult(owner.data.isSuccess);
				owner.data.id = 0;
				owner.data.isReceive = false;
				owner.data.isSuccess = false;
				hsm.ChangeState("IdleState");
			}
		}

		private void ShowResult(bool isSuccess)
		{
			DebugManager.ExDebugLogError((isSuccess ? "成功" : "失败") ?? "");
			switch ((Random_Main_EventType)_protoType.type)
			{
			case Random_Main_EventType.Delegation:
			{
				int result = 0;
				int.TryParse(_protoType.condition, out result);
				if (isSuccess)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(result, _protoType.targetCount);
				}
				break;
			}
			case Random_Main_EventType.None:
			case Random_Main_EventType.SpecialEvent:
			case Random_Main_EventType.ItemDrops:
			case Random_Main_EventType.Fight:
			case Random_Main_EventType.Interaction:
				break;
			}
		}
	}

	private List<int> npcIds = new List<int> { 2005 };

	public RandomEventsData data = new RandomEventsData();

	private float idleTimer;

	private float idleMaxTimer = 180f;

	private float moveTimer;

	private float moveMaxTimer = 300f;

	[MemoryInclude(false)]
	private NpcController eventNPC;

	public static bool isTrigger;

	[MemoryInclude(false)]
	private List<ICustomState> _states;

	[MemoryInclude(false)]
	private HierarchicalStateMachine hsm;

	public static event Action<PlayerState> OnChangePlayerState;

	public static event Action<bool> OnAcceptRandomEvent;

	public static event Action<NpcController> OnCheckRandomEventState;

	public static event Action OnShowDialogComplete;

	public static void DispatchOnChangePlayerState(PlayerState state)
	{
		if (RandomEventsStorage.OnChangePlayerState != null)
		{
			RandomEventsStorage.OnChangePlayerState(state);
		}
	}

	public static void DispatchOnAcceptRandomEvent(bool isAccept)
	{
		if (RandomEventsStorage.OnAcceptRandomEvent != null)
		{
			RandomEventsStorage.OnAcceptRandomEvent(isAccept);
		}
	}

	public static void DispatchOnCheckRandomEventState(NpcController npcId)
	{
		if (RandomEventsStorage.OnCheckRandomEventState != null)
		{
			RandomEventsStorage.OnCheckRandomEventState(npcId);
		}
	}

	public static void DispatchOnShowDialogComplete()
	{
		if (RandomEventsStorage.OnShowDialogComplete != null)
		{
			RandomEventsStorage.OnShowDialogComplete();
		}
	}

	public RandomEventsStorage()
	{
		_states = new List<ICustomState>();
		hsm = new HierarchicalStateMachine(enableDebug: false, this);
		_states.Add(new IdleState(this, hsm));
		_states.Add(new MoveState(this, hsm));
		_states.Add(new TriggerState(this, hsm));
		_states.Add(new WaitCompleteState(this, hsm));
		_states.Add(new CompleteState(this, hsm));
		_states.Add(new PauseMoveState(this, hsm));
		hsm.Init(_states, "IdleState");
	}

	public void Update()
	{
	}

	public void OnDestroy()
	{
		if (hsm != null)
		{
			hsm.CurrentState.OnExit();
		}
	}

	public void Load(JsonData jsonData)
	{
		string json = jsonData["randomEvents"].ToString();
		data = JsonMapper.ToObject<RandomEventsData>(json);
		if (data.isReceive)
		{
			if (RandomEventsProtoType.GetProtoTypeById(data.id).hasNpc == 1)
			{
				eventNPC = WorldManager.Instance.CreateNPCById(2005L, 2005L).GetComponent<NpcController>();
				eventNPC.isRandomEvents = true;
				eventNPC.transform.localPosition = new Vector3((float)data.npcPosX, (float)data.npcPosY, (float)data.npcPosZ);
			}
			hsm.ChangeState("WaitCompleteState");
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		string v = JsonMapper.ToJson(data);
		jsonData.WriteProperty("randomEvents", v);
	}

	public void ChangeStateTrigger()
	{
		if (hsm != null)
		{
			hsm.ChangeState("TriggerState");
		}
	}

	public void ChangeStateSuccess()
	{
		data.isSuccess = true;
		if (hsm != null)
		{
			hsm.ChangeState("CompleteState");
		}
	}

	public void ChangeStateFailed()
	{
		data.isSuccess = false;
		if (hsm != null)
		{
			hsm.ChangeState("CompleteState");
		}
	}
}
