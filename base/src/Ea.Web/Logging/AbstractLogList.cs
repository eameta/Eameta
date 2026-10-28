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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Logging;
using Ea.Net;
using Ea.Web.Authorization;
using Ea.Web.Data;
using Ea.Web.UI;
using System;
using System.Net;
using System.Runtime.InteropServices;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Responsive.PageStyle.FluidHeight100R)]
    internal abstract class AbstractLogList<T, K>: AbstractLogList
        where T: AbstractLogFiltercondition, new()
        where K: ICommonLogInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);
            OnMdiHeadCreated(head);

            HtmlDiv queryPart = CreateQueryPart(Controls);
            CreateQueryPanel(queryPart.Controls);

            HtmlDiv body = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
                .SetIsShowClientId(true)
                .AppendTo<HtmlDiv>(Controls);

            Table table = Table.CreateFirst();
            body.Controls.Add(table);
            table.Responsive = false;
            table.FrozenRightColCount = 1;
            OnTableCreated(table);

            Controls.Add(Pagination.CreateTableBottom(5));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        protected abstract void OnTableCreated(Table table);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected virtual void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new FlushButton());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void CreateQueryPanel(ControlCollection container)
        {
            // 查询
            HtmlDiv formInlinePanel = new HtmlDiv();
            container.Add(formInlinePanel);
            formInlinePanel.AddCss(LayoutCssName.Row, LayoutCssName.G1, SpacingCssName.MY1, FlexCssName.AlignItemsCenter);

            Create<HtmlDiv>(new FilterconditionCurrentRunCheckBox<T>())
                .AddCss(FormCssName.FormCheck, FormCssName.FormCheckInline)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(formInlinePanel.Controls).Controls);

            // Start、End
            HtmlDiv dateInputGroup = new HtmlDiv().AddCss(InputGroupCssName.InputGroup, PositionCssName.PositionRelative)
                .AppendTo<HtmlDiv>(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(formInlinePanel.Controls).Controls);
            new PropertyDateTimeInput<T>(nameof(AbstractLogFiltercondition.Start))
                {
                    EnableTime = true,
                    Format = "yyyy-MM-dd HH:mm",
                    EmptyInputEnable = true,
                    EmptyInputValue = DateTimeType.Default.MinValue
                }
                .SetPlaceHolder(GetPropertyString<T>(nameof(AbstractLogFiltercondition.Start)))
                .AppendTo(dateInputGroup.Controls);
            new HtmlSpan() { Content = "-" }.AddCss(InputGroupCssName.InputGroupText).AppendTo(dateInputGroup.Controls);
            new PropertyDateTimeInput<T>(nameof(AbstractLogFiltercondition.End))
                {
                    EnableTime = true,
                    Format = "yyyy-MM-dd HH:mm",
                    EmptyInputEnable = true,
                    EmptyInputValue = DateTimeType.Default.MaxValue
                }
                .SetPlaceHolder(GetPropertyString<T>(nameof(AbstractLogFiltercondition.End)))
                .AppendTo(dateInputGroup.Controls);

            CreateOtherQueries(formInlinePanel.Controls);

            new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(formInlinePanel.Controls).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected virtual void CreateOtherQueries(ControlCollection container)
        {
            new PropertyCombInput<T>(nameof(AbstractLogFiltercondition.TraceId)) { EmptyInputEnable = true }
                .SetPlaceHolder(GetString(LogField.TraceId))
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="title"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected static TableColumn CreateColumn(Table grid, string title, string fieldName)
        {
            return grid.ColumnWith<SimpleTableRowFieldText>(title, delegate (SimpleTableRowFieldText text)
            {
                text.TableName = CommonPersistence.ENTITY_NAME;
                text.FieldName = fieldName;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="title"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected static TableColumn CreateColumn(Table grid, Control title, string fieldName)
        {
            return grid.ColumnWith<SimpleTableRowFieldText>(title, delegate (SimpleTableRowFieldText text)
            {
                text.TableName = CommonPersistence.ENTITY_NAME;
                text.FieldName = fieldName;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="title"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected static TableColumn CreateIpColumn(Table grid, string title, string fieldName)
        {
            return grid.ColumnWith<HtmlSpan>(title, delegate (HtmlSpan span)
            {
                new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, fieldName)
                    .AppendTo(span.Controls);
                span.AddDataBinding<SimpleTableRow>((control, str) =>
                {
                    string ipString = str.Get<string>(fieldName);
                    IPAddress ipAddress;
                    if (IPAddress.TryParse(ipString, out ipAddress))
                    {
                        span.AddAttribute(HtmlAttribute.Title, IpUtil.GetPlace(control.Kernel, ipAddress));
                    }
                });
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="title"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected static TableColumn CreateEnumColumn<E>(Table grid, string title, string fieldName)
        {
            Func<object, object> func = value => grid.GetString(Enum.ToObject(typeof(E), value));
            return grid.ColumnWith<SimpleTableRowFieldText>(title, delegate (SimpleTableRowFieldText text)
            {
                text.TableName = CommonPersistence.ENTITY_NAME;
                text.FieldName = fieldName;
                text.ValueHandler = func;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="title"></param>
        /// <param name="fieldName"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        protected static TableColumn CreateColumn(Table grid, string title, string fieldName, Func<object, object> handler)
        {
            return grid.ColumnWith<SimpleTableRowFieldText>(title, delegate (SimpleTableRowFieldText text)
            {
                text.TableName = CommonPersistence.ENTITY_NAME;
                text.FieldName = fieldName;
                text.ValueHandler = handler;
            });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            EnsureChildControls();

            T filtercondition = new T();
            InitialFiltercondition(filtercondition);
            current.Set(filtercondition);

            WritablePagingInfo pagingInfo = new WritablePagingInfo(100);
            current.Set(pagingInfo);

            ProdromalCollect(current);
            filtercondition = current.Get<T>();

            SimpleTable results = GetList(filtercondition, current.Get<WritablePagingInfo>().Value);
            current.SetMulti(results.Rows);
            current.Set(results.PagingInfo.ToWritable());

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filtercondition"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        private SimpleTable GetList(T filtercondition, PagingInfo pagingInfo)
        {
            return Log.GetInquiry<K>(Kernel).List(RunningContext, filtercondition, pagingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filtercondition"></param>
        protected virtual void InitialFiltercondition(T filtercondition)
        {
            if (!IsPostBack)
            {
                Comb traceId;
                if (QueryString.TryGet(PARAM_TRACE, out traceId))
                {
                    filtercondition.TraceId = traceId;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>().Add<WritablePagingInfo>().AddMulti<SimpleTableRow>();
        }

        #region 错误徽标控件

        /// <summary>
        /// 
        /// </summary>
        public sealed class BadgeView : Control
        {
            private readonly HtmlSpan span;

            /// <summary>
            /// 
            /// </summary>
            public BadgeView()
            {
                Controls.Add(Literal.Space());
                Controls.Add(span = new HtmlSpan());
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                span.Content = "!";
                span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);

                Exception error;
                if ((error = Log.GetError()) == null)
                {
                    if (Log.IsClosed)
                    {
                        span.AddAttribute(HtmlAttribute.Title, "日志记录功能已关闭。");
                    }
                    else
                    {
                        Visible = false;
                    }
                }
                else
                {
                    span.AddCss(BgCssName.BgWarning);
                    span.AddAttribute(HtmlAttribute.Title, EaException.MessageAndStack(error));
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_TRACE, typeof(Comb), false)]
    internal abstract class AbstractLogList: AbstractPageControl
    {
        /// <summary>
        /// 指定TraceId
        /// </summary>
        internal const string PARAM_TRACE = "trace";
    }
}