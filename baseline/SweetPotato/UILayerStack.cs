using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class UILayerStack : MonoBehaviour
{
	public struct FormDecs
	{
		public string name;

		public Form form;
	}

	public Stack<FormDecs> mFormStack = new Stack<FormDecs>();

	protected int layer;

	public Stack<FormDecs> StackComLayer => mFormStack;

	public int Layer
	{
		get
		{
			return layer;
		}
		set
		{
			layer = value;
		}
	}

	public bool HasForm(Form form)
	{
		foreach (FormDecs item in mFormStack)
		{
			if (item.form == form)
			{
				return true;
			}
		}
		return false;
	}

	public int GetFormStackNum()
	{
		return mFormStack.Count;
	}

	public FormDecs[] GetAllForm()
	{
		return mFormStack.ToArray();
	}

	public Form TopForm()
	{
		while (mFormStack.Count > 0)
		{
			FormDecs formDecs = ((mFormStack.Count > 0) ? mFormStack.Peek() : default(FormDecs));
			if (!string.IsNullOrEmpty(formDecs.name) && formDecs.form == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("Form not found:" + formDecs.name);
				}
				mFormStack.Pop();
				continue;
			}
			return formDecs.form;
		}
		return null;
	}

	public virtual void PushForm(Form f)
	{
		if (!(f != null) || !f.IsClosed())
		{
			return;
		}
		f.gameObject.transform.SetParent(base.gameObject.transform);
		int num = ((mFormStack.Count == 0) ? 1 : (mFormStack.Peek().form.Depth + 5));
		foreach (FormDecs item in mFormStack)
		{
			if (item.form != null && item.form.Depth >= num)
			{
				num = item.form.Depth + 5;
			}
		}
		mFormStack.Push(new FormDecs
		{
			name = f.gameObject.name,
			form = f
		});
		f.baseLayerStack = this;
		f.SetDepth(num, Layer);
		f.Open();
	}

	public void PopAllFormInShowUntilType(FormType formType)
	{
		while (!IsTopmostFormInShowByType(formType) && !(PopForm() == null))
		{
		}
	}

	public void PopAllFormUntilType(FormType formType)
	{
		while (!IsTopmostFormType(formType) && !(PopForm() == null))
		{
		}
	}

	public Form GetFormFromStack(FormType formType)
	{
		foreach (FormDecs item in mFormStack)
		{
			if (item.form.GetFormType() == formType)
			{
				return item.form;
			}
		}
		return null;
	}

	public virtual Form PopForm()
	{
		if (mFormStack.Count == 0)
		{
			return null;
		}
		Form form = mFormStack.Pop().form;
		if (form != null)
		{
			form.Close();
			return form;
		}
		return null;
	}

	public Form PushFormOne(string formName)
	{
		bool flag = false;
		Stack<FormDecs>.Enumerator enumerator = mFormStack.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.name == formName)
			{
				flag = true;
				break;
			}
		}
		enumerator.Dispose();
		if (flag)
		{
			while (true)
			{
				if (mFormStack.Count > 0)
				{
					if (mFormStack.Peek().name == formName)
					{
						break;
					}
					PopForm();
				}
			}
			return mFormStack.Peek().form;
		}
		Form form = FormManager.Instance.GetForm(formName, base.gameObject);
		PushForm(form);
		return form;
	}

	public Form PushFormOne(FormType formType)
	{
		bool flag = false;
		Stack<FormDecs>.Enumerator enumerator = mFormStack.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.form.GetFormType() == formType)
			{
				flag = true;
				break;
			}
		}
		enumerator.Dispose();
		if (flag)
		{
			while (true)
			{
				if (mFormStack.Count > 0)
				{
					if (mFormStack.Peek().form.GetFormType() == formType)
					{
						break;
					}
					PopForm();
				}
			}
			return mFormStack.Peek().form;
		}
		return PushForm(formType);
	}

	public Form PushForm(string formName)
	{
		if (IsTopmostFormByName(formName))
		{
			Form form = TopForm();
			form.Open();
			return form;
		}
		Form form2 = FormManager.Instance.Find(formName);
		if (form2 != null)
		{
			form2.Close();
		}
		Form form3 = FormManager.Instance.GetForm(formName, base.gameObject);
		PushForm(form3);
		return form3;
	}

	public Form PushForm(FormType formType)
	{
		if (IsTopmostFormInShowByType(formType))
		{
			return TopForm();
		}
		Form form = FormManager.Instance.GetForm(FormRegister.mapFormNameType[formType], base.gameObject);
		PushForm(form);
		return form;
	}

	public Form PushFormSingle(FormType formType)
	{
		Form form = null;
		Stack<FormDecs>.Enumerator enumerator = mFormStack.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.form.GetFormType() == formType)
			{
				form = enumerator.Current.form;
				form.gameObject.SetActive(value: true);
				break;
			}
		}
		enumerator.Dispose();
		if (form == null)
		{
			return PushForm(formType);
		}
		return form;
	}

	public Form SwitchForm(string forName)
	{
		while (PopForm() != null)
		{
		}
		return PushForm(forName);
	}

	public Form SwitchFormOnce(string formName)
	{
		PopForm();
		return PushForm(formName);
	}

	private void UnloadTextures(GameObject root)
	{
	}

	public void ClearAllForms()
	{
		while (PopForm() != null)
		{
		}
		mFormStack.Clear();
	}

	public bool IsTopmostFormByName(string formName)
	{
		if (mFormStack.Count > 0 && mFormStack.Peek().form != null && mFormStack.Peek().name == formName && !mFormStack.Peek().form.IsClosed())
		{
			return true;
		}
		return false;
	}

	public bool IsTopmostFormInShowByType(FormType formType)
	{
		if (mFormStack.Count > 0)
		{
			Form form = mFormStack.Peek().form;
			if (form == null)
			{
				mFormStack.Pop();
				return false;
			}
			if (form.GetFormType() == formType)
			{
				return true;
			}
			TableForm tableForm = form as TableForm;
			if (tableForm != null && tableForm.IsActiveTableForm(formType))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTopmostFormType(FormType formType)
	{
		if (mFormStack.Count > 0 && mFormStack.Peek().form.GetFormType() == formType)
		{
			return true;
		}
		return false;
	}

	public void ReOpen()
	{
		FormDecs[] array = mFormStack.ToArray();
		mFormStack.Clear();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num].form.ReOpen())
			{
				mFormStack.Push(array[num]);
			}
			else
			{
				array[num].form.SetDepth(0, Layer * 1000);
				array[num].form.Close();
			}
		}
	}

	public void LockButtonMessage(bool enable)
	{
		base.gameObject.GetComponent<GraphicRaycaster>().enabled = enable;
	}

	public Form FindOrElsePushForm(string formName)
	{
		Form form = FormManager.Instance.Find(formName);
		if (form != null)
		{
			return form;
		}
		return PushForm(formName);
	}

	public Form FindOrElsePushForm(FormType formType, string formName)
	{
		Form form = FormManager.Instance.GetForm(formType);
		if (form != null)
		{
			return form;
		}
		return PushForm(formName);
	}

	public void FindOrElsePushFormAsync(FormType formType, string formName, Action<Form> callback)
	{
		Form form = FormManager.Instance.GetForm(formType);
		if (form == null)
		{
			form = FormManager.Instance.FindFormInPool(formName);
		}
		if (form != null)
		{
			callback(form);
			return;
		}
		FormManager.Instance.CreateFormAsync(formName, base.gameObject, delegate(Form form2)
		{
			if (form2 != null)
			{
				PushForm(form2);
			}
			callback(form2);
		});
	}

	public void SetFormToTop(Form form)
	{
		if (!HasForm(form))
		{
			return;
		}
		FormDecs[] array = mFormStack.ToArray();
		mFormStack.Clear();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num].form != null && array[num].form != form)
			{
				mFormStack.Push(array[num]);
			}
		}
		if (mFormStack.Count > 0)
		{
			form.SetDepth(mFormStack.Peek().form.Depth + 1, Layer);
		}
		else
		{
			form.SetDepth(1, Layer);
		}
		mFormStack.Push(new FormDecs
		{
			name = form.gameObject.name,
			form = form
		});
	}

	public void ForceRemoveForm(Form form)
	{
		if (!HasForm(form))
		{
			return;
		}
		FormDecs[] array = mFormStack.ToArray();
		mFormStack.Clear();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num].form != null && array[num].form != form)
			{
				mFormStack.Push(array[num]);
			}
		}
	}
}
