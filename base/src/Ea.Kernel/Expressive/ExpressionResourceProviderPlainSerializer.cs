using System;
using System.Collections.Generic;
using System.Text;
using Ea.PlainSerialization;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionResourceProviderPlainSerializer : AbstractPlainSerializer<AbstractExpressionResourceProvider>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, AbstractExpressionResourceProvider value)
        {
            List<string> arguments = new List<string>();
            value.InternalAppendArguments(kernel, arguments);
            return Plain.Serialize(arguments.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override AbstractExpressionResourceProvider Deserialize(Kernel kernel, string text)
        {
            string[] strings = kernel.Plain.Deserialize<string[]>(text);
            Type type = kernel.Plain.Deserialize<Type>(strings[0]);
            AbstractExpressionResourceProvider provider = kernel.CreateInstance<AbstractExpressionResourceProvider>(type);
            provider.InternalPostDeserialize(kernel, strings);
            return provider;
        }
    }
}
