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

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9e6a7e03-4973-4da4-9b8c-3d29ab57f4e2")] //037e6a9e7349a44d9b8c3d29ab57f4e2
    public class ExtremumItem : SecondaryMetaModelWithCombIdentified
    {
        private ExtremumItemFilling filling;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ExtremumComputing Parent { get; internal set; }

        /// <summary>
        /// 补充装填（用产生极值的来源数据装填目标数据的其它字段）
        /// </summary>
        public ExtremumItemFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetBfieldName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public AbstractFieldBfield TargetBfield { get; private set; }

        /// <summary>
        /// 极值方向（真=最大值、假=最小值）
        /// </summary>
        public bool Direction { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public Expression SourceExpression { get; set; }

        /// <summary>
        /// 来源表侦听项
        /// </summary>
        public IList<JoinField> SourceListenFields { get; private set; }

        /// <summary>
        /// 计算当前量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public object EvaluateValue(IRunningContext runningContext, Edata source)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(Parent.SourceSourcePrefix, source);
            object value = SourceExpression.Evaluate<object>(runningContext, expressionContext);
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            TargetBfield = Parent.TargetBentity.Get(TargetBfieldName).As<AbstractFieldBfield>();
            SourceListenFields = JoinField.FindFields(runningContext, Parent.SourceSourcePrefix, Parent.SourceEntityName, SourceExpression, false).AsReadOnly();

            // 补充装填：初始化装填项并分析其对来源字段的依赖
            Filling.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return String.Format("{0} -> {1}",
                                        SourceExpression?.GetDisplayPlain(runningContext, ExpressionResource),
                                        TargetBfield.GetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ExtremumComputing.Items), Id);
        }
    }
}
