using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Diagnostics;
using Ea.Extensive;

namespace Ea.Diagnosis
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TypeIdInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            Extension extension = runningContext.Kernel.Extension.Get(AddinTypes.All, new TypeAttributeExpression(typeof(GuidAttribute), false));

            StringBuilder builder = new StringBuilder();

            builder.AppendFormat("Class with TypeId Count: {0}", extension.Count).AppendLine();

            List<Type> errorTypes = new List<Type>();
            foreach (Type type in extension.Types)
            {
                Guid typeGuidId = type.GUID;
                if (!Comb.IsValid(typeGuidId))
                {
                    errorTypes.Add(type);
                }
            }

            builder.AppendFormat("------------ Error Comb {0} -----------", errorTypes.Count).AppendLine();
            foreach (Type type in errorTypes)
            {
                builder.Append("    ").Append(type.GUID).Append("  ").AppendLine(type.FullName);
            }
            return builder.ToString();
        }
    }
}
