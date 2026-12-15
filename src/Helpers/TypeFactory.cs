using System;
using System.Linq;

namespace UnityExplorer.Helpers
{
    static class TypeFactory
    {
        /* Future idea */
        public static object GetDefaultValue(Type type)
        {
            if (type == null) return null;

            if (Nullable.GetUnderlyingType(type) != null) return null;

            if (type == typeof(string)) return string.Empty;

            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }
        
        public static object[] CreateGenericArgInstances(Type t)
        {
            if (t.IsArray)
                return new[] { CreateInstance(t.GetElementType()!) };

            if (!t.IsGenericType)
                return Array.Empty<object>();

            return t.GetGenericArguments()
                .Select(CreateInstance)
                .ToArray();
        }

        public static object? CreateInstance(Type t)
        {
            if (t == typeof(string)) return string.Empty;
            if (t.IsValueType) return Activator.CreateInstance(t);
            if (t.IsArray) return Array.CreateInstance(t.GetElementType()!, 0);
            if (t.IsInterface || t.IsAbstract) return null;
            if (t.IsGenericTypeDefinition) return null;

            return t.GetConstructor(
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic,
                null, Type.EmptyTypes, null) == null ? System.Runtime.Serialization.FormatterServices.GetUninitializedObject(t) : Activator.CreateInstance(t, nonPublic: true);
        }
    }
}