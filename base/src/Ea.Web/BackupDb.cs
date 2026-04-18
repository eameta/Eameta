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
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Driver;
using Ea.Security;
using Ea.Web.Authorization;
using Ea.Web.Properties;

namespace Ea.Web
{
    /// <summary>
    /// 数据库备份（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("47959403-edff-44dc-878e-e55dd3944364")] //03949547ffeddc44878ee55dd3944364
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class BackupDb : AbstractPageControl
    {
        /// <summary>
        /// 是否支持备份，仅支持本地数据库
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static bool IsSupport(IRunningContext runningContext)
        {
            if (runningContext.Kernel.Status != KernelStatus.Normal)
            {
                return false;
            }

            AbstractConnectionString connectionString = AbstractDriver.GetCurrent(runningContext);
            return connectionString.Server == "127.0.0.1"
                || connectionString.Server == "localhost"
                || connectionString.Server == "."
                || (connectionString.Server != null && connectionString.Server.StartsWith("(local)"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static string GetDatabaseName(IRunningContext runningContext)
        {
            AbstractConnectionString connectionString = AbstractDriver.GetCurrent(runningContext);
            return connectionString.Database;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static string GetPassword(IRunningContext runningContext)
        {
            AbstractConnectionString connectionString = AbstractDriver.GetCurrent(runningContext);
            return connectionString.Password;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            DirectoryInfo backupDir = GetBackupDir();
            current.Set(backupDir);
            if (backupDir.Exists)
            {
                List<FileInfo> fileInfos = new List<FileInfo>(backupDir.GetFiles("*.*", SearchOption.TopDirectoryOnly));
                fileInfos.Sort((file1, file2) =>
                {
                    return string.Compare(file2.Name, file1.Name, StringComparison.OrdinalIgnoreCase);
                });
                current.SetMulti(fileInfos);
            }
            else
            {
                current.SetMulti(new FileInfo[0]);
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
            current.Add<DirectoryInfo>().AddMulti<FileInfo>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
            head.Right.Add(new BackupPostgresqlButton(), new BackupSqlServerButton());

            HtmlDiv body = CreateBody(Controls);

            Table table = Table.CreateFirst();
            body.Controls.Add(table);

            table.ColumnWith<HtmlA>(GetString(UsualText.Download), htmlA =>
            {
                htmlA.UsualTarget = AnchorTarget.Blank;
                htmlA.SetResponder<Download>()
                    .SetContent(GetString(UsualText.Download))
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
                htmlA.AddDataBinding<FileInfo>((control, fileInfo) =>
                {
                    string iv = Convert.ToBase64String(Util.GenerateRandomBytes(16));
                    htmlA.AddParameter(Download.PARAM_FILE, AesCrypt.Encrypt(iv, fileInfo.Name))
                        .AddParameter(Download.PARAM_IV, iv);
                });
            }).AddAllCss(TextCssName.TextCenter);
            table.ColumnEval<FileInfo>(GetString(UsualText.FileName), nameof(FileInfo.Name));
            table.ColumnWith<HtmlText>(GetString(UsualText.FileSize), htmlText =>
            {
                htmlText.AddDataBinding<FileInfo>((control, fileInfo) =>
                {
                    htmlText.Value = Formatter.MemorySize(fileInfo.Length);
                });
            }).AddAllCss(TextCssName.TextEnd);
            table.ColumnEval<FileInfo>(GetString(UsualText.CreationTime), nameof(FileInfo.CreationTime));
        }

        /// <summary>
        /// 下载
        /// </summary>
        [DesignIgnoreAttribute]
        [SystemRoleAdd(SystemRoles.Diagnosticians)]
        [QueryString(nameof(PARAM_FILE), typeof(string), true)]
        [QueryString(nameof(PARAM_IV), typeof(string), true)]
        [GuidAttribute("67959403-3f5e-41a3-a195-6437aafbf7df")] //039495675e3fa341a1956437aafbf7df
        private sealed class Download : AbstractAsyncHttpHandler
        {
            internal const string PARAM_FILE = "f";
            internal const string PARAM_IV = "i";

            /// <summary>
            /// 
            /// </summary>
            protected override async Task ProcessRequestAsync()
            {
                string fileName = AesCrypt.Decrypt(QueryString.Get<string>(PARAM_IV), QueryString.Get<string>(PARAM_FILE));
                string filePath = Path.Combine(GetBackupDir().FullName, fileName);

                FileTransfer fileTransfer = new FileTransfer();
                fileTransfer.FileName = fileName;
                fileTransfer.FilePath = filePath;
                fileTransfer.ForceDownload = true;
                await fileTransfer.TransferAsync(HttpContext);
            }
        }

        #region 备份PostgreSQL按钮（调用执行备份脚本）

        /// <summary>
        /// 备份PostgreSQL按钮（调用执行备份脚本）
        /// </summary>
        private sealed class BackupPostgresqlButton: HtmlButton
        {
            const string SCRIPT_NAME = "backup_db.sh";

            /// <summary>
            /// 
            /// </summary>
            public BackupPostgresqlButton()
            {
                FollowupAction = ButtonFollowupAction.None;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                if (AbstractDriver.GetCurrent(RunningContext).DatabaseType != DatabaseType.PostgreSql)
                {
                    SetVisible(false);
                    return;
                }

                string filePath = Path.Combine(GetAppDir().FullName, SCRIPT_NAME);
                if (!File.Exists(filePath))
                {
                    // 无备份脚本
                    Visible = false;
                    return;
                }

                string databaseName = GetDatabaseName(RunningContext);
                if (string.IsNullOrEmpty(databaseName))
                {
                    // 没有取到数据库名
                    Visible = false;
                    return;
                }

                SetContent("执行备份");
                AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                string databaseName = GetDatabaseName(RunningContext);
                string password = GetPassword(RunningContext);
                string command = $"./../{SCRIPT_NAME} {databaseName} {password}";
                (string standardOutput, string standardError) = Shell.ExecuteShellCommand(command);

                if (!string.IsNullOrEmpty(standardOutput))
                {
                    Script.GetAlertHtmlJs(WebUtil.ToHtml(standardOutput), "备份成功");
                }
                else if (!string.IsNullOrEmpty(standardError))
                {
                    Script.GetAlertHtmlJs(WebUtil.ToHtml(standardOutput), "备份发生错误");
                }

                DirtyDataContext<DirectoryInfo>();
            }
        }

        #endregion

        #region 备份SqlServer按钮（调用执行备份脚本）

        /// <summary>
        /// 备份SqlServer按钮
        /// </summary>
        private sealed class BackupSqlServerButton : HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public BackupSqlServerButton()
            {
                FollowupAction = ButtonFollowupAction.None;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                if (AbstractDriver.GetCurrent(RunningContext).DatabaseType != DatabaseType.MsSql)
                {
                    SetVisible(false);
                    return;
                }

                string databaseName = GetDatabaseName(RunningContext);
                if (string.IsNullOrEmpty(databaseName))
                {
                    // 没有取到数据库名
                    Visible = false;
                    return;
                }

                SetContent("执行备份");
                AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                string databaseName = GetDatabaseName(RunningContext);
                string password = GetPassword(RunningContext);
                // 备份文件路径
                DirectoryInfo backupDir = GetBackupDir();
                if (!backupDir.Exists)
                {
                    backupDir.Create();
                }
                string backupFilePath = Path.Combine(backupDir.FullName, string.Format("{0}_{1}.backup", databaseName, DateTime.Now.ToString("yyyyMMdd_HHmmss")));

                // 备份语句
                string backupSql = $"BACKUP DATABASE [{databaseName}] TO DISK = '{backupFilePath}' WITH FORMAT, INIT, NAME = '{databaseName}_Backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10";
                IDao dao = RunningContext.Actuator<IDao>();
                dao.ExecuteSql(backupSql);

                string zipFilePath = backupFilePath + ".zip";
                using (FileStream fileStream = File.Create(zipFilePath))
                {
                    ZipUtil.ZipFile(backupFilePath, fileStream);
                }
                File.Delete(backupFilePath);

                DirtyDataContext<DirectoryInfo>();
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static DirectoryInfo GetBackupDir()
        {
            DirectoryInfo appDir = GetAppDir();
            return new DirectoryInfo(Path.Combine(Path.Combine(appDir.FullName, "backup"), "db"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static DirectoryInfo GetAppDir()
        {
            return new DirectoryInfo(Util.GetConfigDirectory()).Parent;
        }
    }
}
