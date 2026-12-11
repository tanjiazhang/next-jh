using UnityEngine;

public class ThreadRequestElement
{
	public Vector3 startPos;

	public Vector3 endPos;

	public RequestNavPath request;

	public bool isDone = true;

	public bool isCancel;

	public ThreadRequestElement()
	{
		request = new RequestNavPath();
	}
}
