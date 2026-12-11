using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SweetPotato;

public class LoadingView : Form
{
	public enum ELoadingState
	{
		e_LoadingNone,
		e_LoadingWaitSceneRemove,
		e_LoadingSceneInit,
		e_LoadingSceneLoadAssetBundle,
		e_LoadingSceneLoadScene,
		e_LoadingCreateWorld,
		e_LoadingSceneFinished,
		e_LoadingSubSceneFinished,
		e_LoadingSubSceneFinishedPost
	}

	private static LoadingView instance;

	public Slider LoadProgress;

	public TextMeshProUGUI textProgress;

	public TextMeshProUGUI textTip;

	private float m_basePrecent;

	private string[] _stringText;

	public RawImage rawImage;

	public Image image;

	public Transform circle;

	public Transform toggroup;

	public Transform des;

	private ELoadingState _LoadingState;

	private List<LoadingItemProto> selecteditemProtos = new List<LoadingItemProto>();

	private LoadingItemProto selectedLoadingItem;

	private int switchLoadingItemCounter;

	private float m_CreateWorldStartTime;

	private float m_SceneFinishedStartTime;

	private float m_SubScenePostStartTime;

	public static bool m_LoadTeleport;

	private float m_TeleportLoadingNoneTime;

	private bool m_IsTeleportLoadOvertime;

	public float targetProgress;

	public float curProgress;

	private float m_loadSpeed = 0.33f;

	private float m_InitWaitTime = 0.3f;

	private float t;

	private float m_WaitLoadingCount;

	public static LoadingView Instance => instance;

