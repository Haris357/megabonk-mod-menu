using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Il2CppInterop.Runtime;

namespace MegabonkModMenu.Core
{
    /// <summary>
    /// Reflection helpers for calling into the game by name. This keeps the mod working
    /// when a game update changes a method's exact parameters.
    /// </summary>
    internal static class R
    {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        static readonly Dictionary<string, Type> typeCache = new Dictionary<string, Type>();
        static Assembly gameAsm;

        public static Assembly GameAsm => gameAsm ??= AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");

        /// <summary>Find a game type by its class name.</summary>
        public static Type T(string name)
        {
            if (typeCache.TryGetValue(name, out var t)) return t;
            t = GameAsm?.GetTypes().FirstOrDefault(x => x.Name == name && !x.IsNested);
            typeCache[name] = t;
            if (t == null) Plugin.Logger.LogWarning($"Type not found: {name}");
            return t;
        }

        /// <summary>Call a method by name, converting arguments to the parameter types.</summary>
        public static object Call(object target, string method, params object[] args)
        {
            if (target == null) return null;
            var type = target as Type ?? target.GetType();
            var inst = target is Type ? null : target;
            var m = type.GetMethods(All).FirstOrDefault(x => x.Name == method && x.GetParameters().Length == args.Length)
                 ?? type.GetMethods(All).FirstOrDefault(x => x.Name == method && x.GetParameters().Length >= args.Length
                        && x.GetParameters().Skip(args.Length).All(p => p.IsOptional));
            if (m == null) { Plugin.Logger.LogWarning($"Method not found: {type.Name}.{method}({args.Length})"); return null; }

            var ps = m.GetParameters();
            var real = new object[ps.Length];
            for (int i = 0; i < ps.Length; i++)
                real[i] = i < args.Length ? Convert(args[i], ps[i].ParameterType) : ps[i].DefaultValue;

            try { return m.Invoke(inst, real); }
            catch (Exception e) { Plugin.Logger.LogWarning($"{type.Name}.{method} failed: {e.InnerException?.Message ?? e.Message}"); return null; }
        }

        public static object Get(object target, string member)
        {
            if (target == null) return null;
            var type = target as Type ?? target.GetType();
            var inst = target is Type ? null : target;
            var p = type.GetProperty(member, All);
            if (p != null) return p.GetValue(inst);
            return type.GetField(member, All)?.GetValue(inst);
        }

        public static void Set(object target, string member, object value)
        {
            if (target == null) return;
            var type = target.GetType();
            var p = type.GetProperty(member, All);
            if (p != null && p.CanWrite) { p.SetValue(target, Convert(value, p.PropertyType)); return; }
            var f = type.GetField(member, All);
            f?.SetValue(target, Convert(value, f.FieldType));
        }

        static object Convert(object v, Type to)
        {
            if (v == null) return null;
            if (to.IsInstanceOfType(v)) return v;
            if (to.IsEnum) return Enum.ToObject(to, v);
            return System.Convert.ChangeType(v, to);
        }

        /// <summary>All live Unity objects of a game type, wrapped as that type.</summary>
        public static List<object> FindAll(Type t)
        {
            var list = new List<object>();
            if (t == null) return list;
            foreach (var o in UnityEngine.Object.FindObjectsOfType(Il2CppType.From(t)))
                if (o != null) list.Add(Activator.CreateInstance(t, o.Pointer));
            return list;
        }

        public static object FindOne(Type t)
        {
            if (t == null) return null;
            var o = UnityEngine.Object.FindObjectOfType(Il2CppType.From(t));
            return o == null ? null : Activator.CreateInstance(t, o.Pointer);
        }
    }
}
