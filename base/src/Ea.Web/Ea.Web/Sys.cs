using Ea.Authorization;
using Ea.Caching;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("edd67403-6b82-427a-9146-5169a2e40940")] //0374d6ed826b7a4291465169a2e40940
public sealed class Sys: AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm()
            .AppendTo<OneDimCellPanel>(body.Controls);

        // 软件信息
        panel.CreateFormGroup("软件信息");

        panel.CreateFormTitle("软件名");
        panel.CreateFormContent(new HtmlText(Kernel.SoftwareName));

        panel.CreateFormTitle("软件名（英文）");
        panel.CreateFormContent(new HtmlText(Kernel.SoftwareEnglishName));

        panel.CreateFormTitle("软件版本");
        panel.CreateFormContent(new HtmlText(Kernel.Version));

        // 应用
        panel.CreateFormTitle(GetString(MetaStoreType.Basic));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Basic));

        panel.CreateFormTitle(GetString(MetaStoreType.Special));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Special));

        panel.CreateFormTitle(GetString(MetaStoreType.Implement));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Implement));

        // 启动前错误
        panel.CreateFormTitle("启动前错误");
        panel.CreateFormContent(new HtmlText(Program.Error));

        // 考虑包含许可证

        // 机器标识
        panel.CreateFormTitle("机器标识");
        panel.CreateFormContent(new HtmlText(AntiPirate.GetMachineCode()));

        // Mac地址
        panel.CreateFormTitle("Mac地址");
        panel.CreateFormContent(new HtmlText(AntiPirate.GetMacsString()));


        // 操作系统
        panel.CreateFormGroup("操作系统");

        panel.CreateFormTitle("操作系统");
        panel.CreateFormContent(new HtmlText(Util.GetOsInfo()));

        panel.CreateFormTitle(".NET版本");
        panel.CreateFormContent(new HtmlText(Environment.Version), new HtmlText(" / "), new HtmlText(Util.GetVersion(typeof(Int32).Assembly)));

        panel.CreateFormTitle("服务器名称");
        panel.CreateFormContent(new Literal(Environment.MachineName));

        panel.CreateFormTitle("CPU数量");
        panel.CreateFormContent(new HtmlText(Environment.ProcessorCount));

        // Mac地址
        panel.CreateFormTitle("Mac地址");
        panel.CreateFormContent(new HtmlText().AddDataBinding((dataContext, control) =>
        {
            HtmlText htmlText = control.As<HtmlText>();
            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
                // 遍历网络接口
                List<string> macs = new List<string>();
                foreach (var networkInterface in networkInterfaces)
                {
                    // 获取MAC地址
                    byte[] macBytes = networkInterface.GetPhysicalAddress().GetAddressBytes();
                    if (macBytes.All(@byte => @byte == byte.MinValue))
                    {
                        // 排除全0的空值
                        continue;
                    }

                    string macAddress = BitConverter.ToString(macBytes);
                    if (!string.IsNullOrEmpty(macAddress))
                    {
                        macs.Add(macAddress);
                    }
                }
                macs.Sort();
                htmlText.Value = CUtil.Join(macs, ",");
            }
            catch (Exception ex)
            {
                htmlText.Value = $"获取Mac异常：{ex.Message}";
            }
        }));


        // 运行信息
        panel.CreateFormGroup("运行信息");

        panel.CreateFormTitle("服务器运行时长");
        panel.CreateFormContent(new HtmlText(Formatter.TimeSpanLocal(new TimeSpan(Kernel.GetSystemTicks()), TimeUnit.Hour, 2)));

        panel.CreateFormTitle("网络名");
        panel.CreateFormContent(new HtmlText(Environment.UserDomainName));

        panel.CreateFormTitle("用户名");
        panel.CreateFormContent(new HtmlText(Environment.UserName));

        panel.CreateFormTitle("进程");
        panel.CreateFormContent(new HtmlText($"{Environment.ProcessId} - {Environment.ProcessPath}"));

        panel.CreateFormTitle("运行位数");
        panel.CreateFormContent(new HtmlText(Environment.Is64BitProcess ? "64位" : "32位"));

        panel.CreateFormTitle("内存占用");
        panel.CreateFormContent(new HtmlText(Formatter.MemorySize(Environment.WorkingSet)));

        panel.CreateFormTitle("执行目录");
        panel.CreateFormContent(new HtmlText(Util.GetConfigDirectory()));

        panel.CreateFormTitle("当前用户");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = Principal.Current.Inspect();
        }));

        panel.CreateFormTitle("当前请求IP");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = control.Request.Client.Ip.ToString();
        }));

        panel.CreateFormTitle("当前UserAgent");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = control.Request.Headers.UserAgent.ToString();
        }));

        panel.CreateFormTitle("当前请求路径");
        panel.CreateFormContent(new HtmlText(Request.Path));

        panel.CreateFormTitle("当前请求参数");
        panel.CreateFormContent(new HtmlText(Request.QueryString));

        panel.CreateFormTitle("当前请求路径");
        panel.CreateFormContent(new HtmlText(Request.Path));

        panel.CreateFormTitle("当前请求完全路径");
        panel.CreateFormContent(new HtmlText(Request.GetPathAndQueryString()));

        panel.CreateFormTitle("当前请求重写路径");
        panel.CreateFormContent(new HtmlText(Request.UnrewritedUrl));
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class MetaStorageView : Control
    {
        private readonly MetaStoreType metaStoreType;
        private readonly HtmlDiv countView;
        private readonly HtmlDiv versionView;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaStoreType"></param>
        public MetaStorageView(MetaStoreType metaStoreType)
        {
            this.metaStoreType = metaStoreType;
            Controls.Add(countView = new HtmlDiv(), versionView = new HtmlDiv());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Kernel.Status == KernelStatus.Fatal)
            {
                countView.SetContent(GetString(UsualText.Error)).AddCss(ColorCssName.TextDanger);
                versionView.Visible = false;
                return;
            }

            IMetaStorage metaStorage = MetaUtil.GetStorage(Kernel, metaStoreType);
            int total = metaStorage.GetTotal(RunningContext);
            if (total == 0)
            {
                countView.SetContent(GetString(UsualText.EmptyBrackets));
                versionView.Visible = false;
            }
            else
            {
                countView.SetContent(total.ToString());
                versionView.SetContent(MetaUtil.BuildFriendlyVersion(metaStorage.GetMaxVersion(RunningContext)));
            }
        }
    }
}
