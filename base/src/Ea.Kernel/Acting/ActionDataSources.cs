using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Source;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b40e7703-3152-4c0b-bf79-597fb79fafd6")] //03770eb452310b4cbf79597fb79fafd6
    public sealed class ActionDataSources: DataSources
    {
        private Action action;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Action Action
        {
            get { return action; }
            internal set
            {
                action = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Action.DataSources));
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb DataResourceOwnerId => Action == null ? Comb.Empty : Action.Id;

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public override bool EnableMultiple
        {
            get { return Action?.DataSourcesEnableMultiple ?? true; }
        }
    }
}
