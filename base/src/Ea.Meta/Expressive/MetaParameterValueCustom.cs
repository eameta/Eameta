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
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Customization;
using Ea.Xml;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaParameterValueCustom: PlainStringCustom
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PATH = $"Expressive{MetaUtil.PATH_SEPARATOR}MetaParameterValue";

        private string relativePath;

        /// <summary>
        /// 
        /// </summary>
        public MetaParameterValueCustom()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterId"></param>
        public MetaParameterValueCustom(Comb parameterId)
        {
            ParameterId = parameterId;
            relativePath = parameterId.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ParameterId
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        protected override void Deserialize(Kernel kernel, CustomItem customItem)
        {
            base.Deserialize(kernel, customItem);
            relativePath = customItem.Name;
            ParameterId = Plain.DeserializeComb(relativePath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel)
        {
            return kernel.Plain.Serialize(TypedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        public override string RelativePath
        {
            get { return relativePath; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object TypedValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            base.InitializeImpl(runningContext);

            AbstractMetaParameter metaParameter = runningContext.Service<IMetaParameterService>().Get(ParameterId);
            TypedValue = runningContext.Plain.Deserialize(metaParameter.Type, Value);
        }
    }
}
