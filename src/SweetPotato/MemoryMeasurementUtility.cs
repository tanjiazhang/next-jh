using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SweetPotato;

public static class MemoryMeasurementUtility
{
	public static MMemoryUsageInfo Calculate(object obj, bool respectAttribute = true, bool bStaticField = false)
	{
		if (obj == null)
		{
			return default(MMemoryUsageInfo);
		}
		MMemoryUsageInfo result = new MMemoryUsageInfo
		{
			FieldDetails = new List<MFieldDetail>()
		};
		Type type = obj.GetType();
		BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
		bindingFlags = ((!bStaticField) ? (bindingFlags | BindingFlags.Instance) : (bindingFlags | BindingFlags.Static));
		FieldInfo[] fields = type.GetFields(bindingFlags);
		foreach (FieldInfo fieldInfo in fields)
		{
			MemoryIncludeAttribute customAttribute = fieldInfo.GetCustomAttribute<MemoryIncludeAttribute>();
			bool flag = !respectAttribute || (customAttribute?.Include ?? true);
			if (flag)
			{
				long num = CalculateFieldMemorySize(fieldInfo, obj);
				MFieldDetail item = new MFieldDetail
				{
					FieldName = fieldInfo.Name,
					TypeName = fieldInfo.FieldType.Name,
					MemorySize = num,
					IsIncluded = flag,
					Description = (customAttribute?.Description ?? string.Empty)
				};
				result.FieldDetails.Add(item);
				if (flag)
				{
					result.IncludedMemory += num;
					result.IncludedFieldCount++;
				}
				else
				{
					result.ExcludedMemory += num;
					result.ExcludedFieldCount++;
				}
			}
		}
		return result;
	}

	private static long CalculateFieldMemorySize(FieldInfo field, object obj)
	{
		Type fieldType = field.FieldType;
		object value = field.GetValue(obj);
		if (value == null)
		{
			return IntPtr.Size;
		}
		if (fieldType.IsValueType)
		{
			return GetValueTypeSize(fieldType);
		}
		return CalculateReferenceTypeSize(value, fieldType);
	}

	private static long GetValueTypeSize(Type type)
	{
		if (type == typeof(bool))
		{
			return 1L;
		}
		if (type == typeof(byte))
		{
			return 1L;
		}
		if (type == typeof(sbyte))
		{
			return 1L;
		}
		if (type == typeof(short))
		{
			return 2L;
		}
		if (type == typeof(ushort))
		{
			return 2L;
		}
		if (type == typeof(int))
		{
			return 4L;
		}
		if (type == typeof(uint))
		{
			return 4L;
		}
		if (type == typeof(long))
		{
			return 8L;
		}
		if (type == typeof(ulong))
		{
			return 8L;
		}
		if (type == typeof(float))
		{
			return 4L;
		}
		if (type == typeof(double))
		{
			return 8L;
		}
		if (type == typeof(char))
		{
			return 2L;
		}
		if (type == typeof(decimal))
		{
			return 16L;
		}
		if (type.IsEnum)
		{
			return GetValueTypeSize(Enum.GetUnderlyingType(type));
		}
		return IntPtr.Size;
	}

