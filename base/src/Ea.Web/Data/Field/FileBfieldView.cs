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
using Ea.Data.FileStoring;
using Ea.Web.Appearance;
using Ea.Web.Data.File;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractFileBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.File))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("0d046d03-da8a-4061-857f-f45e9edf7d21")] //036d040d8ada6140857ff45e9edf7d21
    public sealed class FileBfieldView : AbstractBfieldControl<AbstractFileBfield>, IInlinable
    {
        /// <summary>
        /// 
        /// </summary>
        public FileBfieldView()
            : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 行内显示方式
        /// </summary>
        public bool Inline { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            IImageBfield imageBfield = Bfield as IImageBfield;
            if (imageBfield != null)
            {
                current.Set(imageBfield);
            }

            Edata hostData = GetEdata(parent);
            Comb fileId = hostData.GetComb(Bfield.EntityFieldName);
            BentityFileBentitySpec bentityFileSpecification = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            Edata fileData;
            if (fileId == Comb.Empty || !Inquiry.TryGet(RunningContext, bentityFileSpecification.EntityName, fileId, out fileData))
            {
                fileData = new Edata(bentityFileSpecification.Bentity.Entity);
            }
            current.Set(String.Empty, fileData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<IImageBfield>().Add<Edata>(Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>().Bentity.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = DataContext.Get<Edata>().Id != Comb.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            AbstractFileBfield fileBfield = runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName).As<AbstractFileBfield>();
            ApplicationAppearance aa = runningContext.Service<IApplicationAppearanceService>().Model;
            SnippetPresenceKey snippetPresenceKey = aa.EnsurePaginationNavPresenceKey(runningContext);
            if (fileBfield.AppearanceStyle == FileAppearanceStyle.Thumb)
            {
                snippetPresenceKey = aa.EnsureBentityFileThumbPresenceKey(runningContext);
            }
            else
            {
                snippetPresenceKey = aa.EnsureBentityFileViewPresenceKey(runningContext);
            }

            BentityFileView bentityFileView = ControlAnatomy.Create<BentityFileView>(runningContext)
                .SetReferencingPresence(snippetPresenceKey)
                .AppendTo<BentityFileView>(Controls);

            // 呈现选取结果
            bentityFileView.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = snippetPresenceKey.Id,
                MappedType = typeof(Edata),
                OwnerId = DesignId
            });
        }
    }
}
