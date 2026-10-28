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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldToBfieldFillingItem : AbstractEdataToBfieldFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string SourceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bfield SourceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 字段装填模式
        /// </summary>
        public Comb BfieldFillingId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            SourceBfield = SourceBentity.Get(SourceBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected override void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            base.MergeSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            if (SourceJoinSequence != null && sourcePrefix == SourceSourcePrefix)
            {
                foreach(EntityField field in SourceBfield.EntityFields)
                {
                    sourceFieldBits.Add(new JoinField(SourceJoinSequence, field));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{GetSourceDesigningDisplayName(runningContext)}.{SourceBfield.DisplayName.Get(runningContext)} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
            else
            {
                return $"{ModelComment} | {GetSourceDesigningDisplayName(runningContext)}.{SourceBfield.DisplayName.Get(runningContext)} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return $"{GetSourceDesigningPrompt(runningContext)}.{SourceBfield.GetDesigningDisplayName(runningContext)} → {TargetBfield.GetDesigningDisplayName(runningContext)}";
        }

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 来源数据字段属强依赖：字段被删除后装填项无法工作，只能删除装填项
            return Max((level, model), GetHardBfieldDependant(targetModel, SourceBfield));
        }

        #endregion
    }
}
