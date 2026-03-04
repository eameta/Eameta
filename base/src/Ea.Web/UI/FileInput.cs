using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Globalization;
using Ea.Security;
using Ea.FileStoring;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("46d77403-8e51-4b8f-bb1b-441cbab18eb6")] //0374d746518e8f4bbb1b441cbab18eb6
    public class FileInput: AbstractHtmlElementControl
    {
        private Comb storageId;
        private UploadFileCollection initialFiles;

        /// <summary>
        /// 
        /// </summary>
        public FileInput()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public int FileSizeMax
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Accept
        {
            get;
            set;
        }

        /// <summary>
        /// 初始文件
        /// </summary>
        public UploadFileCollection InitialFiles
        {
            get { return initialFiles ??= new UploadFileCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Comb GetStorageId()
        {
            return storageId == Comb.Empty ? (storageId = IsPostBack ? Form.Get<Comb>(UniqueId) : Kernel.TempDir.NewId()) : storageId;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;

            if (CssName.IsEmpty())
            {
                AddCss(FileControlCssName.FileListInput);
            }

            FileInputClientOptions clientOptions = new FileInputClientOptions();
            clientOptions.Container = ClientId;
            clientOptions.UniqueId = UniqueId;
            clientOptions.IframeUploadUrl = UrlBuilder.Create<Upload>(Kernel).ToAbsoluteUrl(RunningContext, Request);
            if (!string.IsNullOrEmpty(Accept))
            {
                clientOptions.Accept = Accept;
            }
            clientOptions.CountUpperLimit = 1;
            clientOptions.Currents.AddRange(InitialFiles);

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.UI.FileInput(")
                                              .Append(JsonUtil.Serialize(Kernel, clientOptions))
                                              .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public UploadFile[] GetFiles()
        {
            string jsonString;
            if (Form.TryGet(UniqueId, out jsonString))
            {
                if (!string.IsNullOrEmpty(jsonString))
                {
                    return JsonUtil.DeserializeArray<UploadFile>(Kernel, jsonString);
                }
            }
            return new UploadFile[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(FileControlCssName.FileListInput);
        }

        #region 内嵌类 - 上传处理

        /// <summary>
        /// 
        /// </summary>
        [DesignIgnore]
        [GuidAttribute("4cd77403-a43a-47fb-bc79-384d990a6076")] //0374d74c3aa4fb47bc79384d990a6076
        internal sealed class Upload: FileUpload
        {
        }

        #endregion
    }
}
