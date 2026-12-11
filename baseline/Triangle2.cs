public class Triangle2
{
	public int triIndex;

	public int[] indices;

	public Vector4Int[] edgeLinks;

	public Triangle2(int index)
	{
		triIndex = index;
		indices = new int[3];
		edgeLinks = new Vector4Int[3];
		for (int i = 0; i < 3; i++)
		{
			edgeLinks[i] = Vector4Int.EmptyLink;
		}
	}
}
