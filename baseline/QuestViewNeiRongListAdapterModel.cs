using SweetPotato;

public class QuestViewNeiRongListAdapterModel
{
	public int _NpcId;

	public Dialoguelist _dialoguelist;

	public string m_NpcName;

	public long nameNpcId;

	public string m_ReplaceIStr;

	public string m_ReplaceEStr;

	public string m_ReplaceAStr;

	public string m_ReplaceNStr;

	public string _str;

	public bool HasPendingSizeChange { get; set; }

	public QuestViewNeiRongListAdapterModel()
	{
		HasPendingSizeChange = true;
	}
}
