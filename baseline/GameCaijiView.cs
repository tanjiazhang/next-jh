using System.Collections;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class GameCaijiView : Form
{
	public enum CaiJiState
	{
		None,
		CountDown,
		XiPai,
		FanPai,
		Result
	}

	private static float xipaiTime = 0.5f;

	public GameObject gbStartPart;

	public GameObject gbReadyPart;

	public GameObject gbTipCountDown;

	public Text countDownText;

	public GameObject gbTipXiPai;

	public GameObject gbTipFanPai;

	public Text curFanPaiText;

	public GameObject gbTipResult;

	public Text resultScoreText;

	public Text resultWuxingText;

	private float curTime;

	private int curFanPaiCount;

	public UIItemGrid caijiGrid;

	private CaiJiState curState;

	public int curScore;

	public int curRightCount;

	private int getWuXing;

	public float CurTime
	{
		get
		{
			return curTime;
		}
		set
		{
			curTime = Mathf.Max(value, 0f);
			countDownText.text = ((int)curTime + "." + (int)(curTime * 10f) % 10).ToString() + "s";
			if (CurState == CaiJiState.CountDown)
			{
				_ = curTime;
				_ = 0f;
			}
		}
	}

	public int CurFanPaiCount
	{
		get
		{
			return curFanPaiCount;
		}
		set
		{
			curFanPaiCount = Mathf.Max(value, 0);
			curFanPaiText.text = curFanPaiCount + "次";
			if (CurState == CaiJiState.FanPai && curFanPaiCount <= 0)
			{
				StartCoroutine(OnEnterResult());
			}
		}
	}

	[HideInInspector]
	public int Guid { get; set; }

	public CaiJiState CurState
	{
		get
		{
			return curState;
		}
		set
		{
			curState = value;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void Update()
	{
		base.Update();
		if (CurState == CaiJiState.CountDown)
		{
			CurTime -= Time.deltaTime;
		}
	}

	public void OnEnterCountDown()
	{
	}

	public void OnEnterFanPai()
	{
		if (CurState == CaiJiState.XiPai)
		{
			CurState = CaiJiState.FanPai;
			gbTipCountDown.SetActive(value: false);
			gbTipXiPai.SetActive(value: false);
			gbTipFanPai.SetActive(value: true);
			gbTipResult.SetActive(value: false);
		}
	}

	public IEnumerator OnEnterResult()
	{
		if (CurState != CaiJiState.FanPai)
		{
			yield break;
		}
		CurState = CaiJiState.Result;
		gbTipCountDown.SetActive(value: false);
		gbTipXiPai.SetActive(value: false);
		gbTipFanPai.SetActive(value: false);
		gbTipResult.SetActive(value: true);
		resultScoreText.text = curScore.ToString();
		int num = Random.Range(0, 10000);
		getWuXing = ((num <= (int)((float)curScore / 30f * 10000f)) ? 1 : 0);
		if (curRightCount == CurFanPaiCount)
		{
			_ = curRightCount;
		}
		else if (curRightCount < CurFanPaiCount)
		{
			_ = curRightCount;
		}
		resultWuxingText.text = getWuXing.ToString();
		yield return new WaitForSeconds(4f);
		Form.SafeClose(FormType.FORM_TYPE_GAME_CAIJIVIEW);
		NpcController npc = WorldManager.Instance.GetNpc(Guid);
		if (npc != null && npc.m_NpcEntity.m_NpcPrototype != null)
		{
			if (!WorldManager.Instance.m_PlayerEntity.chacheCaiJi.ContainsKey(npc.m_NpcEntity.m_NpcPrototype.id))
			{
				WorldManager.Instance.m_PlayerEntity.chacheCaiJi.Add(npc.m_NpcEntity.m_NpcPrototype.id, AppGame.Instance.GetRealGamePassTime());
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.chacheCaiJi[npc.m_NpcEntity.m_NpcPrototype.id] = AppGame.Instance.GetRealGamePassTime();
			}
			WorldManager.Instance.m_PlayerEntity.chacheCaiJi1[npc.m_NpcEntity.m_NpcPrototype.id] = false;
		}
	}

	private void ChangeReverse()
	{
		CaijiItemSlot[] componentsInChildren = caijiGrid.GetComponentsInChildren<CaijiItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].OnChangeToReverse();
		}
	}

	private IEnumerator SwapSlotRoutine(UIItemSlot slot1, UIItemSlot slot2, float tweenTime)
	{
		if (!(slot1 == null) && !(slot2 == null))
		{
			caijiGrid.GetComponent<LayoutGroup>().enabled = false;
			slot1.transform.SetSiblingIndex(caijiGrid.transform.childCount - 1);
			slot2.transform.SetSiblingIndex(caijiGrid.transform.childCount - 1);
			slot1.transform.DOMove(slot2.transform.position, tweenTime);
			slot2.transform.DOMove(slot1.transform.position, tweenTime);
			yield return new WaitForSeconds(tweenTime);
			if (slot1.nIndex < slot2.nIndex)
			{
				slot1.transform.SetSiblingIndex(slot1.nIndex);
				slot2.transform.SetSiblingIndex(slot2.nIndex);
			}
			else
			{
				slot2.transform.SetSiblingIndex(slot2.nIndex);
				slot1.transform.SetSiblingIndex(slot1.nIndex);
			}
			caijiGrid.SwapSlot(slot1.nIndex, slot2.nIndex);
			caijiGrid.GetComponent<LayoutGroup>().enabled = true;
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_GAME_CAIJIVIEW;
	}
}
