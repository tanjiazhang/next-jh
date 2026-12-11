using NPOI.SS.UserModel;
using UnityEngine;

public class DialogInfo : ScriptableObject
{
	[SerializeField]
	public string text;

	[SerializeField]
	public string Name;

	[SerializeField]
	public int NPCid;

	[SerializeField]
	public int dialogid;

	[SerializeField]
	public int nextdialogid;

	[SerializeField]
	public int chatType;

	[SerializeField]
	public int chatGroupid;

	[SerializeField]
	public string emoji;

	public bool isCustomDialogId;

	public bool isUpdate;

	public bool isUpdateText;

	public int rowIndex;

	public IRow row;
}
