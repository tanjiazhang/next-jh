using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MailAdapterModle : UIItemData
{
	public MailRoleItemData data;

	public RELATION_TYPE type;

	public int compareGuid;

	public MailAdapterModle(MailRoleItemData _data, RELATION_TYPE _type = RELATION_TYPE.RT_AiMei, int _compareGuid = 0)
	{
		data = _data;
		type = _type;
		compareGuid = _compareGuid;
	}
}
