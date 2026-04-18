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
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 索引维护面板
    /// </summary>
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
    [GuidAttribute("f8347903-1c7b-4610-ac1b-9de79ec676e0")] //037934f87b1c1046ac1b9de79ec676e0
    public sealed class EntityIndexDesk: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<EntityIndex> indexes = new List<EntityIndex>();
            foreach(EntityIndex entityIndex in Service<IEntityIndexService>().GetModels(RunningContext))
            {
                indexes.Add(entityIndex);
            }
            indexes.Sort((index1, index2) =>
            {
                Bentity bentity1 = GetBentity(index1.EntityName);
                Bentity bentity2 = GetBentity(index2.EntityName);
                int result = PrimaryMetaModel.Compare<Bentity>(RunningContext, bentity1, bentity2);
                if (result != 0)
                {
                    return result;
                }

                return String.Compare(bentity1.GetFriendlyDisplayName(RunningContext, index1), bentity2.GetFriendlyDisplayName(RunningContext, index2));
            });

            current.SetMulti(indexes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<EntityIndex>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
            TableClientFilterInput.CreateInline().AppendTo(head.Right);

            HtmlDiv body = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
                .AppendTo<HtmlDiv>(Controls);

            Table table = Table.CreateFirst();
            body.Controls.Add(table);

            table.ColumnWith<HtmlSpan>(GetPropertyString<EntityIndex>(nameof(EntityIndex.EntityName)), (span) =>
            {
                span.AddDataBinding<EntityIndex>((control, entityIndex) =>
                {
                    Bentity bentity = control.RunningContext.Service<IBentityService>().Get(entityIndex.EntityName);
                    span.SetContent(bentity.GetDesigningDisplayName(control.RunningContext));
                });
            });

            table.ColumnWith<HtmlSpan>(GetString<EntityIndex>(), (span) =>
            {
                span.AddDataBinding<EntityIndex>((control, entityIndex) =>
                {
                    Bentity bentity = control.RunningContext.Service<IBentityService>().Get(entityIndex.EntityName);
                    span.SetContent(bentity.GetFriendlyDisplayName(control.RunningContext, entityIndex));
                    span.AddAttribute(HtmlAttribute.Title, entityIndex.Inspect());
                });
            });

            table.ColumnEval<EntityIndex>(GetPropertyString<EntityIndex>(nameof(EntityIndex.PhysicalName)), nameof(EntityIndex.PhysicalName));

            table.ColumnEvalResource<EntityIndex>(GetString(UsualText.MetaModelSource), UsualProperty.META_MODEL_SOURCE)
                .AddAllCss(TextCssName.TextCenter);
            // 已检查
            table.ColumnBoolean<EntityIndex>(GetPropertyString<EntityIndex>(nameof(EntityIndex.IsChecked)), nameof(EntityIndex.IsChecked), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary)
                .AddAllCss(TextCssName.TextCenter);
            // 检查时间
            table.ColumnWith<HtmlText>(GetPropertyString<EntityIndex>(nameof(EntityIndex.CheckAt)), htmlText =>
                {
                    htmlText.AddDataBinding<EntityIndex>((control, entityIndex) =>
                    {
                        if (DateTimeUtil.IsActual(entityIndex.CheckAt))
                        {
                            htmlText.Value = entityIndex.CheckAt.ToString("HH:mm:ss");
                        }
                    });
                })
                .AddAllCss(TextCssName.TextCenter);
            // 耗时
            table.ColumnWith<HtmlText>(GetPropertyString<EntityIndex>(nameof(EntityIndex.Timeconsuming)), htmlText =>
                {
                    htmlText.AddDataBinding<EntityIndex>((control, entityIndex) =>
                    {
                        if (entityIndex.Timeconsuming > TimeSpan.Zero)
                        {
                            htmlText.Value = entityIndex.Timeconsuming.ToString();
                        }
                    });
                })
                .AddAllCss(TextCssName.TextCenter);
            // 立即检查
            table.ColumnWith<BuildButton>(string.Empty, null)
                .AddAllCss(TextCssName.TextCenter);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class BuildButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public BuildButton()
            {
                AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnInline);
                FollowupAction = ButtonFollowupAction.Reload;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();
                SetContent("立即检查");
                SetVisible(!DataContext.Get<EntityIndex>().IsChecked);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                EntityIndex entityIndex = DataContext.Get<EntityIndex>();
                if (!entityIndex.IsChecked)
                {
                    entityIndex.EnsureBuild(RunningContext);
                }
            }
        }
    }
}
