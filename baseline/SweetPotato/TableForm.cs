using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class TableForm : AnimationForm
{
	[Serializable]
	public struct TableSubFormElement
	{
		public string prefrabName;

		public uint id;

		[HideInInspector]
		public TableForm form;

		public int moduleId;
	}

	public List<TableSubFormElement> mTableSubFormElement = new List<TableSubFormElement>();

	public int autoTableSubFormIndex;

	protected Dictionary<string, TableSubFormElement> mChildren = new Dictionary<string, TableSubFormElement>();

	protected string mNextTable = "";

	public GameObject ChildContainer;

	public string CurrentTable { get; set; }

	public TableForm Parent { get; set; }

	public string KeyName { get; set; }

	protected void RefreshCurrencyNum()
	{
	}

	public override bool IsRunAnim()
	{
		return false;
	}

	public TableForm()
	{
		CurrentTable = "";
	}

	public int GetCurrentTableId()
	{
		if (mChildren.ContainsKey(CurrentTable))
		{
			return (int)mChildren[CurrentTable].id;
		}
		return -1;
	}

	private void RepositionBtn()
	{
	}

	protected override void Awake()
	{
		base.Awake();
	}

	public override bool ReOpen()
	{
		if (!string.IsNullOrEmpty(CurrentTable))
		{
			return mChildren[CurrentTable].form.ReOpen();
		}
		return false;
	}

	public override void Open()
	{
		if (mChildren.Count == 0)
		{
			foreach (TableSubFormElement item in mTableSubFormElement)
			{
				AddTable(item);
			}
		}
		if (mTableSubFormElement.Count > 0)
		{
			SetNextTable(mTableSubFormElement[autoTableSubFormIndex].prefrabName);
		}
		RepositionBtn();
		base.Open();
		if (Parent != null)
		{
			baseLayerStack = Parent.baseLayerStack;
		}
		if (mChildren.ContainsKey(CurrentTable))
		{
			mChildren[CurrentTable].form.Open();
		}
	}

	private void AddChild(TableSubFormElement item, bool bNewPos = true)
	{
		if (!mChildren.ContainsKey(item.prefrabName))
		{
			item.form.Parent = this;
			item.form.KeyName = item.prefrabName;
			string text = item.prefrabName;
			if (item.id != 0)
			{
				text += item.id;
			}
			mChildren.Add(text, item);
			if (bNewPos)
			{
				item.form.gameObject.transform.parent = ((ChildContainer == null) ? base.gameObject.transform : ChildContainer.transform);
			}
			item.form.gameObject.transform.localPosition = Vector3.zero;
			item.form.gameObject.SetActive(value: false);
		}
	}

	public void RemoveChild(string keyname)
	{
		if (mChildren.ContainsKey(keyname))
		{
			mChildren[keyname].form.gameObject.transform.parent = null;
			UnityEngine.Object.Destroy(mChildren[keyname].form.gameObject);
			mChildren.Remove(keyname);
			if (keyname == CurrentTable)
			{
				CurrentTable = "";
			}
		}
	}

	public void SetNextTableId(int formid)
	{
		SetNextTable(mTableSubFormElement[formid].prefrabName, isImme: true);
	}

	public virtual Form SetNextTable(string keyname, bool isImme = false)
	{
		if (isImme)
		{
			mNextTable = keyname;
			return SwitchTable();
		}
		if (mChildren.ContainsKey(keyname) && (keyname != CurrentTable || mNextTable != keyname))
		{
			mNextTable = keyname;
		}
		return null;
	}

	protected Form SwitchTable()
	{
		if (mNextTable != "")
		{
			if (!mChildren.ContainsKey(mNextTable))
			{
				string text = "";
				foreach (TableSubFormElement item in mTableSubFormElement)
				{
					text = item.prefrabName;
					if (item.id != 0)
					{
						text += item.id;
					}
					if (text == mNextTable)
					{
						AddTable(item, outPro: true);
						break;
					}
				}
			}
			if (CurrentTable == mNextTable)
			{
				mNextTable = "";
				return null;
			}
			if (!mChildren.ContainsKey(mNextTable))
			{
				return null;
			}
			if (CurrentTable != "")
			{
				mChildren[CurrentTable].form.Close();
			}
			CurrentTable = mNextTable;
			mNextTable = "";
			mChildren[CurrentTable].form.Open();
			return mChildren[CurrentTable].form;
		}
		return null;
	}

	protected override void Update()
	{
		base.Update();
		SwitchTable();
	}

	public Form ActiveForm()
	{
		if (!base.gameObject.activeSelf)
		{
			return null;
		}
		if (CurrentTable == "")
		{
			return null;
		}
		return mChildren[CurrentTable].form;
	}

	public bool IsActiveTable(TableForm tableForm)
	{
		if (!base.gameObject.activeSelf)
		{
			return false;
		}
		if (CurrentTable == "")
		{
			return false;
		}
		return mChildren[CurrentTable].form == tableForm;
	}

	public bool IsActiveTableForm(FormType formType)
	{
		if (!base.gameObject.activeSelf)
		{
			return false;
		}
		if (formType == GetFormType())
		{
			return true;
		}
		if (CurrentTable == "")
		{
			return false;
		}
		if (mChildren[CurrentTable].form.GetFormType() == formType)
		{
			return true;
		}
		return mChildren[CurrentTable].form.IsActiveTableForm(formType);
	}

	private void AddTable(TableSubFormElement item, bool outPro = false)
	{
		if (outPro)
		{
			item.form = FormManager.Instance.Create(item.prefrabName, base.gameObject) as TableForm;
			if (item.form != null)
			{
				int sortingOrder = base.gameObject.GetComponent<Canvas>().sortingOrder;
				Canvas[] componentsInChildren = item.form.GetComponentsInChildren<Canvas>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].sortingOrder += sortingOrder;
				}
				item.form.gameObject.name = item.prefrabName;
				AddChild(item);
			}
			return;
		}
		TableForm[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<TableForm>(includeInactive: true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			if (componentsInChildren2[j].gameObject.name == item.prefrabName)
			{
				item.form = componentsInChildren2[j];
				AddChild(item, bNewPos: false);
				break;
			}
		}
	}

	public override bool IsInTopForm()
	{
		if (Parent == null)
		{
			return base.IsInTopForm();
		}
		if (baseLayerStack != null)
		{
			return baseLayerStack.IsTopmostFormInShowByType(Parent.GetFormType());
		}
		return false;
	}

	public void ResetToggle()
	{
		_ = CurrentTable == "";
	}
}
