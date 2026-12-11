using System.Collections.Generic;

public class ObjectPoolBase<T>
{
	public delegate T CreateFunc();

	public delegate void DeleteFunc(T t);

	public delegate void EnterFunc(T t, bool isEnter);

	private List<T> lst = new List<T>();

	private CreateFunc _createFunc;

	private DeleteFunc _deleteFunc;

	private EnterFunc _enterFunc;

	public ObjectPoolBase(CreateFunc createFunc, EnterFunc enterFunc, DeleteFunc deleteFunc)
	{
		_createFunc = createFunc;
		_deleteFunc = deleteFunc;
		_enterFunc = enterFunc;
	}

	public T CreateObj()
	{
		T val = default(T);
		if (lst.Count > 0)
		{
			val = lst[lst.Count - 1];
			lst.RemoveAt(lst.Count - 1);
		}
		if (_createFunc != null && val == null)
		{
			val = _createFunc();
		}
		if (_enterFunc != null)
		{
			_enterFunc(val, isEnter: true);
		}
		return val;
	}

	public void FreeObj(T t)
	{
		if (_enterFunc != null)
		{
			_enterFunc(t, isEnter: false);
		}
		lst.Add(t);
	}

	public void Release()
	{
		for (int i = 0; i < lst.Count; i++)
		{
			if (_deleteFunc != null)
			{
				_deleteFunc(lst[i]);
			}
		}
		lst.Clear();
	}
}
