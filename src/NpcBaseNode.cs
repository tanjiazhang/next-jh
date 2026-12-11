using SweetPotato;
using UnityEngine;

public class NpcBaseNode : MonoBehaviour
{
	protected NpcEntity _NpcEntity { get; set; }

	public void SetNodeStatus(bool isShow)
	{
		base.gameObject.SetActive(isShow);
		if (isShow)
		{
			Show();
		}
	}

	protected virtual void Show()
	{
	}

	public void RegisterEntity(NpcEntity npcEntity)
	{
		if (_NpcEntity == null)
		{
			_NpcEntity = npcEntity;
		}
	}

	public virtual void OnViewClosed()
	{
		_NpcEntity = null;
	}
}
