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

using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Source
{
    /// <summary>
    /// 从表达式上下文中获取<see cref="IEdataChoice"/>，并转换为表变量
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2b968a03-5fe3-42da-95ca-d7c55098d3f5")] //038a962be35fda4295cad7c55098d3f5
    public sealed class EdataChoiceSource : DataSource
    {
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
        public string ChoiceName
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
        public DataItemResource Current
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Bentity = runningContext.Service<IBentityService>().Get(EntityName);

            DataItemResource = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, Id.ToString(), string.Empty)
                .AddSpecs(Bentity.ToSpecs())
                .AddDisplayName(ModelComment);
            VariableDataItemResources.Add(DataItemResource);

            // 多数据源时，增加上一个、下一个
            if (IsMultiple)
            {
                // 上一条
                Previous = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Previous)}", nameof(Previous))
                    .AddSpecs(Bentity.ToSpecs())
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketPrevious0, new PlainMultilingualText(ModelComment)));
                VariableDataItemResources.Add(Previous);
                // 下一条
                Next = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Next)}", nameof(Next))
                    .AddSpecs(Bentity.ToSpecs())
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketNext0, new PlainMultilingualText(ModelComment)));
                VariableDataItemResources.Add(Next);
            }

            ExpressionResource.ToReadOnly();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override ICollection GetMultipleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            IEdataChoice dataBatchChoice = (IEdataChoice)expressionContext.Parameters.Get(runningContext, ChoiceName);
            return dataBatchChoice.GetCriteria(runningContext).List();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        protected override object GetSingleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            IEdataChoice dataBatchChoice = (IEdataChoice)expressionContext.Parameters.Get(runningContext, ChoiceName);
            return dataBatchChoice.GetCriteria(runningContext).First();
        }
    }
}
