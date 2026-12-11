using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class GameMakerView : Form
{
	public ScrollRect scrollView;

	public Transform artPart;

	public UIItemGrid artItemGrid;

	public Transform playerPart;

	public UIItemGrid playerItemGrid;

	private float origArtWidth;

	private float origPlayerWidth;

	private float origPlayerAnchorX;

	private float origContentWidth;

	private bool mbStart;

	private static float speed = 0.02f;

	private float curNormalizedPos;

	private float CurNormalizedPos
	{
		get
		{
			return curNormalizedPos;
		}
		set
		{
			curNormalizedPos = Mathf.Min(Mathf.Max(0f, value), 1f);
			if (scrollView != null)
			{
				scrollView.horizontalNormalizedPosition = curNormalizedPos;
				if (curNormalizedPos == 0f)
				{
					OnClickClose();
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mbStart = false;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_GAMEMAKER;
	}

	public void OnClickClose()
	{
		mbStart = false;
		Vector2 sizeDelta = scrollView.content.GetComponent<RectTransform>().sizeDelta;
		scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(origContentWidth, sizeDelta.y);
		Vector2 sizeDelta2 = artPart.GetComponent<RectTransform>().sizeDelta;
		artPart.GetComponent<RectTransform>().sizeDelta = new Vector2(origArtWidth, sizeDelta2.y);
		Vector2 sizeDelta3 = playerPart.GetComponent<RectTransform>().sizeDelta;
		playerPart.GetComponent<RectTransform>().sizeDelta = new Vector2(origPlayerWidth, sizeDelta3.y);
		playerPart.GetComponent<RectTransform>().anchoredPosition = new Vector2(origPlayerAnchorX, playerPart.GetComponent<RectTransform>().anchoredPosition.y);
		Form.SafeClose(FormType.FORM_TYPE_GAMEMAKER);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		mbStart = false;
		origContentWidth = scrollView.content.GetComponent<RectTransform>().sizeDelta.x;
		origArtWidth = artPart.GetComponent<RectTransform>().sizeDelta.x;
		origPlayerWidth = playerPart.GetComponent<RectTransform>().sizeDelta.x;
		origPlayerAnchorX = playerPart.GetComponent<RectTransform>().anchoredPosition.x;
		StartCoroutine(OnShowDetailRoutine());
		if (scrollView != null && scrollView.content != null)
		{
			scrollView.gameObject.SetActive(value: true);
			_ = scrollView.content.GetComponent<RectTransform>().anchoredPosition;
			scrollView.content.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
		}
		CurNormalizedPos = scrollView.horizontalNormalizedPosition;
	}

	protected override void Update()
	{
		base.Update();
		if (mbStart)
		{
			CurNormalizedPos -= speed * Time.deltaTime;
		}
	}

	private IEnumerator OnShowDetailRoutine()
	{
		yield return null;
		List<UIItemData> artItemDataList = new List<UIItemData>();
		List<string> nameListByType = MakerPlayerProtype.GetNameListByType(MakerPlayerType.MPT_Art);
		for (int i = 0; i < nameListByType.Count; i++)
		{
			MakerPlayerItemData makerPlayerItemData = new MakerPlayerItemData();
			makerPlayerItemData.playerName = nameListByType[i];
			artItemDataList.Add(makerPlayerItemData);
		}
		artItemGrid.DataProvider = artItemDataList;
		yield return null;
		float moreX0 = 0f;
		if (artItemDataList.Count > 6)
		{
			int num = ((artItemDataList.Count % 2 == 0) ? ((artItemDataList.Count - 6) / 2) : ((artItemDataList.Count - 6) / 2 + 1));
			GridLayoutGroup component = artItemGrid.GetComponent<GridLayoutGroup>();
			moreX0 = (component.cellSize.x + component.spacing.x) * (float)num;
		}
		artPart.GetComponent<RectTransform>().sizeDelta = new Vector2(origArtWidth + moreX0, artPart.GetComponent<RectTransform>().sizeDelta.y);
		artPart.gameObject.SetActive(value: false);
		artPart.gameObject.SetActive(value: true);
		playerPart.GetComponent<RectTransform>().anchoredPosition = new Vector2(origPlayerAnchorX + moreX0, playerPart.GetComponent<RectTransform>().anchoredPosition.y);
		yield return null;
		List<UIItemData> playerItemDataList = new List<UIItemData>();
		List<string> nameListByType2 = MakerPlayerProtype.GetNameListByType(MakerPlayerType.MPT_Player);
		for (int j = 0; j < nameListByType2.Count; j++)
		{
			MakerPlayerItemData makerPlayerItemData2 = new MakerPlayerItemData();
			makerPlayerItemData2.playerName = nameListByType2[j];
			playerItemDataList.Add(makerPlayerItemData2);
		}
		playerItemGrid.DataProvider = playerItemDataList;
		yield return null;
		float moreX1 = 0f;
		if (playerItemDataList.Count > 3)
		{
			int num2 = playerItemDataList.Count - 3;
			GridLayoutGroup component2 = artItemGrid.GetComponent<GridLayoutGroup>();
			moreX1 = (component2.cellSize.x + component2.spacing.x) * (float)num2;
		}
		playerPart.GetComponent<RectTransform>().sizeDelta = new Vector2(origPlayerWidth + moreX1, playerPart.GetComponent<RectTransform>().sizeDelta.y);
		playerPart.gameObject.SetActive(value: false);
		playerPart.gameObject.SetActive(value: true);
		yield return null;
		scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(origContentWidth + moreX0 + moreX1, scrollView.content.GetComponent<RectTransform>().sizeDelta.y);
		mbStart = true;
	}
}
