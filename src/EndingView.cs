using System.Collections;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EndingView : Form
{
	private enum CLICK_STEP
	{
		STEP_BEGIN,
		SHOW_MASK,
		SHOW_CONTENT,
		STAY_CONTETN,
		SHOW_RESULTANIM,
		SHOW_RESULT,
		SHOW_BLACK,
		GOTO_START
	}

	[SerializeField]
	private RectTransform rtf_Result;

	[SerializeField]
	private CanvasGroup cg_BG;

	[SerializeField]
	private CanvasGroup cg_Black;

	[SerializeField]
	private Image img_ViewPort;

	[SerializeField]
	private Image img_Result;

	[SerializeField]
	private Image img_BG;

	[SerializeField]
	private Image img_BG2;

	[SerializeField]
	private Text txt_Title;

	[SerializeField]
	private Text txt_Content;

	private static readonly float CONTENT_LINE_SPACING_NORMAL = 1.62f;

	private static readonly float CONTENT_LINE_SPACING_MORE = 0.95f;

	private static readonly float CONTENT_DELTA = CONTENT_LINE_SPACING_NORMAL - CONTENT_LINE_SPACING_MORE;

	private static readonly int MIN_LENGTH = 101;

	private static readonly int MAX_LENGTH = MIN_LENGTH * 2;

	private END_TYPE endTy;

	private CLICK_STEP step;

	private float bg_fade_time;

	public float stayTime = 2.5f;

	public float showContentTime = 1.5f;

	private float contentTime;

	private int retid;

	private GameEnd gameEnd;

	private Sprite endSP;

	private Sprite endSP1;

	public GameObject btnRoot;

	public CanvasGroup btnCanvas;

	public Button btn_LoadFile;

	public Button btn_Back;

	public Button btn_Over;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.EndingView);
		MainView.instance?.SetActivate(active: false);
		MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_UNITICON2D)?.SetActivate(active: false);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.EndingView);
		MainView.instance?.SetActivate(active: true);
		MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_UNITICON2D)?.SetActivate(active: true);
	}

	protected override void Awake()
	{
		base.Awake();
		endSP = img_Result.sprite;
		endSP1 = img_BG.sprite;
		btn_LoadFile.onClick.AddListener(LoadFile);
		btn_Back.onClick.AddListener(delegate
		{
			AppGame.Instance.BeginGame();
		});
		btn_Over.onClick.AddListener(delegate
		{
			MainViewSettings.X_Instance?.OnClickGameOver();
		});
		btnRoot.SetActivate(active: false);
		btnCanvas.alpha = 0f;
	}

	protected override void Update()
	{
		if (Input.GetMouseButtonDown(0) && endTy == END_TYPE.ET_FAIL)
		{
			JumpStep();
		}
	}

	public override bool ProcessEscKey()
	{
		return false;
	}

	public void Show(int resultid)
	{
		retid = resultid;
		cg_BG.alpha = 0f;
		img_ViewPort.fillAmount = 0f;
		rtf_Result.localScale = Vector3.zero;
		cg_Black.gameObject.SetActive(value: false);
		gameEnd = GameEnd.GetGameEndById(resultid);
		endTy = (END_TYPE)gameEnd.type;
		if (gameEnd == null)
		{
			DebugManager.ExDebugLogErrorFormat("game_end没有id为{0}的数据", resultid);
			Form.SafeClose(GetFormType());
			AppGame.Instance.BeginGame();
			return;
		}
		if (endTy == END_TYPE.ET_FAIL)
		{
			AutomatScriptManager.Instance.ClearScript();
		}
		AudioController.PlayMusic(gameEnd.bgm);
		txt_Title.text = Stringlang.GetStr(gameEnd.nameId);
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_END, gameEnd.bgPic1.ToString());
		if (iconSprite == null)
		{
			iconSprite = endSP1;
		}
		img_BG.sprite = iconSprite;
		Sprite iconSprite2 = Tools.GetIconSprite(IconType.IT_END, GameEnd.GetGameEndById(1).bgPic2.ToString());
		if (iconSprite2 == null)
		{
			iconSprite2 = endSP;
		}
		img_Result.sprite = iconSprite2;
		if (gameEnd.bgPic2 > 0)
		{
			img_Result.sprite = Tools.GetIconSprite(IconType.IT_END, gameEnd.bgPic2.ToString());
		}
		string text = GameEnd.GetRandomEndDes(resultid);
		if (text.Contains('{'))
		{
			text = string.Format(text, WorldManager.Instance.m_PlayerEntity.m_name);
		}
		float value = CONTENT_LINE_SPACING_NORMAL - CONTENT_DELTA * ((float)(text.Length - MIN_LENGTH) / (float)(MAX_LENGTH - MIN_LENGTH));
		txt_Content.lineSpacing = Mathf.Clamp(value, CONTENT_LINE_SPACING_MORE, CONTENT_LINE_SPACING_NORMAL);
		txt_Content.text = text;
		contentTime = ((endTy == END_TYPE.ET_FAIL) ? showContentTime : (showContentTime * 3f));
		step = CLICK_STEP.STEP_BEGIN;
		switch (endTy)
		{
		case END_TYPE.ET_FAIL:
		{
			if (!(PlayerController.Instance != null))
			{
				break;
			}
			AnimationClip[] animationClips = PlayerController.Instance.m_AnimationComponent.m_animators[0].runtimeAnimatorController.animationClips;
			for (int i = 0; i < animationClips.Length; i++)
			{
				if (string.Equals(animationClips[i].name, "dead"))
				{
					bg_fade_time = animationClips[i].length;
					break;
				}
			}
			break;
		}
		case END_TYPE.ET_WIN:
			WorldManager.Instance.m_CurrentDiffWin = true;
			GameSaving.Instance.gameWin = true;
			if (AppGame.Instance.m_GAME_DIFF == GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU)
			{
				GameSaving.Instance.m_Diff1Complete = true;
				GameSaving.Instance.SaveLocalFile();
			}
			else if (AppGame.Instance.m_GAME_DIFF == GameSaving.GAME_DIFF.GD_WULINXINXIU)
			{
				GameSaving.Instance.m_Diff2Complete = true;
				GameSaving.Instance.SaveLocalFile();
			}
			else if (AppGame.Instance.m_GAME_DIFF == GameSaving.GAME_DIFF.GD_WUDAOZONGSHI)
			{
				GameSaving.Instance.m_Diff3Complete = true;
				GameSaving.Instance.SaveLocalFile();
			}
			else if (AppGame.Instance.m_GAME_DIFF == GameSaving.GAME_DIFF.GD_GAISHIBAZHU)
			{
				GameSaving.Instance.m_Diff4Complete = true;
				GameSaving.Instance.SaveLocalFile();
			}
			else if (AppGame.Instance.m_GAME_DIFF == GameSaving.GAME_DIFF.GD_DUBUTIANXIA)
			{
				GameSaving.Instance.m_Diff5Complete = true;
				GameSaving.Instance.SaveLocalFile();
			}
			bg_fade_time = 1f;
			break;
		}
		StartCoroutine(Stay(1f));
	}

	private void JumpStep()
	{
		StopAllCoroutines();
		step++;
		END_TYPE eND_TYPE = endTy;
		if ((uint)eND_TYPE > 1u)
		{
			return;
		}
		switch (step)
		{
		case CLICK_STEP.SHOW_MASK:
			rtf_Result.gameObject.SetActive(value: false);
			img_ViewPort.gameObject.SetActive(value: false);
			StartCoroutine(FadeBG());
			break;
		case CLICK_STEP.SHOW_CONTENT:
			img_ViewPort.gameObject.SetActive(value: true);
			cg_BG.alpha = 1f;
			StartCoroutine(ShowContent());
			break;
		case CLICK_STEP.STAY_CONTETN:
			img_ViewPort.fillAmount = 1f;
			StartCoroutine(Stay(stayTime));
			break;
		case CLICK_STEP.SHOW_RESULTANIM:
			rtf_Result.localScale = Vector3.zero;
			rtf_Result.gameObject.SetActive(gameEnd.bgPic2 > 0);
			img_ViewPort.gameObject.SetActive(value: false);
			if (gameEnd.bgPic2 > 0)
			{
				StartCoroutine(ResultAnim());
			}
			else
			{
				JumpStep();
			}
			break;
		case CLICK_STEP.SHOW_RESULT:
			rtf_Result.localScale = Vector3.one;
			if (gameEnd.bgPic2 > 0)
			{
				StartCoroutine(Stay(stayTime));
			}
			else
			{
				JumpStep();
			}
			break;
		case CLICK_STEP.SHOW_BLACK:
			cg_Black.alpha = 0f;
			cg_Black.gameObject.SetActive(value: true);
			StartCoroutine(ShowBlack());
			break;
		case CLICK_STEP.GOTO_START:
			if (endTy == END_TYPE.ET_FAIL)
			{
				btnRoot.SetActivate(active: true);
				btnCanvas.alpha = 0f;
				btnCanvas.DOFade(1f, 0.5f);
				AppGame.Instance.WaitTimeDo(0.6f, delegate
				{
					Time.timeScale = 0f;
				});
			}
			else if (gameEnd.scriptid > 0)
			{
				AutomatScriptManager.Instance.ExeScript((uint)gameEnd.scriptid, WorldManager.Instance.m_PlayerEntity, AutomatScript.ScriptType.ST_NONE)?.Update();
				Close();
			}
			break;
		}
	}

	public void LoadFile()
	{
		FileView fileView = FormManager.Instance.Find("FileView") as FileView;
		if (fileView != null)
		{
			fileView.OnClickClose();
			return;
		}
		fileView = MainUILayer.Instance.PushForm("FileView") as FileView;
		fileView.Show(isLoad: true);
	}

	private IEnumerator FadeBG()
	{
		float timer = 0f;
		if (!(bg_fade_time > 0.25f))
		{
			_ = bg_fade_time;
		}
		else
		{
			_ = bg_fade_time - 0.25f;
		}
		float time = 1.25f;
		while (timer <= time)
		{
			cg_BG.alpha = Mathf.Lerp(cg_BG.alpha, 1f, timer / time);
			timer += Time.deltaTime;
			yield return null;
		}
		JumpStep();
	}

	private IEnumerator ShowContent()
	{
		float time = contentTime;
		float timer = 0f;
		while (timer < time)
		{
			img_ViewPort.fillAmount = timer / time;
			timer += Time.deltaTime;
			yield return null;
		}
		JumpStep();
	}

	private IEnumerator Stay(float stayTime)
	{
		float timer = 0f;
		while (timer < stayTime)
		{
			timer += Time.deltaTime;
			yield return null;
		}
		JumpStep();
	}

	private IEnumerator ResultAnim()
	{
		float time = 1.2f;
		float timer = 0f;
		float scale = 0f;
		while (timer < time)
		{
			scale = Mathf.Lerp(scale, 1f, timer / time);
			rtf_Result.localScale = Vector3.one * scale;
			timer += Time.deltaTime;
			yield return null;
		}
		scale = 1f;
		rtf_Result.localScale = Vector3.one * scale;
		JumpStep();
	}

	private IEnumerator ShowBlack()
	{
		float timer = 0f;
		float time = 1.5f;
		while (timer <= time)
		{
			cg_Black.alpha = Mathf.Lerp(cg_Black.alpha, 1f, timer / time);
			timer += Time.deltaTime;
			yield return null;
		}
		JumpStep();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ENDINGVIEW;
	}
}
