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
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Ea.Authorization;
using Ea.Web.Authorization;

namespace Ea.Web
{
    /// <summary>
    /// 运行库升级确认
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [QueryString(PARAM_VERSION, typeof(Version), true)]
    [QueryString(PARAM_SITE, typeof(string), true)]
    [QueryString(PARAM_PROCESS, typeof(int), true)]
    [QueryString(PARAM_CONTINUE, typeof(bool), false)]
    [GuidAttribute("4ea89003-5c5b-45f2-b823-53c4991f7ce8")] //0390a84e5b5cf245b82353c4991f7ce8
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Responsive.PageStyle.FluidHeight100R)]
    internal sealed class RuntimeUpdateConfirm: AbstractPageControl
    {
        /// <summary>
        /// 目标版本
        /// </summary>
        internal const string PARAM_VERSION = "v";
        /// <summary>
        /// 站点
        /// </summary>
        internal const string PARAM_SITE = "s";
        /// <summary>
        /// 当前进程（用于判断是否重启）
        /// </summary>
        internal const string PARAM_PROCESS = "p";
        /// <summary>
        /// 继续（用于正在升级时重新进入升级页面）
        /// </summary>
        internal const string PARAM_CONTINUE = "continue";

        const string JS = @"(function(outputPanel, peepUrl, swithToUpdateUrl, stopUrl, redirectUrl){
  function peep(){
    $.ajax(peepUrl)
      .done(function(data){
        if(data.errcode != 0){ addMsgs(data.msgs); }
        else {
          if(data.isEnd) {
            addMsgs(data.msgs);
            setTimeout(swithToUpdate, 5000);
          } else {
            addMsgs(data.msgs);
            setTimeout(peep, 1000);
          }
        }
      })
      .fail(function(xhr, status, error) {
        // 处理错误
        console.error('请求失败:', status, error);
        addMsgs([`升级发生错误，状态：${xhr.status}，${error}`]);
    });
  }

  function addMsgs(msgs){
    $.each(msgs, function(){ $('<div/>', {'class': this[1]?'text-danger':''}).text(this[0]).appendTo(outputPanel); });
    let el = outputPanel.get(0)
    el.scrollTop = el.scrollHeight;
  }

  function swithToUpdate(){
    if(!swithToUpdateUrl){
      stop();
      return;
    }

    addMsgs([['正在进行主程序升级…', false]]);
    $.ajax(swithToUpdateUrl)
      .done(function(){
        addMsgs([['已切换到升级程序，完成后自动切换回主程序，请耐心等待', false]]);
        setTimeout(jump, 15000);
      });
  }

  function stop(){
    addMsgs([['正在停止进程…', false]]);
    $.ajax(stopUrl)
      .done(function(){ setTimeout(jump, 1000); });
  }

  function jump(){
    $.ajax(redirectUrl)
      .done(function(){
        document.location = redirectUrl;
      })
      .fail(function(){
        setTimeout(jump, 1000);
      });
  }

  peep();
})";
        HtmlDiv alertPanel;
        HtmlDiv outputPanel;
        ButtonsBar buttonsBar;
        HtmlInputCheckBox checkBox;
        HtmlButton button;
        HtmlSpan btnSpinner;
        HtmlSpan btnText;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(QueryString.Get<Version>(PARAM_VERSION));
            current.Set(PARAM_SITE, QueryString.Get<string>(PARAM_SITE));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Version>().Add<string>(PARAM_SITE);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            // 继续升级（已在升级中，不用重复执行升级，直接显示进度即可）
            bool _continue = QueryString.Get<bool>(PARAM_CONTINUE, false);
            if (_continue)
            {
                Update(true);
                checkBox.AddAttribute(HtmlAttribute.Disabled, null);
            }

            if (!checkBox.IsChecked() && !_continue)
            {
                button.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            Version toVersion = DataContext.Get<Version>();
            int processId = QueryString.Get<int>(PARAM_PROCESS);
            string site = DataContext.Get<string>(PARAM_SITE);
            string htmlSuffix = $"<div class=\"text-secondary small\">下载包站点：{site}</div>";

            if (Kernel.ProcessId == processId)
            {
                if (toVersion > Kernel.Version)
                {
                    alertPanel.SetHtmlContent($"运行库版本将由 {Kernel.Version} 升级至 <strong>{toVersion}</strong>，请确定是否要升级。{htmlSuffix}")
                        .AddCss(AlertCssName.AlertPrimary);
                }
                else if (toVersion < Kernel.Version)
                {
                    alertPanel.SetHtmlContent($"运行库版本将由 {Kernel.Version} 降级至 <strong>{toVersion}</strong>，请确定是否要降级。{htmlSuffix}")
                        .AddCss(AlertCssName.AlertDanger);
                }
                else
                {
                    alertPanel.SetHtmlContent($"运行库版本将由 {Kernel.Version} 更新至 <strong>{toVersion}</strong>，请确定是否要更新。{htmlSuffix}")
                        .AddCss(AlertCssName.AlertPrimary);
                }
            }
            else
            {
                alertPanel.SetHtmlContent($"运行库更新完成！当前运行库版本：{Kernel.Version}{htmlSuffix}")
                    .AddCss(AlertCssName.AlertSuccess);
                buttonsBar.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(FlexCssName.FlexGrow1, DisplayCssName.DFlex, FlexCssName.FlexColumn, SpacingCssName.MXAuto).SetStyleWidthRem(60);

            // 提醒
            alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert));

            outputPanel = new HtmlDiv() { IsShowClientId = true }
                .AddCss(AlertCssName.Alert, AlertCssName.AlertLight, FlexCssName.FlexGrow1, OverflowCssName.OverflowAuto)
                .AddStyle(HtmlStyle.MinHeight, 20)
                .AppendTo<HtmlDiv>(body.Controls);

            buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            checkBox = new HtmlInputCheckBox();
            buttonsBar.AddToLeft(checkBox.WrapLabel("我确定要更新运行库", false));

            button = new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                .SetIsShowClientId(true)
                .Append(btnSpinner = new HtmlSpan().AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE).AddCss(SpinnerCssName.SpinnerBorder, SpinnerCssName.SpinnerBorderSm, SpacingCssName.ME1).As<HtmlSpan>(),
                        btnText = new HtmlSpan().SetContent("执行升级").As<HtmlSpan>())
                .AppendTo<HtmlButton>(buttonsBar.Right);

            checkBox.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder("if(this.checked)")
                .JQuery(button).Append(".show(); else ").JQuery(button).Append(".hide();")
                .ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            Update(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_continue"></param>
        private void Update(bool _continue)
        {
            btnSpinner.Style.Clear();
            button.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
            btnText.SetContent("正在升级运行库");

            if (!_continue)
            {
                EaConfigurationSection ecs = Kernel.Properties.ConfigurationSection;
                try
                {
                    Program.Update(Kernel, ecs.Beta, ecs.Debug, DataContext.Get<Version>(), site: DataContext.Get<string>(PARAM_SITE));
                    WritePublishAudit(DataContext.Get<Version>(), DataContext.Get<string>(PARAM_SITE), Ea.Logging.AuditResult.Success, null);
                }
                catch (Exception ex)
                {
                    WritePublishAudit(DataContext.Get<Version>(), DataContext.Get<string>(PARAM_SITE), Ea.Logging.AuditResult.Failure, ex);
                    throw;
                }
            }

            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                .JQuery(outputPanel)
                .CommaString(UrlBuilder.Create<RuntimeUpdatePeep>(Kernel).Add(PARAM_PROCESS, Environment.ProcessId).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(Environment.OSVersion.Platform == PlatformID.Win32NT
                    ? UrlBuilder.Create<SwithToUpdate>(Kernel).Add(SwithToUpdate.PARAM_AT, Process.GetCurrentProcess().StartTime.Ticks).ToAbsoluteUrl(RunningContext, Request)
                    : null)
                .CommaString(UrlBuilder.Create<HostStop>(Kernel).Add(HostStop.PARAM_AT, Process.GetCurrentProcess().StartTime.Ticks).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(UrlBuilder.Create<RuntimeUpdateConfirm>(Kernel)
                    .Add(PARAM_VERSION, DataContext.Get<Version>())
                    .Add(PARAM_SITE, DataContext.Get<string>(PARAM_SITE))
                    .Add(PARAM_PROCESS, Kernel.ProcessId)
                    // 随机值，避免缓存
                    .Add("rnd", Comb.NewComb().ToString())
                    .ToAbsoluteUrl(RunningContext, Request))
                .Append(");"));
        }
        /// <summary>
        /// 写发布审核日志
        /// </summary>
        /// <param name="version"></param>
        /// <param name="site"></param>
        /// <param name="result"></param>
        /// <param name="error"></param>
        private void WritePublishAudit(Version version, string site, Ea.Logging.AuditResult result, Exception error)
        {
            try
            {
                string detail = $"Version={version}; Site={site}" + (error == null ? String.Empty : $"; Error={error.Message}");
                Log.GetLogger(typeof(RuntimeUpdateConfirm)).Audit(Ea.Logging.AuditEntry.ForEvent(
                    Ea.Logging.AuditCategory.Other, Ea.Logging.AuditAction.Publish, result,
                    Ea.Logging.AuditClient.Web, string.Empty, 0, detail,
                    "Application", version == null ? String.Empty : version.ToString()));
            }
            catch
            {
                // 审核日志写入失败不影响升级
            }
        }
    }
}
