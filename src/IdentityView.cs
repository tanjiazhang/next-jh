using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IdentityView : Form, IPointerMoveHandler, IEventSystemHandler, IPointerClickHandler
{
	private static IdentityView instance;

	public Button closeBtn;

	public Button[] buttons;

	public Image[] buttonImgs;

	public IdentityPanel identityPanel;

	public RectTransform nodeRect;

	public RectTransform chooseParent;

	public List<RectTransform> choose;

	private List<Image> chooseImg = new List<Image>();

	private List<TextMeshProUGUI> chooseText = new List<TextMeshProUGUI>();

	private RectTransform[] btnRects;

	private Dictionary<IdentityPrototype.IdentityType, List<IdentityPrototype>> chooseDic = new Dictionary<IdentityPrototype.IdentityType, List<IdentityPrototype>>();

	private List<IdentityPrototype> choosed = new List<IdentityPrototype>();

	private List<IdentityPrototype> typeIdentities = new List<IdentityPrototype>();

	public GameObject[] banshuList;

	public Sprite[] bgSp;

	public Image bg;

	public List<TextMeshProUGUI> texts;

	private int index;

	private int lastIndex = -1;

	public static IdentityView Instance
	{
		get
		{
			if (instance == null)
			{
				instance = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_IDENTITY, "IdentityView") as IdentityView;
			}
			return instance;
		}
	}

	public List<IdentityPrototype> Choosed => choosed;

	public List<IdentityPrototype> TypeIdentities => typeIdentities;

	protected override void Awake()
	{
		base.Awake();
		closeBtn.onClick.AddListener(OnClickClose);
		btnRects = new RectTransform[buttons.Length];
		for (int i = 0; i < buttons.Length; i++)
		{
			btnRects[i] = (RectTransform)buttons[i].transform;
		}
		chooseImg.Add(choose[0].GetComponent<Image>());
		chooseText.Add(choose[0].GetComponentInChildren<TextMeshProUGUI>());
		chooseImg[0].enabled = false;
		AudioController.PlayBtn("system_shengfen");
		bg.sprite = bgSp[0];
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int j = 0; j < buttons.Length; j++)
		{
			int j2 = j;
			buttons[j].onClick.AddListener(delegate
			{
				OnClickShenfen(j2);
			});
		}
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.ShenFen);
		WorldManager.Instance.FreezeTime();
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.ShenFen);
		WorldManager.Instance.UnFreezeTime();
	}

	public override bool ProcessEscKey()
	{
		OnClickClose();
		return true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		identityPanel.SetActivate(active: false);
		chooseParent.SetActivate(active: false);
		for (IdentityPrototype.IdentityType identityType = IdentityPrototype.IdentityType.Begin; identityType < IdentityPrototype.IdentityType.Count; identityType++)
		{
			chooseDic.Add(identityType, IdentityPrototype.GetByGroup((int)identityType));
		}
		PlayerController.Instance.FinishMove();
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int i = 0; i < texts.Count; i++)
		{
			List<IdentityPrototype> list = chooseDic[(IdentityPrototype.IdentityType)(i + 1)];
			int num = -1;
			List<IdentityPrototype> list2 = new List<IdentityPrototype>();
			for (int j = 0; j < list.Count; j++)
			{
				IdentityPrototype identityPrototype = list[j];
				if (identityPrototype.type != num)
				{
					list2.Add(identityPrototype);
					num = identityPrototype.type;
				}
			}
			string text = "";
			for (int k = 0; k < list2.Count; k++)
			{
				text = text + Stringlang.GetStr(list2[k].typeName) + "\n";
			}
			texts[i].SetLocalText(text);
		}
	}

	private void OnClickShenfen(int index)
	{
		choosed = chooseDic[(IdentityPrototype.IdentityType)(index + 1)];
		int num = -1;
		typeIdentities.Clear();
		for (int i = 0; i < Instance.Choosed.Count; i++)
		{
			IdentityPrototype identityPrototype = Instance.Choosed[i];
			if (identityPrototype.type != num)
			{
				typeIdentities.Add(identityPrototype);
				num = identityPrototype.type;
			}
		}
		identityPanel.ShowIdentity(0);
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	public void OnPointerMove(PointerEventData eventData)
	{
		if (AppGame.Instance.m_MobileTest || identityPanel.gameObject.activeInHierarchy)
		{
			return;
		}
		if (chooseParent.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(chooseParent, Input.mousePosition, AppGame.Instance.uiCamera))
		{
			index = -1;
			for (int i = 0; i < choose.Count; i++)
			{
				bool flag = RectTransformUtility.RectangleContainsScreenPoint(choose[i], Input.mousePosition, AppGame.Instance.uiCamera);
				if (chooseImg[i].enabled != flag)
				{
					chooseImg[i].enabled = flag;
				}
				if (flag)
				{
					index = i;
				}
			}
			return;
		}
		if (chooseParent.gameObject.activeInHierarchy)
		{
			for (int j = 0; j < choose.Count; j++)
			{
				if (chooseImg[j].enabled)
				{
					chooseImg[j].enabled = false;
				}
			}
		}
		index = -1;
		for (int k = 0; k < buttonImgs.Length; k++)
		{
			if (buttonImgs[k].enabled)
			{
				buttonImgs[k].enabled = false;
			}
		}
		for (int l = 0; l < btnRects.Length; l++)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(btnRects[l], Input.mousePosition, AppGame.Instance.uiCamera))
			{
				index = l;
				switch (l)
				{
				case 0:
					choosed = chooseDic[IdentityPrototype.IdentityType.Begin];
					break;
				case 1:
					choosed = chooseDic[IdentityPrototype.IdentityType.Xueshi];
					break;
				case 2:
					choosed = chooseDic[IdentityPrototype.IdentityType.Jiyi];
					break;
				case 3:
					choosed = chooseDic[IdentityPrototype.IdentityType.Teshu];
					break;
				}
				break;
			}
		}
		if (index >= 0)
		{
			if (!buttonImgs[index].enabled)
			{
				buttonImgs[index].enabled = true;
			}
			AwakeChoose();
		}
		else
		{
			chooseParent.SetActivate(active: false);
		}
	}

	public void AwakeChoose()
	{
		if (lastIndex >= 0 && lastIndex != index)
		{
			chooseParent.SetActivate(active: false);
		}
		if (chooseParent.gameObject.activeInHierarchy)
		{
			return;
		}
		if (choosed.Count == 0)
		{
			chooseParent.SetActivate(active: false);
			return;
		}
		lastIndex = index;
		if (typeIdentities.Count > 0)
		{
			typeIdentities.Clear();
		}
		int num = -1;
		for (int i = 0; i < Instance.Choosed.Count; i++)
		{
			IdentityPrototype identityPrototype = Instance.Choosed[i];
			if (identityPrototype.type != num)
			{
				typeIdentities.Add(identityPrototype);
				num = identityPrototype.type;
			}
		}
		int num2 = typeIdentities.Count - choose.Count;
		chooseParent.SetActivate(active: true);
		for (int j = 0; j < num2; j++)
		{
			RectTransform rectTransform = Object.Instantiate(choose[0], chooseParent);
			choose.Add(rectTransform);
			chooseImg.Add(rectTransform.GetComponent<Image>());
			chooseText.Add(rectTransform.GetComponentInChildren<TextMeshProUGUI>());
		}
		for (int k = 0; k < choose.Count; k++)
		{
			choose[k].SetActivate(k < typeIdentities.Count);
			if (k < typeIdentities.Count)
			{
				chooseText[k].SetLocalText(Stringlang.GetStr(typeIdentities[k].typeName));
			}
		}
		AppGame.ScreenPointToLocalPointInRectangle(nodeRect, (Vector2)Input.mousePosition + Vector2.one * 16f, out var localPoint);
		chooseParent.localPosition = localPoint;
		LayoutRebuilder.ForceRebuildLayoutImmediate(chooseParent);
	}

	public void OnClickClose()
	{
		Form.SafeClose(GetFormType());
	}

	public override void Close()
	{
		base.Close();
		AudioController.PlayBtn("system_tongyongguan");
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_IDENTITY;
	}

	public IdentityPrototype GetPlayerIdentity(IdentityPrototype info)
	{
		IdentityPrototype result = null;
		AttriType attriType = AttriType.ATT_COUNT;
		IdentityPrototype.IdentityType identityType = (IdentityPrototype.IdentityType)info.group;
		if ((uint)(identityType - 1) <= 3u)
		{
			attriType = (AttriType)info.type;
			int num = Tools.GetSkillLevel(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType)) + 1;
			if (chooseDic.TryGetValue((IdentityPrototype.IdentityType)info.group, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value[i].type == info.type && value[i].level == num)
					{
						result = value[i];
						break;
					}
				}
			}
		}
		return result;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!AppGame.Instance.m_MobileTest && eventData.button == PointerEventData.InputButton.Left && chooseParent.gameObject.activeInHierarchy && index >= 0 && RectTransformUtility.RectangleContainsScreenPoint(chooseParent, eventData.position, AppGame.Instance.uiCamera))
		{
			identityPanel.ShowIdentity(index);
			chooseParent.SetActivate(active: false);
		}
	}
}
