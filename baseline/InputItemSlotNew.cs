using System;
using System.Collections;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputItemSlotNew : UIItemSlot
{
	[SerializeField]
	private Button btn_First;

	[SerializeField]
	private Button btn_Second;

	[SerializeField]
	private TextMeshProUGUI txt_First;

	[SerializeField]
	private TextMeshProUGUI txt_Second;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[SerializeField]
	private Image[] img_Mouse;

	[SerializeField]
	private Sprite[] sp_Mouse;

	[SerializeField]
	private InputViewNew view;

	[SerializeField]
	private GameObject[] go_Cursors;

	private KeyData data;

	private bool editingFirst;

	private bool editingSecond;

	private bool editing;

	private bool inputing;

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
				OnEdit(modFirst: true);
			}
			if (editingSecond)
			{
				OnEdit(modFirst: false);
			}
		}
	}

	private void OnFirstClicked()
	{
		txt_First.SetLocalText(string.Empty);
		img_Mouse[0].gameObject.SetActive(value: false);
		editing = true;
		editingFirst = true;
		editingSecond = false;
		inputing = false;
		StartCoroutine(CursorEffect(go_Cursors[0]));
	}

	private void OnSecondClicked()
	{
		txt_Second.SetLocalText(string.Empty);
		img_Mouse[1].gameObject.SetActive(value: false);
		editing = true;
		editingFirst = false;
		editingSecond = true;
		inputing = false;
		StartCoroutine(CursorEffect(go_Cursors[1]));
	}

	private void OnEdit(bool modFirst)
	{
		if (Input.anyKeyDown)
		{
			inputing = true;
			{
				foreach (object value in Enum.GetValues(typeof(KeyCode)))
				{
					if (!Input.GetKey((KeyCode)value))
					{
						continue;
					}
					if (modFirst)
					{
						data.first = (KeyCode)value;
						if (data.first == data.second)
						{
							data.second = KeyCode.None;
						}
					}
					else
					{
						data.second = (KeyCode)value;
						if (data.first == data.second)
						{
							data.first = KeyCode.None;
						}
					}
				}
				return;
			}
		}
		if (inputing)
		{
			inputing = false;
			editing = false;
			editingFirst = false;
			editingSecond = false;
			editingFirst = false;
			editingSecond = false;
			view.OnKeyChange(data);
			OnReset();
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		go_Cursors[0].SetActive(value: false);
		go_Cursors[1].SetActive(value: false);
		data = GetItemData<KeyData>();
		if (data != null)
		{
			img_Mouse[0].gameObject.SetActive(value: false);
			img_Mouse[1].gameObject.SetActive(value: false);
			txt_Des.SetLocalText(Stringlang.GetStr(data.Config.keydes));
			txt_First.SetLocalText("");
			txt_Second.SetLocalText("");
			if (IsMouseBtn(data.first))
			{
				img_Mouse[0].gameObject.SetActive(value: true);
				img_Mouse[0].sprite = sp_Mouse[int.Parse(data.GetDes())];
			}
			else
			{
				txt_First.SetLocalText(data.GetDes());
			}
			if (IsMouseBtn(data.second))
			{
				img_Mouse[1].gameObject.SetActive(value: true);
				img_Mouse[1].sprite = sp_Mouse[int.Parse(data.GetDes(getFirst: false))];
			}
			else
			{
				txt_Second.SetLocalText(data.GetDes(getFirst: false));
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
