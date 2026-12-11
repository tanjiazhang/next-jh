using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MusicGameView : Form
{
	private static MusicGameView instance;

	public float runningTime;

	public int m_Group;

	private List<MusicGameInfo> infoList = new List<MusicGameInfo>();

	public List<MusicGamePrefab> itemList = new List<MusicGamePrefab>();

	public MusicGamePrefab prefab;

	public RectTransform root;

	public float hideTime = 0.5f;

	public Image img_defeated;

	public Image img_succeed;

	public TextMeshProUGUI txt_Combo;

	public TextMeshProUGUI txt_SucRatio;

	public int sucCount;

	public int m_Combo;

	public int showCount;

	public int maxCombo;

	public RectTransform tipRoot;

	public MusicGameState m_State;

	public static MusicGameView Instance => instance;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.MusicView);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.MusicView);
	}

	private new void Awake()
	{
		instance = this;
		prefab.Hide();
		img_succeed.SetActivate(active: false);
		img_defeated.SetActivate(active: false);
		tipRoot.SetActivate(active: false);
	}

	private new void Update()
	{
		if (m_State == MusicGameState.Playing)
		{
			runningTime += Time.unscaledDeltaTime;
			if (runningTime >= (float)infoList[0].duration)
			{
				OnEndGame();
			}
		}
	}

	private void InitData()
	{
		tipRoot.SetActivate(active: false);
		sucCount = 0;
		m_Combo = 0;
		showCount = 0;
		maxCombo = 0;
		m_State = MusicGameState.Wait;
	}

	public void OnRevert()
	{
		InitData();
		m_State = MusicGameState.Wait;
		runningTime = 0f;
		for (int i = 0; i < itemList.Count; i++)
		{
			itemList[i].Refresh();
		}
	}

	public void OnOpen(int group)
	{
		m_Group = group;
		infoList.Clear();
		itemList.Clear();
		InitData();
		infoList = MusicGameInfo.GetInfoListByGroup(group);
		CreatePrefab();
		OnBeginGame();
	}

	private void CreatePrefab()
	{
		for (int i = 0; i < infoList.Count; i++)
		{
			MusicGamePrefab component = Object.Instantiate(prefab, root).GetComponent<MusicGamePrefab>();
			component.OnInit(infoList[i]);
			itemList.Add(component);
		}
	}

	public void OnBeginGame()
	{
		tipRoot.SetActivate(active: true);
		m_State = MusicGameState.Playing;
		AudioController.PlayMusic(infoList[0].music);
	}

	public void OnEndGame()
	{
		m_State = MusicGameState.End;
		MapManager.Instance.OnRefreshCurMusic();
	}

	public void OnSuc()
	{
		img_succeed.SetActivate(active: true);
		img_defeated.SetActivate(active: false);
		img_succeed.transform.DOScale(1.6f, 0.2f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			img_succeed.transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
		});
		m_Combo++;
		sucCount++;
		showCount++;
		if (maxCombo < m_Combo)
		{
			maxCombo = m_Combo;
		}
		RefreshSucCount();
	}

	public void OnDef()
	{
		img_succeed.SetActivate(active: false);
		img_defeated.SetActivate(active: true);
		img_defeated.transform.DOScale(1.6f, 0.2f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			img_defeated.transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
		});
		m_Combo = 0;
		showCount++;
		RefreshSucCount();
	}

	public void RefreshSucCount()
	{
		txt_Combo.SetLocalText(m_Combo.ToString());
		txt_Combo.transform.DOScale(1.3f, 0.2f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			txt_Combo.transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
		});
		int sucRatio = GetSucRatio();
		txt_SucRatio.SetLocalText($"{sucRatio}%");
	}

	public int GetSucRatio()
	{
		return (int)((float)sucCount * 1f / (float)showCount * 100f);
	}

	public void OnClickClose()
	{
		MessageBox.Instance.Show(LocalString.quitgame, delegate
		{
			MapManager.Instance.OnRefreshCurMusic();
			base.Close();
		}, confirmBtnOnly: false, LocalString.surequit, LocalString.restart, delegate
		{
			OnRevert();
		});
	}
}
