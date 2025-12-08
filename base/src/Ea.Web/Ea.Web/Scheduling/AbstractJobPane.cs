using Ea.Data;
using Ea.Scheduling;
using Ea.Service;
using Ea.Web.Data;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractJobPane : Control, INamingContainer
    {
        readonly string groupName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        protected AbstractJobPane(string groupName) : base(DataResourceCreatingType.Inherit)
        {
            this.groupName = groupName;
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

            WritablePagingInfo pagingInfo = new WritablePagingInfo(20);
            current.Set(pagingInfo);

            Parent.Collect();
            ProdromalCollect(current);

            List<JobSituation> results = Service<ISchedulerService>().GetJobs(groupName);
            current.SetMulti(results);
            //current.Set(results.PagingInfo.ToWritable());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<WritablePagingInfo>().AddMulti<JobSituation>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table table = Table.CreateFirst();
            Controls.Add(table);

            table.ColumnWith<Buttons>(GetString(UsualText.Action), null).AddAllCss(TextCssName.TextCenter);
            // Name
            table.ColumnEval<JobSituation>(GetPropertyString<JobSituation>(nameof(JobSituation.Name)), nameof(JobSituation.Name));
            // Description
            table.ColumnEval<JobSituation>(GetPropertyString<JobSituation>(nameof(JobSituation.Description)), nameof(JobSituation.Description));
            // IsPaused
            table.ColumnBoolean<JobSituation>(GetPropertyString<JobSituation>(nameof(JobSituation.IsPaused)), nameof(JobSituation.IsPaused),
                BooleanMeaning.YesNo, BgCssName.BgDanger, BgCssName.BgSuccess).AddAllCss(TextCssName.TextCenter);
            // PreviousFireTime
            table.ColumnEval<JobSituation>(GetPropertyString<JobSituation>(nameof(JobSituation.PreviousFireTime)), nameof(JobSituation.PreviousFireTime));
            // NextFireTime
            table.ColumnEval<JobSituation>(GetPropertyString<JobSituation>(nameof(JobSituation.NextFireTime)), nameof(JobSituation.NextFireTime));

            //Controls.Add(Pager.CreateTableBottom(5));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Buttons : AbstractHtmlElementControl
        {
            HtmlClientButton toggle;

            /// <summary>
            /// 
            /// </summary>
            public Buttons() : base(HtmlTag.Div)
            {
                AddCss(DropdownCssName.Dropdown);

                toggle = new HtmlClientButton()
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnLight, BtnCssName.BtnInline, DropdownCssName.DropdownToggle)
                    .SetDataToggle(UI.DataToggle.Dropdown)
                    .AppendTo<HtmlClientButton>(Controls);

                HtmlUl ul = new HtmlUl()
                    .AddCss(DropdownCssName.DropdownMenu)
                    .AppendTo<HtmlUl>(Controls);

                new StartOrStopButton(true).AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
                new StartOrStopButton(false).AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                toggle.SetContent(GetString(UsualText.Action));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class StartOrStopButton : HtmlButton
        {
            private readonly bool isRunning;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="isRunning"></param>
            public StartOrStopButton(bool isRunning)
            {
                AddCss(DropdownCssName.DropdownItem);
                FollowupAction = ButtonFollowupAction.None;
                this.isRunning = isRunning;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                JobSituation jobSituation = DataContext.Get<JobSituation>();
                if (isRunning)
                {
                    SetContent(GetString(UsualText.Stop));
                    Argument = nameof(UsualText.Stop);
                    if (jobSituation.IsPaused)
                    {
                        AddAttribute(HtmlAttribute.Disabled, null);
                    }
                    else
                    {
                        AddCss(ColorCssName.TextDanger);
                    }
                }
                else
                {
                    SetContent(GetString(UsualText.Start));
                    Argument = nameof(UsualText.Start);
                    if (!jobSituation.IsPaused)
                    {
                        AddAttribute(HtmlAttribute.Disabled, null);
                    }
                    else
                    {
                        AddCss(ColorCssName.TextSuccess);
                    }
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                JobSituation jobSituation = DataContext.Get<JobSituation>();
                switch (eventArgument)
                {
                    case nameof(UsualText.Stop):
                        jobSituation.Pause(Service<ISchedulerService>());
                        break;

                    case nameof(UsualText.Start):
                        jobSituation.Resume(Service<ISchedulerService>());
                        break;
                }

                DirtyDataContext<JobSituation>();
            }
        }
    }
}
