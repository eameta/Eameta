using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// Provides a way to set contextual data that flows with the call and 
    /// async context of a test or invocation.
    /// </summary>
    public static class CallContext
    {
        readonly static ConcurrentDictionary<string, AsyncLocal<object>> state = new ConcurrentDictionary<string, AsyncLocal<object>>();

        /// <summary>
        /// Stores a given object and associates it with the specified name.
        /// </summary>
        /// <param name="name">The name with which to associate the new item in the call context.</param>
        /// <param name="data">The object to store in the call context.</param>
        public static void SetData(string name, object data) =>
            state.GetOrAdd(name, _ => new AsyncLocal<object>()).Value = data;

        /// <summary>
        /// Retrieves an object with the specified name from the <see cref="CallContext"/>.
        /// </summary>
        /// <param name="name">The name of the item in the call context.</param>
        /// <returns>The object in the call context associated with the specified name, or <see langword="null"/> if not found.</returns>
        public static object GetData(string name) =>
            state.TryGetValue(name, out AsyncLocal<object> data) ? data.Value : null;

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T GetData<T>(string name, Func<T> handler)
        {
            AsyncLocal<object> asyncLocal = state.GetOrAdd(name, _ =>
            {
                AsyncLocal<object> al = new AsyncLocal<object>();
                al.Value = handler();
                return al;
            });
            if (asyncLocal.Value == null)
            {
                asyncLocal.Value = handler();
            }
            return (T)asyncLocal.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static string Inspect()
        {
            StringBuilder builder = new();

            builder.AppendLine($"总数量：{state.Count}")
                .AppendLine("=========================");

            foreach (var pair in state)
            {
                builder.Append(pair.Key)
                    .Append(": ");
                object value = pair.Value.Value;
                if (value != null)
                {
                    builder.Append(value.GetType().FullName)
                        .Append($", HashCode={value.GetHashCode()}");
                }
                else
                {
                    builder.Append("null");
                }
                builder.AppendLine();
            }

            return builder.ToString();
        }
    }
}
