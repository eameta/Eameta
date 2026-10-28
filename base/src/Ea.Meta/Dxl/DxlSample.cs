// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
    [GuidAttribute("5d22a303-35ce-4dfb-a656-5e4f7992e34d")] //03a3225dce35fb4da6565e4f7992e34d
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
