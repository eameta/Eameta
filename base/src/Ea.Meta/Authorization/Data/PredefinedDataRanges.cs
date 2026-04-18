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

using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 预定义数据范围组
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a5789203-eb14-479f-87f5-f771346d2d2c")] //039278a514eb9f4787f5f771346d2d2c
    public sealed class PredefinedDataRanges: PrimaryMetaModelWithCombIdentified, IDataRangeParent
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = @"Authorization\Data\PredefinedRange";

        EitherDataRangeCollection dataRanges;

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
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get => Bentity?.Module;
        }

        /// <summary>
        /// 
        /// </summary>
        public EitherDataRangeCollection DataRanges
        {
            get { return dataRanges ??= new EitherDataRangeCollection(this); }
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            DataRanges.Initialize(runningContext);
        }

        #endregion
    }
}
