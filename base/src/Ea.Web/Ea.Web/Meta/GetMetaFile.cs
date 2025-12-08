using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Meta;
using Ea.FileStoring;

namespace Ea.Web.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("06d77403-e1c7-41ae-8987-58168260609a")] //0374d706c7e1ae41898758168260609a
    public sealed class GetMetaFile: AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_WIDTH = "w";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_HEIGHT = "h";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder( Kernel kernel, MetaFile file)
        {
            return UrlBuilder.Create<GetMetaFile>(kernel)
                .Add(PARAM_ID, file.Id)
                .Add(file.Hash, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="file"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder(Kernel kernel, MetaFile file, int width, int height)
        {
            return UrlBuilder.Create<GetMetaFile>(kernel)
                .Add(PARAM_ID, file.Id)
                .Add(PARAM_WIDTH, width)
                .Add(PARAM_HEIGHT, height)
                .Add(file.Hash, null);
        }


        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            Comb fileId = QueryString.Get<Comb>(PARAM_ID);

            MetaFile metaFile;
            if (!RunningContext.Service<IMetaFileService>().TryGet(fileId, out metaFile))
            {
                Return404(string.Concat("Cannot found meta file : ", fileId));
                return;
            }

            string hash = metaFile.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            int width = QueryString.Get<int>(PARAM_WIDTH, 0);
            int height = QueryString.Get<int>(PARAM_HEIGHT, 0);

            FileTransfer fileTransfer = new FileTransfer();
            fileTransfer.MimeType = Service<IMimeTypeMappingService>().DeduceMimeType(metaFile.Extension);
            fileTransfer.FileName = metaFile.GetFileNameWithExtension();
            fileTransfer.ForceDownload = true;
            fileTransfer.Transfer(HttpContext, metaFile.GetBytes(RunningContext, width, height));
        }
    }
}
