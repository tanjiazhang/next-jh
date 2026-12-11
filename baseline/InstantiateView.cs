using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InstantiateView : Form
{
	private enum CutToType
	{
		TopToButtom,
		ButtomToTop,
		LeftToRight,
		RightToLeft
	}

	[Header("左边")]
	[Header("八卦面板")]
	[SerializeField]
	private Button btn_Dice;

	[SerializeField]
	private Image img_Dice;

	[SerializeField]
	private Image img_DiceAnim;

	[SerializeField]
	private Sprite[] sp_Dice;

	[SerializeField]
	private Sprite[] sp_DiceAnim;

	[SerializeField]
	private Button[] btns_Page_1;

	[SerializeField]
	private GameObject[] go_Page_1;

	[SerializeField]
	private Button[] btns_Page_2;

	[SerializeField]
	private GameObject[] go_Page_2;

	[SerializeField]
	private GameObject[] go_Selected;

	[SerializeField]
	private TextMeshProUGUI[] txts_Grade;

	[Header("中间")]
	[SerializeField]
	private TextMeshProUGUI[] txts_Attri;

	[SerializeField]
	private GameObject[] gos_Title;

	[Header("右边")]
	[SerializeField]
	private Button[] btns_Value;

	[SerializeField]
	private Image[] fl_Value;

	[SerializeField]
	private TextMeshProUGUI[] txts_Value;

	[SerializeField]
	private GameObject go_Left;

	[SerializeField]
	private GameObject go_Right;

	private static int[,,] datas = new int[2, 3, 8]
	{
		{
			{ 4, 5, 6, 7, 8, 9, 10, 11 },
			{ 12, 13, 14, 15, 16, 17, 18, 19 },
			{ 34, 35, 36, 37, 38, 39, 40, 41 }
		},
		{
			{ 42, 43, 44, 45, 46, 47, 48, 49 },
			{ 50, 51, 52, 53, 54, 55, 56, 57 },
			{ 58, 59, 60, 61, 62, 63, 64, 65 }
		}
	};

	private Dictionary<int, int[]> dic_Random;

	private int[] maxPoints;

	private int[] currentMax = new int[3];

	private int[] maxValue = new int[3];

	private AttriType[] valueTypes = new AttriType[3]
	{
		AttriType.HpMax,
		AttriType.MpMax,
		AttriType.WuXing
	};

	private AttriManager attri_Player;

	private int selectecPage;

	[Header("生辰八字面板")]
	[SerializeField]
	private InputField if_Name;

	[SerializeField]
	private Button[] btns_Chose;

	[SerializeField]
	private TextMeshProUGUI[] txts_Chose;

	[SerializeField]
	private TextMeshProUGUI txt_Time;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[SerializeField]
	private TextMeshProUGUI[] txts_Talents;

	[SerializeField]
	private TextMeshProUGUI[] txts_TalentsDes;

	[SerializeField]
	private GameObject go_Talent;

	[Header("UIItemGrid")]
	[SerializeField]
	private Button btn_PanelMask;

	[SerializeField]
	private ScrollRect sr_Panel;

	[SerializeField]
	private UIItemGrid uiGrid;

	[SerializeField]
	private RectTransform rtf_SelectPanel;

	[SerializeField]
	private RectTransform[] rtfs_PanelPos;

	[SerializeField]
	private GameObject go_Taiji;

	private string nameInput;

	private int year;

	private int month;

	private int day;

	private int hour;

	private List<UIItemData>[] timeDatas = new List<UIItemData>[4];

	private TimeType selectedType;

	private TimeType lastType = TimeType.COUNT;

	private int maxPoint;

	private int[] talents = new int[3];

	[Header("面板")]
	[SerializeField]
	private GameObject[] go_Panels;

	[SerializeField]
	private Button btn_Next;

	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private CanvasGroup[] groups;

	private int page;

	private bool next;

	private bool back;

	[SerializeField]
	private RectTransform rtf_ViewShenChen;

	[SerializeField]
	private RectTransform rtf_ShenChen;

	[SerializeField]
	private RectTransform rtf_ViewTianFu;

	[SerializeField]
	private RectTransform rtf_TianFu;

	[SerializeField]
	private RectTransform rtf_ViewBaGua;

	[SerializeField]
	private RectTransform rtf_BaGua;

	[SerializeField]
	private RectTransform rtf_ViewTouZi;

	[SerializeField]
	private RectTransform rtf_TouZi;

	[SerializeField]
	private RectTransform rtf_ViewQiXue;

	[SerializeField]
	private RectTransform rtf_QiXue;

	[Header("提示面板")]
	[SerializeField]
	private Button btn_Comfirm;

	[SerializeField]
	private Button btn_Cancel;

	[SerializeField]
	private Button btn_Mask;

	public int Year => year;

	public int Month => month;

	public int Day => day;

	public int Hour => hour;

	public bool IsOpenPanel { get; set; }

	public int selectedIndex { get; set; } = -1;

	private void OpenAttriPanel()
	{
		dic_Random = new Dictionary<int, int[]>();
		attri_Player = new AttriManager(null);
		btn_Dice.onClick.RemoveAllListeners();
		btn_Dice.onClick.AddListener(OnDiceClicked);
		for (int i = 0; i < btns_Page_1.Length; i++)
		{
			btns_Page_1[i].onClick.AddListener(OnPage1Clicked);
		}
		for (int j = 0; j < btns_Page_2.Length; j++)
		{
			btns_Page_2[j].onClick.AddListener(OnPage2Clicked);
		}
		for (int k = 0; k < btns_Value.Length; k++)
		{
			btns_Value[k].onClick.AddListener(OnValuesClicked);
		}
		img_Dice.gameObject.SetActive(value: true);
		img_DiceAnim.gameObject.SetActive(value: false);
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(1);
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId(playerInfoByGroupId.attrId);
		Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
		for (int l = 0; l < infoListByGroupId.Count; l++)
		{
			FormulaBaseAttri formulaBaseAttri = infoListByGroupId[l];
			if (srcAttriDic.ContainsKey(formulaBaseAttri.attriType))
			{
				DebugManager.ExDebugLogErrorFormat("FormulaBaseAttri表中{0}组，属性{1}重复，id为{2}", playerInfoByGroupId.attrId, formulaBaseAttri.attriType, formulaBaseAttri.id);
			}
			else
			{
				srcAttriDic.Add(formulaBaseAttri.attriType, formulaBaseAttri.maxRandom);
			}
		}
		Tools.TransfromAttriDic(ref srcAttriDic);
		for (int m = 0; m < valueTypes.Length; m++)
		{
			if (srcAttriDic.ContainsKey((short)valueTypes[m]))
			{
				maxValue[m] = srcAttriDic[(short)valueTypes[m]];
			}
		}
		for (int n = 0; n < datas.GetLength(0); n++)
		{
			for (int num = 0; num < datas.GetLength(1); num++)
			{
				for (int num2 = 0; num2 < datas.GetLength(2); num2++)
				{
					FormulaBaseAttri formulaBaseAttri2 = null;
					for (int num3 = 0; num3 < infoListByGroupId.Count; num3++)
					{
						if (infoListByGroupId[num3].attriType == datas[n, num, num2])
						{
							formulaBaseAttri2 = infoListByGroupId[num3];
							dic_Random.Add(formulaBaseAttri2.attriType, new int[2] { formulaBaseAttri2.minRandom, formulaBaseAttri2.maxRandom });
							break;
						}
					}
					if (formulaBaseAttri2 != null)
					{
						infoListByGroupId.Remove(formulaBaseAttri2);
					}
				}
			}
		}
		for (int num4 = 0; num4 < infoListByGroupId.Count; num4++)
		{
			if (!dic_Random.ContainsKey(infoListByGroupId[num4].attriType))
			{
				FormulaBaseAttri formulaBaseAttri3 = infoListByGroupId[num4];
				if (formulaBaseAttri3.attriType == 0)
				{
					dic_Random.Add(formulaBaseAttri3.attriType, new int[2] { formulaBaseAttri3.minRandom, formulaBaseAttri3.maxRandom });
				}
				else if (formulaBaseAttri3.attriType == 1)
				{
					dic_Random.Add(formulaBaseAttri3.attriType, new int[2] { formulaBaseAttri3.minRandom, formulaBaseAttri3.maxRandom });
				}
				else if (formulaBaseAttri3.attriType == 73)
				{
					dic_Random.Add(formulaBaseAttri3.attriType, new int[2] { formulaBaseAttri3.minRandom, formulaBaseAttri3.maxRandom });
				}
				else
				{
					AttriType attriType = (AttriType)infoListByGroupId[num4].attriType;
					int minRandom = infoListByGroupId[num4].minRandom;
					int maxExclusive = infoListByGroupId[num4].maxRandom + 1;
					int value = UnityEngine.Random.Range(minRandom, maxExclusive);
					attri_Player.SetAttriField(attriType, value);
				}
			}
		}
		maxPoints = new int[txts_Grade.Length];
		for (int num5 = 0; num5 < datas.GetLength(0); num5++)
		{
			for (int num6 = 0; num6 < datas.GetLength(1); num6++)
			{
				int num7 = 0;
				for (int num8 = 0; num8 < datas.GetLength(2); num8++)
				{
					int key = datas[num5, num6, num8];
					if (dic_Random.ContainsKey(key))
					{
						num7 += dic_Random[key][1];
					}
				}
				int num9 = ((num5 != 0) ? datas.GetLength(1) : 0);
				maxPoints[num9 + num6] = num7;
			}
		}
		selectecPage = 0;
		RandomAttri();
		selectecPage = 1;
		RandomAttri();
		RandomValues();
		OnPage1Clicked();
	}

	public void OnDiceClicked()
	{
		StopCoroutine(Dice());
		StartCoroutine(Dice());
	}

	public void OnValuesClicked()
	{
		RandomValues();
	}

	private IEnumerator<InstantiateView> Dice()
	{
		btn_Dice.interactable = false;
		float time = UnityEngine.Random.Range(0.15f, 0.35f);
		float timer = 0f;
		img_Dice.gameObject.SetActive(value: false);
		img_DiceAnim.gameObject.SetActive(value: true);
		float intervalTime = Time.deltaTime * 2f;
		while (timer < time)
		{
			float intervalTimer = 0f;
			while (intervalTimer <= intervalTime)
			{
				intervalTimer += Time.deltaTime * 1.23f;
				yield return null;
			}
			img_DiceAnim.sprite = sp_DiceAnim[UnityEngine.Random.Range(0, sp_DiceAnim.Length)];
			StringBuilder stringBuilder = new StringBuilder(8);
			int num = 0;
			for (int i = 0; i < datas.GetLength(1); i++)
			{
				for (int j = 0; j < datas.GetLength(2); j++)
				{
					int num2 = datas[selectecPage, i, j];
					if (dic_Random.ContainsKey(num2))
					{
						int minInclusive = dic_Random[num2][0];
						int maxExclusive = dic_Random[num2][1] + 1;
						int num3 = UnityEngine.Random.Range(minInclusive, maxExclusive);
						stringBuilder.Clear();
						stringBuilder.Append($"{LocalStringArray.m_AttrName[num2]} {num3}");
						txts_Attri[num++].SetLocalText(stringBuilder.ToString());
					}
				}
			}
			timer += Time.deltaTime;
			yield return null;
		}
		img_DiceAnim.gameObject.SetActive(value: false);
		img_Dice.sprite = sp_Dice[UnityEngine.Random.Range(0, sp_Dice.Length)];
		img_Dice.gameObject.SetActive(value: true);
		RandomAttri();
		btn_Dice.interactable = true;
	}

	private void OnPage1Clicked()
	{
		selectecPage = 0;
		SetChosenEffect();
	}

	private void OnPage2Clicked()
	{
		selectecPage = 1;
		SetChosenEffect();
	}

	private void SetChosenEffect()
	{
		btns_Page_1[0].gameObject.SetActive(selectecPage == 0);
		btns_Page_1[1].gameObject.SetActive(selectecPage == 1);
		btns_Page_2[0].gameObject.SetActive(selectecPage == 1);
		btns_Page_2[1].gameObject.SetActive(selectecPage == 0);
		go_Selected[0].SetActive(selectecPage == 0);
		go_Selected[1].SetActive(selectecPage == 1);
		go_Page_1[0].SetActive(selectecPage == 0);
		go_Page_1[1].SetActive(selectecPage == 1);
		go_Page_2[0].SetActive(selectecPage == 1);
		go_Page_2[1].SetActive(selectecPage == 0);
		for (int i = 0; i < gos_Title.Length; i++)
		{
			if (i < 3)
			{
				gos_Title[i].SetActive(selectecPage == 0);
			}
			else
			{
				gos_Title[i].SetActive(selectecPage == 1);
			}
		}
		ShowAttriTexts();
	}

	private void RandomAttri()
	{
		for (int i = 0; i < datas.GetLength(1); i++)
		{
			for (int j = 0; j < datas.GetLength(2); j++)
			{
				int num = datas[selectecPage, i, j];
				AttriType attritype = (AttriType)num;
				if (dic_Random.ContainsKey(num))
				{
					int minInclusive = dic_Random[num][0];
					int maxExclusive = dic_Random[num][1] + 1;
					int value = UnityEngine.Random.Range(minInclusive, maxExclusive);
					attri_Player.SetAttriField(attritype, value);
				}
			}
		}
		ShowAttriTexts();
		RandomValues(btnClick: false);
	}

	private void ShowAttriTexts()
	{
		int num = 0;
		for (int i = 0; i < datas.GetLength(1); i++)
		{
			for (int j = 0; j < datas.GetLength(2); j++)
			{
				int num2 = datas[selectecPage, i, j];
				int value = 0;
				if (attri_Player.m_value.ContainsKey(0))
				{
					attri_Player.m_value[0].TryGetValue((short)num2, out value);
				}
				txts_Attri[num++].SetLocalText($"{LocalStringArray.m_AttrName[num2]} {value}");
			}
		}
		CalculatePoint();
	}

	private void CalculatePoint()
	{
		for (int i = 0; i < datas.GetLength(0); i++)
		{
			for (int j = 0; j < datas.GetLength(1); j++)
			{
				int num = 0;
				for (int k = 0; k < datas.GetLength(2); k++)
				{
					int num2 = datas[i, j, k];
					int value = 0;
					if (attri_Player.m_value.ContainsKey(0))
					{
						attri_Player.m_value[0].TryGetValue((short)num2, out value);
					}
					num += value;
				}
				int num3 = ((i != 0) ? datas.GetLength(1) : 0);
				int num4 = maxPoints[num3 + j];
				float num5 = (float)num / (float)num4;
				string text = "差";
				if (num5 >= 0.8f)
				{
					text = "优";
				}
				else if (num5 >= 0.7f)
				{
					text = "良";
				}
				else if (num5 >= 0.6f)
				{
					text = "普";
				}
				txts_Grade[num3 + j].SetLocalText(text);
			}
		}
	}

	private void RandomValues(bool btnClick = true)
	{
		for (int i = 0; i < valueTypes.Length; i++)
		{
			int num = RandomValue(valueTypes[i], i, btnClick);
			StartCoroutine(Fill(num, i));
			currentMax[i] = num;
		}
	}

	private int RandomValue(AttriType attriType, int index, bool btnClick = true)
	{
		int result = 0;
		short key = (short)attriType;
		if (dic_Random.ContainsKey(key))
		{
			int minInclusive = dic_Random[key][0];
			int maxExclusive = dic_Random[key][1] + 1;
			int value = (btnClick ? UnityEngine.Random.Range(minInclusive, maxExclusive) : currentMax[index]);
			if (btnClick)
			{
				attri_Player.SetAttriField(attriType, value);
			}
			Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
			for (short num = 0; num < 95; num++)
			{
				int value2 = 0;
				if (attri_Player.m_value.ContainsKey(0))
				{
					attri_Player.m_value[0].TryGetValue(num, out value2);
				}
				srcAttriDic.Add(num, value2);
			}
			Tools.TransfromAttriDic(ref srcAttriDic);
			result = srcAttriDic[key];
		}
		return result;
	}

	private IEnumerator<InstantiateView> Fill(int newCur, int index)
	{
		int last = currentMax[index];
		if (last != newCur)
		{
			StringBuilder sb = new StringBuilder(32);
			float time = 0.5f;
			float timer = 0f;
			while (timer <= time)
			{
				float t = timer / time;
				float num = Mathf.Lerp(last, newCur, t);
				sb.Clear();
				sb.Append($"{(int)num}");
				txts_Value[index].SetLocalText(sb.ToString());
				fl_Value[index].fillAmount = num / (float)maxValue[index];
				timer += Time.deltaTime;
				yield return null;
			}
			txts_Value[index].SetLocalText(newCur.ToString());
		}
	}

	public AttriManager GetAttri()
	{
		return attri_Player;
	}

	public int GetMaxValue(int i)
	{
		return maxValue[i];
	}

	public static int[] GetAttris(int iIndex, int jIndex)
	{
		if (iIndex < 0 || iIndex >= datas.GetLength(0))
		{
			return null;
		}
		if (jIndex < 0 || jIndex >= datas.GetLength(1))
		{
			return null;
		}
		int[] array = new int[datas.GetLength(2)];
		for (int i = 0; i < datas.GetLength(2); i++)
		{
			array[i] = datas[iIndex, jIndex, i];
		}
		return array;
	}

	public static bool IsZhanDouShuXing(int attri)
	{
		for (int i = 0; i < datas.GetLength(2); i++)
		{
			if (datas[0, 0, i] == attri)
			{
				return true;
			}
		}
		return false;
	}

	private void OnInputNameEnd(string param)
	{
		if (!Tools.IsStrAvailable(param) || !KeywordFilter.CanPass(param))
		{
			btn_Next.interactable = false;
			ExUtils.SetUIGray(btn_Next.gameObject);
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			return;
		}
		nameInput = param;
		if (go_Talent.activeSelf)
		{
			btn_Next.interactable = true;
			ExUtils.SetUIGray(btn_Next.gameObject, isGrey: false);
		}
	}

	private void OnOpenBase()
	{
		go_Taiji.SetActive(value: false);
		txt_Des.gameObject.SetActive(value: false);
		OnShowFengJianMiXin(AppGame.Instance.showFengJianMiXin);
		btn_Next.interactable = false;
		ExUtils.SetUIGray(btn_Next.gameObject);
		if_Name.onEndEdit.AddListener(OnInputNameEnd);
		for (int i = 0; i < btns_Chose.Length; i++)
		{
			if (i == 0)
			{
				btns_Chose[i].onClick.AddListener(delegate
				{
					selectedType = TimeType.YEAR;
					OnBtnSelectClicked();
				});
				year = DateTime.Now.Year - 20;
				txts_Chose[i].SetLocalText(year.ToString());
			}
			if (i == 1)
			{
				btns_Chose[i].onClick.AddListener(delegate
				{
					selectedType = TimeType.MONTH;
					OnBtnSelectClicked();
				});
				month = DateTime.Now.Month;
				txts_Chose[i].SetLocalText(month.ToString());
			}
			if (i == 2)
			{
				btns_Chose[i].onClick.AddListener(delegate
				{
					selectedType = TimeType.DAY;
					OnBtnSelectClicked();
				});
				day = DateTime.Now.Day;
				txts_Chose[i].SetLocalText(day.ToString());
			}
			if (i == 3)
			{
				btns_Chose[i].onClick.AddListener(delegate
				{
					selectedType = TimeType.HOUR;
					OnBtnSelectClicked();
				});
			}
		}
		InitDatas();
		hour = -1;
		btn_PanelMask.onClick.AddListener(delegate
		{
			lastType = TimeType.COUNT;
			btn_PanelMask.gameObject.SetActive(value: false);
			rtf_SelectPanel.gameObject.SetActive(value: false);
		});
		btn_PanelMask.gameObject.SetActive(value: false);
		rtf_SelectPanel.gameObject.SetActive(value: false);
		txt_Des.SetLocalText(LocalString.jianyan);
		nameInput = LocalString.playerNames_1;
		if_Name.text = nameInput;
		go_Talent.SetActive(value: false);
		maxPoint = Horoscope.GetMaxWeight();
	}

	public void OnNameDiceClick()
	{
		string randomName = "";
		RandomName.RandomNameStr(NpcProBaseType.NPBT_MALE, ref randomName);
		nameInput = randomName;
		if_Name.text = nameInput;
		if (go_Talent.activeSelf)
		{
			btn_Next.interactable = true;
			ExUtils.SetUIGray(btn_Next.gameObject, isGrey: false);
		}
	}

	public void OnBtnSelectClicked()
	{
		if (selectedType == lastType)
		{
			lastType = TimeType.COUNT;
			btn_PanelMask.gameObject.SetActive(value: false);
			rtf_SelectPanel.gameObject.SetActive(value: false);
			return;
		}
		int num = (int)selectedType;
		rtf_SelectPanel.anchoredPosition = rtfs_PanelPos[num].anchoredPosition;
		if (selectedType == TimeType.DAY)
		{
			InitDays();
		}
		List<UIItemData> dataProvider = timeDatas[num];
		uiGrid.DataProvider = dataProvider;
		selectedIndex = GetSelectedIndex(txts_Chose[(int)selectedType].text);
		if (selectedIndex > -1)
		{
			float num2 = (float)selectedIndex / (float)(timeDatas[(int)selectedType].Count - 1);
			sr_Panel.verticalNormalizedPosition = 1f - num2;
			uiGrid.gameObject.transform.GetChild(selectedIndex).GetComponent<TimeItemSlot>().SetSelected(selected: true);
		}
		IsOpenPanel = true;
		btn_PanelMask.gameObject.SetActive(value: true);
		rtf_SelectPanel.gameObject.SetActive(value: true);
		lastType = selectedType;
	}

	private void SetText()
	{
		if (year <= 0 || month < 0 || day < 0 || hour < 0 || hour >= LocalStringArray.DI_ZHI.Count)
		{
			return;
		}
		DateTime solar = new DateTime(year, month, day);
		string celestialStemAndTerrestrialBranch = Tools.GetCelestialStemAndTerrestrialBranch(year);
		string text = Tools.SolarToChineseLunisolarMonth(solar);
		string text2 = Tools.SolarToChineseLunisolarDay(solar);
		string text3 = LocalStringArray.DI_ZHI[hour];
		txt_Time.SetLocalText(celestialStemAndTerrestrialBranch + text + text2);
		txt_Time.color = new Color(58f / 85f, 66f / 85f, 0.75686276f);
		int num = 0;
		celestialStemAndTerrestrialBranch = celestialStemAndTerrestrialBranch.Replace("年", "");
		string text4 = "子分数和总分数：";
		Horoscope horoscope;
		for (int i = 1; i < 6; i++)
		{
			horoscope = null;
			switch ((Horoscope.HoroscopeType)i)
			{
			case Horoscope.HoroscopeType.TIANDI:
				horoscope = Horoscope.GetInfo(i, celestialStemAndTerrestrialBranch);
				if (horoscope == null)
				{
					DebugManager.ExDebugLogErrorFormat("没找到{0}年({y})的数据", year, celestialStemAndTerrestrialBranch);
				}
				else
				{
					text4 += $"年：{horoscope.weight} ※ ";
				}
				break;
			case Horoscope.HoroscopeType.YUE:
				horoscope = Horoscope.GetInfo(i, GetLunarIndex(TimeType.MONTH, text));
				if (horoscope == null)
				{
					DebugManager.ExDebugLogErrorFormat("没找到{0}月的数据", text);
				}
				else
				{
					text4 += $"月：{horoscope.weight} ※ ";
				}
				break;
			case Horoscope.HoroscopeType.TIAN:
				horoscope = Horoscope.GetInfo(i, GetLunarIndex(TimeType.DAY, text2));
				if (horoscope == null)
				{
					DebugManager.ExDebugLogErrorFormat("没找到{0}的数据", text2);
				}
				else
				{
					text4 += $"日：{horoscope.weight} ※ ";
				}
				break;
			case Horoscope.HoroscopeType.SHICHEN:
				horoscope = Horoscope.GetInfo(i, hour + 1);
				if (horoscope == null)
				{
					DebugManager.ExDebugLogErrorFormat("没找到{0}时的数据", text3);
				}
				else
				{
					text4 += $"时：{horoscope.weight} ※ ";
				}
				break;
			}
			if (horoscope != null)
			{
				num += horoscope.weight;
			}
		}
		text4 += $"总：{num}";
		horoscope = Horoscope.GetPoint(5, num);
		if (horoscope == null)
		{
			text4 += $" ※ 没找到权重为{num}的数据";
		}
		DebugManager.ExDebugLogWarning(text4);
		if (horoscope != null)
		{
			float weight = (float)num / (float)maxPoint;
			RefreshTalent(weight);
			string origStringLangByStr = DataManager.GetOrigStringLangByStr(horoscope.des);
			txt_Des.SetLocalText(string.Format(LocalString.jianyan2, origStringLangByStr, horoscope.result));
		}
		if (DateTime.Now.Year - year <= 18)
		{
			Tools.MsgBox(LocalString.x18, null, confirmBtnOnly: true);
		}
		else if (!Tools.IsStrAvailable(nameInput) || !KeywordFilter.CanPass(nameInput))
		{
			btn_Next.interactable = false;
			ExUtils.SetUIGray(btn_Next.gameObject);
		}
		else
		{
			btn_Next.interactable = true;
			ExUtils.SetUIGray(btn_Next.gameObject, isGrey: false);
		}
	}

	private void RefreshTalent(float weight)
	{
		bool flag = !go_Talent.activeSelf;
		go_Talent.SetActive(value: true);
		talents = Talentprotype.GetTalentByWeight(weight, 0);
		for (int i = 0; i < talents.Length; i++)
		{
			Talentprotype infoById = Talentprotype.GetInfoById(talents[i]);
			if (infoById != null)
			{
				txts_Talents[i].SetLocalText(Stringlang.GetStr(infoById.name));
				txts_TalentsDes[i].SetLocalText(Stringlang.GetStr(infoById.desc));
			}
		}
		if (flag)
		{
			ShowTianFu(null);
		}
	}

	private void InitDatas()
	{
		for (int i = 0; i < 4; i++)
		{
			timeDatas[i] = new List<UIItemData>();
		}
		for (int j = 1900; j <= DateTime.Now.Year; j++)
		{
			TimeItemData item = new TimeItemData(TimeType.YEAR, j);
			timeDatas[0].Add(item);
		}
		for (int k = 0; k < LocalStringArray.LUNAR.Length; k++)
		{
			TimeItemData item = new TimeItemData(TimeType.MONTH, k + 1);
			timeDatas[1].Add(item);
		}
		InitDays();
		for (int l = 0; l < LocalStringArray.DI_ZHI.Count; l++)
		{
			TimeItemData item = new TimeItemData(TimeType.HOUR, l);
			timeDatas[3].Add(item);
		}
	}

	private void InitDays()
	{
		timeDatas[2].Clear();
		for (int i = 0; i < DateTime.DaysInMonth(year, month); i++)
		{
			TimeItemData item = new TimeItemData(TimeType.DAY, i + 1);
			timeDatas[2].Add(item);
		}
	}

	public void OnItemSelected(UIItemSlot selected)
	{
		if (selected != null)
		{
			TimeItemSlot timeItemSlot = selected as TimeItemSlot;
			if (timeItemSlot != null && timeItemSlot.Data != null)
			{
				switch (timeItemSlot.Data.type)
				{
				case TimeType.YEAR:
					year = timeItemSlot.Data.data;
					txts_Chose[0].SetLocalText(timeItemSlot.Data.content);
					break;
				case TimeType.MONTH:
					month = timeItemSlot.Data.data;
					txts_Chose[1].SetLocalText(timeItemSlot.Data.content);
					break;
				case TimeType.DAY:
					day = timeItemSlot.Data.data;
					txts_Chose[2].SetLocalText(timeItemSlot.Data.content);
					break;
				case TimeType.HOUR:
					hour = timeItemSlot.Data.data;
					txts_Chose[3].SetLocalText(timeItemSlot.Data.content);
					break;
				}
			}
		}
		SetText();
	}

	private int GetLunarIndex(TimeType type, string data)
	{
		switch (type)
		{
		case TimeType.MONTH:
		{
			for (int j = 0; j < LocalStringArray.LUNAR.Length; j++)
			{
				if (data.Equals(LocalStringArray.LUNAR[j]))
				{
					return j + 1;
				}
			}
			break;
		}
		case TimeType.DAY:
		{
			for (int i = 0; i < LocalStringArray.LUNARDAY.Length; i++)
			{
				if (data.Equals(LocalStringArray.LUNARDAY[i]))
				{
					return i + 1;
				}
			}
			break;
		}
		}
		return 0;
	}

	private int GetSelectedIndex(string content)
	{
		List<UIItemData> list = timeDatas[(int)selectedType];
		int num = 0;
		int num2 = list.Count - 1;
		while (num < num2)
		{
			TimeItemData timeItemData = list[num] as TimeItemData;
			TimeItemData timeItemData2 = list[num2] as TimeItemData;
			if (timeItemData.content.Equals(content))
			{
				return num;
			}
			if (timeItemData2.content.Equals(content))
			{
				return num2;
			}
			num++;
			num2--;
		}
		return -1;
	}

	public void SetUnselected()
	{
		if (IsOpenPanel && selectedIndex > -1)
		{
			uiGrid.gameObject.transform.GetChild(selectedIndex).GetComponent<TimeItemSlot>().SetSelected(selected: false);
			IsOpenPanel = false;
		}
	}

	public void OnShowFengJianMiXin(bool show)
	{
		go_Taiji.SetActive(show);
		txt_Des.gameObject.SetActive(show);
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		RegisterBtnEvents();
	}

	private void RegisterBtnEvents()
	{
		OnOpenBase();
		OpenAttriPanel();
		OpenTipPanel();
		page = 0;
		OpenPanel();
		btn_Next.onClick.AddListener(OnBtnNextClicked);
		btn_Back.onClick.AddListener(OnBtnBackClicked);
	}

	private void OnBtnNextClicked()
	{
		next = true;
		back = false;
		if (++page >= go_Panels.Length)
		{
			page--;
		}
		else
		{
			OpenPanel();
		}
	}

	private void OnBtnBackClicked()
	{
		next = false;
		back = true;
		page--;
		if (page < 0)
		{
			Tools.PlayCloud(toScreen: true, OpenPanel, reverse: true, flashScreen: true);
		}
		else
		{
			OpenPanel();
		}
	}

	private void OpenPanel()
	{
		if (page < 0)
		{
			MainUILayer.Instance.FindOrElsePushForm("LoginViewNew");
			if (!Form.SafeClose(GetFormType()))
			{
				Close();
			}
		}
		else if (page == 1 && next && !back)
		{
			List<UnityAction> list = new List<UnityAction>();
			list.Add(delegate
			{
				PanelStatus();
			});
			list.Add(delegate
			{
				ShowBaGua(new List<UnityAction>
				{
					delegate
					{
						go_Left.SetActive(value: true);
					},
					delegate
					{
						go_Right.SetActive(value: true);
					},
					delegate
					{
						ShowTouZi(null);
					},
					delegate
					{
						ShowQiXue(null);
					}
				});
			});
			list.Add(delegate
			{
				go_Left.SetActive(value: false);
			});
			list.Add(delegate
			{
				go_Right.SetActive(value: false);
			});
			HideShengChen(list);
			HideTianFu(null);
		}
		else if (page == 0 && !next && back)
		{
			List<UnityAction> list2 = new List<UnityAction>();
			list2.Add(delegate
			{
				HideBaGua(new List<UnityAction>
				{
					delegate
					{
						PanelStatus();
					},
					delegate
					{
						ShowShengChen(null);
					},
					delegate
					{
						ShowTianFu(null);
					}
				});
			});
			list2.Add(delegate
			{
				go_Left.SetActive(value: false);
				go_Right.SetActive(value: false);
			});
			HideTouZi(list2);
			HideQiXue(null);
		}
		else
		{
			PanelStatus();
		}
	}

	private void PanelStatus()
	{
		for (int i = 0; i < go_Panels.Length; i++)
		{
			go_Panels[i].SetActive(value: false);
		}
		if (page >= 0 && page < go_Panels.Length)
		{
			go_Panels[page].SetActive(value: true);
		}
		if (page == 2)
		{
			go_Panels[1].SetActive(value: true);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_INSTANTIATEVIEW;
	}

	private void SetInteractable(bool interact)
	{
		for (int i = 0; i < groups.Length; i++)
		{
			groups[i].interactable = interact;
		}
		btn_Back.interactable = interact;
		btn_Next.interactable = interact;
	}

	private void ShowShengChen(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: true, rtf_ViewShenChen, rtf_ShenChen, CutToType.TopToButtom, action));
	}

	private void HideShengChen(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: false, rtf_ViewShenChen, rtf_ShenChen, CutToType.ButtomToTop, action));
	}

	private void ShowBaGua(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: true, rtf_ViewBaGua, rtf_BaGua, CutToType.TopToButtom, action));
	}

	private void HideBaGua(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: false, rtf_ViewBaGua, rtf_BaGua, CutToType.ButtomToTop, action));
	}

	private void ShowTianFu(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: true, rtf_ViewTianFu, rtf_TianFu, CutToType.LeftToRight, action));
	}

	private void HideTianFu(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: false, rtf_ViewTianFu, rtf_TianFu, CutToType.RightToLeft, action));
	}

	private void ShowTouZi(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: true, rtf_ViewTouZi, rtf_TouZi, CutToType.RightToLeft, action));
	}

	private void HideTouZi(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: false, rtf_ViewTouZi, rtf_TouZi, CutToType.LeftToRight, action));
	}

	private void ShowQiXue(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: true, rtf_ViewQiXue, rtf_QiXue, CutToType.LeftToRight, action));
	}

	private void HideQiXue(List<UnityAction> action)
	{
		StartCoroutine(CutToRoot(show: false, rtf_ViewQiXue, rtf_QiXue, CutToType.RightToLeft, action));
	}

	private IEnumerator CutToRoot(bool show, RectTransform viewPort, RectTransform target, CutToType cutType, List<UnityAction> actions)
	{
		SetInteractable(interact: false);
		float distance = 0f;
		Vector2 originalPos = viewPort.anchoredPosition;
		switch (cutType)
		{
		case CutToType.TopToButtom:
			distance = target.rect.height;
			viewPort.anchoredPosition = (show ? new Vector2(viewPort.anchoredPosition.x, viewPort.anchoredPosition.y + distance) : viewPort.anchoredPosition);
			target.anchoredPosition = (show ? new Vector2(target.anchoredPosition.x, 0f - distance) : Vector2.zero);
			break;
		case CutToType.ButtomToTop:
			distance = target.rect.height;
			viewPort.anchoredPosition = (show ? new Vector2(viewPort.anchoredPosition.x, viewPort.anchoredPosition.y - distance) : viewPort.anchoredPosition);
			target.anchoredPosition = (show ? new Vector2(target.anchoredPosition.x, distance) : Vector2.zero);
			break;
		case CutToType.LeftToRight:
			distance = target.rect.width;
			viewPort.anchoredPosition = (show ? new Vector2(viewPort.anchoredPosition.x - distance, viewPort.anchoredPosition.y) : viewPort.anchoredPosition);
			target.anchoredPosition = (show ? new Vector2(distance, target.anchoredPosition.y) : Vector2.zero);
			break;
		case CutToType.RightToLeft:
			distance = target.rect.width;
			viewPort.anchoredPosition = (show ? new Vector2(viewPort.anchoredPosition.x + distance, viewPort.anchoredPosition.y) : viewPort.anchoredPosition);
			target.anchoredPosition = (show ? new Vector2(0f - distance, target.anchoredPosition.y) : Vector2.zero);
			break;
		}
		float time = 0.75f;
		float timer = 0f;
		float start = ((cutType == CutToType.ButtomToTop || cutType == CutToType.TopToButtom) ? viewPort.anchoredPosition.y : viewPort.anchoredPosition.x);
		while (timer < time)
		{
			float t = timer / time;
			switch (cutType)
			{
			case CutToType.TopToButtom:
			{
				float x = Mathf.Lerp(start, start - distance, t);
				viewPort.anchoredPosition = new Vector2(viewPort.anchoredPosition.x, x);
				float x2 = (show ? Mathf.Lerp(0f - distance, 0f, t) : Mathf.Lerp(0f, distance, t));
				target.anchoredPosition = new Vector2(target.anchoredPosition.x, x2);
				break;
			}
			case CutToType.ButtomToTop:
			{
				float x = Mathf.Lerp(start, start + distance, t);
				viewPort.anchoredPosition = new Vector2(viewPort.anchoredPosition.x, x);
				float x2 = (show ? Mathf.Lerp(distance, 0f, t) : Mathf.Lerp(0f, 0f - distance, t));
				target.anchoredPosition = new Vector2(target.anchoredPosition.x, x2);
				break;
			}
			case CutToType.LeftToRight:
			{
				float x = Mathf.Lerp(start, start + distance, t);
				viewPort.anchoredPosition = new Vector2(x, viewPort.anchoredPosition.y);
				float x2 = (show ? Mathf.Lerp(distance, 0f, t) : Mathf.Lerp(0f, 0f - distance, t));
				target.anchoredPosition = new Vector2(x2, target.anchoredPosition.y);
				break;
			}
			case CutToType.RightToLeft:
			{
				float x = Mathf.Lerp(start, start - distance, t);
				viewPort.anchoredPosition = new Vector2(x, viewPort.anchoredPosition.y);
				float x2 = (show ? Mathf.Lerp(0f - distance, 0f, t) : Mathf.Lerp(0f, distance, t));
				target.anchoredPosition = new Vector2(x2, target.anchoredPosition.y);
				break;
			}
			}
			timer += Time.deltaTime;
			yield return null;
		}
		if (actions != null)
		{
			for (int i = 0; i < actions.Count; i++)
			{
				actions[i]?.Invoke();
			}
		}
		SetInteractable(interact: true);
		viewPort.anchoredPosition = originalPos;
		target.anchoredPosition = Vector2.zero;
	}

	private void OpenTipPanel()
	{
		btn_Comfirm.onClick.AddListener(Confirm);
		btn_Cancel.onClick.AddListener(OnBtnBackClicked);
		btn_Mask.onClick.AddListener(OnBtnBackClicked);
	}

	private void Confirm()
	{
		btn_Comfirm.interactable = false;
		Tools.PlayCloud(toScreen: true, OnConfirm, reverse: true, flashScreen: true);
	}

	private void OnConfirm()
	{
		Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_LOGIN);
		if (!form.SafeClose())
		{
			form.Close();
		}
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			for (int i = 0; i < 95; i++)
			{
				int value = 0;
				if (attri_Player.m_value.ContainsKey(0) && attri_Player.m_value[0].TryGetValue((short)i, out value))
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)i, value);
				}
			}
			WorldManager.Instance.m_PlayerEntity.GetNpcTalents()?.Clear();
			if (talents.Length != 0)
			{
				WorldManager.Instance.m_PlayerEntity.InitTalentlist();
			}
			for (int j = 0; j < talents.Length; j++)
			{
				WorldManager.Instance.m_PlayerEntity.GetNpcTalents().Add(talents[j]);
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
			WorldManager.Instance.m_PlayerEntity.m_name = nameInput;
		}
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ResetFieldFull();
		Singleton<SectSystem>.Instance.ModifySectMember(0, WorldManager.Instance.m_PlayerEntity, showMsg: false);
		RelationShipManager.Instance.InitNpcDefalutHaoGanToPlayer();
		Singleton<SectSystem>.Instance.AddSectMemberToSectSystemWhenFirstGame();
		Singleton<NpcBubbleChatRegulator>.Instance.ClearBubble();
		AppGame.Instance.m_bNewGameLoad = false;
		PlayerController.Instance.SetCameraFollow();
		if (!AppGame.Instance.m_MobileTest && AppGame.Instance.useOldMainView)
		{
			MainUILayer.Instance.PushForm("MainViewOld");
		}
		else
		{
			MainUILayer.Instance.PushForm("MainView");
		}
		if (LoginViewNew.loadVirtualCamera != null)
		{
			LoginViewNew.loadVirtualCamera.enabled = false;
		}
		WorldManager.Instance.SetCurMapInfo(1);
	}
}
