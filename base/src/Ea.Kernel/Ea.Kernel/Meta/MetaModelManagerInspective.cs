using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaModelManagerInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            List<IPrimaryMetaModelProvider> providers = new List<IPrimaryMetaModelProvider>(MetaModelManager.GetInstance(runningContext.Kernel).Providers);
            providers.Sort(delegate(IPrimaryMetaModelProvider provider1, IPrimaryMetaModelProvider provider2) { return String.Compare(provider1.RootPath, provider2.RootPath, false, CultureInfo.InvariantCulture); });
            StringBuilder builder = new StringBuilder();

            builder.AppendFormat("IPrimaryMetaModelProvider Count: {0}", providers.Count).AppendLine()
                .AppendLine("----------------------------");
            foreach (IPrimaryMetaModelProvider provider in providers)
            {
                builder.Append("    ").AppendLine(MetaUtil.InternalBuildSearchRuleText(provider));
            }

            builder.AppendLine("------------ Details -----------");
            foreach (IPrimaryMetaModelProvider provider in providers)
            {
                builder.Append(MetaUtil.InternalBuildSearchRuleText(provider))
                    .Append("    <Provider> ").AppendLine(provider.GetType().FullName)
                    .Append("    ").AppendFormat("{0} ({1} implement types)", provider.RootType.FullName, provider.ImplementTypes.Count).AppendLine();
                if (provider.ImplementTypes.Count > 1 || (provider.ImplementTypes.Count == 1 && CUtil.First(provider.ImplementTypes) != provider.RootType))
                {
                    foreach (Type type in provider.ImplementTypes)
                    {
                        builder.Append("        ").AppendLine(type.FullName);
                    }
                }
            }
            return builder.ToString();
        }
    }
}
