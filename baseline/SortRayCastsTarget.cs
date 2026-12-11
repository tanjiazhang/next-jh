using System.Collections.Generic;

public class SortRayCastsTarget : IComparer<RayCastWithMags>
{
	public int Compare(RayCastWithMags a, RayCastWithMags b)
	{
		if (a.distanceFromTarget > b.distanceFromTarget)
		{
			return 1;
		}
		if (a.distanceFromTarget < b.distanceFromTarget)
		{
			return -1;
		}
		return 0;
	}
}
