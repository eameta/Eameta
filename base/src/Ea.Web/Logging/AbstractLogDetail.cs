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
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Logging;
using Ea.Web.Authorization;
using Ea.Web.Data;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    // 条件有多种类型，所以这里统一为字符串类型
    [QueryString(PARAM_CONDITION, typeof(string), true)]
    internal abstract class AbstractLogDetail<T, K> : AbstractLogDetail
        where T : AbstractLogFiltercondition
        where K: ICommonLogInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            T filtercondition = QueryString.Get<T>(PARAM_CONDITION);
            current.Set(filtercondition);

            SimpleTableRow row = GetLog(filtercondition.BackupName, QueryString.Get<Comb>(PARAM_ID));
            current.Set(row);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="backupName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        protected virtual SimpleTableRow GetLog(string backupName, Comb id)
        {
            K logInquiry = Log.GetInquiry<K>(Kernel);
            return logInquiry.Get(RunningContext, backupName, id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>().Add<SimpleTableRow>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
            head.Right.Add(new PreviousHyperlink());
            head.Right.Add(new NextHyperlink());

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateThreeGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetString(LogField.Date));
            cellPanel.CreateFormContent(new LogDateView());

            cellPanel.CreateFormTitle(GetString(LogField.Thread));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_THREAD));

            cellPanel.CreateFormTitle(GetString(LogField.RunningNumber));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_RUNNING_NUMBER));

            cellPanel.CreateFormTitle("进程标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_PROCESS_ID));

            cellPanel.CreateFormTitle("内核标识").SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_KERNEL_ID));

            cellPanel.CreateFormTitle(GetString(LogField.TraceId)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_TRACE_ID));

            cellPanel.CreateFormTitle(GetString(LogField.IdentityId)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_IDENTITY_ID));

            cellPanel.CreateFormTitle(GetString(LogField.UserKey)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_USER_KEY));

            CreateProperties(cellPanel);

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
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class NextHyperlink: AbstractHtmlA
        {
            /// <summary>
            /// 
            /// </summary>
            protected override void PreRendering()
            {
                base.PreRendering();

                AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
                Content = GetString(UsualText.NextRecord);
                EnableHistory = false;

                SimpleTableRow current = DataContext.Get<SimpleTableRow>();
                T filtercondition = DataContext.Get<T>();
                long runningNumber = current.Get<long>(CommonPersistence.FIELD_RUNNING_NUMBER);
                Comb nextId;
                if (Log.GetInquiry<K>(Kernel).TryGetNext(RunningContext, filtercondition, runningNumber, out nextId))
                {
                    SetResponderKey(Responder.Key).AddParameter(PARAM_ID, nextId).AddParameter(PARAM_CONDITION, filtercondition);
                }
                else
                {
                    SetHrefVoid0().AddCss(UsualCssName.Disabled);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class PreviousHyperlink : AbstractHtmlA
        {
            /// <summary>
            /// 
            /// </summary>
            protected override void PreRendering()
            {
                base.PreRendering();

                AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
                Content = GetString(UsualText.PreviousRecord);
                EnableHistory = false;

                SimpleTableRow current = DataContext.Get<SimpleTableRow>();
                T filtercondition = DataContext.Get<T>();
                long runningNumber = current.Get<long>(CommonPersistence.FIELD_RUNNING_NUMBER);
                Comb previousId;
                if (Log.GetInquiry<K>(Kernel).TryGetPrevious(RunningContext, filtercondition, runningNumber, out previousId))
                {
                    SetResponderKey(Responder.Key).AddParameter(PARAM_ID, previousId).AddParameter(PARAM_CONDITION, filtercondition);
                }
                else
                {
                    SetHrefVoid0().AddCss(UsualCssName.Disabled);
                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    public abstract class AbstractLogDetail : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CONDITION = "condition";
    }
}