public class ScrollViewItemData
{
	private object data;

	public ScrollViewItemData(object data)
	{
		this.data = data;
	}

	public ScrollViewItemData()
	{
	}

	public T GetData<T>()
	{
		if (data is T)
		{
			return (T)data;
		}
		return default(T);
	}

	public ScrollViewItemData SetData(object data)
	{
		this.data = data;
		return this;
	}
}
