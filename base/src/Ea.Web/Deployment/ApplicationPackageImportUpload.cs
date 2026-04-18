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
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Deployment;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [QueryString(DeploymentConst.PARAM_FIRST, typeof(bool), false)]
    [GuidAttribute("bfd37403-b5a1-47f7-a358-90401d1b307e")] //0374d3bfa1b5f747a35890401d1b307e
    public sealed class ApplicationPackageImportUpload: AbstractPageControl
    {
        private FileInput fileInput;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            ApplicationSpecification applicationSpecification = MetaUtil.GetSingleton<ApplicationSpecification>(RunningContext);
            current.Set(applicationSpecification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ApplicationSpecification>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetString<ApplicationSpecification>());
            cellPanel.CreateFormContent(HtmlText.DisplayName<ApplicationSpecification>(string.Empty));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSpecification>(nameof(ApplicationSpecification.Id)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationSpecification>(nameof(ApplicationSpecification.Id)));

            cellPanel.CreateFormTitleTop("选择应用包文件");
            cellPanel.CreateFormContent(fileInput = new FileInput()
            {
                Accept = Kernel.GetApplicationPackageExtension()
            }
            .AddCss(FileControlCssName.FileListInput).As<FileInput>());

            ButtonsBar bottom = CreateFoot(body.Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.NextStep));
            bottom.Right.Add(button);
            button.Submit += Submit;
            button.FollowupAction = ButtonFollowupAction.None;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            UploadFile[] files = fileInput.GetFiles();
            if (files.Length == 0)
            {
                return;
            }

            UploadFile file = files[0];

            Comb importId = Kernel.TempDir.NewId();
            string directoryPath = Kernel.TempDir.NewDirectoryPath(importId);
            ApplicationPackage applicationPackage = new ApplicationPackage(directoryPath);
            using (FileStream fileStream = File.OpenRead(Kernel.TempDir.GetFilePath(file.TemporaryFileId)))
            {
                applicationPackage.UnzipFrom(fileStream);
            }
            applicationPackage.Initialize(RunningContext);

            ApplicationSpecification applicationSpecification = Service<IApplicationSpecificationService>().Model;
            if (applicationSpecification.Id != Comb.Empty)
            {
                if (applicationPackage.Summary.ApplicationId != applicationSpecification.Id)
                {
                    throw new ArgumentException($"应用设计包与当前应用不匹配！期望是“{applicationSpecification.DisplayName.Get(RunningContext)}({applicationSpecification.Id})”，但实际是“{applicationPackage.Summary.DisplayName}({applicationPackage.Summary.ApplicationId})”。");
                }
            }

            HttpContext.WriteJson4Redirect(UrlBuilder.Create<ApplicationPackageImportPreview>(Kernel)
                                        .Add(DeploymentConst.PARAM_IMPORT, importId)
                                        .Add(DeploymentConst.PARAM_FIRST, QueryString.Get<bool>(DeploymentConst.PARAM_FIRST, false))
                                        .ToAbsoluteUrl(RunningContext, Request));
        }
    }
}
