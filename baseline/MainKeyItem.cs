using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainKeyItem : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private RectTransform rect_TextKuang;

	[SerializeField]
	private TextMeshProUGUI txt_Key;

	[SerializeField]
	private Image img_MouseRight;

	[SerializeField]
	private MainKeyType type;

	public KeyData GetKeyCodeData(int keyType, int keyValue)
	{
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType && keyData.Config.keyvalue == keyValue)
			{
				return keyData;
			}
		}
		return null;
	}

	private string GetDes(KeyData data)
	{
		string text = string.Empty;
		if (data == null)
		{
			return text;
		}
		if (data.first != KeyCode.None)
		{
			text = data.first.ToString();
		}
		else if (data.second != KeyCode.None)
		{
			text = data.second.ToString();
		}
		if (text.Length > 5)
		{
			rect_TextKuang.sizeDelta = new Vector2(100 + (text.Length - 5) * 10, 35f);
		}
		else
		{
			rect_TextKuang.sizeDelta = new Vector2(100f, 35f);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(root);
		return text;
	}

	public void Init()
	{
		switch (type)
		{
		case MainKeyType.TaoLu:
		{
			KeyData keyCodeData = GetKeyCodeData(1, 10);
			string des8 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des8);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des8));
			break;
		}
		case MainKeyType.Lock:
		{
			KeyData keyCodeData = GetKeyCodeData(1, 12);
			string des4 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des4);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des4));
			break;
		}
		case MainKeyType.QingGong:
			if (AppGame.Instance.m_LockCameraView)
			{
				if (img_MouseRight != null)
				{
					img_MouseRight.enabled = true;
				}
				txt_Key.SetLocalText("");
			}
			else
			{
				if (img_MouseRight != null)
				{
					img_MouseRight.enabled = false;
				}
				txt_Key.SetLocalText("Shift");
			}
			break;
		case MainKeyType.Mouse:
			if (AppGame.Instance.m_LockCameraView)
			{
				base.gameObject.SetActivate(active: true);
				txt_Key.SetLocalText("LeftAlt");
			}
			else
			{
				base.gameObject.SetActivate(active: false);
			}
			break;
		case MainKeyType.Item:
		{
			KeyData keyCodeData = GetKeyCodeData(1, 6);
			string des7 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des7);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des7));
			break;
		}
		case MainKeyType.Set:
		{
			KeyData keyCodeData = GetKeyCodeData(4, 33);
			string des6 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des6);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des6));
			break;
		}
		case MainKeyType.DiaoLuoTip:
		{
			KeyData keyCodeData = GetKeyCodeData(1, 34);
			string des5 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des5);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des5));
			break;
		}
		case MainKeyType.Ma:
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[9] != null)
			{
				base.gameObject.SetActivate(active: true);
				KeyData keyCodeData = GetKeyCodeData(3, 47);
				string des3 = GetDes(keyCodeData);
				txt_Key.SetLocalText(des3);
				base.gameObject.SetActivate(!string.IsNullOrEmpty(des3));
			}
			else
			{
				base.gameObject.SetActivate(active: false);
			}
			break;
		case MainKeyType.CunDang:
		{
			KeyData keyCodeData = GetKeyCodeData(4, 40);
			string des2 = GetDes(keyCodeData);
			txt_Key.SetLocalText(des2);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des2));
			break;
		}
		case MainKeyType.DuDang:
		{
			KeyData keyCodeData = GetKeyCodeData(4, 41);
			string des = GetDes(keyCodeData);
			txt_Key.SetLocalText(des);
			base.gameObject.SetActivate(!string.IsNullOrEmpty(des));
			break;
		}
		}
	}
}