	private static long CalculateReferenceTypeSize(object value, Type type)
	{
		long num = IntPtr.Size;
		if (type == typeof(string))
		{
			return GetStringMemorySize((string)value);
		}
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Dictionary<, >))
			{
				return CalculateDictionarySize(value);
			}
			if (genericTypeDefinition == typeof(List<>))
			{
				return CalculateListSize(value);
			}
		}
		if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
		{
			return CalculateEnumerableSize(value);
		}
		if (type == typeof(StringBuilder))
		{
			return GetStringBuilderMemorySize((StringBuilder)value);
		}
		return num + CalculateObjectSize(value, 1);
	}

	private static long CalculateObjectSize(object obj, int depth)
	{
		if (obj == null || depth > 3)
		{
			return 0L;
		}
		long num = 0L;
		Type type = obj.GetType();
		if (type.IsValueType || type == typeof(string))
		{
			return 0L;
		}
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			MemoryIncludeAttribute customAttribute = fieldInfo.GetCustomAttribute<MemoryIncludeAttribute>();
			if (customAttribute != null && !customAttribute.Include)
			{
				continue;
			}
			try
			{
				object value = fieldInfo.GetValue(obj);
				if (value != null)
				{
					if (fieldInfo.FieldType.IsValueType)
					{
						num += GetValueTypeSize(fieldInfo.FieldType);
						continue;
					}
					if (fieldInfo.FieldType == typeof(string))
					{
						num += GetStringMemorySize((string)value);
						continue;
					}
					if (!fieldInfo.FieldType.IsGenericType)
					{
						goto IL_011b;
					}
					Type genericTypeDefinition = fieldInfo.FieldType.GetGenericTypeDefinition();
					if (genericTypeDefinition == typeof(List<>))
					{
						num += CalculateListSize(value);
						continue;
					}
					if (!(genericTypeDefinition == typeof(Dictionary<, >)))
					{
						goto IL_011b;
					}
					num += CalculateDictionarySize(value);
				}
				else
				{
					num += IntPtr.Size;
				}
				goto end_IL_005f;
				IL_011b:
				num = ((!typeof(IEnumerable).IsAssignableFrom(fieldInfo.FieldType) || !(fieldInfo.FieldType != typeof(string))) ? (num + (IntPtr.Size + CalculateObjectSize(value, depth + 1))) : (num + CalculateEnumerableSize(value)));
				end_IL_005f:;
			}
			catch
			{
				num += IntPtr.Size;
			}
		}
		return num;
	}

	private static long GetStringMemorySize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return IntPtr.Size;
		}
		return IntPtr.Size + 4 + str.Length * 2 + 8;
	}

	private static long GetStringBuilderMemorySize(StringBuilder sb)
	{
		if (sb == null)
		{
			return IntPtr.Size;
		}
		return IntPtr.Size + 32 + sb.Capacity * 2;
	}

	public static long CalculateDictionarySize(object dictionary)
	{
		if (dictionary == null)
		{
			return IntPtr.Size;
		}
		long num = IntPtr.Size + 64;
		if (dictionary is IDictionary dictionary2)
		{
			foreach (DictionaryEntry item in dictionary2)
			{
				num += CalculateEntrySize(item.Key, item.Value);
			}
		}
		return num;
	}

	private static long CalculateListSize(object list)
	{
		if (list == null)
		{
			return IntPtr.Size;
		}
		long num = IntPtr.Size + 32;
		if (list is IList list2)
		{
			PropertyInfo property = list.GetType().GetProperty("Capacity");
			if (property != null)
			{
				int num2 = (int)property.GetValue(list);
				Type type = list.GetType().GetGenericArguments()[0];
				if (type.IsValueType)
				{
					num += num2 * GetValueTypeSize(type);
				}
				else
				{
					num += num2 * IntPtr.Size;
					foreach (object item in list2)
					{
						if (item != null)
						{
							num = ((!(type == typeof(string))) ? (num + CalculateObjectSize(item, 1)) : (num + GetStringMemorySize((string)item)));
						}
					}
				}
			}
		}
		return num;
	}

	private static long CalculateEnumerableSize(object enumerable)
	{
		if (enumerable == null)
		{
			return IntPtr.Size;
		}
		long num = IntPtr.Size + 32;
		if (enumerable is IEnumerable enumerable2)
		{
			foreach (object item in enumerable2)
			{
				num = ((item == null) ? (num + IntPtr.Size) : ((!item.GetType().IsValueType) ? ((!(item is string str)) ? (num + (IntPtr.Size + CalculateObjectSize(item, 1))) : (num + GetStringMemorySize(str))) : (num + GetValueTypeSize(item.GetType()))));
			}
		}
		return num;
	}

	private static long CalculateEntrySize(object key, object value)
	{
		long num = 24L;
		if (key != null)
		{
			if (key.GetType().IsValueType)
			{
				num += GetValueTypeSize(key.GetType());
			}
			else if (key is string str)
			{
				num += IntPtr.Size;
				num += GetStringMemorySize(str);
			}
			else
			{
				num += IntPtr.Size;
				num += CalculateObjectSize(key, 1);
			}
		}
		if (value != null)
		{
			if (value.GetType().IsValueType)
			{
				num += GetValueTypeSize(value.GetType());
			}
			else if (value is string str2)
			{
				num += IntPtr.Size;
				num += GetStringMemorySize(str2);
			}
			else
			{
				num += IntPtr.Size;
				num += CalculateObjectSize(value, 1);
			}
		}
		return num;
	}

	private static string FormatMemorySize(long bytes)
	{
		if (bytes >= 1000000)
		{
			return $"{(double)bytes / 1024.0 / 1024.0:F2} M";
		}
		if (bytes >= 1000)
		{
			return $"{(double)bytes / 1024.0:F2} K";
		}
		return $"{bytes} 字节";
	}

	public static string GenerateReport(MMemoryUsageInfo result, string objectName = "Object")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(objectName + " 内存使用详细报告:");
		stringBuilder.AppendLine("========================");
		foreach (MFieldDetail fieldDetail in result.FieldDetails)
		{
			string text = (fieldDetail.IsIncluded ? "[包含]" : "[排除]");
			string text2 = ((!string.IsNullOrEmpty(fieldDetail.Description)) ? (" (" + fieldDetail.Description + ")") : "");
			string text3 = FormatMemorySize(fieldDetail.MemorySize);
			stringBuilder.AppendLine(text + " " + fieldDetail.FieldName + " (" + fieldDetail.TypeName + "): " + text3 + text2);
		}
		stringBuilder.AppendLine("========================");
		stringBuilder.AppendLine($"包含字段数量: {result.IncludedFieldCount}");
		stringBuilder.AppendLine($"排除字段数量: {result.ExcludedFieldCount}");
		stringBuilder.AppendLine("包含字段总内存: " + FormatMemorySize(result.IncludedMemory));
		stringBuilder.AppendLine("排除字段总内存: " + FormatMemorySize(result.ExcludedMemory));
		stringBuilder.AppendLine("全部字段总内存: " + FormatMemorySize(result.TotalMemory));
		return stringBuilder.ToString();
	}

	public static long CalculateCollectionMemorySize<T>(IEnumerable<T> collection) where T : IMemoryMeasurable
	{
		long num = 0L;
		foreach (T item in collection)
		{
			num += item?.CalculateMemorySize() ?? 0;
		}
		return num;
	}
}
