using System.Security.Cryptography;
using System.Text;

using Microsoft.EntityFrameworkCore.Metadata;

namespace EStore.ApiService.Persistence.Extensions;

internal static class EfMetadataExtensions
{
    extension(IConventionTypeBase typeBase)
    {
        public IEnumerable<IConventionComplexProperty> GetComplexPropertiesRecursively(Type type)
        {
            foreach (var complexProperty in typeBase.GetComplexProperties())
            {
                var clrType = Nullable.GetUnderlyingType(complexProperty.ClrType)
                              ?? complexProperty.ClrType;

                if (type.IsAssignableFrom(clrType))
                    yield return complexProperty;

                foreach (var nested in complexProperty.ComplexType
                             .GetComplexPropertiesRecursively(type))
                {
                    yield return nested;
                }
            }
        }
    }

    public static string QuoteIdentifier(string identifier) =>
        "\"" + identifier.Replace("\"", "\"\"") + "\"";
}
