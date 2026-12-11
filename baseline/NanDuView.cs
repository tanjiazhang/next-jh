using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NanDuView : Form
{
	public RectTransform moshiRect;

	public RectTransform nanduRect;

	public TextMeshProUGUI btnText;

	public TextMeshProUGUI attriTitle1;

	public TextMeshProUGUI attriTitle2;

	public TextMeshProUGUI attriTitleDesc;

	public List<TextMeshProUGUI> m_shuxingitems;

	public Image nanduImage;

	public List<Sprite> sprites;

	public ToggleExGroup toggleExGroup;

	public ToggleEx jianghuxiaozuToggle;

	public ToggleEx wulinxinxiuToggle;

	public ToggleEx wudaozongshiToggle;

	public ToggleEx gaishibazhuToggle;

	public ToggleEx dubutianxiaToggle;

	public GameObject checkmark_JiangHuXiaoZu;

	public GameObject checkmark_WuLinXinXiu;

	public GameObject checkmark_WuDaoZongShi;

	public GameObject lock_GaiShiBaZhu;

	public GameObject checkmark_GaiShiBaZhu;

	public GameObject unlockSelected_GaiShiBaZhu;

	public GameObject lock_DuBuTianXia;

	public GameObject checkmark_DuBuTianXia;

	public GameObject unlockSelected_DuBuTianXia;

	public GameObject bg_JiangHuXiaoZu;

	public GameObject bg_WuLinXinXiu;

	public GameObject bg_WuDaoZongShi;

	public GameObject bg_GaiShiBaZhu;

	public GameObject bg_DuBuTianXia;

	public GameObject bg_GaiShiBaZhu_lock;

	public GameObject bg_DuBuTianXia_lock;

	public GameObject btnHoverBack;

	public GameObject btnHoverNext;

	public Material m_DissoveMat;

	public GameObject bgParent;

	public GameObject gbMask;

	public List<Image> bg_nandu;

	public List<Toggle> nanduTogs;

	public TextMeshProUGUI nanduDescText;

	public List<Sprite> selectedSprites;

	public List<Sprite> unselectedSprites;

	public RectTransform waitRect;

	public Image waitCircle;

	public TextMeshProUGUI waitLoadGame;

	public TextMeshProUGUI waitSwitch;

	public RectTransform togParent;

	public TextMeshProUGUI addTalentTitle;

	public TextMeshProUGUI addTalentValue;

	public Image tongguanImage;

	public Image lockImage;

	public Button enterGameBtn;

	public RectTransform lockTip;

	private GameSaving.GAME_DIFF lastDiff;

	private bool mbDissove;

	private List<ToggleEx> toggles;

	private List<string> nanduDesc;

	public bool selectMoshi;

	private int nanduIndex;

	protected override void Awake()
	{
		nanduDesc = new List<string>
		{
			LocalString.nandu_1,
			LocalString.nandu_2,
			LocalString.nandu_3,
			LocalString.nandu_4
		};
		base.Awake();
		waitRect.SetActivate(active: false);
		toggles = new List<ToggleEx>();
		toggles.Add(jianghuxiaozuToggle);
		toggles.Add(wulinxinxiuToggle);
		toggles.Add(wudaozongshiToggle);
		toggles.Add(gaishibazhuToggle);
		toggles.Add(dubutianxiaToggle);
		RefreshToggle();
		for (int i = 0; i < nanduTogs.Count; i++)
		{
			int j = i;
			RectTransform component = nanduTogs[i].transform.FindChildCustom<RectTransform>("lock");
			bool unlock = IsWin() || j == 2;
			component.SetActivate(!unlock);
			nanduTogs[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					enterGameBtn.interactable = unlock;
					lockTip.SetActivate(!unlock);
				}
				OnClickNanDUToggle(j, isOn);
				OnClickNanDUToggleForMobile(nanduTogs[j], isOn, j);
			});
		}
		nanduTogs[2].isOn = true;
	}

	public void Open(bool selectMoshi)
	{
		this.selectMoshi = selectMoshi;
		moshiRect.SetActivate(selectMoshi);
		nanduRect.SetActivate(!selectMoshi);
		if (btnText != null)
		{
			btnText.SetLocalText(selectMoshi ? LocalString.selectcharacter : LocalString.entergame);
		}
		if (selectMoshi)
		{
			enterGameBtn.SetActivate(active: true);
		}
		else
		{
			jianghuxiaozuToggle.isOn = true;
		}
	}

	private void RefreshAttriItems()
	{
		if (m_shuxingitems != null)
		{
			for (int i = 0; i < m_shuxingitems.Count; i++)
			{
				AttriType attriType = InstantiateViewNewNew_mobile.GetAttriType(i);
				string attriDesc = InstantiateViewNewNew_mobile.GetAttriDesc(attriType);
				m_shuxingitems[i].SetLocalText(LocalStringArray.m_AttrName[(int)attriType] + "<color=#616161><size=#28>(" + attriDesc + ")");
			}
		}
	}

	private bool IsWin()
	{
		if (!GameSaving.Instance.m_Diff1Complete && !GameSaving.Instance.m_Diff2Complete && !GameSaving.Instance.m_Diff3Complete && !GameSaving.Instance.m_Diff4Complete)
		{
			return GameSaving.Instance.m_Diff5Complete;
		}
		return true;
	}

	private void OnClickNanDUToggleForMobile(Toggle toggle, bool isOn, int index)
	{
		RectTransform component = toggle.GetComponent<RectTransform>();
		RectTransform component2 = toggle.graphic.GetComponent<RectTransform>();
		RectTransform component3 = toggle.targetGraphic.GetComponent<RectTransform>();
		component2.FindChildCustom("arrow").SetActivate(isOn);
		Vector2 zero = Vector2.zero;
		if (isOn)
		{
			zero = component2.sizeDelta;
			nanduDescText.transform.parent.SetSiblingIndex(index + 1);
			if (attriTitle1 != null)
			{
				attriTitle1.SetLocalText(LocalStringArray.GameMode[index]);
			}
			if (attriTitle2 != null)
			{
				attriTitle2.SetLocalText(LocalString.attripoint2, LocalStringArray.GameMode[index]);
			}
			if (attriTitleDesc != null)
			{
				string text = LocalString.attrititle_1;
				switch (index)
				{
				case 2:
					text = LocalString.attrititle_2;
					break;
				case 3:
					text = LocalString.attrititle_3;
					break;
				}
				attriTitleDesc.SetLocalText(text);
			}
			if (m_shuxingitems != null)
			{
				for (int i = 0; i < m_shuxingitems.Count; i++)
				{
					if (i <= 4)
					{
						m_shuxingitems[i].SetActivate(active: true);
					}
					else
					{
						m_shuxingitems[i].SetActivate(index != 2);
					}
				}
			}
			RefreshAttriItems();
		}
		else
		{
			zero = component3.sizeDelta;
		}
		component.sizeDelta = zero;
	}

	private void OnClickNanDUToggle(int index, bool isOn)
	{
		if (isOn)
		{
			OnClickNandu(index);
		}
	}

	private void OnClickNandu(int index)
	{
		StartCoroutine(WaitSwitch(index));
	}

	private IEnumerator WaitSwitch(int index)
	{
		nanduDescText.SetLocalText(nanduDesc[index]);
		GameSaving.GAME_TYPE gAME_TYPE = AppGame.Instance.CurGameType;
		switch (index)
		{
		case 0:
			gAME_TYPE = GameSaving.GAME_TYPE.GT_SHUANGWEN;
			break;
		case 1:
			gAME_TYPE = GameSaving.GAME_TYPE.GT_XIANE;
			break;
		case 2:
			gAME_TYPE = GameSaving.GAME_TYPE.GT_ZHENSHI;
			break;
		case 3:
			gAME_TYPE = GameSaving.GAME_TYPE.GT_DANGMO;
			break;
		}
		if (AppGame.Instance.CurGameType != gAME_TYPE)
		{
			AppGame.Instance.CurGameType = gAME_TYPE;
			waitRect.SetActivate(active: true);
			waitLoadGame.SetActivate(active: false);
			waitSwitch.SetActivate(active: true);
			yield return new WaitForSeconds(1f);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Singleton<DataMgr>.Instance.ReInitCSVData2();
			stopwatch.Stop();
			Debuger.LogError("time = " + stopwatch.ElapsedMilliseconds);
			waitRect.SetActivate(active: false);
		}
	}

	protected override void OnOpen()
	{
		mbDissove = false;
		base.gameObject.SetActive(value: true);
		jianghuxiaozuToggle.isOn = false;
		wulinxinxiuToggle.isOn = false;
		wudaozongshiToggle.isOn = false;
		gaishibazhuToggle.isOn = false;
		dubutianxiaToggle.isOn = false;
		btnHoverBack.gameObject.SetActive(value: false);
		btnHoverNext.gameObject.SetActive(value: false);
		RefreshToggle();
		switch (AppGame.Instance.m_GAME_DIFF)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
			jianghuxiaozuToggle.isOn = true;
			break;
		case GameSaving.GAME_DIFF.GD_WULINXINXIU:
			wulinxinxiuToggle.isOn = true;
			break;
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			wudaozongshiToggle.isOn = true;
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			gaishibazhuToggle.isOn = true;
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			dubutianxiaToggle.isOn = true;
			break;
		}
	}

	private void RefreshToggle()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			Transform component = toggles[i].transform.FindChildRecursively("leveltip");
			Transform component2 = toggles[i].transform.FindChildRecursively("desc");
			Transform component3 = toggles[i].transform.FindChildRecursively("value");
			component.SetActivate(active: false);
			component2.SetActivate(active: false);
			component3.SetActivate(active: false);
			if (GameSaving.Instance.m_Diff5Complete && i < 5)
			{
				component.SetActivate(active: true);
			}
			else if (GameSaving.Instance.m_Diff4Complete && i < 4)
			{
				component.SetActivate(active: true);
			}
			else if (GameSaving.Instance.m_Diff3Complete && i < 3)
			{
				component.SetActivate(active: true);
			}
			else if (GameSaving.Instance.m_Diff2Complete && i < 2)
			{
				component.SetActivate(active: true);
			}
			else if (GameSaving.Instance.m_Diff1Complete && i < 1)
			{
				component.SetActivate(active: true);
			}
		}
	}

	public void OnClickJiangHuXiaoZu()
	{
		if (!mbDissove)
		{
			RefreshText(jianghuxiaozuToggle, jianghuxiaozuToggle.isOn);
			if (jianghuxiaozuToggle.isOn)
			{
				lastDiff = AppGame.Instance.m_GAME_DIFF;
				AppGame.Instance.m_GAME_DIFF = GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU;
				RefreshDetail();
				RefreshValue(0);
				CheckTongGuan(0);
				SwitchImage(0);
			}
		}
	}

	public void OnClickWuLinXinXiu()
	{
		if (!mbDissove)
		{
			RefreshText(wulinxinxiuToggle, wulinxinxiuToggle.isOn);
			if (wulinxinxiuToggle.isOn)
			{
				lastDiff = AppGame.Instance.m_GAME_DIFF;
				AppGame.Instance.m_GAME_DIFF = GameSaving.GAME_DIFF.GD_WULINXINXIU;
				RefreshDetail();
				RefreshValue(1);
				CheckTongGuan(1);
				SwitchImage(1);
			}
		}
	}

	public void OnClickWuDaoZongShi()
	{
		if (!mbDissove)
		{
			RefreshText(wudaozongshiToggle, wudaozongshiToggle.isOn);
			if (wudaozongshiToggle.isOn)
			{
				lastDiff = AppGame.Instance.m_GAME_DIFF;
				AppGame.Instance.m_GAME_DIFF = GameSaving.GAME_DIFF.GD_WUDAOZONGSHI;
				RefreshDetail();
				RefreshValue(2);
				CheckTongGuan(2);
				SwitchImage(2);
			}
		}
	}

	public void OnClickGaiShiBaZhu()
	{
		if (!mbDissove)
		{
			RefreshText(gaishibazhuToggle, gaishibazhuToggle.isOn);
			if (gaishibazhuToggle.isOn)
			{
				lastDiff = AppGame.Instance.m_GAME_DIFF;
				AppGame.Instance.m_GAME_DIFF = GameSaving.GAME_DIFF.GD_GAISHIBAZHU;
				RefreshDetail();
				RefreshValue(3);
				CheckTongGuan(3);
				SwitchImage(3);
			}
		}
	}

	public void OnClickDuBuTianXia()
	{
		if (!mbDissove)
		{
			RefreshText(dubutianxiaToggle, dubutianxiaToggle.isOn);
			if (dubutianxiaToggle.isOn)
			{
				lastDiff = AppGame.Instance.m_GAME_DIFF;
				AppGame.Instance.m_GAME_DIFF = GameSaving.GAME_DIFF.GD_DUBUTIANXIA;
				RefreshDetail();
				RefreshValue(4);
				CheckTongGuan(4);
				SwitchImage(4);
			}
		}
	}

	private void SwitchImage(int index)
	{
		if (nanduImage != null)
		{
			nanduImage.sprite = sprites[index];
		}
	}

	private void RefreshText(ToggleEx toggle, bool isOn)
	{
		TextMeshProUGUI textMeshProUGUI = toggle.transform.FindChildCustom<TextMeshProUGUI>("name");
		Color color2;
		if (isOn)
		{
			if (ColorUtility.TryParseHtmlString("#141313", out var color))
			{
				textMeshProUGUI.color = color;
			}
		}
		else if (ColorUtility.TryParseHtmlString("#f0f0f0", out color2))
		{
			textMeshProUGUI.color = color2;
		}
	}

	private void CheckTongGuan(int index)
	{
		tongguanImage.SetActivate(IsTongGuan(index));
	}

	private bool IsTongGuan(int index)
	{
		if (GameSaving.Instance.m_Diff5Complete && index < 5)
		{
			return true;
		}
		if (GameSaving.Instance.m_Diff4Complete && index < 4)
		{
			return true;
		}
		if (GameSaving.Instance.m_Diff3Complete && index < 3)
		{
			return true;
		}
		if (GameSaving.Instance.m_Diff2Complete && index < 2)
		{
			return true;
		}
		if (GameSaving.Instance.m_Diff1Complete && index < 1)
		{
			return true;
		}
		return false;
	}

	private void RefreshValue(int index)
	{
		TextMeshProUGUI component = null;
		TextMeshProUGUI textMeshProUGUI = null;
		textMeshProUGUI = addTalentValue;
		component.SetActivate(active: true);
		textMeshProUGUI.SetActivate(active: true);
		int num = 0;
		nanduIndex = index;
		textMeshProUGUI.SetLocalText($"+{index switch
		{
			4 => 150, 
			3 => 100, 
			2 => 60, 
			1 => 30, 
			_ => 10, 
		}}");
		bool num2 = IsTongGuan(index);
		bool flag = IsUnLock(index);
		lockImage.SetActivate(!flag);
		enterGameBtn.SetActivate(flag);
		Color color3;
		if (num2)
		{
			if (ColorUtility.TryParseHtmlString("#848484", out var color))
			{
				textMeshProUGUI.color = color;
			}
			if (ColorUtility.TryParseHtmlString("#848484", out var color2))
			{
				addTalentTitle.color = color2;
			}
		}
		else if (ColorUtility.TryParseHtmlString("#58d194", out color3))
		{
			textMeshProUGUI.color = color3;
			addTalentTitle.color = color3;
		}
	}

	private bool IsUnLock(int index)
	{
		return index switch
		{
			3 => AnswerViewNew.IsMatchMultCondition(NanDu.GetInfoById(4).condition, null), 
			4 => AnswerViewNew.IsMatchMultCondition(NanDu.GetInfoById(5).condition, null), 
			_ => true, 
		};
	}

	public void RefreshDetail()
	{
		NanDu infoById = NanDu.GetInfoById((int)(AppGame.Instance.m_GAME_DIFF + 1));
		checkmark_JiangHuXiaoZu.SetActivate(active: true);
		checkmark_WuLinXinXiu.SetActivate(active: true);
		checkmark_WuDaoZongShi.SetActivate(active: true);
		NanDu infoById2 = NanDu.GetInfoById(4);
		lock_GaiShiBaZhu.SetActivate(!AnswerViewNew.IsMatchMultCondition(infoById2.condition, null));
		checkmark_GaiShiBaZhu.SetActivate(AnswerViewNew.IsMatchMultCondition(infoById2.condition, null));
		unlockSelected_GaiShiBaZhu.SetActivate(active: false);
		NanDu infoById3 = NanDu.GetInfoById(5);
		lock_DuBuTianXia.SetActivate(!AnswerViewNew.IsMatchMultCondition(infoById3.condition, null));
		checkmark_DuBuTianXia.SetActivate(AnswerViewNew.IsMatchMultCondition(infoById3.condition, null));
		unlockSelected_DuBuTianXia.SetActivate(active: false);
		for (int i = 0; i < toggles.Count; i++)
		{
			Transform component = toggles[i].transform.FindChildRecursively("desc");
			Transform component2 = toggles[i].transform.FindChildRecursively("value");
			component.SetActivate(active: false);
			component2.SetActivate(active: false);
		}
		if (lastDiff == AppGame.Instance.m_GAME_DIFF)
		{
			bg_JiangHuXiaoZu.SetActivate(active: false);
			bg_WuLinXinXiu.SetActivate(active: false);
			bg_WuDaoZongShi.SetActivate(active: false);
			bg_GaiShiBaZhu.SetActivate(active: false);
			bg_DuBuTianXia.SetActivate(active: false);
			bg_GaiShiBaZhu_lock.SetActivate(active: false);
			bg_DuBuTianXia_lock.SetActivate(active: false);
			switch (AppGame.Instance.m_GAME_DIFF)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				bg_JiangHuXiaoZu.SetActivate(active: true);
				checkmark_JiangHuXiaoZu.SetActivate(active: false);
				SetDetail(bg_JiangHuXiaoZu, infoById);
				break;
			case GameSaving.GAME_DIFF.GD_WULINXINXIU:
				bg_WuLinXinXiu.SetActivate(active: true);
				checkmark_WuLinXinXiu.SetActivate(active: false);
				SetDetail(bg_WuLinXinXiu, infoById);
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				bg_WuDaoZongShi.SetActivate(active: true);
				checkmark_WuDaoZongShi.SetActivate(active: false);
				SetDetail(bg_WuDaoZongShi, infoById);
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				bg_GaiShiBaZhu.SetActivate(active: true);
				checkmark_GaiShiBaZhu.SetActivate(active: false);
				unlockSelected_GaiShiBaZhu.SetActivate(AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
				bg_GaiShiBaZhu_lock.SetActivate(!AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
				SetDetail(bg_GaiShiBaZhu, infoById);
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				bg_DuBuTianXia.SetActivate(active: true);
				checkmark_DuBuTianXia.SetActivate(active: false);
				unlockSelected_DuBuTianXia.SetActivate(AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
				bg_DuBuTianXia_lock.SetActivate(!AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
				SetDetail(bg_DuBuTianXia, infoById);
				break;
			}
		}
		else
		{
			GameObject gbEnd = null;
			switch (AppGame.Instance.m_GAME_DIFF)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				gbEnd = bg_JiangHuXiaoZu;
				break;
			case GameSaving.GAME_DIFF.GD_WULINXINXIU:
				gbEnd = bg_WuLinXinXiu;
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				gbEnd = bg_WuDaoZongShi;
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				gbEnd = bg_GaiShiBaZhu;
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				gbEnd = bg_DuBuTianXia;
				break;
			}
			switch (lastDiff)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				Dissove(bg_JiangHuXiaoZu, gbEnd);
				break;
			case GameSaving.GAME_DIFF.GD_WULINXINXIU:
				Dissove(bg_WuLinXinXiu, gbEnd);
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				Dissove(bg_WuDaoZongShi, gbEnd);
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				Dissove(bg_GaiShiBaZhu, gbEnd);
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				Dissove(bg_DuBuTianXia, gbEnd);
				break;
			}
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NANDUVIEW;
	}

	public void OnClickReturnToFace()
	{
		Invoke("InvokeSetActiveFalse", 0.5f);
		btnHoverBack.gameObject.SetActive(value: false);
		InstantiateViewNewNew_mobile.Instance?.OnBackClick();
	}

	private void InvokeSetActiveFalse()
	{
		base.gameObject.SetActive(value: false);
	}

	private void DelayClose()
	{
		Close();
	}

	public override bool ProcessEscKey()
	{
		return true;
	}

	public void OnClickEnterGame()
	{
		if (selectMoshi)
		{
			InstantiateViewNewNew_mobile.Instance?.OnNextClick();
			base.gameObject.SetActivate(active: false);
			return;
		}
		btnHoverNext.gameObject.SetActive(value: false);
		bool flag = false;
		switch (AppGame.Instance.m_GAME_DIFF)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
		case GameSaving.GAME_DIFF.GD_WULINXINXIU:
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			flag = true;
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			flag = !bg_GaiShiBaZhu_lock.activeInHierarchy;
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			flag = !bg_DuBuTianXia_lock.activeInHierarchy;
			break;
		}
		if (flag)
		{
			MessageBox.Instance.Show(LocalString.surenandu, delegate
			{
				StartCoroutine(WaitLoad(delegate
				{
					if (AppGame.Instance.IsZhenShiJiangHu)
					{
						AppGame.Instance.UseNewJingMaiSystem = true;
					}
					Invoke("DelayClose", 0.5f);
					InstantiateViewNewNew_mobile.Instance?.OnNextClick();
				}));
			});
		}
		else
		{
			MessageBox.Instance.Show(LocalString.nandulock, delegate
			{
			});
		}
	}

	private IEnumerator WaitLoad(Action action)
	{
		waitRect.SetActivate(active: true);
		waitLoadGame.SetActivate(active: true);
		waitSwitch.SetActivate(active: false);
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		action?.Invoke();
		waitRect.SetActivate(active: false);
	}

	private new void Update()
	{
		if ((bool)waitCircle)
		{
			waitCircle.transform.Rotate(new Vector3(0f, 0f, 2f));
		}
	}

	private void Dissove(GameObject gb, GameObject gbEnd)
	{
		mbDissove = true;
		toggleExGroup.SetAllToggleExsAllowClick(mbAllowClick: false);
		gb.transform.SetAsLastSibling();
		gbEnd.SetActive(value: true);
		NanDu infoById = NanDu.GetInfoById((int)(AppGame.Instance.m_GAME_DIFF + 1));
		SetDetail(gb, infoById);
		SetDetail(gbEnd, infoById);
		switch (AppGame.Instance.m_GAME_DIFF)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
			checkmark_JiangHuXiaoZu.SetActive(value: false);
			break;
		case GameSaving.GAME_DIFF.GD_WULINXINXIU:
			checkmark_WuLinXinXiu.SetActive(value: false);
			break;
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			checkmark_WuDaoZongShi.SetActive(value: false);
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			checkmark_GaiShiBaZhu.SetActive(value: false);
			unlockSelected_GaiShiBaZhu.SetActive(AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
			bg_GaiShiBaZhu_lock.SetActive(!AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			checkmark_DuBuTianXia.SetActive(value: false);
			unlockSelected_DuBuTianXia.SetActive(AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
			bg_DuBuTianXia_lock.SetActive(!AnswerViewNew.IsMatchMultCondition(infoById.condition, null));
			break;
		}
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (Graphic graphic in gb.GetComponentsInChildren<Graphic>().ToList())
		{
			if (graphic.GetComponent<TMP_SubMeshUI>() != null)
			{
				continue;
			}
			Material originMat = graphic.material;
			graphic.material = new Material(m_DissoveMat);
			if (graphic is TextMeshProUGUI)
			{
				CanvasGroup cg = graphic.GetOrAddComponent<CanvasGroup>();
				cg.alpha = 1f;
				s.Join(DOTween.To(() => 1f, delegate(float v)
				{
					cg.alpha = v;
				}, 0f, 1f).OnComplete(delegate
				{
					cg.alpha = 1f;
				}));
			}
			else
			{
				s.Join(DOTween.To(() => 0f, delegate(float v)
				{
					graphic.material.SetFloat("_DissolveFactor", v);
				}, 8f, 1f).OnComplete(delegate
				{
					graphic.material = originMat;
				}));
			}
		}
		s.AppendCallback(delegate
		{
			gb.SetActive(value: false);
			mbDissove = false;
			toggleExGroup.SetAllToggleExsAllowClick(mbAllowClick: true);
		});
	}

	public void SetDetail(GameObject gb, NanDu nanDu)
	{
		TextMeshProUGUI component = Tools.FindChildRecursive(gb.transform, "desc").GetComponent<TextMeshProUGUI>();
		TextMeshProUGUI component2 = Tools.FindChildRecursive(gb.transform, "tip").GetComponent<TextMeshProUGUI>();
		UIItemGrid component3 = Tools.FindChildRecursive(gb.transform, "subgrid").GetComponent<UIItemGrid>();
		component.SetLocalText(DataManager.GetStringLangById(nanDu.descId));
		component2.SetLocalText(DataManager.GetStringLangById(nanDu.tipId));
		if (Tools.IsStrAvailable(nanDu.detailIdStr))
		{
			List<UIItemData> list = new List<UIItemData>();
			string[] array = nanDu.detailIdStr.Split('&');
			foreach (string s in array)
			{
				NanDuDetailItemData nanDuDetailItemData = new NanDuDetailItemData();
				nanDuDetailItemData.detailId = int.Parse(s);
				list.Add(nanDuDetailItemData);
			}
			component3.AutoSelect = false;
			component3.DataProvider = list;
			AppGame.Instance.StartCoroutine(ForceLayout(component3.GetComponent<RectTransform>()));
		}
	}

	private IEnumerator ForceLayout(RectTransform rectTransform)
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
	}
}
