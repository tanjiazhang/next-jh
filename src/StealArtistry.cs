using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StealArtistry : MonoBehaviour
{
	public Button btnKeep;

	public GameObject goGame;

	public Slider sldGame;

	public Slider sldBG;

	public GameObject goSchedule;

	public Image imgSchedule1;

	public Image imgSchedule2;

	private float gameSpeed = 0.2f;

	private float bgSpeed = 0.15f;

	private int signValue = 1;

	private float signTimer;

	private float keepTimer;

	private int scheduleValue;

	private float waitOpenTimer;

	private int speed = 1;

	public TextMeshProUGUI txt_speed;

	private float _stealTimer;

	private bool IsWaiting;

	public Action ontealStart;

	public Action onCloseView;

	public Action<bool> onStealComplete;

	public Action<float> onStealStateChangeToSlider;

	private bool isMouseDown;

	public Image img_CountDown;

	public Sprite[] sp_CountDown;

	public float gameWaitTime;

	public bool IsStealing { get; set; }

	private void Awake()
	{
		goGame.SetActivate(active: false);
		img_CountDown.SetActivate(active: false);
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
	}

	private void Start()
	{
		StartStealing();
	}

	private void Update()
	{
		OnWaitOpenGame();
		Ontealing();
	}

	private void Ontealing()
	{
		if (!IsStealing || sldGame == null || sldBG == null)
		{
			return;
		}
		_stealTimer += Time.deltaTime;
		sldGame.value -= gameSpeed * Time.deltaTime;
		if (_stealTimer >= signTimer)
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
			OnSetGameValue(gameSpeed * Time.deltaTime * 3f);
		}
		if ((WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.Fish.WasPerformedThisFrame()) || WorldManager.Instance.m_PlayerInputAction.UI.Fish.WasPressedThisFrame() || WorldManager.Instance.m_PlayerInputAction.UI.Fish.IsPressed())
		{
			OnSetGameValue(gameSpeed * Time.deltaTime * 3f);
		}
		if (_stealTimer > keepTimer)
		{
			keepTimer += 0.1f;
			float num = (AppGame.Instance.m_MobileTest ? 0.125f : 0.1f);
			if (sldGame.value > sldBG.value + num || sldGame.value < sldBG.value - num)
			{
				AddScheduleValue(-1);
			}
			else
			{
				AddScheduleValue(speed);
			}
		}
	}

	public void SetSpeed(int speed)
	{
		this.speed = speed;
	}

	private void StartStealing()
	{
		if (!IsStealing)
		{
			(FormManager.Instance.Find("StealView") as StealView).m_DisableEscClose = true;
			ResetTimer();
			InitializeValue();
			OnCloseGame();
			IsWaiting = true;
			img_CountDown.gameObject.SetActivate(active: true);
			goGame.SetActivate(active: true);
			AddScheduleValue(0);
		}
	}

	private void OnWaitOpenGame()
	{
		if (!IsWaiting)
		{
			return;
		}
		waitOpenTimer += Time.deltaTime * 3f;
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
		IsStealing = true;
		img_CountDown.gameObject.SetActivate(active: false);
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("crouch", "idle", 0.3f);
	}

	public void OnCloseGame()
	{
		if (!IsStealing)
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
			IsStealing = false;
			OnComplelte(scheduleValue >= 100);
		}
	}

	public void OnComplelte(bool success)
	{
		StealView stealView = FormManager.Instance.Find("StealView") as StealView;
		if (stealView != null)
		{
			stealView.m_DisableEscClose = false;
		}
		PlayerController.Instance.m_AnimationComponent.PlayAnim("idle");
		OnCloseGame();
		onStealComplete?.Invoke(success);
	}

	public void ResetTimer()
	{
		_stealTimer = 0f;
	}
}
