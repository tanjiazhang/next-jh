using UnityEngine;

namespace UnityWebSocket.Demo;

public class UnityWebSocketDemo : MonoBehaviour
{
	public string address = "wss://echo.websocket.events";

	public string sendText = "Hello UnityWebSocket!";

	private IWebSocket socket;

	private bool logMessage = true;

	private string log = "";

	private int sendCount;

	private int receiveCount;

	private Vector2 scrollPos;

	private Color green = new Color(0.1f, 1f, 0.1f);

	private Color red = new Color(1f, 0.1f, 0.1f);

	private Color wait = new Color(0.7f, 0.3f, 0.3f);

	private int frame;

	private float time;

	private float fps;

	private void AddLog(string str)
	{
		if (logMessage)
		{
			if (str.Length > 100)
			{
				str = str.Substring(0, 100) + "...";
			}
			log = log + str + "\n";
			if (log.Length > 22528)
			{
				log = log.Substring(log.Length - 22528);
			}
			scrollPos.y = 2.1474836E+09f;
		}
	}

	private void Socket_OnOpen(object sender, OpenEventArgs e)
	{
		AddLog($"Connected: {address}");
	}

	private void Socket_OnMessage(object sender, MessageEventArgs e)
	{
		if (e.IsBinary)
		{
			AddLog(string.Format("Receive Bytes ({1}): {0}", e.Data, e.RawData.Length));
		}
		else if (e.IsText)
		{
			AddLog($"Receive: {e.Data}");
		}
		receiveCount++;
	}

	private void Socket_OnClose(object sender, CloseEventArgs e)
	{
		AddLog($"Closed: StatusCode: {e.StatusCode}, Reason: {e.Reason}");
	}

	private void Socket_OnError(object sender, ErrorEventArgs e)
	{
		AddLog($"Error: {e.Message}");
	}

	private void OnApplicationQuit()
	{
		if (socket != null && socket.ReadyState != WebSocketState.Closed)
		{
			socket.CloseAsync();
		}
	}

	private void Update()
	{
		frame++;
		time += Time.deltaTime;
		if (time >= 0.5f)
		{
			fps = (float)frame / time;
			frame = 0;
			time = 0f;
		}
	}
}