	public ELoadingState m_LoadingState
	{
		get
		{
			return _LoadingState;
		}
		set
		{
			_LoadingState = value;
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LOADING;
	}

	protected override void Awake()
	{
		instance = this;
	}

	protected void OnDestroy()
	{
		instance = null;
	}

	public void SetProgress(float _gress)
	{
		targetProgress = _gress;
	}

	protected override void Start()
	{
		m_loadSpeed = 0.33f;
		base.Start();
	}

	protected override void OnClose()
	{
		rawImage.texture = null;
		WorldManager.Instance.UnloadUnusedAssets();
		SceneManager.sceneLoaded -= LoadFinishedScene;
		WorldManager.Instance.LoadPost2();
	}

	protected override void OnOpen()
	{
		base.Awake();
		m_InitWaitTime = 0.3f;
		base.gameObject.GetComponent<Canvas>().sortingOrder = 1000;
		SetProgress(0f);
		textProgress.SetLocalText($"0%");
		SceneManager.sceneLoaded += LoadFinishedScene;
		List<LoadingItemProto> list = LoadingItemProto.mTemplateList.Values.ToList();
		if (list.Count > 0)
		{
			selecteditemProtos.Clear();
			for (int i = 0; i < 7; i++)
			{
				int index = Random.Range(0, list.Count);
				LoadingItemProto selecteditem = list[index];
				selecteditemProtos.Add(selecteditem);
				list.Remove(selecteditem);
				toggroup.GetChild(i).GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool ison)
				{
					if (ison)
					{
						SelectLoadingItem(selecteditem);
					}
				});
			}
			SelectLoadingItem(selecteditemProtos[selecteditemProtos.Count / 2]);
		}
		if (AppGame.Instance != null)
		{
			AppGame.Instance.m_LoadSceneFinished = false;
		}
		m_LoadingState = ELoadingState.e_LoadingNone;
		LoadProgress.value = 0f;
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			AudioController.StopAll();
		}
		textTip.SetLocalText(string.Format(LocalString.hint2));
		m_TeleportLoadingNoneTime = 0f;
	}

	private void SelectLoadingItem(LoadingItemProto selectitem)
	{
		string text = "Texture/load/" + selectitem.picture;
		Texture texture = Resources.Load(text, typeof(Texture)) as Texture;
		if (texture != null)
		{
			rawImage.texture = texture;
		}
		if (image != null)
		{
			Sprite sprite = ResourceManager.Instance.GetSprite(text + "_txt");
			image.SetActivate(sprite != null);
			if (sprite != null)
			{
				image.sprite = sprite;
				image.SetNativeSize();
			}
		}
		des.Find("title").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(selectitem.name));
		string[] array = Stringlang.GetStr(selectitem.des).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			des.Find(i.ToString()).GetComponent<Text>().SetLocalText(array[i]);
		}
		selectedLoadingItem = selectitem;
		int num = 0;
		foreach (LoadingItemProto selecteditemProto in selecteditemProtos)
		{
			if (selectedLoadingItem == selecteditemProto)
			{
				toggroup.GetChild(num).GetComponent<Toggle>().SetIsOnWithoutNotify(value: true);
				break;
			}
			num++;
		}
	}

	public void JumpToNextLoadingItem()
	{
		for (int i = 0; i < selecteditemProtos.Count; i++)
		{
			if (selectedLoadingItem == selecteditemProtos[i])
			{
				if (i == selecteditemProtos.Count - 1)
				{
					SelectLoadingItem(selecteditemProtos[0]);
				}
				else
				{
					SelectLoadingItem(selecteditemProtos[i + 1]);
				}
				break;
			}
		}
	}

	public void JumpToLastLoadingItem()
	{
		for (int i = 0; i < selecteditemProtos.Count; i++)
		{
			if (selectedLoadingItem == selecteditemProtos[i])
			{
				if (i == 0)
				{
					SelectLoadingItem(selecteditemProtos[selecteditemProtos.Count - 1]);
				}
				else
				{
					SelectLoadingItem(selecteditemProtos[i - 1]);
				}
				break;
			}
		}
	}

	private void BeginLoad()
	{
		m_basePrecent = 0f;
		SetProgress(m_basePrecent);
		m_LoadingState = ELoadingState.e_LoadingNone;
		DebugManager.ExDebugLog("e_LoadingNone " + Time.time);
	}

	public IEnumerator LoadScene(int index)
	{
		float diagT0 = Time.realtimeSinceStartup;
		yield return MySceneManager.Instance.CheckSceneResources();
		Debuger.DiagFormat("LoadScene CheckSceneResources cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
		float diagT1 = Time.realtimeSinceStartup;
		if (index == 2)
		{
			string text = (MoveComponent.USECUSTOMNAVMESH ? "art_6_world_NoNavMesh" : "art_6_world");
			if (SceneManager.GetActiveScene().name == text)
			{
				m_LoadingState = ELoadingState.e_LoadingSceneLoadScene;
				yield break;
			}
			MySceneManager.Instance.Clear();
			AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(text);
			while (!asyncOperation.isDone)
			{
				yield return null;
			}
		}
		else
		{
			AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(index);
			while (!asyncOperation.isDone)
			{
				yield return null;
			}
		}
		Debuger.DiagFormat("LoadScene AsyncLoad cost {0}ms", (Time.realtimeSinceStartup - diagT1) * 1000f);
		m_LoadingState = ELoadingState.e_LoadingSceneLoadScene;
	}

	private void LoadFinishedScene(Scene scene, LoadSceneMode mode)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.m_LoadSceneFinished = true;
			WorldManager.Instance.SetSceneState(scene);
			_ = MoveComponent.USECUSTOMNAVMESH;
		}
	}

	protected override void Update()
	{
		if (m_InitWaitTime > 0f)
		{
			m_InitWaitTime -= Time.deltaTime;
			return;
		}
		if (m_LoadTeleport)
		{
			UpdateTeleport();
		}
		else
		{
			UpdateLoading();
		}
		if ((double)curProgress > 0.5 && (double)curProgress < 0.6)
		{
			t += Time.deltaTime;
			if (t >= 1f)
			{
				t -= 1f;
				if (Debuger.EnableLog)
				{
					Debuger.Log("curProgress:" + curProgress + m_LoadingState);
				}
				if (m_LoadingState == ELoadingState.e_LoadingSceneFinished && Debuger.EnableLog)
				{
					Debuger.Log("m_LoadingState:" + m_LoadingState.ToString() + MySceneManager.Instance.m_SceneLoadingCountAll);
				}
			}
		}
		if ((double)curProgress < 0.99 && curProgress < targetProgress)
		{
			curProgress += m_loadSpeed * Time.deltaTime;
			LoadProgress.value = curProgress;
		}
		if (!IsClosed())
		{
			textProgress.SetLocalText($"{(int)(LoadProgress.value * 100f)}%");
		}
		else if (SingletonMonoBehaviour<AudioController>.Instance != null)
		{
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume = (float)GameSaving.Instance.m_soundVolume;
			AudioController.StopAll(mbIncludeMusic: false);
		}
		foreach (KeyValuePair<int, LoadingTips> mTemplate in LoadingTips.mTemplateList)
		{
			if ((int)(LoadProgress.value * 100f) % mTemplate.Value.rate < 2)
			{
				textTip.GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(mTemplate.Value.des));
			}
		}
	}

	public void UpdateTeleport()
	{
		if (m_LoadingState == ELoadingState.e_LoadingNone)
		{
			WorldManager.Instance.m_bLoadingScene = true;
			SetProgress(0f);
			m_LoadingState = ELoadingState.e_LoadingWaitSceneRemove;
		}
		else if (m_LoadingState == ELoadingState.e_LoadingWaitSceneRemove)
		{
			if (MySceneManager.Instance.IsLoading())
			{
				m_LoadingState = ELoadingState.e_LoadingSceneFinished;
				return;
			}
			m_TeleportLoadingNoneTime += Time.deltaTime;
			if (m_TeleportLoadingNoneTime >= 2f)
			{
				m_LoadingState = ELoadingState.e_LoadingSceneFinished;
				m_IsTeleportLoadOvertime = true;
				if (Debuger.EnableLog)
				{
					Debuger.LogError("m_TeleportLoadingNoneTime >= 2");
				}
			}
		}
		else if (m_LoadingState == ELoadingState.e_LoadingSceneFinished)
		{
			if (MySceneManager.Instance.m_SceneLoadingCount == 0)
			{
				m_LoadingState = ELoadingState.e_LoadingSubSceneFinished;
				SetProgress(1f);
			}
			else
			{
				float progress = 1f - (float)MySceneManager.Instance.m_SceneLoadingCount / (float)MySceneManager.Instance.m_SceneLoadingCountAll;
				SetProgress(progress);
			}
		}
		else if (m_LoadingState == ELoadingState.e_LoadingSubSceneFinished && curProgress > 0.99f)
		{
			WorldManager.Instance.m_bLoadingScene = false;
			if (m_IsTeleportLoadOvertime)
			{
				WorldManager.Instance?.LoadSceneState();
				m_IsTeleportLoadOvertime = false;
			}
			if (!Form.SafeClose(FormType.FORM_TYPE_LOADING))
			{
				Close();
			}
		}
	}

	private IEnumerator WaitSetProgress()
	{
		while ((double)curProgress < 0.99)
		{
			if (curProgress < targetProgress)
			{
				curProgress += m_loadSpeed * Time.deltaTime;
				LoadProgress.value = curProgress;
			}
			yield return new WaitForEndOfFrame();
		}
	}

	private void UpdateLoading()
	{
		circle?.Rotate(new Vector3(0f, 0f, 2f));
		switchLoadingItemCounter++;
		if (switchLoadingItemCounter % 200 == 0)
		{
			switchLoadingItemCounter = 0;
			JumpToNextLoadingItem();
		}
		float num = 0f;
		switch (m_LoadingState)
		{
		case ELoadingState.e_LoadingNone:
			if (AppGame.Instance != null)
			{
				AppGame.Instance.InitGame();
			}
			m_basePrecent += 0.1f;
			SetProgress(m_basePrecent);
			m_LoadingState = ELoadingState.e_LoadingSceneInit;
			DebugManager.ExDebugLog("e_LoadingSceneInit " + Time.time);
			break;
		case ELoadingState.e_LoadingSceneInit:
			if (WorldManager.Instance.m_CurMapinfo.type == 3)
			{
				MapInfo mapInfo = (from e in MapInfo.mTemplateList
					where e.Value.type == 1
					select e.Value).FirstOrDefault();
				MySceneManager.Instance.m_CustomTargetPos = new Vector3(1161f, 419f, 1754f);
				m_LoadingState = ELoadingState.e_LoadingSceneLoadAssetBundle;
				AppGame.Instance.StartCoroutine(LoadScene(mapInfo.SceneNameid));
			}
			else
			{
				m_LoadingState = ELoadingState.e_LoadingSceneLoadAssetBundle;
				AppGame.Instance.StartCoroutine(LoadScene(WorldManager.Instance.m_CurMapinfo.SceneNameid));
			}
			WorldManager.Instance.LoadMapTexture(ResoureNode.GetResoureNodeById(WorldManager.Instance.m_CurMapinfo.SceneNameid)._path);
			break;
		case ELoadingState.e_LoadingSceneLoadAssetBundle:
			m_basePrecent = 0.2f;
			SetProgress(m_basePrecent);
			break;
		case ELoadingState.e_LoadingSceneLoadScene:
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (Debuger.EnableLog)
			{
				Debuger.Log("InitSound start");
			}
			TestManagedHeap.printMemory();
			AppGame.Instance.InitSound();
			stopwatch.Stop();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("InitSound end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
			stopwatch.Start();
			LoadComplete.LoadSceneComplete();
			stopwatch.Stop();
			Debuger.DiagFormat("ELoadingState.e_LoadingSceneLoadScene LoadSceneComplete  cost {0} ms", stopwatch.ElapsedMilliseconds);
			m_LoadingState = ELoadingState.e_LoadingCreateWorld;
			m_CreateWorldStartTime = Time.realtimeSinceStartup;
			m_basePrecent = 0.3f;
			break;
		}
		case ELoadingState.e_LoadingCreateWorld:
		{
			_ = WorldManager.Instance.m_Dir.Count;
			bool flag = true;
			bool hasPlayer = PlayerController.Instance != null;
			Vector3 playerPos = hasPlayer ? PlayerController.Instance.transform.position : Vector3.zero;
			foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
			{
				if ((bool)(item.Value as NpcController) && item.Value.m_MeshComponent.m_isShowMesh && !item.Value.m_MeshComponent.IsLoadComplete() && item.Value.m_MeshComponent.m_eLoadMeshStep != MeshComponent.LoadState.Un_Load)
				{
					if (hasPlayer && (item.Value.transform.position - playerPos).sqrMagnitude > 10000f)
					{
						continue;
					}
					flag = false;
				}
			}
			if (flag)
			{
				num = 0.1f + m_basePrecent;
			}
			SetProgress(num);
			if (num >= 0.4f)
			{
				WorldManager.Instance.m_bLoadingSceneMain = false;
				m_basePrecent = 0.4f;
				MySceneManager.Instance.Update();
				Debuger.DiagFormat("e_LoadingCreateWorld cost {0}ms", (Time.realtimeSinceStartup - m_CreateWorldStartTime) * 1000f);
				m_LoadingState = ELoadingState.e_LoadingSceneFinished;
				m_SceneFinishedStartTime = Time.realtimeSinceStartup;
				Debuger.DiagFormat("e_LoadingSceneFinished{0}", Time.time);
			}
			break;
		}
		case ELoadingState.e_LoadingSceneFinished:
			if (!MySceneManager.Instance.IsLoading())
			{
				Debuger.DiagFormat("e_LoadingSceneFinished cost {0}ms", (Time.realtimeSinceStartup - m_SceneFinishedStartTime) * 1000f);
				SetProgress(0.9f);
				m_LoadingState = ELoadingState.e_LoadingSubSceneFinished;
				if (AppGame.Instance.m_bNewGameLoad)
				{
					AutomatScriptManager.Instance.ExeScript(Tools.INIT_SRIPT, null, AutomatScript.ScriptType.ST_TRIGGER);
					Singleton<SectSystem>.Instance.ModifySectMember(0, WorldManager.Instance.m_PlayerEntity);
					RelationShipManager.Instance.InitNpcDefalutHaoGanToPlayer();
					Singleton<SectSystem>.Instance.AddSectMemberToSectSystemWhenFirstGame();
					Singleton<NpcBubbleChatRegulator>.Instance.ClearBubble();
					AppGame.Instance.m_bNewGameLoad = false;
				}
				if (Debuger.EnableLog)
				{
					Debuger.Log("e_LoadingSubSceneFinished");
				}
			}
			else
			{
				float progress = 0.9f - (float)MySceneManager.Instance.m_SceneLoadingCount / (float)MySceneManager.Instance.m_SceneLoadingCountAll * 0.5f;
				SetProgress(progress);
			}
			break;
		case ELoadingState.e_LoadingSubSceneFinished:
			WorldManager.Instance.UnloadUnusedAssets();
			RefreshManager.Instance.UpdateReal();
			m_WaitLoadingCount = 0f;
			m_SubScenePostStartTime = Time.realtimeSinceStartup;
			m_LoadingState = ELoadingState.e_LoadingSubSceneFinishedPost;
			if (Debuger.EnableLog)
			{
				Debuger.Log("e_LoadingSubSceneFinishedPost");
			}
			break;
		case ELoadingState.e_LoadingSubSceneFinishedPost:
		{
			if (GameSaving.Instance.IsLoadingData)
			{
				break;
			}
			if (ResourceManager.loadingCount > 0 && m_WaitLoadingCount < 10f)
			{
				m_WaitLoadingCount += Time.deltaTime;
				float num2 = 0.9f + m_WaitLoadingCount;
				if (num2 > 1f)
				{
					num2 = 1f;
				}
				SetProgress(num2);
				break;
			}
			MainView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView;
			obj?.RefreshQuest();
			obj?.CheckSkillsCoolDown();
			Debuger.DiagFormat("LoadingPost cost {0}ms loadingCount={1} wait={2}s", (Time.realtimeSinceStartup - m_SubScenePostStartTime) * 1000f, ResourceManager.loadingCount, m_WaitLoadingCount);
			// Custom: Floyd 寻路数据延迟到进游戏时加载（登录界面不需要，省约 1 秒启动时间）
			if (WorldManager.Instance.m_PlayerEntity != null && !FloydManager.s_Loaded)
			{
				Singleton<FloydManager>.Instance.Load();
			}
			WorldManager.Instance.m_bLoadingScene = false;
			if (!Form.SafeClose(FormType.FORM_TYPE_LOADING))
			{
				Close();
			}
			break;
		}
		case ELoadingState.e_LoadingWaitSceneRemove:
			break;
		}
	}
}
