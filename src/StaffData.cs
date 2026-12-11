using Excalibur;
using SweetPotato;

public class StaffData : UIItemData
{
	public NpcEntity entity;

	public StaffData(NpcEntity entity)
	{
		this.entity = entity;
	}

	public int GetJob()
	{
		return Singleton<QingLouManager>.Instance.GetJobByNpc(entity.guid);
	}

	public bool HasWork()
	{
		return Singleton<QingLouManager>.Instance.HasWork(entity.guid);
	}

	public int GetTitle()
	{
		if (HasWork())
		{
			return GetJob() / 4;
		}
		return -1;
	}
}
