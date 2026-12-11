using System;
using System.Collections.Generic;
using UnityEngine;

namespace CTS;

public static class CTSConstants
{
	public enum ShaderType
	{
		Unity,
		Basic,
		Advanced,
		Tesselation,
		Lite
	}

	public enum ShaderFeatureSet
	{
		None,
		Cutout
	}

	public enum EnvironmentRenderer
	{
		BuiltIn,
		LightWeight,
		HighDefinition,
		Universal
	}

	public enum ShaderMode
	{
		DesignTime,
		RunTime
	}

	public enum AOType
	{
		None,
		NormalMapBased,
		TextureBased
	}

	public enum TextureSize
	{
		Texture_64,
		Texture_128,
		Texture_256,
		Texture_512,
		Texture_1024,
		Texture_2048,
		Texture_4096,
		Texture_8192
	}

	public enum TextureType
	{
		Albedo,
		Normal,
		AmbientOcclusion,
		Height,
		Splat,
		Emission
	}

	public enum TextureChannel
	{
		R,
		G,
		B,
		A
	}

	[Flags]
	public enum TerrainChangedFlags
	{
		NoChange = 0,
		Heightmap = 1,
		TreeInstances = 2,
		DelayedHeightmapUpdate = 4,
		FlushEverythingImmediately = 8,
		RemoveDirtyDetailsImmediately = 0x10,
		WillBeDestroyed = 0x100
	}

	public static readonly int MajorVersion = 2019;

	public static readonly int MinorVersion = 1;

	public static readonly int PatchVersion = 6;

	public static readonly string CTSPresentSymbol = "CTS_PRESENT";

	public static readonly Dictionary<CTSShaderCriteria, string> shaderNames = new Dictionary<CTSShaderCriteria, string>
	{
		{
			new CTSShaderCriteria(EnvironmentRenderer.HighDefinition, ShaderType.Basic, ShaderFeatureSet.None),
			"CTS/HDRP/CTS Terrain Shader Basic"
		},
		{
			new CTSShaderCriteria(EnvironmentRenderer.HighDefinition, ShaderType.Basic, ShaderFeatureSet.Cutout),
			"CTS/HDRP/CTS Terrain Shader Basic CutOut"
		},
		{
			new CTSShaderCriteria(EnvironmentRenderer.HighDefinition, ShaderType.Advanced, ShaderFeatureSet.None),
			"CTS/HDRP/CTS Terrain Shader Advanced"
		},
		{
			new CTSShaderCriteria(EnvironmentRenderer.HighDefinition, ShaderType.Advanced, ShaderFeatureSet.Cutout),
			"CTS/HDRP/CTS Terrain Shader Advanced CutOut"
		},
		{
			new CTSShaderCriteria(EnvironmentRenderer.HighDefinition, ShaderType.Lite, ShaderFeatureSet.None),
			"CTS/HDRP/CTS Terrain Shader Lite"
		}
	};

	public const string CTSShaderName = "CTS/CTS Terrain";

	public const string CTSShaderMeshBlenderName = "CTS/CTS_Model_Blend";

	public const string CTSShaderMeshBlenderAdvancedName = "CTS/CTS_Model_Blend_Advanced";

	public static readonly List<TextureFormat> desktopAndConsoleFormats = new List<TextureFormat>
	{
		TextureFormat.RGB24,
		TextureFormat.RGBA32,
		TextureFormat.RGBAHalf,
		TextureFormat.DXT1,
		TextureFormat.DXT5,
		TextureFormat.BC6H,
		TextureFormat.BC7
	};

	public static int GetTextureSize(TextureSize size)
	{
		return size switch
		{
			TextureSize.Texture_64 => 64, 
			TextureSize.Texture_128 => 128, 
			TextureSize.Texture_256 => 256, 
			TextureSize.Texture_512 => 512, 
			TextureSize.Texture_1024 => 1024, 
			TextureSize.Texture_2048 => 2048, 
			TextureSize.Texture_4096 => 4096, 
			TextureSize.Texture_8192 => 8192, 
			_ => 0, 
		};
	}
}
