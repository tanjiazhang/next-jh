using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChronicleView : Form
{
	public const float scrollsSize = 1735f;

	public const float scrollsStartSize = 220f;

	private RectTransform body;

	private Button closeBtn;

	private Button leftBtn;

	private Button rightBtn;

	public int currentYear;

	public int currentMonth;

	private Transform yearGroup;

	private Transform noRecord;

	private Vector2 yearItemRect;

	private ChronicleYearItem CurrentShowYear { get; set; }

	private ChronicleYearItem LastShowYear { get; set; }

	private ChronicleYearItem NextShowYear { get; set; }

	protected override void Awake()
	{
		base.Awake();
		FindComponent();
		AddListener();
	}

	private void FindComponent()
	{
		body = base.transform.FindChildCustom<RectTransform>("Body");
		closeBtn = base.transform.FindChildCustom<Button>("Close");
		leftBtn = body.FindChildCustom<Button>("LeftBtn");
		rightBtn = body.FindChildCustom<Button>("RightBtn");
		yearGroup = body.FindChildCustom("YearGroup");
		noRecord = body.FindChildCustom("NoRecord");
	}

	private void AddListener()
	{
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(CloseUI);
		leftBtn.onClick.RemoveAllListeners();
		leftBtn.onClick.AddListener(OnClickLeftCall);
		rightBtn.onClick.RemoveAllListeners();
		rightBtn.onClick.AddListener(OnClickRightCall);
	}

	private void OnClickRightCall()
	{
		if (CurrentShowYear.year < currentYear && (currentYear != CurrentShowYear.year + 1 || currentMonth != 1))
		{
			rightBtn.interactable = false;
			leftBtn.interactable = false;
			int year = NextShowYear.year;
			LastShowYear.SetItem(year, currentYear, currentMonth);
			CurrentShowYear.transform.localPosition = Vector3.one * 10000f;
			ChronicleYearItem lastShowYear = LastShowYear;
			ChronicleYearItem currentShowYear = CurrentShowYear;
			CurrentShowYear = NextShowYear;
			NextShowYear = lastShowYear;
			LastShowYear = currentShowYear;
			NextShowYear.SetItem(year + 1, currentYear, currentMonth);
			CurrentShowYear.SetNativeSize();
			CurrentShowYear.transform.localPosition = Vector3.zero;
			rightBtn.interactable = year < currentYear && (year != currentYear - 1 || currentMonth != 1);
			leftBtn.interactable = year != 1;
		}
	}

	private void OnClickLeftCall()
	{
		if (CurrentShowYear.year > 1)
		{
			rightBtn.interactable = false;
			leftBtn.interactable = false;
			int year = LastShowYear.year;
			CurrentShowYear.transform.localPosition = Vector3.one * 10000f;
			ChronicleYearItem nextShowYear = NextShowYear;
			ChronicleYearItem currentShowYear = CurrentShowYear;
			CurrentShowYear = LastShowYear;
			NextShowYear = currentShowYear;
			LastShowYear = nextShowYear;
			LastShowYear.SetItem(year - 1, currentYear, currentMonth);
			CurrentShowYear.SetNativeSize();
			CurrentShowYear.transform.localPosition = Vector3.zero;
			rightBtn.interactable = year < currentYear && (year != currentYear - 1 || currentMonth != 1);
			leftBtn.interactable = year != 1;
		}
	}

	private IEnumerator DelayCall(float timer, Action call)
	{
		if (timer <= 0f)
		{
			yield return null;
		}
		else
		{
			yield return new WaitForSeconds(timer);
		}
		call?.Invoke();
	}

	private void Init()
	{
		currentYear = (int)AppGame.Instance.GetRealGamePassTime() / 518400 + 1;
		currentMonth = (int)AppGame.Instance.GetRealGamePassTime() / 43200 % 12 + 1;
		if (currentYear <= 1 && currentMonth == 1)
		{
			yearGroup.gameObject.SetActive(value: false);
			noRecord.gameObject.SetActive(value: true);
			leftBtn.gameObject.SetActive(value: false);
			rightBtn.gameObject.SetActive(value: false);
			OpenJZ(isOpen: false);
			return;
		}
		noRecord.gameObject.SetActive(value: false);
		yearItemRect = yearGroup.GetComponent<RectTransform>().sizeDelta;
		CurrentShowYear = yearGroup.GetChild(0).GetComponent<ChronicleYearItem>();
		GameObject gameObject = UnityEngine.Object.Instantiate(yearGroup.GetChild(0).gameObject, yearGroup);
		gameObject.transform.localPosition = Vector3.one * 10000f;
		gameObject.transform.localScale = Vector3.one;
		LastShowYear = gameObject.GetComponent<ChronicleYearItem>();
		gameObject = UnityEngine.Object.Instantiate(yearGroup.GetChild(0).gameObject, yearGroup);
		gameObject.transform.localPosition = Vector3.one * 10000f;
		gameObject.transform.localScale = Vector3.one;
		NextShowYear = gameObject.GetComponent<ChronicleYearItem>();
		CurrentShowYear.SetItem(currentYear, currentYear, currentMonth);
		LastShowYear.SetItem(CurrentShowYear.year - 1, currentYear, currentMonth);
		NextShowYear.SetItem(CurrentShowYear.year + 1, currentYear, currentMonth);
		OpenJZ(isOpen: true, currentYear != 1 && (currentYear != 2 || currentMonth != 1), isOpenRight: false);
	}

	private void OpenJZ(bool isOpen, bool isOpenLeft = true, bool isOpenRight = true)
	{
		Vector2 size = body.sizeDelta;
		DOTween.To(delegate(float p)
		{
			body.sizeDelta = new Vector2(p, size.y);
		}, 220f, 1735f, 1f).SetDelay(0.5f).OnComplete(delegate
		{
			closeBtn.gameObject.SetActive(value: true);
			leftBtn.gameObject.SetActive(isOpen);
			rightBtn.gameObject.SetActive(isOpen);
			leftBtn.interactable = isOpenLeft;
			rightBtn.interactable = isOpenRight;
		});
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Vector2 sizeDelta = body.sizeDelta;
		body.sizeDelta = new Vector2(220f, sizeDelta.y);
		closeBtn.gameObject.SetActive(value: false);
		leftBtn.gameObject.SetActive(value: false);
		rightBtn.gameObject.SetActive(value: false);
		Init();
	}

	private void CloseUI()
	{
		closeBtn.gameObject.SetActive(value: false);
		leftBtn.gameObject.SetActive(value: false);
		rightBtn.gameObject.SetActive(value: false);
		Vector2 size = body.sizeDelta;
		DOTween.To(delegate(float p)
		{
			body.sizeDelta = new Vector2(p, size.y);
		}, 1735f, 220f, 1f).OnComplete(delegate
		{
			SafeClose();
		});
	}
}
