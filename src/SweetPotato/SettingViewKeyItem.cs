using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class SettingViewKeyItem : MonoBehaviour
{
	public TextMeshProUGUI text;

	public RectTransform pkey;

	public RectTransform skey;

	public TextMeshProUGUI title;

	public RectTransform xian;

	public KeyData m_keydata;

	public Sprite[] sp_Mouse;

	private TextMeshProUGUI txt_First;

	private TextMeshProUGUI txt_Second;

	private Image img_First;

	private Image img_Second;

	private Image img_Firstselect;

	private Image img_Secondselect;

	private bool editing;

	private bool editingFirst;

	private bool editingSecond;

	private bool inputing;

	private Vector2 originsize;

	private static SettingViewKeyItem lastSelect;

	private void Awake()
	{
		txt_First = pkey.FindChildCustom<TextMeshProUGUI>("keyname");
		txt_Second = skey.FindChildCustom<TextMeshProUGUI>("keyname");
		img_First = pkey.FindChildCustom<Image>("shubiao");
		img_Second = skey.FindChildCustom<Image>("shubiao");
		img_Firstselect = pkey.FindChildCustom<Image>("select");
		img_Secondselect = skey.FindChildCustom<Image>("select");
		PointerInOutClickComponnet orAddComponent = pkey.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet orAddComponent2 = skey.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = delegate
		{
			OnFirstClicked();
		};
		orAddComponent2.On_MouseClick = delegate
		{
			OnSecondClicked();
		};
		originsize = GetComponent<RectTransform>().sizeDelta;
	}

	private void Update()
	{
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
						if (SettingViewNew.Instance.CheckAnjianChongtu(this, (KeyCode)value, isfirst: true))
						{
							m_keydata.first = (KeyCode)value;
							if (m_keydata.first == m_keydata.second)
							{
								m_keydata.second = KeyCode.None;
							}
						}
					}
					else if (SettingViewNew.Instance.CheckAnjianChongtu(this, (KeyCode)value, isfirst: false))
					{
						m_keydata.second = (KeyCode)value;
						if (m_keydata.first == m_keydata.second)
						{
							m_keydata.first = KeyCode.None;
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
			UnSelect();
			SettingViewNew.Instance.OnKeyChange(m_keydata);
			RefreshKeyUI();
			SettingViewNew.Instance.CloseMask();
		}
	}

	private void OnFirstClicked()
	{
		if (m_keydata != null && (m_keydata.Config.keyvalue == 1 || m_keydata.Config.keyvalue == 17))
		{
			return;
		}
		txt_First.SetLocalText(string.Empty);
		img_First.gameObject.SetActive(value: false);
		editing = true;
		editingFirst = true;
		editingSecond = false;
		inputing = false;
		img_Firstselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: false);
		img_Firstselect.SetActivate(active: true);
		if (lastSelect != this)
		{
			if (lastSelect != null)
			{
				UnSelect();
			}
			lastSelect = this;
		}
		SettingViewNew.Instance.OpenMask();
	}

	private void OnSecondClicked()
	{
		if (m_keydata != null && (m_keydata.Config.keyvalue == 1 || m_keydata.Config.keyvalue == 17))
		{
			return;
		}
		txt_Second.SetLocalText(string.Empty);
		img_Second.gameObject.SetActive(value: false);
		editing = true;
		editingFirst = false;
		editingSecond = true;
		inputing = false;
		img_Firstselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: true);
		if (lastSelect != this)
		{
			if (lastSelect != null)
			{
				UnSelect();
			}
			lastSelect = this;
		}
		SettingViewNew.Instance.OpenMask();
	}

	public void OnFugai()
	{
		RefreshKeyUI();
		SettingViewNew.Instance.OnKeyChange(m_keydata);
		UnSelect();
	}

	public void UnSelect()
	{
		lastSelect = null;
		img_Firstselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: false);
	}

	public void SetTitle(string _title, bool istop = false)
	{
		text.SetActivate(active: false);
		pkey.SetActivate(active: false);
		skey.SetActivate(active: false);
		title.SetActivate(active: true);
		title.SetLocalText(_title);
		xian.SetActivate(active: true);
		img_Firstselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: false);
		base.transform.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
		if (!istop)
		{
			Vector2 sizeDelta = originsize;
			sizeDelta.y *= 2.5f;
			GetComponent<RectTransform>().sizeDelta = sizeDelta;
		}
	}

	public void SetKey(KeyData keyData)
	{
		text.SetActivate(active: true);
		pkey.SetActivate(active: true);
		skey.SetActivate(active: true);
		title.SetActivate(active: false);
		xian.SetActivate(active: false);
		img_Firstselect.SetActivate(active: false);
		img_Secondselect.SetActivate(active: false);
		base.transform.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
		m_keydata = keyData;
		RefreshKeyUI();
	}

	public void RefreshKeyUI()
	{
		txt_First.SetLocalText("");
		txt_Second.SetLocalText("");
		if (IsMouseBtn(m_keydata.first))
		{
			img_First.gameObject.SetActive(value: true);
			img_First.sprite = sp_Mouse[int.Parse(m_keydata.GetDes())];
		}
		else
		{
			img_First.gameObject.SetActive(value: false);
			txt_First.SetLocalText(m_keydata.GetDes());
		}
		if (IsMouseBtn(m_keydata.second))
		{
			img_Second.gameObject.SetActive(value: true);
			img_Second.sprite = sp_Mouse[int.Parse(m_keydata.GetDes(getFirst: false))];
		}
		else
		{
			img_Second.gameObject.SetActive(value: false);
			txt_Second.SetLocalText(m_keydata.GetDes(getFirst: false));
		}
		text.SetLocalText(Stringlang.GetStr(m_keydata.Config.keydes));
	}

	private bool IsMouseBtn(KeyCode key)
	{
		if (key >= KeyCode.Mouse0)
		{
			return key <= KeyCode.Mouse2;
		}
		return false;
	}
}
