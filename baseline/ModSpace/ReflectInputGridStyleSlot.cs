using System;
using System.Collections.Generic;
using System.Reflection;
using Excalibur;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ModSpace;

public class ReflectInputGridStyleSlot : UIModItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public class DropData : TMP_Dropdown.OptionData
	{
		public MyEnumAttribute extData;
	}

	[SerializeField]
	private TextMeshProUGUI _Text_Title;

	[SerializeField]
	private TMP_InputField _TextInput;

	[SerializeField]
	private TMP_Dropdown _Dropdown;

	[SerializeField]
	private MultiSelectTMPDropdown _MultiDropdown;

	[SerializeField]
	private Toggle _Toggle;

	[SerializeField]
	private Button _Button;

	[SerializeField]
	private GameObject _Vector;

	[SerializeField]
	private TMP_InputField _x;

	[SerializeField]
	private TMP_InputField _y;

	[SerializeField]
	private TMP_InputField _z;

	public PropertyDescription data;

	public override void OnReset()
	{
		base.OnReset();
		data = GetItemData<PropertyDescription>();
		_TextInput.onValueChanged.RemoveAllListeners();
		_Dropdown?.onValueChanged.RemoveAllListeners();
		_MultiDropdown?.onValueChanged.RemoveAllListeners();
		_Toggle?.onValueChanged.RemoveAllListeners();
		_x?.onValueChanged.RemoveAllListeners();
		_y?.onValueChanged.RemoveAllListeners();
		_z?.onValueChanged.RemoveAllListeners();
		Refresh();
	}

	private void HideAllInput()
	{
		_Toggle.gameObject.SetActive(value: false);
		_TextInput.gameObject.SetActive(value: false);
		_Dropdown?.gameObject.SetActive(value: false);
		_Button?.gameObject.SetActive(value: false);
		_Vector?.gameObject.SetActive(value: false);
		_MultiDropdown?.gameObject.SetActive(value: false);
	}

	public void Refresh()
	{
		HideAllInput();
		if (_Text_Title != null)
		{
			_Text_Title.SetLocalText(Excalibur.Singleton<LocalMgr>.Instance.GetStr((int)data.myCustomAttribute.Name));
		}
		RefreshField();
	}

	private void CallBackPop(UIItemData selectData)
	{
		if (data.memberInfo.FieldType == typeof(int) || data.memberInfo.FieldType == typeof(long))
		{
			if (selectData != null)
			{
				_TextInput.text = selectData.GetId().ToString();
			}
		}
		else if (data.memberInfo.FieldType == typeof(string) && data.myCustomAttribute.Type == InputGroupType.StringLang && selectData is Stringlang stringlang)
		{
			_TextInput.text = stringlang._str;
		}
	}

	private List<UIItemData> _TryGetFilterItemDataWithName(PropertyDescription property, PropertyDescription targetproperty, string MethodName)
	{
		List<UIItemData> list = ReflectMethod.CallMethod<List<UIItemData>>(property.target, MethodName, new object[1] { targetproperty.memberInfo });
		if (list != null && list.Count > 0)
		{
			return list;
		}
		for (PropertyDescription parent = data.parent; parent != null; parent = parent.parent)
		{
			list = _TryGetFilterItemDataWithName(parent, targetproperty, MethodName);
			if (list != null)
			{
				return list;
			}
		}
		return null;
	}

	private List<UIItemData> _TryGetFilterItemData(PropertyDescription property)
	{
		MyDataProviderAttribute customAttribute = property.memberInfo.GetCustomAttribute<MyDataProviderAttribute>();
		if (customAttribute != null && customAttribute.MethodName != "")
		{
			return _TryGetFilterItemDataWithName(property, property, customAttribute.MethodName);
		}
		return null;
	}

	private List<UIItemData> TryGetFilterItemData()
	{
		List<UIItemData> list = _TryGetFilterItemData(data);
		if (list != null)
		{
			return list;
		}
		for (PropertyDescription parent = data.parent; parent != null; parent = parent.parent)
		{
			list = _TryGetFilterItemData(parent);
			if (list != null)
			{
				return list;
			}
		}
		return null;
	}

	private void ShowEnum(Type enumType)
	{
		_Dropdown.gameObject.SetActive(value: true);
		_Dropdown.onValueChanged.RemoveAllListeners();
		MyBranchAttribute myBranchAttribute = data.memberInfo.GetCustomAttribute<MyBranchAttribute>();
		MemberInfo[] members = enumType.GetMembers();
		List<TMP_Dropdown.OptionData> dropData = new List<TMP_Dropdown.OptionData>();
		int num = (int)data.memberInfo.GetValue(data.target);
		int value = 0;
		int num2 = 0;
		MemberInfo[] array = members;
		for (int i = 0; i < array.Length; i++)
		{
			MyEnumAttribute customAttribute = array[i].GetCustomAttribute<MyEnumAttribute>();
			if (customAttribute != null)
			{
				dropData.Add(new DropData
				{
					text = Excalibur.Singleton<LocalMgr>.Instance.GetStr((int)customAttribute.Name),
					extData = customAttribute
				});
				if (customAttribute.Value == num)
				{
					value = num2;
				}
				num2++;
			}
		}
		_Dropdown.options = dropData;
		_Dropdown.value = value;
		_Dropdown.onValueChanged.AddListener(delegate(int x)
		{
			int value2 = (dropData[x] as DropData).extData.Value;
			object value3 = Enum.ToObject(enumType, value2);
			data.memberInfo.SetValue(data.target, value3);
			if (data._callBack != null)
			{
				data._callBack(data.target);
			}
			if (myBranchAttribute != null)
			{
				if (myBranchAttribute.MethodName != "")
				{
					ReflectMethod.CallMethod(data.target, myBranchAttribute.MethodName, new object[0]);
				}
				mItemGrid.Refresh();
			}
		});
	}

	private void CallBackPop2(UIItemData selectData)
	{
		if (selectData != null)
		{
			_TextInput.text = (selectData as ModIcon).path;
		}
	}

	private void RefreshField()
	{
		_TextInput.onEndEdit.RemoveAllListeners();
		_TextInput.interactable = true;
		if (data.memberInfo.GetCustomAttribute<MyDataPanelAttribute>() != null)
		{
			_TextInput.gameObject.SetActive(value: true);
			_TextInput.text = "Class Object";
			UnityAction _action = null;
			_Button.gameObject.SetActive(value: true);
			_Button.onClick.RemoveAllListeners();
			_action = delegate
			{
				DataPanel obj = MonoSingleton<FormMgr>.Instance.CreateAndPushForm("DataPanel") as DataPanel;
				TryGetFilterItemData();
				obj.OnInit(data);
			};
			_Button.onClick.AddListener(delegate
			{
				_action();
			});
		}
		else if (data.myCustomAttribute.IsIcon)
		{
			UnityAction _action2 = null;
			_Button.gameObject.SetActive(value: true);
			_Button.onClick.RemoveAllListeners();
			_TextInput.interactable = false;
			_action2 = delegate
			{
				DataPanel obj = MonoSingleton<FormMgr>.Instance.CreateAndPushForm("DataPanel") as DataPanel;
				obj.OnInit(data, "选择图片", isIcon: true);
				obj.SetCallback(CallBackPop2);
			};
			_Button.onClick.AddListener(delegate
			{
				_action2();
			});
		}
		else if (data.myCustomAttribute.Type != InputGroupType.None)
		{
			UnityAction _action3 = null;
			_Button.gameObject.SetActive(value: true);
			_Button.onClick.RemoveAllListeners();
			_action3 = delegate
			{
				ShowDbDataForm showDbDataForm = MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ShowDbDataForm") as ShowDbDataForm;
				List<UIItemData> list2 = TryGetFilterItemData();
				if (list2 != null)
				{
					bool single = data.memberInfo.FieldType == typeof(int) || data.memberInfo.FieldType == typeof(long) || data.memberInfo.FieldType == typeof(string);
					showDbDataForm.Init(data.myCustomAttribute.Type, list2, CallBackPop, single);
				}
				else
				{
					showDbDataForm.Init(data.myCustomAttribute.Type, CallBackPop);
				}
			};
			_Button.onClick.AddListener(delegate
			{
				_action3();
			});
		}
		Type type = data.memberInfo.FieldType;
		if (type == typeof(object))
		{
			type = data.memberInfo.GetValue(data.target).GetType();
		}
		if (type == typeof(int) || type == typeof(long))
		{
			MyEnumFlagAttribute customAttribute = data.memberInfo.GetCustomAttribute<MyEnumFlagAttribute>();
			if (customAttribute != null)
			{
				_MultiDropdown.gameObject.SetActive(value: true);
				_MultiDropdown.onValueChanged.RemoveAllListeners();
				MyBranchAttribute myBranchAttribute = data.memberInfo.GetCustomAttribute<MyBranchAttribute>();
				MemberInfo[] members = customAttribute.enumType.GetMembers();
				List<TMP_Dropdown.OptionData> dropData = new List<TMP_Dropdown.OptionData>();
				int num = (int)data.memberInfo.GetValue(data.target);
				int num2 = 0;
				List<int> list = new List<int>();
				MemberInfo[] array = members;
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					MyEnumAttribute customAttribute2 = array[num3].GetCustomAttribute<MyEnumAttribute>();
					if (customAttribute2 != null)
					{
						dropData.Add(new DropData
						{
							text = Excalibur.Singleton<LocalMgr>.Instance.GetStr((int)customAttribute2.Name),
							extData = customAttribute2
						});
						if ((customAttribute2.Value & num) != 0)
						{
							list.Add(num2);
						}
						num2++;
					}
				}
				_MultiDropdown.options = dropData;
				_MultiDropdown.SetSelectedIndices(list);
				_MultiDropdown.onValueChanged.AddListener(delegate
				{
					int num4 = 0;
					foreach (int selectedIndex in _MultiDropdown.SelectedIndices)
					{
						num4 += (dropData[selectedIndex] as DropData).extData.Value;
					}
					data.memberInfo.SetValue(data.target, num4);
					if (myBranchAttribute != null)
					{
						(mItemGrid as SetDataGrid).Refresh();
					}
				});
				return;
			}
			MyEnumCondAttribute customAttribute3 = data.memberInfo.GetCustomAttribute<MyEnumCondAttribute>();
			if (customAttribute3 != null)
			{
				Type type2 = ReflectMethod.CallMethod<Type>(data.target, customAttribute3.MethodName, new object[0]);
				if (type2 != null)
				{
					ShowEnum(type2);
				}
				return;
			}
			MyIntRangeAttribute rangeAttribute = data.memberInfo.GetCustomAttribute<MyIntRangeAttribute>();
			_TextInput.contentType = TMP_InputField.ContentType.IntegerNumber;
			_TextInput.text = Convert.ToInt32(data.memberInfo.GetValue(data.target)).ToString();
			_TextInput.readOnly = data.memberInfo.GetCustomAttribute<MyReadOnlyAttribute>() != null;
			_TextInput.gameObject.SetActive(value: true);
			_TextInput.onValueChanged.RemoveAllListeners();
			_TextInput.onValueChanged.AddListener(delegate(string x)
			{
				if (int.TryParse(x, out var result))
				{
					if (rangeAttribute != null && (result < rangeAttribute.Min || result > rangeAttribute.Max))
					{
						result = Math.Clamp(result, rangeAttribute.Min, rangeAttribute.Max);
						_TextInput.text = result.ToString();
					}
					data.memberInfo.SetValue(data.target, result);
					if (data._callBack != null)
					{
						data._callBack(data.target);
					}
				}
			});
		}
		else if (type.Equals(typeof(string)))
		{
			if (data.memberInfo.GetAttribute<MyStrInputAttribute>() != null)
			{
				_Button.gameObject.SetActive(value: true);
				_Button.onClick.RemoveAllListeners();
				UnityAction _action4 = delegate
				{
					(MonoSingleton<FormMgr>.Instance.CreateAndPushForm("InputStrPanel") as InputStrPanel).OnShow(LocalString.inputcontent, (string)data.memberInfo.GetValue(data.target), delegate(string x)
					{
						data.memberInfo.SetValue(data.target, x);
						_TextInput.text = (string)data.memberInfo.GetValue(data.target);
					});
				};
				_Button.onClick.AddListener(delegate
				{
					_action4?.Invoke();
				});
			}
			_TextInput.contentType = TMP_InputField.ContentType.Standard;
			_TextInput.text = (string)data.memberInfo.GetValue(data.target);
			_TextInput.gameObject.SetActive(value: true);
			_TextInput.onValueChanged.RemoveAllListeners();
			_TextInput.readOnly = data.memberInfo.GetCustomAttribute<MyReadOnlyAttribute>() != null;
			if (MonoSingleton<ModelView>.Instance._DataType == ModelSetType.YedScript)
			{
				_TextInput.onEndEdit.AddListener(delegate(string x)
				{
					YedScript.RenameFile(x, (string)data.memberInfo.GetValue(data.target));
					data.memberInfo.SetValue(data.target, x);
					if (data.memberInfo.GetAttribute<NameAttribute>() != null)
					{
						MPEventArgs args = new MPEventArgs(MPETypes.ModNameChanged)
						{
							Params = { data.target }
						};
						MPEventManager.Instance.AddNewEvent(args);
					}
				});
				return;
			}
			_TextInput.onValueChanged.AddListener(delegate(string x)
			{
				data.memberInfo.SetValue(data.target, x);
				if (data.memberInfo.GetAttribute<NameAttribute>() != null)
				{
					MPEventArgs args = new MPEventArgs(MPETypes.ModNameChanged)
					{
						Params = { data.target }
					};
					MPEventManager.Instance.AddNewEvent(args);
				}
			});
		}
		else if (type.Equals(typeof(float)))
		{
			_TextInput.contentType = TMP_InputField.ContentType.Standard;
			_TextInput.text = Convert.ToSingle(data.memberInfo.GetValue(data.target)).ToString();
			_TextInput.gameObject.SetActive(value: true);
			_TextInput.onValueChanged.RemoveAllListeners();
			_TextInput.readOnly = data.memberInfo.GetCustomAttribute<MyReadOnlyAttribute>() != null;
			_TextInput.onValueChanged.AddListener(delegate(string x)
			{
				if (float.TryParse(x, out var result))
				{
					data.memberInfo.SetValue(data.target, result);
				}
			});
		}
		else if (type.Equals(typeof(Vector3)))
		{
			_Vector.gameObject.SetActive(value: true);
			Vector3 vector3 = (Vector3)data.memberInfo.GetValue(data.target);
			_x.text = vector3.x.ToString();
			_x.onValueChanged.RemoveAllListeners();
			_x.onValueChanged.AddListener(delegate(string x)
			{
				if (float.TryParse(x, out var result))
				{
					vector3.x = result;
					data.memberInfo.SetValue(data.target, vector3);
				}
			});
			_y.text = vector3.y.ToString();
			_y.onValueChanged.RemoveAllListeners();
			_y.onValueChanged.AddListener(delegate(string x)
			{
				if (float.TryParse(x, out var result))
				{
					vector3.y = result;
					data.memberInfo.SetValue(data.target, vector3);
				}
			});
			_z.text = vector3.z.ToString();
			_z.onValueChanged.RemoveAllListeners();
			_z.onValueChanged.AddListener(delegate(string x)
			{
				if (float.TryParse(x, out var result))
				{
					vector3.z = result;
					data.memberInfo.SetValue(data.target, vector3);
				}
			});
		}
		else if (type.IsEnum)
		{
			ShowEnum(type);
		}
		else if (type.IsGenericType)
		{
			_TextInput.gameObject.SetActive(value: true);
			_TextInput.text = "List Object";
			_Button.gameObject.SetActive(value: true);
			_Button.onClick.RemoveAllListeners();
			UnityAction _action5 = delegate
			{
				(MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ShowDataListForm") as ReflectListObjectForm).Init(data);
			};
			_Button.onClick.AddListener(delegate
			{
				_action5?.Invoke();
			});
		}
		else
		{
			if (!type.Equals(typeof(bool)))
			{
				return;
			}
			_Toggle.gameObject.SetActive(value: true);
			_Toggle.isOn = (bool)data.memberInfo.GetValue(data.target);
			bool isReadOnly = data.memberInfo.GetCustomAttribute<MyReadOnlyAttribute>() != null;
			_Toggle.onValueChanged.AddListener(delegate(bool x)
			{
				if (isReadOnly)
				{
					_Toggle.isOn = (bool)data.memberInfo.GetValue(data.target);
				}
				else
				{
					data.memberInfo.SetValue(data.target, x);
				}
			});
		}
	}

	public void SetDropDown(int value)
	{
	}

	public int GetInputFileIntValue()
	{
		int.TryParse(_TextInput.text, out var result);
		return result;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		string str = Excalibur.Singleton<LocalMgr>.Instance.GetStr((int)data.myCustomAttribute.Description);
		if (!string.IsNullOrEmpty(str))
		{
			MonoSingleton<FormMgr>.Instance.ShowTips(Input.mousePosition, str);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (TipsForm.Instance != null)
		{
			UnityEngine.Object.Destroy(TipsForm.Instance.gameObject);
		}
	}
}
