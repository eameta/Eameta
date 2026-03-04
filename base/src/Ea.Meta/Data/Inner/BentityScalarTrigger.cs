using Ea.Data.Triggering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityScalarTrigger : AbstractDataTrigger
    {
        readonly BentityScalar bentityScalar;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalar"></param>
        /// <param name="dataStatus"></param>
        /// <param name="stage"></param>
        public BentityScalarTrigger(BentityScalar bentityScalar, DataStatus dataStatus, DataTriggerStage stage)
            : base(Comb.NewComb(bentityScalar.Id, dataStatus), bentityScalar.EntityName, dataStatus, bentityScalar.ListenFields, stage)
        {
            this.bentityScalar = bentityScalar;
            SourceMetaModel = bentityScalar;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            if (bentityScalar.IsUser)
            {
                // 会话型
            }
            else
            {
                // 非会话型
            }
        }
    }
}
