using System.Collections.Generic;

public class SortRayCastsCamera : IComparer<RayCastWithMags>
{
	public int Compare(RayCastWithMags a, RayCastWithMags b)
	{
		if (a.distanceFromCamera > b.distanceFromCamera)
		{
			return 1;
		}
		if (a.distanceFromCamera < b.distanceFromCamera)
		{
			return -1;
		}
		return 0;
	}
}
