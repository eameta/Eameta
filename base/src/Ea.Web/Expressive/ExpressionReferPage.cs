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
using Ea.Expressive.SystemParameters;
using Ea.Web.Iconic;
using Ea.Web.UI;
using Markdig;
using Markdig.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_RESOURCE, typeof(ExpressionResource), true)]
    [GuidAttribute("19cb7d03-2906-4a83-bd4a-b78d0d587422")] //037dcb190629834abd4ab78d0d587422
    public sealed class ExpressionReferPage: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_RESOURCE = "r";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            ExpressionResource expressionResource = QueryString.Get<ExpressionResource>(PARAM_RESOURCE);
            expressionResource.Initialize(RunningContext);
            current.Set(expressionResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ExpressionResource>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
            TableClientFilterInput.CreateInline().AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            TabControl tabControl = new TabControl();
            body.Controls.Add(tabControl);

            tabControl.Create("上下文", new ExpressionResourcePanel());
            tabControl.Create("函数", new FunctionsPanel());
            tabControl.Create("提供器", new ExpressionResourceOthersPanel());
        }

        #region 表达式资源

        /// <summary>
        /// 表达式资源
        /// </summary>
        private sealed class ExpressionResourcePanel: Control
        {
            private readonly Repeater repeater;

            /// <summary>
            /// 
            /// </summary>
            public ExpressionResourcePanel(): base(DataResourceCreatingType.InheritClearMulti)
            {
                Controls.Add(repeater = new Repeater());
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataContextInitialize(DataContext parent, DataContext current)
            {
                base.DataContextInitialize(parent, current);
                List<ExpressionResource> resources = new List<ExpressionResource>();
                ExpressionResource cer = parent.Get<ExpressionResource>();
                while(cer != null)
                {
                    resources.Add(cer);
                    cer = cer.Parent;
                }
                current.SetMulti(resources);
                current.Set(new HashSet<string>());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<ExpressionResource>().Add<HashSet<string>>();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="container"></param>
            /// <param name="groupIndex"></param>
            /// <exception cref="NotImplementedException"></exception>
            private void Repeater_ItemGroupCreate(ControlCollection container, int groupIndex)
            {
                container.Add(new RepeaterItem(groupIndex).Append(new LevelPanel()));
            }

            /// <summary>
            /// 显示指定层表达式资源
            /// </summary>
            private sealed class LevelPanel: Control
            {
                private readonly VariableTable vt;
                private readonly ParameterTable pt;

                public LevelPanel()
                {
                    Controls.Add(vt = new VariableTable());
                    Controls.Add(pt = new ParameterTable());
                }
            }

            #region 变量表

            /// <summary>
            /// 
            /// </summary>
            private sealed class VariableTable: Control, INamingContainer
            {
                Table table;

                /// <summary>
                /// 
                /// </summary>
                public VariableTable() : base(DataResourceCreatingType.InheritClearMulti)
                {
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="parent"></param>
                /// <param name="current"></param>
                protected override void DataContextInitialize(DataContext parent, DataContext current)
                {
                    base.DataContextInitialize(parent, current);

                    ExpressionResource expressionResource = current.Get<ExpressionResource>();
                    List<DataItemResource> dirs = new List<DataItemResource>();
                    List<IExpressionResourceProvider> providers = new List<IExpressionResourceProvider>();
                    foreach(IExpressionResourceProvider provider in expressionResource.Providers)
                    {
                        if (provider.VariableSources != null)
                        {
                            foreach(DataItemResource dir in provider.VariableSources)
                            {
                                dirs.Add(dir);
                                providers.Add(provider);
                            }
                        }
                    }
                    current.SetMulti(dirs);
                    current.SetMulti(providers);
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="parent"></param>
                /// <param name="current"></param>
                protected override void DataResourceInitialize(DataResource parent, DataResource current)
                {
                    base.DataResourceInitialize(parent, current);
                    current.AddMulti<DataItemResource>().AddMulti<IExpressionResourceProvider>();
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void PreRender()
                {
                    base.PreRender();
                    Visible = DataContext.CountMulti() > 0;
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void CreateChildControls()
                {
                    HtmlFieldset fieldset = new HtmlFieldset()
                        .AddTitle(GetPropertyString<ExpressionResource>(nameof(ExpressionResource.Variables)))
                        .AddCss(FieldsetCssName.Normal)
                        .AppendTo<HtmlFieldset>(Controls);

                    fieldset.AddBody(table = new Table());
                    table.AddCss(TableCssName.Table, TableCssName.TableSm, TableCssName.Second);

                    table.Controls.Add(TableColumn.With<HtmlText>(GetString(UsualText.DisplayName), htmlText =>
                    {
                        htmlText.AddDataBinding<DataItemResource>((control, dir) =>
                        {
                            htmlText.Value = dir.DisplayName.Get(control.RunningContext);
                        });
                    }));

                    table.Controls.Add(TableColumn.With<HtmlSpan>(GetPropertyString<DataItemResource>(nameof(DataItemResource.GlobalName)), htmlSpan =>
                    {
                        htmlSpan.AddDataBinding((dataContext, control) =>
                        {
                            DataItemResource dir = dataContext.Get<DataItemResource>();
                            htmlSpan.SetContent(dir.GlobalName);
                            htmlSpan.AddAttribute(HtmlAttribute.Title, dataContext.Get<IExpressionResourceProvider>().GetType().FullName);
                        });
                    }));

                    table.Controls.Add(TableColumn.With<HtmlText>(GetPropertyString<DataItemResource>(nameof(DataItemResource.Alias)), htmlText =>
                    {
                        htmlText.AddDataBinding((dataContext, control) =>
                        {
                            DataItemResource dir = dataContext.Get<DataItemResource>();
                            HashSet<string> usedAliases = dataContext.Get<HashSet<string>>();
                            if (dir.HasAlias)
                            {
                                if (usedAliases.Contains(dir.Alias))
                                {
                                    htmlText.Value = "<无>";
                                }
                                else
                                {
                                    if (dir.Alias.Length == 0)
                                    {
                                        htmlText.Value = "空(默认)";
                                    }
                                    else
                                    {
                                        htmlText.Value = dir.Alias;
                                    }
                                    usedAliases.Add(dir.Alias);
                                }
                            }
                            else
                            {
                                htmlText.Value = "<无>";
                            }
                        });
                    }));


                    table.Controls.Add(TableColumn.With<HtmlText>(GetString<Bentity>(), htmlText =>
                    {
                        htmlText.AddDataBinding<DataItemResource>((control, dir) =>
                        {
                            Bentity bentity;
                            if (dir.TryGetSpec(out bentity))
                            {
                                htmlText.Value = bentity.GetDesigningDisplayName(control.RunningContext);
                            }
                            else
                            {
                                Entity entity = dir.GetSpec<Entity>();
                                if (control.Service<IBentityService>().TryGet(entity.Name, out bentity))
                                {
                                    htmlText.Value = bentity.GetDesigningDisplayName(control.RunningContext);
                                }
                                else
                                {
                                    htmlText.Value = dir.GetSpec<Entity>().Name;
                                }
                            }
                        });
                    }));

                    table.Controls.Add(TableColumn.With<HtmlClientButton>(GetString<Bfield>(), button =>
                    {
                        button.IsShowClientId = true;
                        button.SetIcon(Iconic.Bicons.Eye).AddCss(BtnCssName.Btn, BtnCssName.BtnLink, BtnCssName.BtnInline);
                        button.DataToggleType = DataToggle.Popover;
                        button.AddDataBinding<DataItemResource>((control, dir) =>
                        {
                            string text;
                            Bentity bentity;
                            if (dir.TryGetSpec(out bentity))
                            {
                                text = CUtil.Join(bentity.Fields, ", ", field => field.GetDesigningDisplayName(control.RunningContext));
                            }
                            else
                            {
                                Entity entity = dir.GetSpec<Entity>();
                                if (control.Service<IBentityService>().TryGet(entity.Name, out bentity))
                                {
                                    text = CUtil.Join(bentity.Fields, ", ", field => field.GetDesigningDisplayName(control.RunningContext));
                                }
                                else
                                {
                                    text = CUtil.Join(entity.Fields, ", ", field => field.Name);
                                }
                            }
                            button.AddAttribute("data-bs-content", text);
                        });

                        //button.Script.RegisterAfterJs(new JavascriptBuilder("new bootstrap.Popover(").JQuery(button).Append(".get(0));"));
                    }).AddAllCss(TextCssName.TextCenter));
                }
            }

            #endregion

            #region 参数表

            /// <summary>
            /// 
            /// </summary>
            private sealed class ParameterTable : Control, INamingContainer
            {
                Table table;

                /// <summary>
                /// 
                /// </summary>
                public ParameterTable() : base(DataResourceCreatingType.InheritClearMulti)
                {
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="parent"></param>
                /// <param name="current"></param>
                protected override void DataContextInitialize(DataContext parent, DataContext current)
                {
                    base.DataContextInitialize(parent, current);

                    ExpressionResource expressionResource = current.Get<ExpressionResource>();
                    List<IParameter> ps = new List<IParameter>();
                    List<IExpressionResourceProvider> providers = new List<IExpressionResourceProvider>();
                    foreach (IExpressionResourceProvider provider in expressionResource.Providers)
                    {
                        if (provider.Parameters != null)
                        {
                            foreach (IParameter parameter in provider.Parameters)
                            {
                                ps.Add(parameter);
                                providers.Add(provider);
                            }
                        }
                    }
                    current.SetMulti(ps);
                    current.SetMulti(providers);
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="parent"></param>
                /// <param name="current"></param>
                protected override void DataResourceInitialize(DataResource parent, DataResource current)
                {
                    base.DataResourceInitialize(parent, current);
                    current.AddMulti<IParameter>().AddMulti<IExpressionResourceProvider>();
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void PreRender()
                {
                    base.PreRender();
                    Visible = DataContext.CountMulti() > 0;
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void CreateChildControls()
                {
                    HtmlFieldset fieldset = new HtmlFieldset()
                        .AddTitle(GetPropertyString<ExpressionResource>(nameof(ExpressionResource.Parameters)))
                        .AddCss(FieldsetCssName.Normal)
                        .AppendTo<HtmlFieldset>(Controls);

                    fieldset.AddBody(table = new Table());
                    table.AddCss(TableCssName.Table, TableCssName.TableSm, TableCssName.Second);

                    table.Controls.Add(TableColumn.With<HtmlText>(GetString(UsualText.DisplayName), htmlText =>
                    {
                        htmlText.AddDataBinding<IParameter>((control, parameter) =>
                        {
                            htmlText.Value = parameter.GetDisplayName(control.RunningContext);
                        });
                    }));

                    table.Controls.Add(TableColumn.With<HtmlSpan>(GetPropertyString<IParameter>(nameof(IParameter.Name)), htmlSpan =>
                    {
                        htmlSpan.AddDataBinding((dataContext, control) =>
                        {
                            IParameter parameter = dataContext.Get<IParameter>();
                            IExpressionResourceProvider provider = dataContext.Get<IExpressionResourceProvider>();
                            htmlSpan.SetContent(parameter.Name);
                            htmlSpan.AddAttribute(HtmlAttribute.Title, provider.GetType().FullName);
                        });
                    }));

                    table.Controls.Add(TableColumn.With<HtmlText>(GetPropertyString<IParameter>(nameof(IParameter.Type)), htmlText =>
                    {
                        htmlText.AddDataBinding<IParameter>((control, parameter) =>
                        {
                            htmlText.Value = parameter.Type.Name;
                        });
                    }));
                }
            }

            #endregion
        }

        #endregion

        #region 函数

        /// <summary>
        /// 函数
        /// </summary>
        private sealed class FunctionsPanel : Control, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            public FunctionsPanel(): base(DataResourceCreatingType.InheritClearMulti)
            {
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataContextInitialize(DataContext parent, DataContext current)
            {
                base.DataContextInitialize(parent, current);
                current.SetMulti(FunctionExpressionRegistry.Get(Kernel).GetSortedInfos());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<FunctionInfo>();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void CreateChildControls()
            {
                Table table = Table.CreateSecond();
                Controls.Add(table);

                table.Controls.Add(TableColumn.EvalResource<FunctionInfo>(GetString(UsualText.Type), nameof(FunctionInfo.Category)).AddAllCss(TextCssName.TextCenter));
                table.Controls.Add(TableColumn.Eval<FunctionInfo>(GetString(UsualText.Name), nameof(FunctionInfo.Token)));
                table.Controls.Add(TableColumn.Eval<FunctionInfo>(GetString(UsualText.ResultType), $"{nameof(FunctionInfo.ResultType)}.Name").AddAllCss(TextCssName.TextCenter));
                table.Controls.Add(TableColumn.With<HtmlText>(GetString(UsualText.DisplayName), text =>
                    {
                        text.AddDataBinding((dataContext, control) =>
                        {
                            FunctionInfo info = dataContext.Get<FunctionInfo>();
                            control.As<HtmlText>().Value = control.Kernel.Resource.GetString(info.Type) ?? string.Empty;
                        });
                    }).AddBodyCss(TextCssName.TextWrap));
                table.Controls.Add(TableColumn.CollapseWith<FuncDetailView>(null, toggleBtn =>
                {
                    toggleBtn.SetIcon(new EnumIconKey(Bicons.Eye));
                    toggleBtn.AddCss(BtnCssName.Btn, BtnCssName.BtnLink, BtnCssName.BtnInline);
                    toggleBtn.AddAttribute(HtmlAttribute.Title, toggleBtn.GetString(UsualText.Detail));
                    toggleBtn.AddDataBinding((dataContext, control) =>
                    {
                        FunctionInfo info = dataContext.Get<FunctionInfo>();
                        string funcDetail = control.Resource.GetDetail(info.Type);
                        control.Visible = !string.IsNullOrEmpty(funcDetail);
                    });
                }, null)
                    .AddBodyCss(TextCssName.Small, ColorCssName.TextSecondary, TextCssName.TextWrap));

            }

            /// <summary>
            /// 
            /// </summary>
            public sealed class FuncDetailView: Control
            {
                readonly Literal content;

                /// <summary>
                /// 
                /// </summary>
                public FuncDetailView()
                {
                    Controls.Add(content = new Literal());
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void PreRender()
                {
                    base.PreRender();

                    FunctionInfo info = DataContext.Get<FunctionInfo>();
                    string funcDetail = Resource.GetDetail(info.Type);
                    if (string.IsNullOrEmpty(funcDetail))
                    {
                        Visible = false;
                        return;
                    }

                    MarkdownDocument markdownDocument = Markdown.Parse(funcDetail, MarkdownUtil.Pipeline);
                    content.Value = markdownDocument.ToHtml(MarkdownUtil.Pipeline);
                }
            }
        }

        #endregion

        #region 表达式资源补充信息

        /// <summary>
        /// 表达式资源
        /// </summary>
        private sealed class ExpressionResourceOthersPanel : Control
        {
            private readonly HtmlPre pre;

            public ExpressionResourceOthersPanel()
            {
                Controls.Add(pre = new HtmlPre());
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                ExpressionResource expressionResource = DataContext.Get<ExpressionResource>();
                StringBuilder builder = new StringBuilder();

                ExpressionResource current = expressionResource;
                int level = 0;
                while (current != null)
                {
                    builder.AppendLine($"=== {++level} ===");
                    foreach (IExpressionResourceProvider provider in current.Providers)
                    {
                        builder.Append(provider.GetType().FullName).Append(" ").Append(Kernel.Plain.Serialize(provider)).AppendLine();
                    }
                    current = current.Parent;
                }

                pre.SetContent(builder.ToString());
            }
        }

        #endregion
    }
}
