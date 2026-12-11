using System;
using System.Collections.Generic;
using System.Reflection;
using Excalibur;

namespace ModSpace;

public class ReflectMethod
{
	public static List<ItemTextShow> GetPropertyTitle(Type target)
	{
		if (target == null)
		{
			return null;
		}
		List<ItemTextShow> list = new List<ItemTextShow>();
		MemberInfo[] members = target.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (MemberInfo memberInfo in members)
		{
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo == null)
			{
				continue;
			}
			MyCustomAttribute customAttribute = memberInfo.GetCustomAttribute<MyCustomAttribute>();
			if (customAttribute == null)
			{
				continue;
			}
			if (customAttribute.ShowCondition != "")
			{
				MethodInfo method = target.GetMethod(customAttribute.ShowCondition, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null && !(bool)method.Invoke(target, new object[1] { fieldInfo }))
				{
					continue;
				}
			}
			if (fieldInfo.FieldType.IsClass && fieldInfo.FieldType != typeof(string))
			{
				if (fieldInfo.FieldType.IsGenericType)
				{
					ItemTextShow itemTextShow = new ItemTextShow();
					itemTextShow.text = Singleton<LocalMgr>.Instance.GetStr((int)customAttribute.Name);
					list.Add(itemTextShow);
				}
				else
				{
					list.AddRange(GetPropertyTitle(fieldInfo.FieldType));
				}
			}
			else
			{
				ItemTextShow itemTextShow2 = new ItemTextShow();
				itemTextShow2.text = Singleton<LocalMgr>.Instance.GetStr((int)customAttribute.Name);
				list.Add(itemTextShow2);
			}
		}
		return list;
	}

	public static T CallMethod<T>(object target, string methodName, object[] parameters)
	{
		T result = default(T);
		MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (method != null)
		{
			return (T)method.Invoke(target, parameters);
		}
		return result;
	}

	public static void CallMethod(object target, string methodName, object[] parameters)
	{
		MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(target, parameters);
		}
	}

	public static List<PropertyDescription> GetProperty(object target, PropertyDescription parent = null)
	{
		if (target == null)
		{
			return null;
		}
		List<PropertyDescription> list = new List<PropertyDescription>();
		MemberInfo[] members = target.GetType().GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (MemberInfo memberInfo in members)
		{
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo == null)
			{
				continue;
			}
			MyCustomAttribute customAttribute = memberInfo.GetCustomAttribute<MyCustomAttribute>();
			if (customAttribute == null)
			{
				continue;
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log(memberInfo.Name + " 的别名是 " + Singleton<LocalMgr>.Instance.GetStr((int)customAttribute.Name));
			}
			PropertyDescription propertyDescription = new PropertyDescription();
			propertyDescription.myCustomAttribute = customAttribute;
			propertyDescription.memberInfo = fieldInfo;
			propertyDescription.target = target;
			propertyDescription.parent = parent;
			if (customAttribute.ShowCondition != "" && !CallMethod<bool>(target, customAttribute.ShowCondition, new object[1] { fieldInfo }))
			{
				continue;
			}
			if (fieldInfo.FieldType.IsClass && fieldInfo.FieldType == typeof(object))
			{
				object value = fieldInfo.GetValue(target);
				if (value != null)
				{
					List<PropertyDescription> property = GetProperty(value, propertyDescription);
					if (property != null && property.Count > 0)
					{
						list.AddRange(property);
					}
					else
					{
						list.Add(propertyDescription);
					}
				}
			}
			else if (fieldInfo.FieldType.IsClass && fieldInfo.FieldType != typeof(string))
			{
				if (fieldInfo.FieldType.IsGenericType)
				{
					list.Add(propertyDescription);
					continue;
				}
				if (memberInfo.GetCustomAttribute<MyDataPanelAttribute>() != null)
				{
					list.Add(propertyDescription);
					continue;
				}
				object value2 = fieldInfo.GetValue(target);
				if (value2 != null)
				{
					list.AddRange(GetProperty(value2, propertyDescription));
				}
			}
			else
			{
				list.Add(propertyDescription);
			}
		}
		return list;
	}
}
