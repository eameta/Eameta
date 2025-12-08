using Ea.Data.Operational;
using Ea.Operational;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Dxl
{
    /// <summary>
    /// 数据动作语言示例
    /// </summary>
    public abstract class DxlSample<T>: DxlSample where T: Dxl
    {
        /// <summary>
        /// 
        /// </summary>
        public T Dxl
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Dxl = JsonUtil.Deserialize<T>(runningContext.Kernel, Json);
        }
    }

    /// <summary>
    /// 数据动作语言示例
    /// </summary>
    public abstract class DxlSample: PrimaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = "Data" + MetaUtil.PATH_SEPARATOR + "DxlSample";

        /// <summary>
        /// 操作标识
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityOperation Operation
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Json
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Operation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);
            DisplayName.AddCandidate(Operation.FullDisplayName);
        }
    }
}
