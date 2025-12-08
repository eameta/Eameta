using Ea.Data;
using Ea.Data.FileStoring;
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
    public sealed class FileListBfieldView : AbstractBfieldHtmlContainerElementControl<AbstractFileListBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public FileListBfieldView()
            : base(HtmlTag.Div, DataResourceCreatingType.InheritClearMulti)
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
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Bfield.AppearanceStyle == FileListAppearanceStyle.Thumb
                || Bfield.AppearanceStyle == FileListAppearanceStyle.ThumbLg
                || Bfield.AppearanceStyle == FileListAppearanceStyle.ThumbSm)
            {
                IsShowClientId = true;
                Script.RegisterAfterJs(new JavascriptBuilder().Append("new Viewer(").JQuery(this).Append("[0]);"));
            }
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

            switch (fileBfield.AppearanceStyle)
            {
                case FileListAppearanceStyle.Item:
                    AddCss(FileControlCssName.FileListView);
                    DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<FileListBfieldViewDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
                    break;

                case FileListAppearanceStyle.Thumb:
                    AddCss(FileControlCssName.FileListThumb);
                    DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<FileListBfieldViewThumbDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
                    break;

                case FileListAppearanceStyle.ThumbLg:
                    AddCss(FileControlCssName.FileListThumb, FileControlCssName.FileListThumbLg);
                    DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<FileListBfieldViewThumbDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
                    break;

                case FileListAppearanceStyle.ThumbSm:
                    AddCss(FileControlCssName.FileListThumb, FileControlCssName.FileListThumbSm);
                    DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<FileListBfieldViewThumbDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
                    break;

                default:
                    AddCss(FileControlCssName.FileListThumb);
                    DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<FileListBfieldViewDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
                    DynamicPresence = runningContext.Kernel.GetTypeId<FileListBfieldViewThumbDynamicPresence>();
                    break;
            }
        }
    }
}
