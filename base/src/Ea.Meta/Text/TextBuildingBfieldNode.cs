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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 字段节点
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("39fe7d03-7188-401d-8db5-5ccaaded722a")] //037dfe3988711d408db55ccaaded722a
    public sealed class TextBuildingBfieldNode: TextBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence JoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bfield Bfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            ExpressionResource expressionResource = ExpressionResource;
            DataItemResource dataItemResource = expressionResource.GetBySourcePrefix(SourcePrefix);
            Bentity startBentity = dataItemResource.GetSpec<Bentity>();
            JoinSequence = JoinSequence.Parse(runningContext, startBentity.EntityName, JoinPrefix);
            Bentity endBentity = runningContext.Service<IBentityService>().Get(JoinSequence.EndEntity.Name);
            Bfield = endBentity.Get(BfieldName);
        }

        /// <summary>
        /// 收集字段节点引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        public override void CollectSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            base.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            if (sourceFieldBits == null || sourceFieldBits.Entity == null || String.IsNullOrEmpty(BfieldName) || !String.IsNullOrEmpty(JoinPrefix))
            {
                return;
            }
            DataItemResource nodeResource = expressionResource == null ? null : expressionResource.GetBySourcePrefix(SourcePrefix);
            DataItemResource sourceResource = expressionResource == null ? null : expressionResource.GetBySourcePrefix(sourcePrefix);
            if (nodeResource == null || sourceResource == null || nodeResource.GlobalName != sourceResource.GlobalName)
            {
                return;
            }
            EntityField field;
            if (sourceFieldBits.Entity.Fields.TryGet(BfieldName, out field))
            {
                sourceFieldBits.AddRange(new JoinSequence(sourceFieldBits.Entity), new[] { field });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected override void DryRunItSelf(IRunningContext runningContext, StringBuilder builder)
        {
            builder.Append(GetDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{Prefix}{GetDisplayName(runningContext)}{Suffix}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetDisplayName(IRunningContext runningContext)
        {
            if (JoinSequence.IsEmpty)
            {
                return Bfield.GetDesigningDisplayName(runningContext);
            }
            else
            {
                return $"[{JoinSequenceUtil.GetDisplayName(runningContext, JoinSequence)}]{Bfield.GetDesigningDisplayName(runningContext)}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata data = expressionContext.VariableSources.Get<Edata>(runningContext, SourcePrefix);
            if (!JoinSequence.IsEmpty)
            {
                data = JoinSequence.InquiryFirst(runningContext, data, null);
            }

            if (data == null)
            {
                return string.Empty;
            }
            return Bfield.Format(runningContext, data, FormatString);
        }
    }
}
