using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Security;
using Ea.FileStoring;
using SixLabors.ImageSharp;

namespace Ea.Web.UI
{
    /// <summary>
    /// 文件上传处理页面基类
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_CALLBACK, typeof(String), true)]
    public abstract class FileUpload: AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CALLBACK = "callback";

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            JsonArray uploadFilesJson = Process();
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("parent[").String(QueryString.Get<string>(PARAM_CALLBACK)).Append("](")
                .Append(uploadFilesJson)
                .Append(");");

            StringBuilder builder = new StringBuilder(@"<!doctype html><html><head></head><body><script>")
                .Append(jsBuilder.ToString())
                .Append("</script></body></html>");
            ReturnHtml(builder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonArray Process()
        {
            JsonArray resultJson = new JsonArray();

            if (Request.Files.Count == 0)
            {
                return resultJson;
            }

            foreach (HttpFile file in Request.Files)
            {
                UploadFile uploadFile = new UploadFile();

                uploadFile.FileName = file.FileName;
                uploadFile.MimeType = file.ContentType;
                uploadFile.Length = file.ContentLength;

                // 修正MimeType
                uploadFile.FixMimeType(RunningContext);

                uploadFile.TemporaryFileId = Comb.NewComb();
                file.SaveAs(Kernel.TempDir.GetFilePath(uploadFile.TemporaryFileId));

                file.InputStream.Position = 0;
                uploadFile.Hash = HashUtil.Compute(file.InputStream, HashType.Sha1, BinaryFormatType.ZBase32);

                if (MimeTypeMapping.IsWebImage(uploadFile.MimeType))
                {
                    try
                    {
                        file.InputStream.Position = 0;
                        Image image = Image.Load(file.InputStream);
                        uploadFile.Width = image.Width;
                        uploadFile.Height = image.Height;
                    }
                    catch
                    {
                        // 忽略错误
                    }
                    finally
                    {
                        file.InputStream.Position = 0;
                    }
                }

                OnUploadFileProcessed(uploadFile);
                resultJson.Add(JsonUtil.Serialize(Kernel, uploadFile));
            }
            return resultJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadFile"></param>
        protected virtual void OnUploadFileProcessed(UploadFile uploadFile)
        {
        }
    }
}
