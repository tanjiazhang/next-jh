namespace ModSpace;

public class KeyValuePair
{
	[MyCustom(LocalStringType.modreflect_kvp_k_name, LocalStringType.None, InputGroupType.None, "", false)]
	public AttriType key;

	[MyCustom(LocalStringType.modreflect_kvp_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public KeyValuePairType type;

	[MyCustom(LocalStringType.modreflect_kvp_v_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int value;

	public string ToStringDB(char split = '|')
	{
		int num = (int)key;
		if (type == KeyValuePairType.比例值)
		{
			num += 1000;
		}
		return $"{num}{split}{value}";
	}
}
