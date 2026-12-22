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
using Ea.UI;
using Ea.Web.Css;
using Ea.Web.Data.Field;
using Ea.Web.Expressive.Normal;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [SpecialParent(typeof(Table), false)]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("c0d77403-4323-4fee-9413-1553e8c7e782")] //0374d7c02343ee4f94131553e8c7e782
    public class TableColumn : Control, IRepeatableControl, IEdataControl
    {
        private Action<IRunningContext, ControlCollection, int> cloningHandler;
        private readonly TableCellContainer head;
        private readonly TableCellContainer body;
        private readonly TableCellContainer foot;

        private CssName allCssName;
        private CssName bodyCssName;

        private List<List<TableCell>> bodyCellsGroupByGroupIndex;

        /// <summary>
        /// 
        /// </summary>
        public TableColumn(): this(DataResourceCreatingType.None)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        public TableColumn(DataResourceCreatingType dataResourceCreatingType): base(dataResourceCreatingType)
        {
            Controls.Add(head = new TableCellContainer(HtmlTablePart.Head));
            Controls.Add(body = new TableCellContainer(HtmlTablePart.Body));
            Controls.Add(foot = new TableCellContainer(HtmlTablePart.Foot));
        }

        /// <summary>
        /// 
        /// </summary>
        public Table Table
        {
            get { return (Table) Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(TableCell), true)]
        public ControlCollection Head
        {
            get { return head.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(TableCell), true, Repeatable = true)]
        public ControlCollection Body
        {
            get { return body.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(TableCell), true)]
        public ControlCollection Foot
        {
            get { return foot.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 关联前缀
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 表
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 字段
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 当前文本对齐方式
        /// </summary>
        [XmlIgnoreValue(TextAlign.Auto)]
        public TextAlign TextAlign
        {
            get;
            set;
        }

        /// <summary>
        /// 获取文本对齐方式
        /// </summary>
        /// <returns></returns>
        public virtual TextAlign GetTextAlign()
        {
            if (TextAlign != TextAlign.Auto)
            {
                return TextAlign;
            }

            if (!string.IsNullOrEmpty(EntityName) && !string.IsNullOrEmpty(BfieldName) && HasRunningContext())
            {
                if (Service<IBentityService>().TryGet(EntityName, out Bentity bentity))
                {
                    if (bentity.Fields.TryGet(BfieldName, out Bfield bfield))
                    {
                        return bfield.GetTextAlign();
                    }
                }
            }

            return TextAlign;
        }

        /// <summary>
        /// 是否支持个性化
        /// </summary>
        [XmlIgnoreValue(true)]
        public virtual bool EnableIndividuality
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 确保计算可见性
        /// </summary>
        public virtual void EnsureVisible()
        {
            if (IsDesigningControl || string.IsNullOrEmpty(EntityName) || string.IsNullOrEmpty(BfieldName))
            {
                return;
            }

            if (DataContext.Contains<BentityRuntimeAccess>())
            {
                Visible = DataContext.Get<BentityRuntimeAccess>(string.Empty).EnsureGet(BfieldName).IsReadable();
            }
            else
            {
                Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public event Action<IRunningContext, int, ControlCollection> BodyGroupCreate;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected internal virtual int GetColumnColspan()
        {
            return 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        protected internal virtual void CreateBodyGroup(int groupIndex)
        {
            BodyGroupCreate?.Invoke(RunningContext, groupIndex, body.Controls);
            cloningHandler?.Invoke(RunningContext, body.Controls, groupIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="allocator"></param>
        /// <param name="rowIndex"></param>
        /// <param name="columnGroupIndex"></param>
        internal bool RenderHead(HtmlWriter writer, GridCellAllocator allocator, int rowIndex, int columnGroupIndex)
        {
            if (DesignIdIsAssigned)
            {
                writer.AddAttribute("ea-col-design-id", DesignId.ToString());
            }
            return allocator.Render(writer, rowIndex, columnGroupIndex, head);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="allocator"></param>
        /// <param name="rowIndex"></param>
        /// <param name="columnGroupIndex"></param>
        internal bool RenderBody(HtmlWriter writer, GridCellAllocator allocator, int rowIndex, int columnGroupIndex)
        {
            return allocator.Render(writer, rowIndex, columnGroupIndex, body);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="dataIndex"></param>
        /// <param name="indexInData"></param>
        /// <param name="columnGroupIndex"></param>
        internal bool RenderBody(HtmlWriter writer, int dataIndex, int indexInData, int columnGroupIndex)
        {
            List<TableCell> cells = EnsurceGetBodyCellsGroupByGroupIndex()[dataIndex];
            if (indexInData < cells.Count)
            {
                cells[indexInData].RenderControl(writer);
                return indexInData < cells.Count - 1;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private List<List<TableCell>> EnsurceGetBodyCellsGroupByGroupIndex()
        {
            if (bodyCellsGroupByGroupIndex == null)
            {
                bodyCellsGroupByGroupIndex = body.GetCellsGroupByGroupIndex();
            }
            return bodyCellsGroupByGroupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="allocator"></param>
        /// <param name="rowIndex"></param>
        /// <param name="columnGroupIndex"></param>
        internal bool RenderFoot(HtmlWriter writer, GridCellAllocator allocator, int rowIndex, int columnGroupIndex)
        {
            return allocator.Render(writer, rowIndex, columnGroupIndex, foot);
        }

        #region 样式名

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNames"></param>
        /// <returns></returns>
        public TableColumn AddAllCss(params object[] cssNames)
        {
            (allCssName ??= new CssName()).Add(cssNames);

            // 处理已有数据
            if (Head.Count > 0)
            {
                foreach (TableCell cell in Head)
                {
                    cell.AddCss(cssNames);
                }
            }

            if (Body.Count > 0)
            {
                foreach (TableCell cell in Body)
                {
                    cell.AddCss(cssNames);
                }
            }

            if (Foot.Count > 0)
            {
                foreach (TableCell cell in Foot)
                {
                    cell.AddCss(cssNames);
                }
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNames"></param>
        /// <returns></returns>
        public TableColumn AddBodyCss(params object[] cssNames)
        {
            (bodyCssName ??= new CssName()).Add(cssNames);

            if (Body.Count > 0)
            {
                // 处理已有数据
                foreach(TableCell cell in Body)
                {
                    cell.AddCss(cssNames);
                }
            }

            return this;
        }

        #endregion

        #region 内嵌样式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableColumn AddHeadStyle(string name, string value)
        {
            if (Head.Count > 0)
            {
                foreach (TableCell cell in Head)
                {
                    cell.AddStyle(name, value);
                }
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableColumn AddHeadStyle(string name, int value)
        {
            if (Head.Count > 0)
            {
                foreach (TableCell cell in Head)
                {
                    cell.AddStyle(name, value);
                }
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableColumn AddHeadStyle(HtmlStyle key, string value)
        {
            if (Head.Count > 0)
            {
                foreach (TableCell cell in Head)
                {
                    cell.AddStyle(key, value);
                }
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableColumn AddHeadStyle(HtmlStyle key, int value)
        {
            if (Head.Count > 0)
            {
                foreach (TableCell cell in Head)
                {
                    cell.AddStyle(key, value);
                }
            }
            return this;
        }

        #endregion

        #region IRepeatableControl 成员

        bool IRepeatableControl.IsRepeatableControl
        {
            get { return true; }
        }

        void IRepeatableControl.RegisterCloningHandler(string propertyName, Action<IRunningContext, ControlCollection, int> handler)
        {
            cloningHandler = handler;
        }

        void IRepeatableControl.SetCloningHandlers(IRepeatableControl target)
        {
            target.RegisterCloningHandler(nameof(Controls), cloningHandler);
        }

        #endregion

        #region 常用创建方法

        /// <summary>
        /// 创建后自动处理单元格子
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        protected TableCell ProcessCell(TableCell cell)
        {
            if (allCssName != null)
            {
                cell.AddCss(allCssName);
            }

            if (bodyCssName != null)
            {
                cell.AddCss(bodyCssName);
            }
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn Boolean<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      //
                                                      controls.Add(column.ProcessCell(new TableCell(HtmlText.Boolean<T>(evalStatement)).SetGroupIndex(index)));
                                                  };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <param name="meaning"></param>
        /// <param name="trueCss"></param>
        /// <param name="falseCss"></param>
        /// <returns></returns>
        public static TableColumn Boolean<T>(string headTitle, string evalStatement, BooleanMeaning meaning, BgCssName trueCss, BgCssName falseCss)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                        {
                                            HtmlSpan span;
                                            controls.Add(column.ProcessCell(new TableCell(span = Create<HtmlSpan>(new HtmlText())).SetGroupIndex(index)));
                                            span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
                                            span.AddDataBinding<T>(delegate(Control control, T value)
                                                                    {
                                                                        object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                                                                        HtmlSpan _span = control.As<HtmlSpan>();
                                                                        HtmlText text = _span.Controls[0].As<HtmlText>();
                                                                        if ((bool)result)
                                                                        {
                                                                            text.Value = BooleanUtil.GetDisplayName(control.Kernel, meaning, true);
                                                                            _span.AddCss(trueCss);
                                                                        }
                                                                        else
                                                                        {
                                                                            text.Value = BooleanUtil.GetDisplayName(control.Kernel, meaning, false);
                                                                            _span.AddCss(falseCss);
                                                                        }
                                                                        control.As<HtmlSpan>().AddCss((bool)result ? trueCss : falseCss);
                                                                    });
                                        };
            return column;
        }

        /// <summary>
        /// 直接估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn Eval<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      //
                                                      controls.Add(column.ProcessCell(new TableCell(HtmlText.Eval<T>(evalStatement)).SetGroupIndex(index)));
                                                  };
            return column;
        }

        /// <summary>
        /// 估值目标结果，使用枚举值及类型的友好名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn EvalResource<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      //
                                                      controls.Add(column.ProcessCell(new TableCell(HtmlText.EvalResource<T>(evalStatement)).SetGroupIndex(index)));
                                                  };
            return column;
        }

        /// <summary>
        /// 函数返回值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public static TableColumn Func<T>(string headTitle, Func<T, string> func)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate (IRunningContext runningContext, int index, ControlCollection controls)
            {
                //
                controls.Add(column.ProcessCell(new TableCell(HtmlText.Func<T>(func)).SetGroupIndex(index)));
            };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn EvalModelComment<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate (IRunningContext runningContext, int index, ControlCollection controls)
            {
                //
                controls.Add(column.ProcessCell(new TableCell(HtmlText.EvalModelComment<T>(evalStatement)).SetGroupIndex(index)));
            };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn EvalDesigningDisplayName<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      //
                                                      controls.Add(column.ProcessCell(new TableCell(HtmlText.EvalDesigningDisplayName<T>(evalStatement)).SetGroupIndex(index)));
                                                  };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn EvalDesigningPrompt<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
            {
                //
                controls.Add(column.ProcessCell(new TableCell(HtmlText.EvalDesigningPrompt<T>(evalStatement)).SetGroupIndex(index)));
            };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TableColumn With<T>(string headTitle, Action<T> handler) where T : Control, new()
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      T control = new T();
                                                      controls.Add(column.ProcessCell(new TableCell(control).SetGroupIndex(index)));
                                                      if (handler != null)
                                                      {
                                                          handler(control);
                                                      }
                                                  };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TableColumn With<T>(Control headTitle, Action<T> handler) where T : Control, new()
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(headTitle));
            column.BodyGroupCreate += delegate (IRunningContext runningContext, int index, ControlCollection controls)
            {
                T control = new T();
                controls.Add(column.ProcessCell(new TableCell(control).SetGroupIndex(index)));
                if (handler != null)
                {
                    handler(control);
                }
            };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TControl"></typeparam>
        /// <typeparam name="TData"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TableColumn With<TControl, TData>(string headTitle, Action<TControl, TData> handler) where TControl : Control, new()
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
            {
                TControl control = new TControl();
                controls.Add(column.ProcessCell(new TableCell(control).SetGroupIndex(index)));
                if (handler != null)
                {
                    control.AddDataBinding(
                        delegate(DataContext dataContext, Control c)
                            {
                                handler(c.As<TControl>(), dataContext.Get<TData>());
                            });
                }
            };
            return column;
        }

        /// <summary>
        /// 估值结果为多语言文本或具有名为DisplayName的多语言文本属性的对象，显示该多语言文本当前文字
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static TableColumn DisplayName<T>(string headTitle, string evalStatement)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate(IRunningContext runningContext, int index, ControlCollection controls)
                                                  {
                                                      //
                                                      controls.Add(column.ProcessCell(new TableCell(HtmlText.DisplayName<T>(evalStatement)).SetGroupIndex(index)));
                                                  };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headTitle"></param>
        /// <param name="toggleHandler"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TableColumn CollapseWith<T>(string headTitle, Action<HtmlClientButton> toggleHandler, Action<T> handler) where T : Control, new()
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate (IRunningContext runningContext, int index, ControlCollection controls)
            {
                HtmlClientButton toggleBtn = new HtmlClientButton();
                controls.Add(column.ProcessCell(new TableCell(toggleBtn).SetGroupIndex(index)));
                toggleHandler?.Invoke(toggleBtn);

                T control = new T();
                TableCell detailCell;
                controls.Add(column.ProcessCell(detailCell = new TableCell(control) { EntireRow = true }.SetGroupIndex(index)));
                detailCell.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                handler?.Invoke(control);

                toggleBtn.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder()
                    .JQuery(detailCell)
                    .Append(".toggle();")
                    .ToString());
            };
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="headTitle"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TableColumn Create(string headTitle, Action<IRunningContext, int, ControlCollection> handler)
        {
            TableColumn column = new TableColumn();
            column.Head.Add(new TableCell(new HtmlText(headTitle)));
            column.BodyGroupCreate += delegate (IRunningContext runningContext, int index, ControlCollection controls)
            {
                handler?.Invoke(runningContext, index, controls);
            };
            return column;
        }

        #endregion

        #region 获取友好名称

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFriendlyName(IRunningContext runningContext)
        {
            StringBuilder builder = new();

            // 优先用设计标题
            if (!string.IsNullOrEmpty(DesignTitle))
            {
                return DesignTitle;
            }

            // 表头
            foreach(Control headChild in Head)
            {
                RetrieveFriendlyName(runningContext, builder, headChild);
                if (builder.Length > 0)
                {
                    return builder.ToString();
                }
            }

            // 表体
            foreach (Control bodyChild in Body)
            {
                RetrieveFriendlyName(runningContext, builder, bodyChild);
                if (builder.Length > 0)
                {
                    return builder.ToString();
                }
            }

            return Formatter.String(Kernel, UsualTextTemplate.Column0, Parent.Controls.IndexOf(this) + 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        /// <param name="control"></param>
        private static void RetrieveFriendlyName(IRunningContext runningContext, StringBuilder builder, Control control)
        {
            if (control is HtmlText htmlText)
            {
                builder.Append(htmlText.Value.Get(runningContext));
                return;
            }

            if (!string.IsNullOrEmpty(control.DesignTitle))
            {
                // 优先用设计标题
                builder.Append(control.DesignTitle);
                return;
            }
            else if (control is IBfieldControl bfieldControl)
            {
                // 针对表头中含有业务元素排序控件的情况做特殊处理
                try
                {
                    Bfield bfield = runningContext.Service<IBentityService>().Get(bfieldControl.EntityName).Get(bfieldControl.BfieldName);
                    builder.Append(bfield.GetDesigningDisplayName(runningContext));
                }
                catch
                {
                    // 忽略错误
                    builder.Append(bfieldControl.EntityName)
                       .Append(".")
                       .Append(bfieldControl.BfieldName);
                }
                return;
            }

            if (control is AbstractHtmlContainerElementControl containerElementControl && containerElementControl.Content != null)
            {
                builder.Append(containerElementControl.Content.Get(runningContext));
                if (builder.Length > 0)
                {
                    return;
                }
            }

            foreach (Control child in control.Controls)
            {
                RetrieveFriendlyName(runningContext, builder, child);
                if (builder.Length > 0)
                {
                    return;
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            Head.Add(new TableCell());
            Body.Add(new TableCell());
        }
    }
}