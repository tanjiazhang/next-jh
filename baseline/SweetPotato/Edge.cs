namespace SweetPotato;

public class Edge
{
	public short tail;

	public short head;

	public short width;

	public Edge(short tail, short head, short width)
	{
		this.tail = tail;
		this.head = head;
		this.width = width;
	}
}
