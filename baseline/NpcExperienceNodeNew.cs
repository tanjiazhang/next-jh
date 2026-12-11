using UnityEngine;

public class NpcExperienceNodeNew : NpcBaseNode
{
	[SerializeField]
	private ExperienceMap experienceMap;

	protected override void Show()
	{
		base.Show();
		experienceMap.InitExperienceMap(base._NpcEntity.guid);
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		experienceMap.OnClose();
	}
}
