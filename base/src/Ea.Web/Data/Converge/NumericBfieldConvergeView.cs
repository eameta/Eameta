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
using System.Runtime.InteropServices;
using Ea.Confluences;
using Ea.Data.Expressive;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Converge
{
    /// <summary>
    /// 数值字段聚合查看控件：按指定的聚合方式（求和/平均/最小/最大/计数）显示
    /// 所在列表页当前查询条件下的聚合值。
    /// </summary>
    // 聚合控件不是字段值的显示控件，只登记为“其它”目标；
    // 若声明 DataControlTargets.View，会因字段类型（AbstractNumericBfield）比 BfieldText 的 Bfield 更具体，
    // 在“调整查看表格”新增数值字段时被优先选中，顶掉默认的 BfieldText。
    [DataControlDescription(DataControlTargets.Other, typeof(AbstractNumericBfield))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Numeric))]
    [XmlSerializable]
    [GuidAttribute("b7e2c9a4-5d18-4f03-8c6b-2a9d1e4f7b60")]
    public sealed class NumericBfieldConvergeView : AbstractConvergeView, IEdataBfieldControl
    {
        private AbstractNumericBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Bfield))]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据名
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 连接前缀
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 聚合方式
        /// </summary>
        [XmlIgnoreValue(ConvergingType.Sum)]
        public ConvergingType ConvergingType
        {
            get;
            set;
        } = ConvergingType.Sum;

        /// <summary>
        /// 参与聚合的数值字段
        /// </summary>
        private AbstractNumericBfield Bfield
        {
            get
            {
                if (bfield == null && !string.IsNullOrEmpty(EntityName) && !string.IsNullOrEmpty(BfieldName))
                {
                    bfield = Service<IBentityService>().Get(EntityName).Fields.Get(BfieldName) as AbstractNumericBfield;
                }
                return bfield;
            }
        }

        /// <summary>
        /// 计数不依赖具体字段，其余聚合方式必须选中数值字段
        /// </summary>
        protected override bool CanConverge
        {
            get
            {
                if (string.IsNullOrEmpty(EntityName))
                {
                    return false;
                }

                if (ConvergingType == ConvergingType.Count)
                {
                    return true;
                }

                return Bfield != null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string DesigningText
        {
            get
            {
                string typeText = ConvergingType.ToString();
                return string.IsNullOrEmpty(BfieldName) ? $"{typeText}(数值字段)" : $"{typeText}({BfieldName})";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression CreateConvergingExpression()
        {
            Expression argument = null;
            if (ConvergingType != ConvergingType.Count)
            {
                AbstractNumericBfield field = Bfield;
                if (field == null || field.EntityField == null)
                {
                    return null;
                }
                argument = field.EntityField.ToExpression();
            }

            return CreateConvergingExpression(ConvergingType, argument);
        }

        /// <summary>
        /// 按聚合方式创建聚合表达式。计数固定为 COUNT(*)，忽略参数字段（与 ConvergingToBfield 一致）。
        /// </summary>
        /// <param name="convergingType"></param>
        /// <param name="argument"></param>
        /// <returns></returns>
        internal static Expression CreateConvergingExpression(ConvergingType convergingType, Expression argument)
        {
            switch (convergingType)
            {
                case ConvergingType.Sum:
                    return new SumExpression(argument);
                case ConvergingType.Avg:
                    return new AvgExpression(argument);
                case ConvergingType.Min:
                    return new MinExpression(argument);
                case ConvergingType.Max:
                    return new MaxExpression(argument);
                case ConvergingType.Count:
                    return new CountExpression();
                default:
                    throw new NotSupportedException($"未知的聚合方式：{convergingType}。");
            }
        }
    }
}
