using UnityEngine;
using UnityEngine.Serialization;

public class EditData : MonoBehaviour
{
	[FormerlySerializedAs("iscretemode")]
	public bool isCreateMode;

	[FormerlySerializedAs("iscretemode2")]
	public bool isCreateMode2;

	[FormerlySerializedAs("isdeletemode")]
	public bool isDeleteMode;

	[FormerlySerializedAs("ismodifymode")]
	public bool isModifyArrowMode;

	[FormerlySerializedAs("isSettingGroup")]
	public bool isSettingGroup;

	private void OnEnable()
	{
	}

	public virtual void Clear()
	{
	}

	public virtual void Create()
	{
		isCreateMode = true;
	}

	public virtual void Create2()
	{
		isCreateMode2 = true;
	}

	public virtual void Modify()
	{
		isModifyArrowMode = true;
	}

	public virtual void SettingGroup()
	{
		isSettingGroup = true;
	}

	public virtual void Delete()
	{
		isDeleteMode = true;
	}

	public virtual void Find()
	{
	}

	public virtual void Save()
	{
	}

	public virtual void Back()
	{
	}

	public virtual void refresh()
	{
	}

	public virtual void closetoggle()
	{
		isDeleteMode = false;
		isCreateMode = false;
		isCreateMode2 = false;
		isModifyArrowMode = false;
		isSettingGroup = false;
	}

	public virtual bool CheckSelect(Transform trans)
	{
		return false;
	}

	public virtual int GetIdFromObjName(Transform trans)
	{
		return 0;
	}
}
