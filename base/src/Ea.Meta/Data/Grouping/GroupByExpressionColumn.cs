using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("40387f03-254b-4ee0-ad3a-af2de1edb063")] //037f38404b25e04ead3aaf2de1edb063
    public sealed class GroupByExpressionColumn: GroupByColumn
    {
        private GroupByItem[] items;

        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, Edata data)
        {
            return data.Items[Expression.ToString()];
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ICollection<GroupByItem> Items => items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return Expression?.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            items = new GroupByItem[] { new GroupByItem() { Expression = Expression } };
        }
    }
}
