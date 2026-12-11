using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class EffectEventDelegate
{
	public delegate void EventHandler(AnimEventDispatcher holder, string[] commands);

	private static List<string> m_PlayerAudioLists = new List<string>();

	public static bool IsSingleAudio = false;

	public static bool IsRecordAudio = false;

	public static Dictionary<string, EventHandler> EventHandlerMap = new Dictionary<string, EventHandler>();

	public static string m_lastAudioId;

	private static bool _initHandler = false;

	private static bool CanPlayAudio(string playAudioStr)
	{
		if (IsSingleAudio)
		{
			m_PlayerAudioLists.Add(playAudioStr);
		}
		else if (IsRecordAudio)
		{
			m_PlayerAudioLists.Add(playAudioStr);
		}
		return true;
	}

	private static void ProcessRegister()
	{
		if (!_initHandler)
		{
			_initHandler = true;
			EventHandlerMap.Add("PlayNpcAnim", PrasePlayAnim);
			EventHandlerMap.Add("PlayAnimSpeed", PrasePlayAnimSpeed);
			EventHandlerMap.Add("PlayMusic", PrasePlayMusic);
			EventHandlerMap.Add("PlaySound", PrasePlaySound);
			EventHandlerMap.Add("PlaySceneBGM", PrasePlaySceneBGM);
			EventHandlerMap.Add("SetFindPath", PraseSetFindPath);
			EventHandlerMap.Add("SetMovePath", PraseSetMovePath);
			EventHandlerMap.Add("SetMovePathWalk", PraseSetMovePathWalk);
			EventHandlerMap.Add("SetMoveSpeed", PraseSetMoveSpeed);
			EventHandlerMap.Add("PauseCinematic", PrasePauseCinematic);
			EventHandlerMap.Add("CameraShake", PraseCameraShake);
			EventHandlerMap.Add("DelayPauseCinematic", PraseDelayPauseCinematic);
			EventHandlerMap.Add("SlowTime", PraseSlowTime);
			EventHandlerMap.Add("LoadNpc", PraseLoadNpc);
			EventHandlerMap.Add("DestroyNpc", PraseDestroyNpc);
			EventHandlerMap.Add("PlaySFX", PrasePlaySFX);
			EventHandlerMap.Add("PlayTrail", PrasePlayTrail);
			EventHandlerMap.Add("StopTrail", PraseStopTrail);
			EventHandlerMap.Add("SetPosition", PraseSetPosition);
			EventHandlerMap.Add("SetPositionAndState", PraseSetPositionAndState);
			EventHandlerMap.Add("PopDialog", ParsePopDialog);
			EventHandlerMap.Add("SetNpcState", ParseSetNpcState);
			EventHandlerMap.Add("SetCinematicPos", ParseSetCinematicPos);
			EventHandlerMap.Add("PushCinematicInfo", ParsePushCinematicInfo);
			EventHandlerMap.Add("SetNpcRotation", ParseSetNpcRotation);
			EventHandlerMap.Add("SetNpcFindPathandAni", ParseSetNpcFindPathandAni);
			EventHandlerMap.Add("SetMovePathandAni", PraseSetMovePathandAni);
			EventHandlerMap.Add("PlayAudioBGS", PrasePlayAudioOneShot);
			EventHandlerMap.Add("PlayAudioBGM", PrasePlayAudioBackAuidio);
			EventHandlerMap.Add("AcceptQuestById", PraseAcceptQuestById);
			EventHandlerMap.Add("FinishQuestById", PraseFinishQuestById);
			EventHandlerMap.Add("EnterOneState", PraseEnterOneState);
		}
	}

	public static void PraseLoadNpc(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			int num = int.Parse(param[1]);
			WorldManager.Instance.CreateNPCById(num, num);
		}
	}

	public static void PrasePlayAudioOneShot(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			AudioController.Play(param[1]);
		}
	}

	public static void PrasePlayAudioBackAuidio(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			AudioController.PlayMusic(param[1]);
		}
	}

	public static void PraseAcceptQuestById(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			int num = int.Parse(param[1]);
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(num);
		}
	}

	public static void PraseFinishQuestById(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			int num = int.Parse(param[1]);
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(num);
		}
	}

	public static void PraseEnterOneState(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			int state = int.Parse(param[1]);
			int num = int.Parse(param[2]);
			WorldManager.Instance.GetNpc(num).m_AnimationComponent.EnterState((STATE_ID)state);
		}
	}

	public static void PraseDestroyNpc(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			int num = int.Parse(param[1]);
			WorldManager.Instance.CreateNPCById(num, num);
		}
	}

	public static void PrasePlayTrail(AnimEventDispatcher holder, string[] param)
	{
	}

	public static void PraseStopTrail(AnimEventDispatcher holder, string[] param)
	{
	}

	public static void PrasePlaySFX(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 5)
		{
			return;
		}
		UnitController unitController = null;
		if ("Horse" == param[1])
		{
			unitController = PlayerController.Instance.m_HorseComponent.m_HorseController;
		}
		else
		{
			int num = int.Parse(param[1]);
			unitController = WorldManager.Instance.GetUnit(num, needCreate: true);
		}
		if (!(unitController != null))
		{
			return;
		}
		string text = param[2];
		string effectName = param[3];
		bool follow = param[4] == "true";
		GameObject gameObject = null;
		if (text == "self")
		{
			gameObject = unitController.gameObject;
		}
		else
		{
			gameObject = UnityHelper.FindContain(unitController.gameObject, text);
			if (gameObject == null)
			{
				gameObject = unitController.gameObject;
			}
		}
		float speed = 1f;
		if (param.Length >= 6)
		{
			speed = float.Parse(param[5]);
		}
		EffectManager.Instance.PlayEffect(unitController, effectName, gameObject, follow, isFlush: false, null, speed);
	}

	public static void PraseSetPosition(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 5)
		{
			return;
		}
		int num = int.Parse(param[1]);
		UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
		if (unit != null)
		{
			unit.SetPosition(new Vector3(float.Parse(param[2]), float.Parse(param[3]), float.Parse(param[4])));
			if (param.Length >= 6)
			{
				unit.SetDirectionY(float.Parse(param[5]));
			}
		}
	}

	public static void PraseSetPositionAndState(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 6)
		{
			return;
		}
		int num = int.Parse(param[1]);
		bool flag = int.Parse(param[2]) == 1;
		UnitController unit = WorldManager.Instance.GetUnit(num, flag);
		if (unit != null)
		{
			unit.SetPosition(new Vector3(float.Parse(param[3]), float.Parse(param[4]), float.Parse(param[5])));
			if (param.Length >= 7)
			{
				unit.SetDirectionY(float.Parse(param[6]));
			}
		}
		unit.m_MeshComponent.SetObjectActive(flag);
	}

	public static void PrasePlayMusic(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			AudioController.PlayMusic(param[1]);
		}
	}

	public static void PrasePlaySound(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			AudioController.Play(param[1]);
		}
	}

	public static void PrasePlaySceneBGM(AnimEventDispatcher holder, string[] param)
	{
		AudioController.PlayMusic(WorldManager.Instance.m_CurMapinfo.BGM);
	}

	public static void PrasePlayAnimSpeed(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 4)
		{
			int num = int.Parse(param[1]);
			UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
			if (unit != null)
			{
				string stateName = param[2];
				float num2 = float.Parse(param[3]);
				int.Parse(param[4]);
				float y = float.Parse(param[5]);
				unit.m_AnimationComponent.m_animators[0].speed = num2;
				unit.m_AnimationComponent.m_animators[0].Play(stateName);
				Vector3 eulerAngles = unit.transform.rotation.eulerAngles;
				eulerAngles.y = y;
				unit.transform.rotation = Quaternion.Euler(eulerAngles);
				unit.m_AnimationComponent.ResetSpeed(unit.m_AnimationComponent.m_animators[0].GetCurrentAnimatorStateInfo(0).length * num2);
			}
		}
	}

	public static void PrasePlayAnim(AnimEventDispatcher holder, string[] param)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.StartCoroutine(AppGame.Instance.EnumPlayAnim(param));
		}
	}

	public static void ParseSetNpcFindPathandAni(AnimEventDispatcher holder, string[] param)
	{
		int num = int.Parse(param[1]);
		Vector3 des = new Vector3(float.Parse(param[2]), float.Parse(param[3]), float.Parse(param[4]));
		string stateName = param[5];
		float speed = float.Parse(param[6]);
		UnitController unitController = ((num == 1) ? PlayerController.Instance : WorldManager.Instance.GetUnit(num, needCreate: true));
		if (unitController != null)
		{
			unitController.m_AnimationComponent.m_animators[0].Play(stateName);
			unitController.AutoFindWay(des, 0.1f, speed);
		}
	}

	public static void PraseSetMoveSpeed(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 3)
		{
			int num = int.Parse(param[1]);
			UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
			float speed = float.Parse(param[2]);
			if (unit != null)
			{
				unit.m_MoveComponent.speed = speed;
			}
		}
	}

	public static void PraseSetFindPath(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 4)
		{
			int num = int.Parse(param[1]);
			UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
			if (unit != null)
			{
				Vector3 des = new Vector3(float.Parse(param[2]), float.Parse(param[3]), float.Parse(param[4]));
				unit.AutoFindWay(des);
			}
		}
	}

	public static void ParsePopDialog(AnimEventDispatcher holder, string[] commands)
	{
		int num = int.Parse(commands[1]);
		(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowNpcTalk(num, 0L);
	}

	public static void ParseSetNpcRotation(AnimEventDispatcher holder, string[] commands)
	{
		int num = int.Parse(commands[1]);
		float x = float.Parse(commands[2]);
		float y = float.Parse(commands[3]);
		float z = float.Parse(commands[4]);
		float.Parse(commands[5]);
		UnitController unitController = new UnitController();
		unitController = ((num == 1) ? PlayerController.Instance : WorldManager.Instance.GetUnit(num, needCreate: true));
		Vector3 dir = new Vector3(x, y, z) - unitController.gameObject.transform.position;
		unitController.SetDirection(dir, isImmi: false);
	}

	public static void ParseSetCinematicPos(AnimEventDispatcher holder, string[] commands)
	{
		float x = float.Parse(commands[1]);
		float y = float.Parse(commands[2]);
		float z = float.Parse(commands[3]);
		float tangle = float.Parse(commands[4]);
		CinematicManager.Instance.SetPos(new Vector3(x, y, z), tangle);
	}

	public static void ParsePushCinematicInfo(AnimEventDispatcher holder, string[] commands)
	{
		List<int> list = new List<int>();
		for (int i = 1; i < commands.Length; i++)
		{
			if (int.TryParse(commands[i], out var result))
			{
				list.Add(result);
			}
		}
		CinematicManager.Instance.PushInfo(list);
	}

	public static void ParseSetNpcState(AnimEventDispatcher holder, string[] commands)
	{
		int num = int.Parse(commands[1]);
		int num2 = int.Parse(commands[2]);
		UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(num);
		bool unitEntityActive = num2 == 1;
		unitEntity.SetUnitEntityActive(unitEntityActive);
	}

	public static void PraseSetMovePath(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 3)
		{
			return;
		}
		int num = int.Parse(param[1]);
		UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
		if (!(unit != null))
		{
			return;
		}
		new List<Vector3>().Clear();
		int num2 = int.Parse(param[2]);
		if (param.Length > 2 + 3 * num2)
		{
			for (int i = 0; i < num2; i++)
			{
				int num3 = 3 * i + 3;
				Vector3 des = new Vector3(float.Parse(param[num3]), float.Parse(param[num3 + 1]), float.Parse(param[num3 + 2]));
				unit.AutoFindWay(des);
			}
		}
	}

	public static void PraseSetMovePathWalk(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 3)
		{
			return;
		}
		int num = int.Parse(param[1]);
		UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
		if (!(unit != null))
		{
			return;
		}
		int num2 = int.Parse(param[2]);
		if (param.Length > 2 + 3 * num2)
		{
			for (int i = 0; i < num2; i++)
			{
				int num3 = 3 * i + 3;
				Vector3 des = new Vector3(float.Parse(param[num3]), float.Parse(param[num3 + 1]), float.Parse(param[num3 + 2]));
				unit.AutoFindWay(des);
			}
		}
	}

	public static void PraseSetMovePathandAni(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length < 3)
		{
			return;
		}
		int num = int.Parse(param[1]);
		UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
		Animator animator = unit.m_AnimationComponent.m_animators[0];
		if (!(unit != null) || !(animator != null))
		{
			return;
		}
		int num2 = int.Parse(param[3]);
		string text = param[2];
		if (param.Length <= 2 + 3 * num2)
		{
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			int num3 = 3 * i + 4;
			Vector3 des = new Vector3(float.Parse(param[num3]), float.Parse(param[num3 + 1]), float.Parse(param[num3 + 2]));
			if (unit.m_AnimationComponent != null && animator.HasState(0, Animator.StringToHash(text)))
			{
				unit.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_RUN);
				unit.m_AnimationComponent.m_animators[0].Play(text);
				unit.AutoFindWay(des);
			}
		}
	}

	public static void PraseDelayPauseCinematic(AnimEventDispatcher holder, string[] param)
	{
		if (MainUILayer.Instance.IsTopmostFormInShowByType(FormType.FORM_TYPE_NPC_CHAT))
		{
			CinematicManager.Instance.Pause();
		}
	}

	public static void PrasePauseCinematic(AnimEventDispatcher holder, string[] param)
	{
		CinematicManager.Instance.Pause();
	}

	public static void PraseCameraShake(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			string shakeName = param[1];
			CameraController.Instance.LoadShake(shakeName);
		}
	}

	public static void PraseSlowTime(AnimEventDispatcher holder, string[] param)
	{
		if (param.Length >= 2)
		{
			Time.timeScale = float.Parse(param[1]);
		}
	}

	public static void ParseEvent(AnimEventDispatcher gameObject, string eventName)
	{
		ProcessRegister();
		string[] array = eventName.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length == 0)
			{
				break;
			}
			EventHandler value = null;
			EventHandlerMap.TryGetValue(array2[0], out value);
			value?.Invoke(gameObject, array2);
		}
	}
}
