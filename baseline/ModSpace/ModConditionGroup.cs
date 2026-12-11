namespace ModSpace;

public class ModConditionGroup
{
	[MyBranch("SwitchConditionType")]
	[MyCustom(LocalStringType.modreflect_mcg_ct_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ExtraConditonType conditionType;

	[MyCustom(LocalStringType.modreflect_mcg_data_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionData data;

	public void SwitchConditionType()
	{
		data = new ModConditionData();
		switch (conditionType)
		{
		case ExtraConditonType.ECT_Task:
			data._ECT_Task = new ECT_Task();
			break;
		case ExtraConditonType.ECT_NPCATTRI:
			data._ECT_NPCATTRI = new ECT_NPCATTRI();
			break;
		case ExtraConditonType.ECT_AutoChat:
			data._ECT_AutoChat = new ECT_AutoChat();
			break;
		case ExtraConditonType.ECT_Item:
			data._ECT_Item = new ECT_Item();
			break;
		case ExtraConditonType.ECT_ISBEATSOMENPC:
			data._ECT_ISBEATSOMENPC = new ECT_ISBEATSOMENPC();
			break;
		}
		MPEventArgs args = new MPEventArgs(MPETypes.ModReflectListObjectRefresh);
		MPEventManager.Instance?.AddNewEvent(args);
	}

	public bool ParseParam(string[] param)
	{
		conditionType = (ExtraConditonType)int.Parse(param[0]);
		SwitchConditionType();
		if (data == null)
		{
			return false;
		}
		return data.ParseParam(param);
	}

	public string ToStringDB()
	{
		string text = data.ToStringDB();
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return $"{(int)conditionType}|{text}";
	}
}
