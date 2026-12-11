using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ReflectListObjectForm : Form
{
	public class KeyPairValue
	{
		[MyReadOnly]
		[MyCustom(LocalStringType.modreflect_kpv_va_name, LocalStringType.None, InputGroupType.None, "", false)]
		public bool isValid;

		[MyCustom(LocalStringType.modreflect_kpv_k_name, LocalStringType.None, InputGroupType.None, "", false)]
		public object Key;

		[MyCustom(LocalStringType.modreflect_kpv_v_name, LocalStringType.None, InputGroupType.None, "", false)]
		public object Value;
	}

	[SerializeField]
	private ReflectListObjectGrid _Grid;

	[SerializeField]
	private DataListAdapter _DataListAdapter;

	[SerializeField]
	private Toggle _Toggle;

	[SerializeField]
	private Button btn_Add;

	[SerializeField]
	private Button btn_Remove;

	[SerializeField]
	private Button btn_close;

	[SerializeField]
	private TMP_InputField _Input;

	public List<ItemDataObject> _SelectList = new List<ItemDataObject>();

	public List<UIItemData> _DataList = new List<UIItemData>();

	public bool _Single;

	public bool isList = true;

	private Type keyType;

	private Type elementType;

	private PropertyDescription targetProperty;

	protected override void Awake()
	{
		btn_Add.onClick.AddListener(OnAddClick);
		btn_Remove.onClick.AddListener(OnRemoveClick);
		btn_close.onClick.AddListener(Close);
	}

	public void Refresh()
	{
		_DataListAdapter.SetItems(_DataList.Select((UIItemData e) => new DataListAdapterModle(e)).ToList());
		_Input.text = _DataList.Count.ToString();
	}

	public void OnSelect(ReflectListGridInnerSlot _slot)
	{
		if (_Single)
		{
			_SelectList.Clear();
			_SelectList.Add(_slot._Data);
		}
		else if (!_SelectList.Contains(_slot._Data))
		{
			_SelectList.Add(_slot._Data);
		}
		else
		{
			_SelectList.Remove(_slot._Data);
		}
	}

	public bool IsSelected(ReflectListGridInnerSlot _slot)
	{
		return _SelectList.Contains(_slot._Data);
	}

	public void OnRemoveClick()
	{
		if (isList)
		{
			IList listInstance = targetProperty.memberInfo.GetValue(targetProperty.target) as IList;
			_SelectList.ForEach(delegate(ItemDataObject e)
			{
				if (_DataList.Contains(e))
				{
					_DataList.Remove(e);
					listInstance.Remove(e);
				}
			});
		}
		else
		{
			IDictionary dictInstance = targetProperty.memberInfo.GetValue(targetProperty.target) as IDictionary;
			_SelectList.ForEach(delegate(ItemDataObject e)
			{
				if (_DataList.Contains(e))
				{
					_DataList.Remove(e);
					dictInstance.Remove((e.target as KeyPairValue).Key);
				}
			});
		}
		_SelectList.Clear();
		Refresh();
	}

	public void OnAddClick()
	{
		if (isList)
		{
			object obj = Activator.CreateInstance(elementType);
			(targetProperty.memberInfo.GetValue(targetProperty.target) as IList).Add(obj);
			ItemDataObject itemDataObject = new ItemDataObject();
			itemDataObject.parent = targetProperty;
			itemDataObject.target = obj;
			_DataList.Add(itemDataObject);
		}
		else
		{
			object key = Activator.CreateInstance(keyType);
			object value = Activator.CreateInstance(elementType);
			IDictionary dictionary = targetProperty.memberInfo.GetValue(targetProperty.target) as IDictionary;
			KeyPairValue keyPairValue = new KeyPairValue();
			keyPairValue.Key = key;
			keyPairValue.Value = value;
			keyPairValue.isValid = false;
			ItemDataObject itemDataObject2 = new ItemDataObject();
			itemDataObject2.parent = targetProperty;
			itemDataObject2.target = keyPairValue;
			if (!dictionary.Contains(keyPairValue.Key))
			{
				dictionary.Add(keyPairValue.Key, keyPairValue.Value);
				keyPairValue.isValid = true;
			}
			_DataList.Add(itemDataObject2);
		}
		Refresh();
	}

	public void OnToggleValue(bool _isOn)
	{
		_Single = !_isOn;
	}

	public void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private Type GetListElementType(FieldInfo fieldInfo)
	{
		if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(List<>))
		{
			Type[] genericArguments = fieldInfo.FieldType.GetGenericArguments();
			if (genericArguments.Length != 0)
			{
				return genericArguments[0];
			}
		}
		return null;
	}

	public static void GetDictionaryKeyValueType(FieldInfo fieldInfo, out Type keyType, out Type valueType)
	{
		keyType = null;
		valueType = null;
		if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
		{
			Type[] genericArguments = fieldInfo.FieldType.GetGenericArguments();
			if (genericArguments.Length == 2)
			{
				keyType = genericArguments[0];
				valueType = genericArguments[1];
			}
		}
	}

	public void Init(PropertyDescription attribute)
	{
		_DataList.Clear();
		targetProperty = attribute;
		isList = targetProperty.memberInfo.FieldType.GetGenericTypeDefinition() == typeof(List<>);
		if (isList)
		{
			keyType = null;
			elementType = GetListElementType(targetProperty.memberInfo);
			if (targetProperty.memberInfo.GetValue(targetProperty.target) is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					ItemDataObject itemDataObject = new ItemDataObject();
					itemDataObject.parent = targetProperty;
					itemDataObject.target = item;
					_DataList.Add(itemDataObject);
				}
			}
		}
		else
		{
			GetDictionaryKeyValueType(targetProperty.memberInfo, out keyType, out elementType);
			foreach (DictionaryEntry item2 in targetProperty.memberInfo.GetValue(targetProperty.target) as IDictionary)
			{
				KeyPairValue keyPairValue = new KeyPairValue();
				keyPairValue.Key = item2.Key;
				keyPairValue.Value = item2.Value;
				keyPairValue.isValid = true;
				ItemDataObject itemDataObject2 = new ItemDataObject();
				itemDataObject2.parent = targetProperty;
				itemDataObject2.target = keyPairValue;
				_DataList.Add(itemDataObject2);
			}
		}
		_Grid.title.Init(keyType, elementType);
		Refresh();
	}

	private void RefreshAll()
	{
		_DataListAdapter.RefreshAllVH();
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		}
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		}
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ModReflectListObjectRefresh)
		{
			RefreshAll();
		}
		return true;
	}

	protected override void OnClose()
	{
	}

	public void OnChangeKey(object obj)
	{
		if (!(obj is KeyPairValue keyPairValue))
		{
			return;
		}
		IDictionary dictionary = targetProperty.memberInfo.GetValue(targetProperty.target) as IDictionary;
		if (!dictionary.Contains(keyPairValue.Key))
		{
			if (keyPairValue.isValid)
			{
				foreach (DictionaryEntry item in dictionary)
				{
					if (keyPairValue.Value == item.Value)
					{
						dictionary.Remove(item.Key);
						break;
					}
				}
			}
			dictionary.Add(keyPairValue.Key, keyPairValue.Value);
			keyPairValue.isValid = true;
		}
		else if (keyPairValue.isValid)
		{
			foreach (DictionaryEntry item2 in dictionary)
			{
				if (keyPairValue.Value == item2.Value)
				{
					dictionary.Remove(item2.Key);
					break;
				}
			}
			keyPairValue.isValid = false;
		}
		Refresh();
	}
}
