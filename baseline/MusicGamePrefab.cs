using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MusicGamePrefab : MonoBehaviour
{
	public Image m_Icon;

	public Image m_Quan;

	public Button button;

	public MusicGameInfo m_Info;

	public MusicGameView view;

	public MusicGameState m_State;

	private KeyCode m_KeyCode;

	private int m_type;

	public CanvasGroup m_CanvasGroup;

	public TextMeshProUGUI txt_Title;

	public Image image_Title;

	public Sprite[] sprites;

	public Sprite[] infoSprites;

	public void OnInit(MusicGameInfo _info)
	{
		m_Info = _info;
		m_KeyCode = m_Info.GetKeyCode();
		m_type = m_Info.GetReinValue();
		Refresh();
	}

	public void Refresh()
	{
		m_CanvasGroup.alpha = 0f;
		m_State = MusicGameState.Wait;
		m_Quan.transform.localScale = Vector3.one * 2f;
		txt_Title.SetLocalText(m_KeyCode.ToString());
		txt_Title.SetActivate(active: true);
		image_Title.SetActivate(active: false);
		m_Icon.sprite = infoSprites[m_Info.image];
		if (AppGame.Instance.m_MobileTest)
		{
			image_Title.transform.parent.SetActivate(active: false);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnInput);
		}
	}

	private void Update()
	{
		if (m_Info == null || view.m_State != MusicGameState.Playing)
		{
			return;
		}
		if (m_State == MusicGameState.Wait)
		{
			if (view.runningTime >= m_Info.GetBeginTime())
			{
				Begin();
			}
		}
		else if (m_State == MusicGameState.Playing)
		{
			if (view.runningTime >= m_Info.GetEndTime())
			{
				End();
			}
			if (Input.GetKey(m_KeyCode) || CheckUseRein(m_type))
			{
				OnInput();
			}
		}
	}

	private void OnInput()
	{
		if (m_State == MusicGameState.Playing)
		{
			Hit();
		}
	}

	private void Begin()
	{
		m_State = MusicGameState.Playing;
		m_CanvasGroup.alpha = 1f;
		(base.transform as RectTransform).anchoredPosition = m_Info.GetPos();
		m_Quan.SetActivate(active: true);
		m_Quan.transform.DOScale(1f, m_Info.GetHitTime()).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			m_Quan.SetActivate(active: false);
		});
	}

	private void Hit()
	{
		AudioController.PlayBtn(m_Info.GetSound(), mbOverlap: true);
		m_State = MusicGameState.End;
		m_Icon.transform.DOScale(1.6f, 0.2f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			m_Icon.transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
		});
		m_CanvasGroup.DOFade(0f, view.hideTime).SetUpdate(isIndependentUpdate: true);
		view.OnSuc();
	}

	private void End()
	{
		m_State = MusicGameState.End;
		view.OnDef();
		Hide();
	}

	public void Hide()
	{
		m_CanvasGroup.alpha = 0f;
	}

	private bool CheckUseRein(int type)
	{
		if (type <= 0)
		{
			return false;
		}
		if (!WorldManager.Instance.IsShouBing())
		{
			txt_Title.SetActivate(active: true);
			image_Title.SetActivate(active: false);
			return false;
		}
		if (WorldManager.Instance.m_PlayerInputAction == null)
		{
			txt_Title.SetActivate(active: true);
			image_Title.SetActivate(active: false);
			return false;
		}
		txt_Title.SetActivate(active: false);
		image_Title.SetActivate(active: true);
		image_Title.sprite = sprites[type - 1];
		return type switch
		{
			1 => WorldManager.Instance.m_PlayerInputAction.UI.ZhuiZongWuPin.WasPressedThisFrame(), 
			2 => WorldManager.Instance.m_PlayerInputAction.UI.QueRen.WasPressedThisFrame(), 
			3 => WorldManager.Instance.m_PlayerInputAction.UI.KuaiSuShiYong.WasPressedThisFrame(), 
			4 => WorldManager.Instance.m_PlayerInputAction.UI.QuXiao.WasPressedThisFrame(), 
			5 => WorldManager.Instance.m_PlayerInputAction.UI.ToForward.WasPressedThisFrame(), 
			6 => WorldManager.Instance.m_PlayerInputAction.UI.ToBack.WasPressedThisFrame(), 
			7 => WorldManager.Instance.m_PlayerInputAction.UI.ToLeft.WasPressedThisFrame(), 
			8 => WorldManager.Instance.m_PlayerInputAction.UI.ToRight.WasPressedThisFrame(), 
			_ => false, 
		};
	}
}
