namespace ModSpace;

public class ModConditionData
{
	[MyCustom(LocalStringType.modreflect_mcd_ectt_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ECT_Task _ECT_Task;

	[MyCustom(LocalStringType.modreflect_mcd_ectn_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ECT_NPCATTRI _ECT_NPCATTRI;

	[MyCustom(LocalStringType.modreflect_mcd_ecta_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ECT_AutoChat _ECT_AutoChat;

	[MyCustom(LocalStringType.modreflect_mcd_ectitem_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ECT_Item _ECT_Item;

	[MyCustom(LocalStringType.modreflect_mcd_ectis_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ECT_ISBEATSOMENPC _ECT_ISBEATSOMENPC;

	public bool ParseParam(string[] param)
	{
		if (_ECT_Task == null && _ECT_NPCATTRI == null && _ECT_AutoChat == null && _ECT_Item == null && _ECT_ISBEATSOMENPC == null)
		{
			return false;
		}
		if (_ECT_Task != null)
		{
			_ECT_Task.questID = int.Parse(param[1]);
			_ECT_Task.finish = bool.Parse(param[2]);
		}
		else if (_ECT_NPCATTRI != null)
		{
			_ECT_NPCATTRI.npcid = int.Parse(param[1]);
			_ECT_NPCATTRI.attri = (AttriType)int.Parse(param[2]);
			_ECT_NPCATTRI.value = int.Parse(param[3]);
			_ECT_NPCATTRI.opt = ECT_NPCATTRI.FromStr(param[4]);
		}
		else if (_ECT_AutoChat != null)
		{
			_ECT_AutoChat.talkID = int.Parse(param[1]);
			_ECT_AutoChat.talked = bool.Parse(param[2]);
		}
		else if (_ECT_Item != null)
		{
			_ECT_Item.itemid = int.Parse(param[1]);
			_ECT_Item.itemcount = int.Parse(param[2]);
		}
		else if (_ECT_ISBEATSOMENPC != null)
		{
			_ECT_ISBEATSOMENPC.npcid = int.Parse(param[1]);
			_ECT_ISBEATSOMENPC.killed = bool.Parse(param[2]);
		}
		return true;
	}

	public string ToStringDB()
	{
		if (_ECT_Task == null && _ECT_NPCATTRI == null && _ECT_AutoChat == null && _ECT_Item == null && _ECT_ISBEATSOMENPC == null)
		{
			return "";
		}
		if (_ECT_Task != null)
		{
			return $"{_ECT_Task.questID}|{(_ECT_Task.finish ? 1 : 0)}";
		}
		if (_ECT_NPCATTRI != null)
		{
			return $"{_ECT_NPCATTRI.npcid}|{(int)_ECT_NPCATTRI.attri}|{_ECT_NPCATTRI.value}|{ECT_NPCATTRI.ToStr(_ECT_NPCATTRI.opt)}";
		}
		if (_ECT_AutoChat != null)
		{
			return $"{_ECT_AutoChat.talkID}|{(_ECT_AutoChat.talked ? 1 : 0)}";
		}
		if (_ECT_Item != null)
		{
			return $"{_ECT_Item.itemid}|{_ECT_Item.itemcount}";
		}
		if (_ECT_ISBEATSOMENPC != null)
		{
			return $"{_ECT_ISBEATSOMENPC.npcid}|{_ECT_ISBEATSOMENPC.killed}";
		}
		return "";
	}
}
