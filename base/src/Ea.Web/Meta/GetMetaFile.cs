using Ea.Data;
using Ea.FileStoring;
using Ea.Meta;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("06d77403-e1c7-41ae-8987-58168260609a")] //0374d706c7e1ae41898758168260609a
    public sealed class GetMetaFile: AbstractAsyncHttpHandler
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
        protected override async Task ProcessRequestAsync()
        {
            Comb fileId = QueryString.Get<Comb>(PARAM_ID);

            MetaFile metaFile;
            if (!RunningContext.Service<IMetaFileService>().TryGet(fileId, out metaFile))
            {
                Return404(string.Concat("Cannot found meta file : ", fileId));
                return;
            }

            int width = QueryString.Get<int>(PARAM_WIDTH, 0);
            int height = QueryString.Get<int>(PARAM_HEIGHT, 0);
            string etag = $"{metaFile.Hash}_{width}.{height}";
            if (EnableETag(etag))
            {
                return;
            }

            (byte[] bytes, bool isThumb) = metaFile.GetBytes(RunningContext, width, height);

            FileTransfer fileTransfer = new FileTransfer();
            fileTransfer.Etag = etag;
            if (isThumb)
            {
                fileTransfer.MimeType = MimeTypeMapping.WEBP;
            }
            else
            {
                fileTransfer.MimeType = Service<IMimeTypeMappingService>().DeduceMimeType(metaFile.Extension);
                fileTransfer.FileName = metaFile.GetFileNameWithExtension();
            }
            await fileTransfer.TransferAsync(HttpContext, bytes);
        }
    }
}
