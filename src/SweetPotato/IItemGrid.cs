namespace SweetPotato;

public interface IItemGrid
{
	void SelectHolder(int currentIndex)
	{
	}

	int CurrentSelectedIndex()
	{
		return -1;
	}

	void SetAllUnSelect()
	{
	}

	void RefreshAllVH()
	{
	}

	bool IsMultiSelected()
	{
		return false;
	}
}
