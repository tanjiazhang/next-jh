using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class MyTimeline : MonoBehaviour
{
	public string m_TimeLineName;

	public bool m_FinishDestroy = true;

	public PlayableDirector playableDirector;

	public GameObject m_PlayerModelConvert;

	public bool m_PlayerModelConvertHideWeapon;

	private GameObject m_LoadNewPlayerModel;

	private List<UnitController> _unitControllers = new List<UnitController>();

	private Dictionary<int, GameObject> _CreatedNpcModel = new Dictionary<int, GameObject>();

	private Dictionary<Animator, RuntimeAnimatorController> _recoverAnimatorControllers = new Dictionary<Animator, RuntimeAnimatorController>();

	private Animator playerControllerAnimator;

	private Material m_OldMat;

	private GameObject dlTemp;

	private GameObject dlTemp1;

	private void Awake()
	{
		playableDirector = base.transform.GetOrAddComponent<PlayableDirector>();
		if (m_PlayerModelConvert != null && m_PlayerModelConvert.transform.childCount > 0 && WorldManager.Instance.m_PlayerEntity != null)
		{
			Transform child = m_PlayerModelConvert.transform.GetChild(0);
			child.SetActivate(active: false);
			if (PlayerController.Instance != null && PlayerController.Instance.m_FashionComponent != null)
			{
				GameObject partGameObject = PlayerController.Instance.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Body);
				if (partGameObject != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(partGameObject, child.parent);
					gameObject.SetActivate(active: true);
					gameObject.transform.localPosition = child.transform.localPosition;
					gameObject.transform.localRotation = child.transform.localRotation;
					m_LoadNewPlayerModel = gameObject;
					AnimatorEvent[] componentsInChildren = gameObject.transform.GetComponentsInChildren<AnimatorEvent>();
					RootMotionRedirect[] componentsInChildren2 = gameObject.transform.GetComponentsInChildren<RootMotionRedirect>();
					AnimatorEvent[] array = componentsInChildren;
					for (int i = 0; i < array.Length; i++)
					{
						UnityEngine.Object.Destroy(array[i]);
					}
					RootMotionRedirect[] array2 = componentsInChildren2;
					for (int i = 0; i < array2.Length; i++)
					{
						UnityEngine.Object.Destroy(array2[i]);
					}
					if (m_PlayerModelConvertHideWeapon)
					{
						Transform transform = gameObject.transform.FindChildCustom<Transform>("ChangBingWuQi_bone001");
						if ((bool)transform)
						{
							while (transform.childCount > 0)
							{
								UnityEngine.Object.DestroyImmediate(transform.GetChild(0).gameObject);
							}
						}
						Transform transform2 = gameObject.transform.FindChildCustom<Transform>("DuanbingWuQi");
						if ((bool)transform2)
						{
							while (transform2.childCount > 0)
							{
								UnityEngine.Object.DestroyImmediate(transform2.GetChild(0).gameObject);
							}
						}
						Transform transform3 = gameObject.transform.FindChildCustom<Transform>("BingQifushou_bone001");
						if ((bool)transform3)
						{
							while (transform3.childCount > 0)
							{
								UnityEngine.Object.DestroyImmediate(transform3.GetChild(0).gameObject);
							}
						}
					}
					MyTimeLinePlayerModelConvertStayObj[] componentsInChildren3 = child.GetComponentsInChildren<MyTimeLinePlayerModelConvertStayObj>();
					if (componentsInChildren3.Length != 0)
					{
						MyTimeLinePlayerModelConvertStayObj[] array3 = componentsInChildren3;
						foreach (MyTimeLinePlayerModelConvertStayObj myTimeLinePlayerModelConvertStayObj in array3)
						{
							if (myTimeLinePlayerModelConvertStayObj.transform.parent != null)
							{
								Transform parent = gameObject.transform.FindChildCustom<Transform>(myTimeLinePlayerModelConvertStayObj.transform.parent.name);
								GameObject obj = UnityEngine.Object.Instantiate(myTimeLinePlayerModelConvertStayObj.gameObject, parent);
								obj.SetActivate(active: true);
								obj.transform.localPosition = myTimeLinePlayerModelConvertStayObj.transform.localPosition;
								obj.transform.localRotation = myTimeLinePlayerModelConvertStayObj.transform.localRotation;
							}
						}
					}
				}
			}
		}
		ReBindPlayerController();
		if (PlayerController.Instance != null)
		{
			Item equipedWeapon = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedWeapon();
			if (equipedWeapon != null)
			{
				ItemEquip equip = equipedWeapon.GetEquip();
				if (equip != null && equip.subTypeId == 3)
				{
					PlayerController.Instance.m_FashionComponent.ShowWeapon(show: false);
				}
			}
		}
		if (playableDirector.extrapolationMode != DirectorWrapMode.Loop)
		{
			playableDirector.stopped -= OnTimelineFinished;
			playableDirector.stopped += OnTimelineFinished;
		}
		playableDirector.Play();
	}

	public void ReBindPlayerController()
	{
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (output.streamName.Equals("PlayerControllerAnimator") && output.sourceObject is AnimationTrack)
			{
				_ = output.sourceObject;
				Animator value = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).FirstOrDefault();
				playableDirector.SetGenericBinding(output.sourceObject, value);
			}
			for (int num = 1; num <= 10; num++)
			{
				if (output.streamName.Equals("PlayerControllerAnimator" + num) && output.sourceObject is AnimationTrack)
				{
					List<Animator> list = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).ToList();
					if (list.Count > num - 1)
					{
						playableDirector.SetGenericBinding(output.sourceObject, list[num - 1]);
					}
				}
				if (m_LoadNewPlayerModel != null && output.streamName.Equals("PlayerModelConvert" + num) && output.sourceObject is AnimationTrack)
				{
					List<Animator> list2 = (from e in m_LoadNewPlayerModel.GetComponentsInChildren<Animator>()
						where e != null
						select e).ToList();
					if (list2.Count > num - 1)
					{
						playableDirector.SetGenericBinding(output.sourceObject, list2[num - 1]);
					}
				}
			}
			if (m_LoadNewPlayerModel != null && output.streamName.Equals("PlayerModelConvertMove") && output.sourceObject is AnimationTrack)
			{
				Animator orAddComponent = m_LoadNewPlayerModel.GetOrAddComponent<Animator>();
				playableDirector.SetGenericBinding(output.sourceObject, orAddComponent);
			}
			if (output.streamName.Equals("SetPlayerControllerAnimatorPostionToThis"))
			{
				UnityEngine.Object genericBinding = playableDirector.GetGenericBinding(output.sourceObject);
				if (PlayerController.Instance != null && output.sourceObject != null && genericBinding is Animator animator)
				{
					PlayerController.Instance.SetPosition(animator.transform.position);
					PlayerController.Instance.transform.forward = animator.transform.forward;
					animator.gameObject.SetActive(value: false);
				}
			}
			if (output.streamName.Equals("PlayerController") && output.sourceObject is AnimationTrack)
			{
				playerControllerAnimator = PlayerController.Instance.GetOrAddComponent<Animator>();
				playableDirector.SetGenericBinding(output.sourceObject, PlayerController.Instance.gameObject);
			}
			if (int.TryParse(output.streamName, out var result) && output.sourceObject is AnimationTrack)
			{
				UnitController unit = WorldManager.Instance.GetUnit(result);
				if (unit != null && unit.m_AnimationComponent.m_animators.Length != 0)
				{
					playableDirector.SetGenericBinding(output.sourceObject, unit.m_AnimationComponent.m_animators[0]);
					_unitControllers.Add(unit);
				}
			}
			if (output.sourceObject is CinemachineTrack || output.sourceObject is CinemachineTrackEx)
			{
				playableDirector.SetGenericBinding(output.sourceObject, Camera.main.transform.GetOrAddComponent<CinemachineBrain>());
			}
			if (output.sourceObject is AnimationTrackEx)
			{
				AnimationTrackEx animationTrackEx = output.sourceObject as AnimationTrackEx;
				if (!string.IsNullOrEmpty(animationTrackEx.CustomParams) && int.TryParse(animationTrackEx.CustomParams, out var result2))
				{
					UnitController unit2 = WorldManager.Instance.GetUnit(result2);
					if (unit2 != null && unit2.m_AnimationComponent.m_animators.Length != 0)
					{
						playableDirector.SetGenericBinding(output.sourceObject, unit2.m_AnimationComponent.m_animators[0]);
						_unitControllers.Add(unit2);
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("Timeline Animation Track Ex 找不到 npc {0}", result2);
					}
				}
				else if (animationTrackEx.BindAnimatorNpcId > 0)
				{
					UnitController unit3 = WorldManager.Instance.GetUnit(animationTrackEx.BindAnimatorNpcId);
					if (unit3 != null)
					{
						GameObject gameObject = null;
						switch (animationTrackEx.BodyType)
						{
						case AnimationTrackExBodyType.Body:
							gameObject = unit3.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Body);
							break;
						case AnimationTrackExBodyType.Hair:
							gameObject = unit3.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Hair);
							break;
						case AnimationTrackExBodyType.Head:
							gameObject = unit3.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Head);
							break;
						}
						if (gameObject != null)
						{
							if (!gameObject.TryGetComponent<Animator>(out var component))
							{
								component = gameObject.GetComponentInChildren<Animator>();
							}
							if (component != null)
							{
								_recoverAnimatorControllers[component] = component.runtimeAnimatorController;
								component.runtimeAnimatorController = null;
								playableDirector.SetGenericBinding(output.sourceObject, component);
							}
						}
					}
				}
			}
			if (output.sourceObject is AnimationTrack)
			{
				string[] array = output.streamName.Split("|");
				if (array.Length > 2 && array[1] == "BindNpcRoot" && int.TryParse(array[2], out var result3))
				{
					UnitController unit4 = WorldManager.Instance.GetUnit(result3);
					if (unit4 != null)
					{
						Animator orAddComponent2 = unit4.GetOrAddComponent<Animator>();
						playableDirector.SetGenericBinding(output.sourceObject, orAddComponent2);
					}
				}
			}
			if (!(output.sourceObject is ActivationTrack))
			{
				continue;
			}
			string[] array2 = output.streamName.Split("|");
			if (array2.Length >= 2 && array2[0].Equals("NPCID") && int.TryParse(array2[1], out var result4))
			{
				UnitController unit5 = WorldManager.Instance.GetUnit(result4);
				if (unit5 != null)
				{
					playableDirector.SetGenericBinding(output.sourceObject, unit5);
				}
			}
		}
	}

	public void SetPlaySpecialMusic()
	{
		WorldManager.Instance.mbPlaySpecialMusic = true;
	}

	public void StopTimeline()
	{
		if (playableDirector != null)
		{
			playableDirector.stopped -= OnTimelineFinished;
			playableDirector.stopped += OnTimelineFinished;
		}
	}

	private void OnTimelineFinished(PlayableDirector playableDirector)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("OnTimelineFinished " + playableDirector.transform.gameObject.name);
		}
		foreach (KeyValuePair<Animator, RuntimeAnimatorController> recoverAnimatorController in _recoverAnimatorControllers)
		{
			if (recoverAnimatorController.Key != null && recoverAnimatorController.Value != null)
			{
				recoverAnimatorController.Key.runtimeAnimatorController = recoverAnimatorController.Value;
			}
		}
		_recoverAnimatorControllers.Clear();
		foreach (UnitController unitController in _unitControllers)
		{
			if (unitController != null)
			{
				unitController.m_EnableRootMoveGravity = true;
			}
		}
		if (m_FinishDestroy)
		{
			UnityEngine.Object.Destroy(base.transform.parent.gameObject);
		}
		foreach (GameObject value in _CreatedNpcModel.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.DestroyImmediate(value);
			}
		}
		_CreatedNpcModel.Clear();
		if (playerControllerAnimator != null)
		{
			UnityEngine.Object.DestroyImmediate(playerControllerAnimator);
		}
		if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.transform.rotation.eulerAngles.z != 0f)
		{
			Vector3 eulerAngles = CameraControllerNew.Instance.transform.rotation.eulerAngles;
			CameraControllerNew.Instance.transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 0f);
		}
		if (!(PlayerController.Instance != null))
		{
			return;
		}
		Item equipedWeapon = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedWeapon();
		if (equipedWeapon != null)
		{
			ItemEquip equip = equipedWeapon.GetEquip();
			if (equip != null && equip.subTypeId == 3)
			{
				PlayerController.Instance.m_FashionComponent.ShowWeapon(show: true);
			}
		}
	}

	public void ShowDialog(string dialogId)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log(dialogId);
		}
	}

	public void SetPlayerAction(bool allow)
	{
		PlayerController.Instance.m_AllowPlayerAction = allow;
		PlayerController.Instance.m_bBanMoveByScript = allow;
	}

	public void SetPlayerCameraEnable(bool enable)
	{
		CameraControllerNew.Instance.enabled = enable;
	}

	public bool IsFinished()
	{
		if (playableDirector != null)
		{
			return playableDirector.time >= playableDirector.duration - 0.009999999776482582;
		}
		return false;
	}

	public bool IsPlaying()
	{
		return playableDirector.state == PlayState.Playing;
	}

	public void Stop()
	{
		playableDirector.Stop();
	}

	public void SetNpcRootMoveGravity(string param)
	{
		string[] array = param.Split("|");
		if (array.Length >= 2)
		{
			int num = int.Parse(array[0]);
			UnitController unit = WorldManager.Instance.GetUnit(num);
			if (unit != null)
			{
				unit.m_EnableRootMoveGravity = int.Parse(array[1]) == 1;
			}
		}
	}

	public void SetNpcPosition(string param)
	{
		string[] array = param.Split("|");
		if (array.Length >= 4)
		{
			int num = int.Parse(array[0]);
			float x = float.Parse(array[1]);
			float y = float.Parse(array[2]);
			float z = float.Parse(array[3]);
			UnitController unit = WorldManager.Instance.GetUnit(num);
			if (unit != null)
			{
				unit.transform.position = new Vector3(x, y, z);
			}
		}
	}

	public void SetNpcRootMoveEnable(string param)
	{
		string[] array = param.Split("|");
		if (array.Length < 2)
		{
			return;
		}
		int num = int.Parse(array[0]);
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null)
		{
			RootMotionRedirect componentInChildren = unit.transform.GetComponentInChildren<RootMotionRedirect>();
			if (componentInChildren != null)
			{
				componentInChildren.m_animator.applyRootMotion = int.Parse(array[1]) == 1;
				componentInChildren.enabled = int.Parse(array[1]) == 1;
			}
		}
	}

	public void SetNpcRedirectMoveEnable(string param)
	{
		string[] array = param.Split("|");
		if (array.Length < 2)
		{
			return;
		}
		int num = int.Parse(array[0]);
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null)
		{
			RootMotionRedirect componentInChildren = unit.transform.GetComponentInChildren<RootMotionRedirect>();
			if (componentInChildren != null && int.Parse(array[1]) == 0)
			{
				UnityEngine.Object.Destroy(componentInChildren);
				unit.m_AnimationComponent.m_animators[0].transform.GetOrAddComponent<RootMotionRedirect>();
			}
			else if (componentInChildren == null && int.Parse(array[1]) == 1 && unit.m_AnimationComponent.m_animators.Length != 0)
			{
				componentInChildren = unit.m_AnimationComponent.m_animators[0].transform.GetOrAddComponent<RootMotionRedirect>();
				componentInChildren.m_animator = unit.m_AnimationComponent.m_animators[0];
				componentInChildren.m_UnitController = unit;
			}
		}
	}

	public void HidePaoPaoDialog()
	{
		Singleton<NpcBubbleChatRegulator>.Instance.m_CanShowBubble = false;
	}

	public void ShowPaoPaoDialog()
	{
		Singleton<NpcBubbleChatRegulator>.Instance.m_CanShowBubble = true;
	}

	public void ShowBlackScreen()
	{
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText(1.5f, "", 0.25f);
	}

	public void ShowBlackScreenNew()
	{
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen();
	}

	public void LoadAnimationModel()
	{
		playableDirector.Pause();
		bool flag = false;
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (!(output.sourceObject is AnimationTrackEx))
			{
				continue;
			}
			AnimationTrackEx animationTrackEx = output.sourceObject as AnimationTrackEx;
			if (string.IsNullOrEmpty(animationTrackEx.CreateNpcId) || !int.TryParse(animationTrackEx.CreateNpcId, out var result))
			{
				continue;
			}
			NpcPrototype infoById = NpcPrototype.GetInfoById(result);
			NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
			if (infoById != null && npcPrototypeBase != null && (!_CreatedNpcModel.TryGetValue(result, out var value) || !(value != null)))
			{
				GameObject gameObject = new GameObject("TimelineModel_" + result);
				gameObject.transform.SetParent(base.transform);
				gameObject.transform.position = Vector3.zero;
				_CreatedNpcModel[result] = gameObject;
				MeshComponent orAddComponent = gameObject.GetOrAddComponent<MeshComponent>();
				gameObject.GetOrAddComponent<FashionComponent>();
				orAddComponent.LoadMesh((uint)npcPrototypeBase.modelid);
				orAddComponent.LoadHead((uint)NpcPrototypeBase.GetHead(npcPrototypeBase.id));
				orAddComponent.LoadHair((uint)NpcPrototypeBase.GetHair(npcPrototypeBase.id));
				if (animationTrackEx.CustomNpcWeaponId > 0)
				{
					orAddComponent.LoadWeapon((uint)animationTrackEx.CustomNpcWeaponId);
				}
				else
				{
					orAddComponent.LoadWeapon((uint)NpcPrototypeBase.GetWeapon(npcPrototypeBase.id));
				}
				flag = true;
			}
		}
		if (flag)
		{
			StartCoroutine(WaitLoadToPlay());
		}
		else
		{
			playableDirector.Resume();
		}
	}

	private IEnumerator WaitLoadToPlay()
	{
		bool flag;
		do
		{
			yield return new WaitForEndOfFrame();
			flag = true;
			foreach (KeyValuePair<int, GameObject> item in _CreatedNpcModel)
			{
				FashionComponent fashionComponent = item.Value?.GetComponent<FashionComponent>();
				if (!(fashionComponent == null) && fashionComponent.IsLoading())
				{
					flag = false;
					break;
				}
			}
		}
		while (!flag);
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack animationTrack)
			{
				string[] array = animationTrack.name.Split("|");
				if (array.Length > 1)
				{
					if (!int.TryParse(array[1], out var result))
					{
						continue;
					}
					string value = array[2];
					AnimationTrackExBodyType animationTrackExBodyType = (AnimationTrackExBodyType)Enum.Parse(typeof(AnimationTrackExBodyType), value);
					if (_CreatedNpcModel.TryGetValue(result, out var value2) && value2.TryGetComponent<FashionComponent>(out var component))
					{
						GameObject gameObject = null;
						switch (animationTrackExBodyType)
						{
						case AnimationTrackExBodyType.Head:
							gameObject = component.GetPartGameObject(FashionPartType.FashionPartType_Head);
							break;
						case AnimationTrackExBodyType.Hair:
							gameObject = component.GetPartGameObject(FashionPartType.FashionPartType_Hair);
							break;
						case AnimationTrackExBodyType.Body:
							gameObject = component.GetPartGameObject(FashionPartType.FashionPartType_Body);
							break;
						case AnimationTrackExBodyType.FullBody:
							gameObject = component.GetPartGameObject(FashionPartType.FashionPartType_Body);
							break;
						case AnimationTrackExBodyType.Root:
							gameObject = value2;
							gameObject.GetOrAddComponent<Animator>();
							break;
						}
						if (gameObject != null)
						{
							if (!gameObject.TryGetComponent<Animator>(out var component2))
							{
								component2 = gameObject.GetComponentInChildren<Animator>();
							}
							if (component2 != null)
							{
								component2.runtimeAnimatorController = null;
								playableDirector.SetGenericBinding(output.sourceObject, component2);
							}
						}
					}
				}
			}
			if (!(output.sourceObject is AnimationTrackEx))
			{
				continue;
			}
			AnimationTrackEx animationTrackEx = output.sourceObject as AnimationTrackEx;
			if (string.IsNullOrEmpty(animationTrackEx.CreateNpcId) || !int.TryParse(animationTrackEx.CreateNpcId, out var result2) || !_CreatedNpcModel.TryGetValue(result2, out var value3) || !value3.TryGetComponent<FashionComponent>(out var component3))
			{
				continue;
			}
			GameObject gameObject2 = null;
			switch (animationTrackEx.BodyType)
			{
			case AnimationTrackExBodyType.Head:
				gameObject2 = component3.GetPartGameObject(FashionPartType.FashionPartType_Head);
				break;
			case AnimationTrackExBodyType.Hair:
				gameObject2 = component3.GetPartGameObject(FashionPartType.FashionPartType_Hair);
				break;
			case AnimationTrackExBodyType.Body:
				gameObject2 = component3.GetPartGameObject(FashionPartType.FashionPartType_Body);
				break;
			case AnimationTrackExBodyType.FullBody:
				gameObject2 = component3.GetPartGameObject(FashionPartType.FashionPartType_Body);
				break;
			}
			if (gameObject2 != null)
			{
				if (!gameObject2.TryGetComponent<Animator>(out var component4))
				{
					component4 = gameObject2.GetComponentInChildren<Animator>();
				}
				if (component4 != null)
				{
					component4.runtimeAnimatorController = null;
					playableDirector.SetGenericBinding(output.sourceObject, component4);
				}
			}
		}
		playableDirector.Resume();
	}

	public void ShowPlayerFlyTrail()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_PlayerStateComponent.PlayTrail();
		}
	}

	public void HidePlayerFlyTrail()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_PlayerStateComponent.RemoveTrail();
		}
	}

	public void SetGameObjectToPlayerController(string objName)
	{
		if (PlayerController.Instance != null)
		{
			Transform transform = base.transform.FindChildCustom<Transform>(objName);
			if (transform != null)
			{
				_ = transform.localPosition;
				_ = transform.localRotation;
				transform.SetParent(PlayerController.Instance.transform, worldPositionStays: false);
			}
		}
	}

	public void ShowPlayerAfterImage(string matPath)
	{
		if (PlayerController.Instance != null)
		{
			if (!string.IsNullOrEmpty(matPath))
			{
				Material loadMat = Resources.Load<Material>(matPath);
				m_OldMat = PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat;
				PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat = loadMat;
			}
			PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = true;
		}
	}

	public void HidePlayerAfterImage()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = false;
			if (m_OldMat != null)
			{
				PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat = m_OldMat;
				m_OldMat = null;
			}
		}
	}

	public void SetLoginTMLFinished(string istrue)
	{
		WorldManager.Instance.m_bEnteredMap = false;
		MySceneManager.Instance.loadRangeBigExtra = 0;
		if (istrue.Equals("0"))
		{
			InstantiateViewNew.m_IsNewLoginTMLFinished = false;
		}
		else if (istrue.Equals("1"))
		{
			InstantiateViewNew.m_IsNewLoginTMLFinished = true;
		}
	}

	public void CreateOrRemoveVirtualCameraAgent(string istrue)
	{
		if (istrue.Equals("0"))
		{
			if (CameraControllerNew.Instance != null)
			{
				CameraControllerNew.Instance.CreateVirtualCameraAgent();
			}
		}
		else if (istrue.Equals("1") && CameraControllerNew.Instance != null)
		{
			CameraControllerNew.Instance.RemoveVirtualCameraAgent();
		}
	}

	public void SetVirtualCameraAgentPriority(string priority)
	{
		if (CameraControllerNew.Instance != null && int.TryParse(priority, out var result))
		{
			CameraControllerNew.Instance.SetVirtualCameraAgentPriority(result);
		}
	}

	public void PlayMusic(string param)
	{
		AudioController.PlayMusic(param);
	}

	public void PlayBtnSound(string param)
	{
		AudioController.PlayBtn(param);
	}

	public void PauseMusic()
	{
		AudioController.PauseMusic();
	}

	public void ResumeMusic()
	{
		AudioController.ResumeMusic();
	}

	public void HideMainDirectionalLight()
	{
		if (dlTemp == null)
		{
			dlTemp = GameObject.Find("Directional Light");
		}
		if (dlTemp1 == null)
		{
			dlTemp1 = GameObject.Find("TodParent");
		}
		dlTemp.SetActivate(active: false);
		dlTemp1.SetActivate(active: false);
	}

	public void ShowMainDirectionalLight()
	{
		if (dlTemp == null)
		{
			dlTemp = GameObject.Find("Directional Light");
		}
		if (dlTemp1 == null)
		{
			dlTemp1 = GameObject.Find("TodParent");
		}
		dlTemp.SetActivate(active: true);
		dlTemp1.SetActivate(active: true);
	}

	public void NpcAddItems(string param)
	{
		string[] array = param.Split("&");
		if (array.Length < 2 || !int.TryParse(array[0], out var result))
		{
			return;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(result) as NpcEntity;
		string[] array2 = array[1].Split(";");
		if (npcEntity == null || array2.Length == 0)
		{
			return;
		}
		string[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			string[] array4 = array3[i].Split("|");
			if (array4 != null && array4.Length >= 2 && int.TryParse(array4[0], out var result2) && int.TryParse(array4[1], out var result3))
			{
				npcEntity.m_itemStorage?.CreateAndAddByItemId(result2, result3);
			}
		}
	}

	public void OpenFaceView(string param)
	{
		FaceSetView faceSetView = MainUILayer.Instance.FindOrElsePushForm(FormType.FaceSetView, "FaceSetView") as FaceSetView;
		if (faceSetView != null)
		{
			faceSetView.SetName = true;
			faceSetView.Show();
			faceSetView.onClose = delegate
			{
				MonoSingleton<TimelineManager>.Instance.ResumeTimeLine(param);
				ReBindPlayerController();
			};
		}
		MonoSingleton<TimelineManager>.Instance.PauseTimeLine(param);
	}

	public void OpenJingMaiYinDao()
	{
		if (!AppGame.Instance.UseNewJingMaiSystem)
		{
			LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
			if (learnViewNew != null)
			{
				learnViewNew.m_jingmaiGraphView.yindaoView.SetActivate(active: true);
				learnViewNew.OnClickJingMai();
				base.gameObject.SetActive(value: false);
				learnViewNew.m_jingmaiGraphView.OpenYinDao();
			}
			else
			{
				learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
				learnViewNew.m_jingmaiGraphView.yindaoView.SetActivate(active: true);
				learnViewNew.OnClickJingMai();
				base.gameObject.SetActive(value: false);
				learnViewNew.m_jingmaiGraphView.OpenYinDao();
			}
		}
	}

	public void ShowOrHideMainView(string param)
	{
		if (param.Equals("0"))
		{
			if (MainView.instance != null)
			{
				MainView.instance.ShowAll();
			}
		}
		else if (param.Equals("1") && MainView.instance != null)
		{
			MainView.instance.HideAll();
		}
	}
}
