using Ea.Data;
using Ea.Data.FileStoring;
using Ea.FileStoring;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2aab9703-1dfe-4391-a6b3-de4a81becd00")] //0397ab2afe1d9143a6b3de4a81becd00
    public sealed class FileViewHyperlink: AbstractHtmlA, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableHistory
        {
            get => false;
            set {}
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
            Edata fileData = GetEdata(DataContext);
            string extension = fileData.GetString(bentitySpec.ExtensionBfield.EntityFieldName);

            switch (extension)
            {
                case ".pdf":
                    ProcessPdf(fileData);
                    return;
            }

            // 不可查看
            Visible = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileData"></param>
        private void ProcessPdf(Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder("pdf/web/viewer.html");
            urlBuilder.Add("file", FileGet.CreateUrl(RunningContext, fileData, false).ToAbsoluteUrl(RunningContext, Request.PathBase));
            Href = urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase);
        }
    }
}
