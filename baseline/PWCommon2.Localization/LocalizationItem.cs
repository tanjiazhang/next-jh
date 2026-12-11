namespace PWCommon2.Localization;

public class LocalizationItem
{
	public string Key;

	public string Val = "";

	public string Tooltip = "";

	public string Help = "";

	public string Context = "";

	public override string ToString()
	{
		return Key;
	}
}
