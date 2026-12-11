using SweetPotato;

public class WaitingUILayer : UILayerStack
{
	private static WaitingUILayer mInstance;

	private WaitingBox watingBox;

	public static WaitingUILayer Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	public void ShowReconnected()
	{
		_ = watingBox != null;
	}
}
