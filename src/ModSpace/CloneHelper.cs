using System;
using System.Collections;
using System.Reflection;

namespace ModSpace;

public class CloneHelper
{
	public static object Clone(object obj)
	{
		Type type = obj.GetType();
		object obj2 = Activator.CreateInstance(type);
		Copy(obj2, obj, type);
		return obj2;
	}

	public static void Copy<T>(T dst, T src)
	{
		Copy(dst, src, typeof(T));
	}

	private static void Copy(object dst, object src, Type type)
	{
		if (type.IsGenericType)
		{
			if (type.GetInterface("IList") != null)
			{
				IList obj = src as IList;
				IList list = dst as IList;
				{
					foreach (object item in obj)
					{
						Type type2 = item.GetType();
						if (type2.IsPrimitive || type2.IsValueType || type2 == typeof(string))
						{
							list.Add(item);
						}
						else
						{
							list.Add(Clone(item));
						}
					}
					return;
				}
			}
			if (type.GetInterface("IDictionary") != null)
			{
				IDictionary dictionary = src as IDictionary;
				IDictionary dictionary2 = dst as IDictionary;
				{
					foreach (object key in dictionary.Keys)
					{
						object obj2 = dictionary[key];
						Type type3 = key.GetType();
						if (type3.IsPrimitive || type3.IsValueType || type3 == typeof(string))
						{
							if (type3.IsPrimitive || type3.IsValueType || type3 == typeof(string))
							{
								dictionary2.Add(key, obj2);
							}
							else
							{
								dictionary2.Add(key, Clone(obj2));
							}
						}
						else if (type3.IsPrimitive || type3.IsValueType || type3 == typeof(string))
						{
							dictionary2.Add(Clone(key), obj2);
						}
						else
						{
							dictionary2.Add(Clone(key), Clone(obj2));
						}
					}
					return;
				}
			}
		}
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsStatic)
			{
				continue;
			}
			if (fieldInfo.FieldType.IsPrimitive || fieldInfo.FieldType.IsValueType || fieldInfo.FieldType == typeof(string))
			{
				fieldInfo.SetValue(dst, fieldInfo.GetValue(src));
				continue;
			}
			if (fieldInfo.FieldType == typeof(int[]))
			{
				int[] array = fieldInfo.GetValue(src) as int[];
				Array array2 = Array.CreateInstance(typeof(int), array.Length);
				Array.Copy(array, array2, array.Length);
				fieldInfo.SetValue(dst, array2);
				continue;
			}
			if (fieldInfo.FieldType == typeof(ushort[]))
			{
				ushort[] array3 = fieldInfo.GetValue(src) as ushort[];
				Array array4 = Array.CreateInstance(typeof(ushort), array3.Length);
				Array.Copy(array3, array4, array3.Length);
				fieldInfo.SetValue(dst, array4);
				continue;
			}
			try
			{
				object value = fieldInfo.GetValue(src);
				if (value != null)
				{
					fieldInfo.SetValue(dst, Clone(value));
				}
			}
			catch (Exception message)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(message);
				}
			}
		}
	}
}
