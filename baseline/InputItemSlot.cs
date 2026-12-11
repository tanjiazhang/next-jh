using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class InputItemSlot : UIItemSlot
{
	[SerializeField]
	private Button btn_First;

	[SerializeField]
	private Button btn_Second;

	[SerializeField]
	private Text txt_First;

	[SerializeField]
	private Text txt_Second;

	[SerializeField]
	private Text txt_Des;

	[SerializeField]
	private Image[] img_Mouse;

	[SerializeField]
	private Sprite[] sp_Mouse;

	[SerializeField]
	private InputView view;

	[SerializeField]
	private GameObject[] go_Cursors;

	private InputData data;

	private bool editingFirst;

	private bool editingSecond;

	private bool editing;

	private bool inputing;

	private List<KeyCode> input1 = new List<KeyCode>();

	private List<KeyCode> input2 = new List<KeyCode>();

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		btn_First.onClick.AddListener(OnFirstClicked);
		btn_Second.onClick.AddListener(OnSecondClicked);
	}

	protected override void Update()
	{
		base.Update();
		if (editing)
		{
			if (editingFirst)
			{
				OnEdit(input1);
			}
			if (editingSecond)
			{
				OnEdit(input2);
			}
		}
	}

	private void OnFirstClicked()
	{
		if (!data.IsFMouse() && !data.IsSMouse())
		{
			input1 = new List<KeyCode>();
			editing = true;
			editingFirst = true;
			editingSecond = false;
			inputing = false;
			txt_First.text = string.Empty;
			img_Mouse[0].gameObject.SetActive(value: false);
			StartCoroutine(CursorEffect(go_Cursors[0]));
		}
	}

	private void OnSecondClicked()
	{
		if (!data.IsFMouse() && !data.IsSMouse())
		{
			input2 = new List<KeyCode>();
			editing = true;
			editingFirst = false;
			editingSecond = true;
			inputing = false;
			txt_Second.text = string.Empty;
			img_Mouse[1].gameObject.SetActive(value: false);
			StartCoroutine(CursorEffect(go_Cursors[1]));
		}
	}

	private void OnEdit(List<KeyCode> lst)
	{
		if (Input.anyKey)
		{
			inputing = true;
			{
				foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
				{
					if (!Input.GetKey(value))
					{
						continue;
					}
					if (lst.Contains(value))
					{
						break;
					}
					if (IsMouseBtn(value))
					{
						if (lst.Count <= 0)
						{
							OnEditEnd(apply: false);
						}
						else
						{
							OnEditEnd();
						}
						break;
					}
					if (value == KeyCode.KeypadEnter || value == KeyCode.Return)
					{
						OnEditEnd();
						break;
					}
					if (lst.Count > 0 && IsMouseBtn(value))
					{
						OnEditEnd();
						break;
					}
					lst.Add(value);
					if (lst.Count >= ExInputSystem.MACKEYNUM)
					{
						OnEditEnd();
						break;
					}
				}
				return;
			}
		}
		if (inputing)
		{
			inputing = false;
			OnEditEnd();
		}
	}

	private void OnEditEnd(bool apply = true)
	{
		editing = false;
		if (apply)
		{
			List<KeyCode> list = (editingFirst ? input1 : input2);
			data.UpdateKeys(list.ToArray(), editingSecond);
			editingFirst = false;
			editingSecond = false;
		}
		else
		{
			editingFirst = false;
			editingSecond = false;
		}
		view.UpdateInputData(data);
	}

	protected override void OnReset()
	{
		base.OnReset();
		go_Cursors[0].SetActive(value: false);
		go_Cursors[1].SetActive(value: false);
		if (data == null)
		{
			data = GetItemData<InputData>();
		}
		if (data != null)
		{
			for (int i = 0; i < img_Mouse.Length; i++)
			{
				img_Mouse[i].gameObject.SetActive(value: false);
			}
			KeyList config = data.GetConfig();
			txt_Des.text = ((data.Value != KeyValue.LensRotate) ? Stringlang.GetStr(config.keydes) : (Stringlang.GetStr(config.keydes) + LocalString.longclick));
			string keysDes = Singleton<ExInputSystem>.Instance.GetKeysDes((KeyValue)config.keyvalue);
			if (keysDes.Contains("Mouse"))
			{
				txt_First.text = string.Empty;
				keysDes = keysDes.Substring(5, 1);
				img_Mouse[0].sprite = sp_Mouse[int.Parse(keysDes)];
				img_Mouse[0].gameObject.SetActive(value: true);
			}
			else
			{
				txt_First.text = keysDes;
			}
			keysDes = Singleton<ExInputSystem>.Instance.GetKeysDes((KeyValue)config.keyvalue, getCustom: true);
			if (keysDes.Contains("Mouse"))
			{
				txt_Second.text = string.Empty;
				keysDes = keysDes.Substring(5, 1);
				img_Mouse[1].sprite = sp_Mouse[int.Parse(keysDes)];
				img_Mouse[1].gameObject.SetActive(value: true);
			}
			else
			{
				txt_Second.text = keysDes;
			}
		}
	}

	private bool IsMouseBtn(KeyCode key)
	{
		if (key >= KeyCode.Mouse0)
		{
			return key <= KeyCode.Mouse2;
		}
		return false;
	}

	private IEnumerator CursorEffect(GameObject cursor)
	{
		float frequency = 0.12f;
		float timer = frequency;
		bool show = true;
		while (editing)
		{
			timer = (show ? (timer - Time.deltaTime) : (timer + Time.deltaTime));
			if (timer > frequency)
			{
				show = true;
			}
			else if (timer < 0f)
			{
				show = false;
			}
			cursor.SetActive(show);
			yield return null;
		}
		cursor.SetActive(value: false);
	}
}
