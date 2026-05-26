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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Web.Expressive;
using Ea.Web.Mold;
using Ea.Web.Properties;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractEdataBatchPage : AbstractEdataPage
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_QUERY = "query";

        /// <summary>
        /// 表达式资源
        /// </summary>
        public const string PARM_EXPRESSION_RESOURCE = "er";

        /// <summary>
        /// 记录数
        /// </summary>
        public const string PARM_COUNT = "count";

        /// <summary>
        /// 第一条数据全键（用于测试）
        /// </summary>
        public const string PARM_FIRST = "first";

        QueryConditionsView queryConditionsView;
        HtmlDiv messagePanel;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            QueryConditions queryConditions;
            string queryXml;
            if (Form.TryGet(PARAM_QUERY, out queryXml))
            {
                queryConditions = XmlUtil.Deserialize<QueryConditions>(Kernel, queryXml);
            }
            else
            {
                queryConditions = new QueryConditions(EntityName);
            }
            current.Set(queryConditions);

            ExpressionResource expressionResource = Form.Get<ExpressionResource>(PARM_EXPRESSION_RESOURCE);
            expressionResource.Initialize(RunningContext);
            current.Set(expressionResource);

            current.Set(PARM_COUNT, Form.Get<int>(PARM_COUNT));
            current.Set(PARM_FIRST, Form.Get<DataKey>(PARM_FIRST));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<QueryConditions>().Add<ExpressionResource>().Add<int>(PARM_COUNT).Add<DataKey>(PARM_FIRST);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageSubtitle = Bentity.EntityName;

            ExpressionResource expressionResource = DataContext.Get<ExpressionResource>();
            queryConditionsView.EditExpressionResource = expressionResource;

            int itemCount = DataContext.Get<int>(PARM_COUNT);
            messagePanel.SetHtmlContent($"共有<strong>{itemCount}</strong>条数据符合条件");
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual AlertCssName MessageCssName
        {
            get => AlertCssName.AlertPrimary;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            new NamedInputHidden(PARAM_QUERY).AppendTo(body.Controls);
            new NamedInputHidden(PARM_EXPRESSION_RESOURCE).AppendTo(body.Controls);
            new NamedInputHidden(PARM_COUNT).AppendTo(body.Controls);
            new NamedInputHidden(PARM_FIRST).AppendTo(body.Controls);

            queryConditionsView = new QueryConditionsView();
            queryConditionsView.AddCss(QueryCssName.QueryConditions, SpacingCssName.MB1).AppendTo(body.Controls);

            body.Controls.Add(messagePanel = new HtmlDiv());
            messagePanel.AddCss(AlertCssName.Alert, MessageCssName);

            CreateBody(body);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected virtual void CreateBody(HtmlDiv body)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityField"></param>
        /// <returns></returns>
        protected string GetDisplayName(EntityField entityField)
        {
            Bfield bfield;
            if (Bentity.Fields.TryGetByEntityItem(entityField.Name, out bfield))
            {
                return $"{entityField.Name}({bfield.DisplayName.Get(RunningContext)})";
            }
            return entityField.Name;
        }
    }
}