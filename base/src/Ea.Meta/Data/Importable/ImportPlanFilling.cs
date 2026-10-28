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
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 导入模板的数据装填（目标表为导入计划的业务表，来源为待导入数据）
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("7d1a2b3c-4e5f-4671-8a9b-c0d1e2f30415")] //034c2ba1d74e71648a9bc0d1e2f30415
    public sealed class ImportPlanFilling : BentityFilling
    {
        /// <summary>
        /// 所属导入模板
        /// </summary>
        [XmlIgnore]
        public ImportPlan Parent
        {
            get { return (ImportPlan)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.TargetBizTable; }
        }

        /// <summary>
        /// 装填目标的变量源前缀（待导入数据）
        /// </summary>
        public override string TargetSourcePrefix => ImportPlan.PARAM_SOURCE_IMPORTING;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ImportPlan.Filling));
        }
    }
}
