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
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;
using SixLabors.ImageSharp.Advanced;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    public abstract class AbstractEdataAction : Action
    {
        /// <summary>
        /// 
        /// </summary>
        public const string KEY_TARGET = "Target";

        private DataItemResource targetDataItemResource;

        /// <summary>
        /// 目标数据表
        /// </summary>
        public abstract Bentity TargetBentity { get; }

        /// <summary>
        /// 目标数据项资源（用于直接指定目标数据的情况）
        /// </summary>
        [XmlIgnore]
        public DataItemResource TargetDataItemResource
        {
            get { return targetDataItemResource ??= CreateTargetDataItemResource(Id, TargetBentity); }
        }

        /// <summary>
        /// 创建目标数据项资源（用于直接指定目标数据的情况）
        /// </summary>
        /// <param name="actionId"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public DataItemResource CreateTargetDataItemResource(Comb actionId, Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(bentity), bentity);
            return DataItemResource.Create<Edata>(false, actionId, KEY_TARGET, String.Empty)
                .AddSpecs(bentity.ToSpecs())
                .AddDisplayName((rc) => $"{ModelComment}{Resources.TypeRes_Ea_Acting_AbstractEdataAction_Target}" );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override sealed string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            List<string> segments = new List<string>();
            AppendDesigningPromptSegment(runningContext, segments);
            return CUtil.Join(segments, Formatter.COMMA_SPACE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected virtual void AppendDesigningPromptSegment(IRunningContext runningContext, List<string> segments)
        {
            segments.Add(Formatter.String(runningContext.Kernel,
                UsualTextTemplate.Colon0_1,
                runningContext.Kernel.Resource.GetPropertyString<AbstractEdataAction>(nameof(TargetBentity)),
                TargetBentity.GetDesigningDisplayName(runningContext)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="action"></param>
        /// <param name="targetBentity"></param>
        /// <returns></returns>
        public static IExpressionResourceProvider CreateTargetQueryExpressionResourceProvider(IRunningContext runningContext, Action action, Bentity targetBentity)
        {
            return new VariableExpressionResourceProvider(action.Id, KEY_TARGET, targetBentity, string.Empty)
            {
                DisplayName = $"{action.ModelComment}{Resources.TypeRes_Ea_Acting_AbstractEdataAction_Target}"
            };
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

            // 与目标表强依赖
            if (MetaUtil.IsSameKey(targetModel, TargetBentity) || MetaUtil.IsSameKey(targetModel, TargetBentity.Entity))
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            return (MetaModelDependentLevel.None, this);
        }

        #endregion
    }
}
