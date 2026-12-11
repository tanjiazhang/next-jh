using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShuangXiuView : Form
{
	public class AttriCaculateResult
	{
		public int attriType;

		public int offset;

		public int attri_add_1;

		public int attri_add_2;

		public bool isMedicine;

		public AttriCaculateResult()
		{
		}

		public AttriCaculateResult(int type, int value_1, int value_2)
		{
			attriType = type;
			offset = Mathf.Abs(value_1 - value_2);
			int num = value_1 + value_2;
			int num2 = 2 + Mathf.RoundToInt(3f * (float)offset / (float)num);
			attri_add_1 = 1 + Mathf.RoundToInt((float)(num2 - 2) * (float)value_1 / (float)num);
			attri_add_2 = num2 - attri_add_1;
		}
	}

	private static ShuangXiuView _instance;

	[Space]
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Button btn_Start;

	[SerializeField]
	private Button btn_Finish;

	[Header("人物面板")]
	[SerializeField]
	private Image img_LeftIcon;

	[SerializeField]
	private TextMeshProUGUI txt_LeftName;

	[SerializeField]
	private Image img_RightIcon;

	[SerializeField]
	private TextMeshProUGUI txt_RightName;

	[SerializeField]
	private RectTransform rect_Effect;

	[Space]
	[Header("秘药选择")]
	[SerializeField]
	private ShuangXiuMedicineInfoPanel infoPanel;

	[SerializeField]
	private ShuangXiuMedicineSelectAdapter medicineGrid;

	private int m_CurMedicineId = -1;

	[Header("修炼结果")]
	[SerializeField]
	private ShuangXiuResultPanel resultPanel;

	private Dictionary<int, int> medicineInfoDict = new Dictionary<int, int>();

	private List<AttriCaculateResult> resultList = new List<AttriCaculateResult>();

	public NpcEntity npcEntity;

	private Tweener tween_Effect;

	private static List<AttriType> compareAttriType = new List<AttriType>
	{
		AttriType.DaoFa,
		AttriType.JianShu,
		AttriType.BoJi,
		AttriType.QiangGun,
		AttriType.Anqi,
		AttriType.BinXue,
		AttriType.GuiXue,
		AttriType.DaoXue,
		AttriType.FoXue,
		AttriType.RuXue,
		AttriType.MoXue,
		AttriType.MoFaXue,
		AttriType.NongXue,
		AttriType.LianDan,
		AttriType.LianQi,
		AttriType.QiaoShou,
		AttriType.FengRen,
		AttriType.NiangJiu,
		AttriType.PenRen,
		AttriType.QinYi,
		AttriType.QiYi,
		AttriType.ShuFa,
		AttriType.HuaDao,
		AttriType.JiuLiang,
		AttriType.ChuiDiao
	};

	public static ShuangXiuView Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = (ShuangXiuView)MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHUANGXIU, "ShuangXiuView");
			}
			return _instance;
		}
	}

	public PlayerEntity playerEntity => WorldManager.Instance.m_PlayerEntity;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHUANGXIU;
	}

	protected override void Awake()
	{
		base.Awake();
		btn_Close.onClick.AddListener(OnClickClose);
		btn_Start.onClick.AddListener(OnBtnStartClick);
		btn_Finish.onClick.AddListener(OnBtnFinishClick);
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.ShuangXiu);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.ShuangXiu);
	}

	public void Open(long guid)
	{
		base.Open();
		npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		if (npcEntity == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("双修对象为空");
			}
			OnClickClose();
			return;
		}
		GetMedicineInfo();
		m_CurMedicineId = -1;
		img_LeftIcon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, playerEntity.modelClothesId.ToString());
		img_LeftIcon.SetNativeSize();
		txt_LeftName.SetLocalText(playerEntity.GetNpcName());
		img_RightIcon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
		txt_RightName.SetLocalText(npcEntity.GetNpcName());
		img_RightIcon.SetNativeSize();
		btn_Start.SetActivate(active: true);
		btn_Finish.SetActivate(active: false);
		infoPanel.OpenPanel(m_CurMedicineId);
		resultPanel.ClosePanel();
		List<ShuangXiuMedicineData> list = new List<ShuangXiuMedicineData>();
		ShuangXiuMedicineData shuangXiuMedicineData = new ShuangXiuMedicineData();
		shuangXiuMedicineData.itemId = -1;
		list.Add(shuangXiuMedicineData);
		foreach (KeyValuePair<int, int> item in medicineInfoDict)
		{
			shuangXiuMedicineData = new ShuangXiuMedicineData();
			shuangXiuMedicineData.itemId = item.Key;
			shuangXiuMedicineData.costAmount = item.Value;
			list.Add(shuangXiuMedicineData);
		}
		medicineGrid.SetItems(list);
		medicineGrid.AutoSelectFirst();
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public override void Close()
	{
		base.Close();
		if (resultList.Count > 0)
		{
			AddAttri();
		}
	}

	private void StartOrEndEffect(bool isStart)
	{
		if (tween_Effect != null)
		{
			tween_Effect.Kill();
		}
		if (isStart)
		{
			tween_Effect = rect_Effect.DOLocalRotate(new Vector3(0f, 0f, rect_Effect.transform.localEulerAngles.z + 360f), 2.4f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}
	}

	public void SelectMedicine(int itemId)
	{
		m_CurMedicineId = itemId;
		infoPanel.RefreshPanel(itemId);
	}

	private void OnBtnStartClick()
	{
		if (playerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 50)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.no50jingli);
			return;
		}
		if (m_CurMedicineId != -1 && playerEntity.m_itemStorage.GetItemCount(m_CurMedicineId) < medicineInfoDict[m_CurMedicineId])
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.nomedical);
			return;
		}
		if (m_CurMedicineId != -1)
		{
			playerEntity.m_itemStorage.RemoveItem(m_CurMedicineId, medicineInfoDict[m_CurMedicineId]);
		}
		playerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -50);
		GetResult();
		infoPanel.ClosePanel();
		StartOrEndEffect(isStart: true);
		resultPanel.OpenPanel(resultList, delegate
		{
			StartOrEndEffect(isStart: false);
			btn_Finish.SetActivate(active: true);
			AddAttri();
		});
		btn_Start.SetActivate(active: false);
	}

	private void OnBtnFinishClick()
	{
		resultPanel.ClosePanel();
		StartOrEndEffect(isStart: false);
		infoPanel.OpenPanel(m_CurMedicineId);
		medicineGrid.Refresh();
		btn_Start.SetActivate(active: true);
		btn_Finish.SetActivate(active: false);
	}

	private void AddAttri()
	{
		for (int i = 0; i < resultList.Count; i++)
		{
			playerEntity.m_AttriManager.ModAttriField((AttriType)resultList[i].attriType, resultList[i].attri_add_1);
			npcEntity.m_AttriManager.ModAttriField((AttriType)resultList[i].attriType, resultList[i].attri_add_2);
		}
		resultList.Clear();
	}

	private void GetResult()
	{
		List<AttriCaculateResult> list = new List<AttriCaculateResult>();
		AttriCaculateResult attriCaculateResult = null;
		for (int i = 0; i < compareAttriType.Count; i++)
		{
			attriCaculateResult = new AttriCaculateResult((int)compareAttriType[i], playerEntity.m_AttriManager.GetAttriResult(compareAttriType[i]), npcEntity.m_AttriManager.GetAttriResult(compareAttriType[i]));
			list.Add(attriCaculateResult);
		}
		list.Sort(delegate(AttriCaculateResult v1, AttriCaculateResult v2)
		{
			if (v1.offset == v2.offset)
			{
				return 0;
			}
			return (v1.offset > v2.offset) ? 1 : (-1);
		});
		resultList.Clear();
		Tuple<int, int, bool> medicineEffect = GetMedicineEffect();
		for (int num = 0; num < 2 + medicineEffect.Item1; num++)
		{
			attriCaculateResult = list[num];
			if (medicineEffect.Item3)
			{
				attriCaculateResult.attri_add_1 *= medicineEffect.Item2;
				attriCaculateResult.attri_add_2 *= medicineEffect.Item2;
				attriCaculateResult.isMedicine = true;
			}
			else if (num >= 2)
			{
				attriCaculateResult.isMedicine = true;
			}
			resultList.Add(attriCaculateResult);
		}
	}

	private Tuple<int, int, bool> GetMedicineEffect()
	{
		int item = 0;
		int item2 = 1;
		bool item3 = false;
		if (m_CurMedicineId == 37766)
		{
			item = 1;
		}
		if (m_CurMedicineId == 37767)
		{
			item = 1;
			item2 = 2;
			item3 = true;
		}
		if (m_CurMedicineId == 37768)
		{
			item = 2;
		}
		if (m_CurMedicineId == 37769)
		{
			item = 2;
			item2 = 2;
			item3 = true;
		}
		return new Tuple<int, int, bool>(item, item2, item3);
	}

	private void GetMedicineInfo()
	{
		string[] array = CustomDataInfo.GetValue(5).Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("&");
			if (array2.Length < 2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("双修秘药配置不正确");
				}
				break;
			}
			int num = int.Parse(array2[0]);
			if (medicineInfoDict.ContainsKey(num))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"双修秘药{num}重复添加，请修改表中配置");
				}
			}
			else
			{
				medicineInfoDict[num] = int.Parse(array2[1]);
			}
		}
	}
}
