using LitJson;

namespace SweetPotato;

public class JsonWriterWrap
{
	public JsonData jsonData { get; set; }

	public JsonWriter jsonWriter { get; set; }

	public void WriteProperty(string name, int v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, long v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, float v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, double v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, bool v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, string v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, ulong v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, sbyte v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, byte v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty(string name, short v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(v);
		}
		else
		{
			jsonData[name] = v;
		}
	}

	public void WriteProperty<T>(string name, T v)
	{
		throw new JsonException("Unsupported type for WriteProperty: " + typeof(T));
	}

	public void WritePropertyJson(string name, object v)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			jsonWriter.Write(JsonMapper.ToJson(v));
		}
		else
		{
			jsonData[name] = JsonMapper.ToJson(v);
		}
	}

	public JsonWriterWrap NewJsonData(string name)
	{
		if (jsonWriter != null)
		{
			jsonWriter.WritePropertyName(name);
			return this;
		}
		JsonData value = new JsonData();
		jsonData[name] = value;
		return new JsonWriterWrap
		{
			jsonData = value
		};
	}

	public void WriteObjectStart()
	{
		if (jsonWriter != null)
		{
			jsonWriter.WriteObjectStart();
		}
	}

	public void WriteEndObject()
	{
		if (jsonWriter != null)
		{
			jsonWriter.WriteObjectEnd();
		}
	}
}
