using Ea.Authorization;
using Ea.Authorization.Data;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 任一数据范围集合，即按顺序使用符合条件的第一个数据范围
    /// </summary>
    [XmlEnumerable(typeof(EitherDataRange), false)]
    public sealed class EitherDataRangeCollection: AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<EitherDataRange>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EitherDataRangeCollection(IDataRangeParent owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public IDataRangeParent Owner
        {
            get;
        }

        /// <summary>
        /// 获取第一个匹配的数据范围
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <returns></returns>
        internal EitherDataRange GetFirstMatch(IRunningContext runningContext, Principal principal)
        {
            foreach (EitherDataRange dataRange in this)
            {
                if (dataRange.IsMatch(runningContext, principal))
                {
                    // 返回第一个匹配的数据范围
                    return dataRange;
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataRange"></param>
        protected override void OnAdded(EitherDataRange dataRange)
        {
            base.OnAdded(dataRange);
            dataRange.Parent = Owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach (EitherDataRange dataRange in this)
            {
                dataRange.Initialize(runningContext);
            }
        }
    }
}
