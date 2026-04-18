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
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fc248303-a849-454d-a8f4-3cfdeecc97a6")] //038324fc49a84d45a8f43cfdeecc97a6
    [Product(typeof(IntCiteBfield))]
    [ControlTag(ControlTag.Query)]
    public class QueryItemIntCiteBfieldControl : QueryItemBfieldControl
    {
        readonly HtmlSelect<int> select;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemIntCiteBfieldControl()
        {
            Body.Add(select = new HtmlSelect<int>() { Multiple = true, SortEnable = false, DataActionsBox = true });
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(TargetFilterConditionExpressionResourceCreator))]
        public Expression TargetFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IntCiteBfield bfield = QueryItemBfield.Bfield.As<IntCiteBfield>();
            Bentity intCiteBentity = GetBentity(bfield.EntityIntCite.TargetEntityName);
            select.NonselectOptionText = GetString(UsualText.NotTakenBrackets);

            List<Edata> dataList = IntIdUtil.GetAll(RunningContext, bfield.EntityIntCite.TargetEntityName, Expression.And(QueryItemBfield.TargetFilterCondition, TargetFilterCondition));
            if (intCiteBentity.GroupBfield == null)
            {
                foreach (Edata data in dataList)
                {
                    select.AddOption(data.GetToken(Kernel), data.IntId);
                }
            }
            else
            {
                foreach (Edata data in dataList)
                {
                    string group = intCiteBentity.GroupBfield.Format(RunningContext, data, null);
                    select.AddOption(data.GetToken(Kernel), data.IntId, group);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            int[] values;
            if (!select.TryGetPostBackValue(out values) || values.Length == 0)
            {
                return null;
            }

            if (values.Length == 1)
            {
                return new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(values[0]));
            }
            else
            {
                return new InExpression(QueryItemBfield.Variables[0], values);
            }
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class TargetFilterConditionExpressionResourceCreator : AbstractControlExpressionResourceCreator<QueryItemIntCiteBfieldControl>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, QueryItemIntCiteBfieldControl control)
            {
                return control.QueryItemBfield.TargetExpressionResource;
            }
        }

        #endregion
    }
}
