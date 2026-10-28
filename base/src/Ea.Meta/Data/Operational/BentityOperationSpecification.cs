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

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Globalization;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 业务表操作规格说明
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("c1d57403-1e53-4005-95a4-99b81f510b4e")] //0374d5c1531e054095a499b81f510b4e
    public sealed class BentityOperationSpecification: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = @"Data\BentityOperationSpec";

        private OperationInterfaceCollection interfaces;

        private readonly Dictionary<Comb, BentityOperation> operations = new Dictionary<Comb,BentityOperation>();

        /// <summary>
        /// 
        /// </summary>
        public BentityOperationSpecification()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        internal BentityOperationSpecification(string entityName)
        {
            EntityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public OperationInterfaceCollection Interfaces
        {
            get { return interfaces ??= new OperationInterfaceCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ICollection<BentityOperation> Operations
        {
            get { return operations.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        internal void RegisterOperation(BentityOperation operation)
        {
            operations.Add(operation.Id, operation);
            if (operation.IsMetaModel)
            {
                // 排除非原生操作，比如分组报表自动生成的操作
                Interfaces.RegisterOperation(operation);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Interfaces.InternalInitialize();
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Dot0_1, GetType(), Bentity.DisplayName.Get(runningContext));
        }
    }
}
