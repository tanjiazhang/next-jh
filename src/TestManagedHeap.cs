using System.Runtime.InteropServices;
using UnityEngine.Profiling;

public class TestManagedHeap
{
	public int arraysize = 209715200;

	public int arraysize_frame = 10485760;

	private static TestManagedHeap Instance;

	[DllImport("mono.dll")]
	public static extern long mono_gc_get_used_size();

	[DllImport("mono.dll")]
	public static extern long mono_gc_get_heap_size();

	private void Start()
	{
	}

	public static long GetUsedsizeMemory()
	{
		return Profiler.GetMonoUsedSizeLong();
	}

	public static long printMemory()
	{
		long monoUsedSizeLong = Profiler.GetMonoUsedSizeLong();
		long monoHeapSizeLong = Profiler.GetMonoHeapSizeLong();
		long num = monoHeapSizeLong - monoUsedSizeLong;
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("使用内存:{0}M,剩余内存{1}M,托管堆内存{2}M", (float)monoUsedSizeLong / 1024f / 1024f, (float)num / 1024f / 1024f, (float)monoHeapSizeLong / 1024f / 1024f);
		}
		return monoUsedSizeLong;
	}

	public static TestManagedHeap GetInstance()
	{
		if (Instance == null)
		{
			Instance = new TestManagedHeap();
		}
		return Instance;
	}
}
