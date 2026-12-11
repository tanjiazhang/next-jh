namespace Common;

public static class WorldServices
{
	public static IWorldCullService CullService { get; private set; }

	public static void RegisterCullService(IWorldCullService service)
	{
		CullService = service;
	}

	public static void UnregisterCullService(IWorldCullService service)
	{
		if (CullService == service)
		{
			CullService = null;
		}
	}

	public static void RefreshCullInfo()
	{
		CullService?.RefreshCullInfo();
	}
}
