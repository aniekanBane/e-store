using System.Reflection;

namespace EStore.TestHelpers.Utilities;

public static class ReflectionHelpers
{
    extension<T>(T obj) where T : class
    {
        public void SetField(string name, object? value)
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            FieldInfo? fieldInfo = null;
            for (
                var type = obj.GetType();
                type is not null && type != typeof(object);
                type = type.BaseType)
            {
                fieldInfo = type.GetField(
                    name,
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly
                );

                if (fieldInfo is not null) break;
            }

            if (fieldInfo is null)
            {
                throw new InvalidOperationException(
                    $"Field '{name}' not found in type '{obj.GetType().Name}'."
                );
            }

            if (value is null)
            {
                var nullabilityCtx = new NullabilityInfoContext().Create(fieldInfo);
                if (nullabilityCtx.WriteState is NullabilityState.NotNull)
                {
                    throw new InvalidOperationException(
                        $"Cannot set non-nullable field '{name}' to null."
                    );
                }
            }

            fieldInfo.SetValue(obj: obj, value: value);
        }

        public void SetProperty(string name, object? value)
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            PropertyInfo? propertyInfo = null;
            for (
                var type = obj.GetType();
                type is not null && type != typeof(object);
                type = type.BaseType)
            {
                propertyInfo = type.GetProperty(
                    name,
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.Instance |
                    BindingFlags.DeclaredOnly
                );

                if (propertyInfo is not null) break;
            }

            if (propertyInfo is null)
            {
                throw new InvalidOperationException(
                    $"Property '{name}' not found in type '{obj.GetType().Name}'."
                );
            }

            if (!propertyInfo.CanWrite)
            {
                throw new InvalidOperationException(
                    $"Property '{name}' on type '{obj.GetType().Name}' does not have a setter."
                );
            }

            if (value is null)
            {
                var nullabilityCtx = new NullabilityInfoContext().Create(propertyInfo);
                if (nullabilityCtx.WriteState is NullabilityState.NotNull)
                {
                    throw new InvalidOperationException(
                        $"Cannot set non-nullable property '{name}' to null."
                    );
                }
            }

            propertyInfo.SetValue(obj: obj, value: value);
        }
    }
}
