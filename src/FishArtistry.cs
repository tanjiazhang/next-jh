using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishArtistry : MonoBehaviour
{
	public enum FishState
	{
		None,
		YuComing,
		YuYouDang,
		Hooked,
		TiQianShouGan,
		KeYiShouGan,
		MeiYu,
		YouYu,
		Null
	}

	private static FishArtistry instance;

	public FishLootItemShow m_fishLootItemShow;

	public Button btn_Details;

	public Button btnCast;

	public Button btnDisCast;

	public Button btnLeave;

	public Button btnUp;

	public Button btnDown;

	public Image imgCount;

	public TextMeshProUGUI textCount;

	public Button btnKeep;

	public GameObject goGame;

	public Slider sldGame;

	public Slider sldBG;

	public GameObject goSchedule;

	public Image imgSchedule1;

	public Image imgSchedule2;

	public GameObject goSelectPannel;

	private Item rod;

	private Item baits;

	private Item lastrod;

	private Item lastbaits;

	public float spaceRatio = 3f;

	public float reinRatio = 3f;

	public float keepRatio = 10f;

	public int baitsCount = 1;

	private float gameSpeed = 0.2f;

	private float bgSpeed = 0.15f;

	private int signValue = 1;

	private float signTimer;

	private float keepTimer;

	private int scheduleValue;

	private float waitOpenTimer;

	private int waitCountDown;

	public TextMeshProUGUI txt_baits;

	public TextMeshProUGUI txt_speed;

	private long fishPoint;

	private float _fishTimer;

	private bool IsWaiting;

	public List<UIItemData> FishList = new List<UIItemData>(10);

	public XYindao xYindao;

	private long fishGroupID;

	public Action onFishStart;

	public Action onCloseView;

	public Action<List<UIItemData>> onFishComplete;

	public Action<float> onFishStateChangeToSlider;

	public Action<FishState> onFishStateChangeToText;

	private bool isMouseDown;

	public Image img_CountDown;

	public Sprite[] sp_CountDown;

	public float gameWaitTime;

	private static List<AnswerConditions> StaticAnswerCondition;

	public static FishArtistry Instance => instance;

	public long FishPoint
	{
		set
		{
			fishPoint = value;
			if (NpcPrototype.mTemplateList.ContainsKey(fishPoint))
			{
				List<long> list = NpcPrototype.GetlootGroupIds(fishPoint);
				fishGroupID = list[0];
			}
		}
	}

	private bool Success { get; set; }

	public bool IsFishing { get; set; }

	public UIItemData Bait { get; set; }

	public UIItemData Fish { get; set; }

	private void Awake()
	{
		instance = this;
		if (btn_Details != null)
		{
			btn_Details.onClick.AddListener(delegate
			{
				m_fishLootItemShow.SetActivate(!m_fishLootItemShow.gameObject.activeSelf);
			});
		}
		if (AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet orAddComponent = btnKeep.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseDown = delegate
			{
				isMouseDown = true;
			};
			orAddComponent.On_MouseUp = delegate
			{
				isMouseDown = false;
			};
		}
		btnCast.onClick.AddListener(StartFishing);
		btnLeave.onClick.AddListener(OnLeaveBtnClick);
		btnUp.onClick.AddListener(OnAddBaitsCount);
		btnDown.onClick.AddListener(OnReduceBaitsCount);
		goGame.SetActivate(active: false);
		img_CountDown.SetActivate(active: false);
		xYindao.OnNextYindao();
		if (xYindao.yindao)
		{
			(FormManager.Instance.Find("FishAndPlantView") as FishAndPlantView).m_DisableEscClose = true;
		}
	}

	public void RefreshTitle()
	{
		rod = MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item;
		baits = MonoSingleton<PropSlotUIKit>.Instance.Props[0].Item;
		if (baits != null)
		{
			txt_speed.SetLocalText($"{LocalString.ratebonus}<color=#ecc36c>{baits.Proto_NOS().miscvalue2}%</color>");
		}
		if (rod != null)
		{
			txt_baits.SetLocalText($"{LocalString.maxrod}<color=#ecc36c>{rod.Proto_NOS().miscvalue2}</color>");
		}
	}

	private void OnReduceBaitsCount()
	{
		rod = MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item;
		baits = MonoSingleton<PropSlotUIKit>.Instance.Props[0].Item;
		if (baits == null)
		{
			Tools.ShowItemUsedPop(LocalString.xianrod);
			return;
		}
		if (baitsCount <= 1)
		{
			Tools.ShowItemUsedPop(LocalString.onerod);
			return;
		}
		baitsCount--;
		OnRefreshBaitsCount();
	}

	private void OnAddBaitsCount()
	{
		rod = MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item;
		baits = MonoSingleton<PropSlotUIKit>.Instance.Props[0].Item;
		if (baits == null)
		{
			Tools.ShowItemUsedPop(LocalString.xianrod);
			return;
		}
		if (baitsCount >= Tools.GetItemMiscvalue2Int(rod.Proto_NOS().miscvalue2))
		{
			Tools.ShowItemUsedPop(LocalString.overmaxrod);
			return;
		}
		if (baitsCount >= baits.Amount_NOS)
		{
			Tools.ShowItemUsedPop(LocalString.nomorerod);
			return;
		}
		baitsCount++;
		OnRefreshBaitsCount();
	}

	private void OnLeaveBtnClick()
	{
		onCloseView?.Invoke();
	}

	private void Update()
	{
		OnWaitOpenGame();
		OnFishing();
	}

	private void OnClickFish()
	{
		if (IsFishing && !(sldGame == null) && !(sldBG == null))
		{
			OnSetGameValue(gameSpeed * Time.deltaTime * keepRatio);
		}
	}

	private void OnFishing()
	{
		if (!IsFishing || sldGame == null || sldBG == null)
		{
			return;
		}
		_fishTimer += Time.deltaTime;
		sldGame.value -= gameSpeed * Time.deltaTime;
		if (_fishTimer >= signTimer)
		{
			signTimer += 1f;
			if ((double)sldBG.value <= 0.3)
			{
				signValue = 1;
			}
			else if ((double)sldBG.value >= 0.7)
			{
				signValue = -1;
			}
			else
			{
				signValue = ((UnityEngine.Random.Range(0, 2) == 1) ? 1 : (-1));
			}
		}
		sldBG.value += (float)signValue * bgSpeed * Time.deltaTime;
		if (Input.GetKey(KeyCode.Space) || isMouseDown)
		{
			OnSetGameValue(gameSpeed * Time.deltaTime * spaceRatio);
		}
		if ((WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.Fish.WasPerformedThisFrame()) || WorldManager.Instance.m_PlayerInputAction.UI.Fish.WasPressedThisFrame() || WorldManager.Instance.m_PlayerInputAction.UI.Fish.IsPressed())
		{
			OnSetGameValue(gameSpeed * Time.deltaTime * reinRatio);
		}
		if (_fishTimer > keepTimer)
		{
			keepTimer += 0.1f;
			float num = (AppGame.Instance.m_MobileTest ? 0.125f : 0.1f);
			if (sldGame.value > sldBG.value + num || sldGame.value < sldBG.value - num)
			{
				AddScheduleValue(-1);
			}
			else if (baits != null)
			{
				AddScheduleValue(1 + Tools.GetItemMiscvalue2Int(baits.Proto_NOS().miscvalue2) / 100);
			}
		}
	}

	private void StartFishing()
	{
		if (xYindao.yindao)
		{
			xYindao.OnNextYindao();
			(FormManager.Instance.Find("FishAndPlantView") as FishAndPlantView).m_DisableEscClose = false;
		}
		if (IsFishing)
		{
			return;
		}
		if (!Tools.IsPlayerVigorEng(3))
		{
			Tools.ShowItemUsedPop(LocalString.nohavejingli);
			return;
		}
		rod = MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item;
		baits = MonoSingleton<PropSlotUIKit>.Instance.Props[0].Item;
		if (baits == null)
		{
			Tools.ShowItemUsedPop(LocalString.xianrod2);
		}
		else if (HasFishRod())
		{
			(FormManager.Instance.Find("FishAndPlantView") as FishAndPlantView).m_DisableEscClose = true;
			AudioController.PlayBtn("system_shuaigan");
			ResetTimer();
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("Chengnan_diaoyu_01", "Chengnan_diaoyu_02", 0.5f);
			PlayerController.Instance.m_MeshComponent.LoadWeapon(3851u);
			InitializeValue();
			OnCloseGame();
			IsWaiting = true;
			img_CountDown.gameObject.SetActivate(active: true);
			goSelectPannel.gameObject.SetActivate(active: false);
			goGame.SetActivate(active: true);
			AddScheduleValue(0);
			lastrod = rod;
			lastbaits = baits;
		}
	}

	private void OnWaitOpenGame()
	{
		if (!IsWaiting)
		{
			return;
		}
		waitOpenTimer += Time.deltaTime;
		if (img_CountDown.gameObject.activeInHierarchy)
		{
			int num = (int)Math.Floor(gameWaitTime - waitOpenTimer);
			if (num < 0)
			{
				num = 0;
			}
			img_CountDown.sprite = sp_CountDown[num];
		}
		if (waitOpenTimer >= gameWaitTime)
		{
			IsWaiting = false;
			OnOpenGame();
		}
	}

	private void OnOpenGame()
	{
		AudioController.PlayBtn("system_diaoyuzhong");
		IsFishing = true;
		img_CountDown.gameObject.SetActivate(active: false);
	}

	public void OnCloseGame()
	{
		if (!IsFishing)
		{
			goGame.SetActivate(active: false);
		}
	}

	private void OnSetGameValue(float value)
	{
		sldGame.value += value;
	}

	private void InitializeValue()
	{
		sldGame.value = 0.5f;
		sldBG.value = 0.5f;
		signTimer = 0f;
		scheduleValue = 25;
		keepTimer = 0f;
		waitOpenTimer = 0f;
		isMouseDown = false;
	}

	private void AddScheduleValue(int value)
	{
		scheduleValue += value;
		imgSchedule1.fillAmount = (float)scheduleValue / 100f;
		imgSchedule2.fillAmount = (float)scheduleValue / 100f;
		if (scheduleValue <= 0 || scheduleValue >= 100)
		{
			IsFishing = false;
			Success = scheduleValue >= 100;
			goSelectPannel.gameObject.SetActivate(active: true);
			OnComplelte();
		}
	}

	private void GetLastItem()
	{
		if (lastrod != null && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(lastrod.m_pProtoId) != null)
		{
			MonoSingleton<PropSlotUIKit>.Instance.Props[1].SetItem(lastrod);
		}
		if (lastbaits != null && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(lastbaits.m_pProtoId) != null)
		{
			MonoSingleton<PropSlotUIKit>.Instance.Props[0].SetItem(lastbaits);
		}
	}

	public void OnRefreshItem()
	{
		lastbaits = null;
		lastrod = null;
	}

	public void OnRefreshBaitsCount(bool isInit = false, bool yugan = false)
	{
		RefreshTitle();
		GetLastItem();
		rod = MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item;
		baits = MonoSingleton<PropSlotUIKit>.Instance.Props[0].Item;
		if (isInit)
		{
			if (yugan)
			{
				baitsCount = ((baits != null) ? 1 : 0);
			}
			else
			{
				baitsCount = Math.Clamp(baits.Amount_NOS, 1, Tools.GetItemMiscvalue2Int(rod.Proto_NOS().miscvalue2));
			}
		}
		if (rod == null)
		{
			baitsCount = 0;
			textCount.SetLocalText($"0/1");
			return;
		}
		if (baits == null)
		{
			baitsCount = 0;
		}
		textCount.SetLocalText($"{baitsCount}/{Tools.GetItemMiscvalue2Int(rod.Proto_NOS().miscvalue2)}");
	}

	private void RevertWeapon()
	{
		(MainUILayer.Instance.FindOrElsePushForm("FishAndPlantView") as FishAndPlantView).RevertWeapon();
	}

	public void OnComplelte()
	{
		FishAndPlantView fishAndPlantView = FormManager.Instance.Find("FishAndPlantView") as FishAndPlantView;
		if (fishAndPlantView != null)
		{
			fishAndPlantView.m_DisableEscClose = false;
		}
		AudioController.PlayBtn("system_shougan");
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("Chengnan_diaoyu_03", "idle", 0.5f);
		Invoke("RevertWeapon", 1.7f);
		OnCloseGame();
		Fish = null;
		if (!Success)
		{
			FishList.Add(Fish);
			onFishComplete?.Invoke(FishList);
			WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(success: false, AttriType.ChuiDiao);
			baitsCount = Math.Clamp(baits.Amount_NOS, 1, Tools.GetItemMiscvalue2Int(rod.Proto_NOS().miscvalue2));
			OnRefreshBaitsCount();
			return;
		}
		FishList.Clear();
		WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(success: true, AttriType.ChuiDiao);
		WorldManager.Instance.m_PlayerEntity.m_DiaoYuCount++;
		Singleton<LivingSystem>.Instance?.ModifyVigor(-3);
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(fishGroupID);
		for (int i = 0; i < baitsCount; i++)
		{
			long randomIDFromLootGroup = Tools.GetRandomIDFromLootGroup(infoByGroupID);
			if (randomIDFromLootGroup > 0)
			{
				Fish = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(randomIDFromLootGroup, 1);
				if (Fish == null)
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, 200);
					Tools.ShowItemUsedPop(LocalString.fish200coin);
				}
				FishList.Add(Fish);
				Fish = null;
			}
		}
		if (WorldManager.Instance.m_PlayerEntity.m_DiaoYuCount == 1)
		{
			Fish = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(14009L, 1);
			FishList.Add(Fish);
			Fish = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(54070L, 1);
			FishList.Add(Fish);
		}
		CheckAddFish1();
		CheckAddFish2();
		if (rod != null)
		{
			DebugManager.ExDebugLogErrorFormat("物品ID：{0},名字：{1},耐久度-1，当前剩余耐久度：{2}", rod.m_pProtoId, rod.Name_NOS, rod.m_Durability);
			if (rod.m_Durability <= 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(rod, baitsCount);
				rod = null;
			}
		}
		onFishComplete?.Invoke(FishList);
		WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnDiaoYuFinished();
		baitsCount = Math.Clamp(baits.Amount_NOS, 1, Tools.GetItemMiscvalue2Int(rod.Proto_NOS().miscvalue2));
		OnRefreshBaitsCount();
		FishList.Clear();
	}

	private static void InitGlobal()
	{
		if (StaticAnswerCondition == null)
		{
			StaticAnswerCondition = new List<AnswerConditions>();
			StaticAnswerCondition.Add(AnswerManager.ParseAnswers("0&24|997047|1", 0));
			StaticAnswerCondition.Add(AnswerManager.ParseAnswers("0&1|1014004|1", 0));
			StaticAnswerCondition.Add(AnswerManager.ParseAnswers("0&24|948228|1", 0));
			StaticAnswerCondition.Add(AnswerManager.ParseAnswers("0&24|948227|1", 0));
		}
	}

	private void CheckAddFish1()
	{
		InitGlobal();
		if (AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[0]) && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(14014L) == null && !AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[1]))
		{
			Fish = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(14014L, 1);
			FishList.Add(Fish);
		}
	}

	private void CheckAddFish2()
	{
		InitGlobal();
		if (AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[2]) && !AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[3]))
		{
			Fish = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(37380L, 1);
			FishList.Add(Fish);
		}
	}

	private void SetBtnState()
	{
		btnCast.interactable = !IsFishing;
		ExUtils.SetUIGray(btnCast.gameObject, IsFishing);
		btnLeave.interactable = !IsFishing;
		ExUtils.SetUIGray(btnLeave.gameObject, IsFishing);
	}

	private bool HasFishRod()
	{
		if (rod == null)
		{
			Tools.ShowItemUsedPop(LocalString.nopole);
		}
		return rod != null;
	}

	public bool RodExist()
	{
		return rod != null;
	}

	public void ResetTimer()
	{
		_fishTimer = 0f;
	}

	public void OnLootItemShow()
	{
		m_fishLootItemShow.OnInit(Loot_items.GetInfoByGroupID(fishGroupID));
	}

	public void Show(bool isShow = true)
	{
		base.gameObject.SetActive(isShow);
	}
}
