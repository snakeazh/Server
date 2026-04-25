using System.Text.Json;
using System.Text.Json.Nodes;
using Luban;

namespace SimpleJSON;

public sealed class JSONNode
{
    private readonly JsonNode? _node;

    private JSONNode(JsonNode? node) => _node = node;

    public JSONNodeType Tag
    {
        get
        {
            if (_node is null)
                return JSONNodeType.None;
            if (_node is JsonValue jv && jv.GetValueKind() == JsonValueKind.Null)
                return JSONNodeType.NullValue;
            if (_node is JsonObject)
                return JSONNodeType.Object;
            if (_node is JsonArray)
                return JSONNodeType.Array;
            if (_node is JsonValue v)
            {
                return v.GetValueKind() switch
                {
                    JsonValueKind.String => JSONNodeType.String,
                    JsonValueKind.Number => JSONNodeType.Number,
                    JsonValueKind.True or JsonValueKind.False => JSONNodeType.Bool,
                    _ => JSONNodeType.None
                };
            }

            return JSONNodeType.None;
        }
    }

    public static JSONNode Parse(string json)
    {
        var root = JsonNode.Parse(json);
        if (root is null)
            throw new SerializationException("JSON root is null");
        return new JSONNode(root);
    }

    public JSONNode this[string key]
    {
        get
        {
            if (_node is not JsonObject obj)
                throw new SerializationException();
            return new JSONNode(obj[key]);
        }
    }

    public JSONNode this[int index]
    {
        get
        {
            if (_node is not JsonArray arr)
                throw new SerializationException();
            return new JSONNode(arr[index]);
        }
    }

    public bool IsNumber =>
        _node is JsonValue v && (v.TryGetValue(out double _) || v.TryGetValue(out long _));

    public bool IsString =>
        _node is JsonValue v && v.GetValueKind() == JsonValueKind.String;

    public bool IsObject => _node is JsonObject;

    public bool IsArray => _node is JsonArray;

    public int Count => _node switch
    {
        JsonArray a => a.Count,
        JsonObject o => o.Count,
        _ => 0
    };

    public IEnumerable<JSONNode> Children
    {
        get
        {
            if (_node is JsonArray a)
            {
                foreach (var item in a)
                    yield return new JSONNode(item);
            }
            else if (_node is JsonObject o)
            {
                foreach (var kv in o)
                    yield return new JSONNode(kv.Value);
            }
        }
    }

    public int AsInt
    {
        get
        {
            if (_node is JsonValue v)
            {
                if (v.TryGetValue(out int i))
                    return i;
                if (v.TryGetValue(out long l))
                    return checked((int)l);
                if (v.TryGetValue(out double d))
                    return (int)d;
            }

            throw new SerializationException();
        }
    }

    public static implicit operator int(JSONNode n) => n.AsInt;

    public static implicit operator float(JSONNode n)
    {
        if (n._node is JsonValue v)
        {
            if (v.TryGetValue(out float f))
                return f;
            if (v.TryGetValue(out double d))
                return (float)d;
            if (v.TryGetValue(out int i))
                return i;
        }

        throw new SerializationException();
    }

    public static implicit operator string(JSONNode n)
    {
        if (n._node is JsonValue v && v.TryGetValue(out string? s) && s is not null)
            return s;
        throw new SerializationException();
    }
}
