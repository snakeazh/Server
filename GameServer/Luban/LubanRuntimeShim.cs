using System.Collections.Generic;

namespace Luban;

/// <summary>
/// Luban 生成代码所需的最小运行时（与官方 Luban C# 运行时 API 对齐）。
/// </summary>
public abstract class BeanBase
{
    public abstract int GetTypeId();
}

public sealed class SerializationException : Exception
{
    public SerializationException()
    {
    }

    public SerializationException(string message) : base(message)
    {
    }
}

public static class StringUtil
{
    public static string CollectionToString<T>(IEnumerable<T>? collection)
    {
        if (collection is null)
            return "[]";
        return "[" + string.Join(",", collection) + "]";
    }
}
