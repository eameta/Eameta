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
using Ea.Json;
using Ea.Security;
using Ea.FileStoring;
using SixLabors.ImageSharp;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 文件上传处理页面基类
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_CALLBACK, typeof(String), true)]
    public abstract class FileUpload: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CALLBACK = "callback";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task ProcessRequestAsync()
        {
            JsonArray uploadFilesJson = await Process();
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("parent[").String(QueryString.Get<string>(PARAM_CALLBACK)).Append("](")
                .Append(uploadFilesJson)
                .Append(");");

            StringBuilder builder = new StringBuilder(@"<!doctype html><html><head></head><body><script>")
                .Append(jsBuilder.ToString())
                .Append("</script></body></html>");
            await ReturnHtml(builder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task<JsonArray> Process()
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
                await file.SaveAsAsync(Kernel.TempDir.GetFilePath(uploadFile.TemporaryFileId));

                file.InputStream.Position = 0;
                uploadFile.Hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, file.InputStream);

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

                await OnUploadFileProcessed(uploadFile);
                resultJson.Add(JsonUtil.Serialize(Kernel, uploadFile));
            }
            return resultJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadFile"></param>
#pragma warning disable CS1998 // 异步方法缺少 "await" 运算符，将以同步方式运行
        protected virtual async Task OnUploadFileProcessed(UploadFile uploadFile)
#pragma warning restore CS1998 // 异步方法缺少 "await" 运算符，将以同步方式运行
        {
        }
    }
}
