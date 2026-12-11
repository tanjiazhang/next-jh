using System.Collections.Generic;

namespace ModSpace;

public class TalkedIdsData
{
	[MyCustom(LocalStringType.modreflect_talkid_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<TalkDialogListId> talkIds = new List<TalkDialogListId>();
}
