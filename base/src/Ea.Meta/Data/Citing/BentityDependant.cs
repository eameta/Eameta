using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 按引用目标表归集所有引用
    /// </summary>
    public sealed class BentityDependant
    {
        private readonly Bentity bentity;
        private readonly BentityRequirementCollection requirements = new BentityRequirementCollection();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public BentityDependant(Bentity bentity)
        {
            this.bentity = bentity;
        }

        /// <summary>
        /// 被依赖表，即引用目标表
        /// </summary>
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 被依赖表，即引用目标表
        /// </summary>
        public string EntityName
        {
            get { return bentity.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityRequirementCollection Requirements
        {
            get { return requirements; }
        }

        #region 监视

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        internal void Inspect(StringBuilder builder)
        {
            builder.AppendFormat("{0} ({1})", EntityName, Requirements.Count)
                .AppendLine();

            foreach(BentityRequirement bentityRequirtment in Requirements)
            {
                builder.AppendFormat("    {0} ({1})", bentityRequirtment.EntityName, bentityRequirtment.Break.Count + bentityRequirtment.Cascading.Count + bentityRequirtment.None.Count)
                    .AppendLine();
                // Break
                if (bentityRequirtment.Break.Count > 0)
                {
                    builder.Append("        ").AppendFormat("Break {0}", bentityRequirtment.Break.Count).AppendLine();
                    bentityRequirtment.Break.Inspect(builder, "            ");
                }
                // Cascading
                if (bentityRequirtment.Cascading.Count > 0)
                {
                    builder.Append("        ").AppendFormat("Cascading {0}", bentityRequirtment.Cascading.Count).AppendLine();
                    bentityRequirtment.Cascading.Inspect(builder, "            ");
                }
                // None
                if (bentityRequirtment.None.Count > 0)
                {
                    builder.Append("        ").AppendFormat("None {0}", bentityRequirtment.None.Count).AppendLine();
                    bentityRequirtment.None.Inspect(builder, "            ");
                }
            }
        }

        #endregion
    }
}
