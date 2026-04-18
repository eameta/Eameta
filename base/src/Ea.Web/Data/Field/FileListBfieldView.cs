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
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractFileListBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.File))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("52126d03-1a07-4a9d-9d3d-96851198c0d4")] //036d1252071a9d4a9d3d96851198c0d4
    public sealed class FileListBfieldView : AbstractBfieldControl<AbstractFileListBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public FileListBfieldView()
            : base(DataResourceCreatingType.InheritClearMulti)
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

            Edata hostData = GetEdata(parent);
            int fileCount = hostData.GetInt32(Bfield.EntityFieldName);
            BentityFileBentitySpec bentityFileSpecification = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            List<Edata> fileDataList;
            if (fileCount > 0)
            {
                fileDataList = bentityFileSpecification.GetAll(RunningContext, hostData.DataKey, Bfield.Id);
            }
            else
            {
                fileDataList = new List<Edata>();
            }

            current.SetMulti<Edata>(String.Empty, fileDataList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Edata>(Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>().Bentity.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            Kernel kernel = runningContext.Kernel;
            AbstractFileListBfield fileBfield = runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName).As<AbstractFileListBfield>();

            ApplicationAppearance aa = runningContext.Service<IApplicationAppearanceService>().Model;
            SnippetPresenceKey snippetPresenceKey;
            if (fileBfield.AppearanceStyle == FileListAppearanceStyle.Item)
            {
                snippetPresenceKey = aa.EnsureBentityFileListViewPresenceKey(runningContext);
            }
            else
            {
                snippetPresenceKey = aa.EnsureBentityFileListThumbPresenceKey(runningContext);
            }

            BentityFileListView bentityFileListView = ControlAnatomy.Create<BentityFileListView>(runningContext)
                .SetReferencingPresence(snippetPresenceKey)
                .AppendTo<BentityFileListView>(Controls);

            // 呈现选取结果
            bentityFileListView.DataResourceMapping.MultiItems.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                IsMulti = true,
                MappedOwnerId = snippetPresenceKey.Id,
                MappedType = typeof(Edata),
                OwnerId = DesignId
            });
        }
    }
}
