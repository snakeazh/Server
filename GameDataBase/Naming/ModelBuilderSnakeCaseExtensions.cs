using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GameDataBase;

public static class ModelBuilderSnakeCaseExtensions
{
    public static ModelBuilder ApplySnakeCaseNames(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Table name
            var tableName = entityType.GetTableName();
            if (!string.IsNullOrWhiteSpace(tableName))
            {
                entityType.SetTableName(SnakeCase(tableName));
            }

            // Columns
            foreach (var property in entityType.GetProperties())
            {
                var storeObjectId = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
                var columnName = property.GetColumnName(storeObjectId);
                if (!string.IsNullOrWhiteSpace(columnName))
                {
                    property.SetColumnName(SnakeCase(columnName));
                }
            }

            // Keys / indexes / constraints names can stay as generated or be customized later.
        }

        return modelBuilder;
    }

    private static string SnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        // Fast path: already lower_snake
        var hasUpper = false;
        foreach (var c in name)
        {
            if (char.IsUpper(c))
            {
                hasUpper = true;
                break;
            }
        }
        if (!hasUpper)
            return name;

        var chars = new List<char>(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c))
            {
                if (i > 0)
                {
                    var prev = name[i - 1];
                    var next = i + 1 < name.Length ? name[i + 1] : '\0';

                    // FooBar -> foo_bar
                    // URLValue -> url_value (split before V)
                    if (prev != '_' && (char.IsLower(prev) || (next != '\0' && char.IsLower(next))))
                        chars.Add('_');
                }
                chars.Add(char.ToLowerInvariant(c));
            }
            else
            {
                chars.Add(c);
            }
        }
        return new string(chars.ToArray());
    }
}

