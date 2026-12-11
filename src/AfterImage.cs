using UnityEngine;

internal class AfterImage : Object
{
	public Mesh _Mesh;

	public Material _Material;

	public Matrix4x4 _Matrix;

	public float _Alpha;

	public float _StartTime;

	public float _Duration;

	public float _FadeStartTime;

	public Gradient _ColorGradient;

	public AfterImage(Mesh mesh, Material material, Matrix4x4 matrix4x4, float alpha, float startTime, float duration, float fadeStartTime = 0f, Gradient colorGradient = null)
	{
		_Mesh = mesh;
		_Material = material;
		_Matrix = matrix4x4;
		_Alpha = alpha;
		_StartTime = startTime;
		_Duration = duration;
		_FadeStartTime = fadeStartTime;
		_ColorGradient = colorGradient;
	}
}
