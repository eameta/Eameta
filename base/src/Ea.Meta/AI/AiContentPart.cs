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
using Ea.FileStoring;
using Ea.Json;

namespace Ea.AI
{
    /// <summary>
    /// 对话消息的内容片段（content part）
    /// </summary>
    internal static class AiContentPart
    {
        /// <summary>
        /// 文本片段
        /// </summary>
        public const string TYPE_TEXT = "text";

        /// <summary>
        /// 图片片段
        /// </summary>
        public const string TYPE_IMAGE_URL = "image_url";

        /// <summary>
        /// 文件片段
        /// </summary>
        public const string TYPE_FILE = "file";

        /// <summary>
        /// 创建文本片段
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static JsonObject CreateTextPart(string text)
        {
            return new JsonObject()
                .AddValue("type", TYPE_TEXT)
                .AddValue("text", text);
        }

        /// <summary>
        /// 创建图片片段
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static JsonObject CreateImagePart(FileContent content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return new JsonObject()
                .AddValue("type", TYPE_IMAGE_URL)
                .Add("image_url", new JsonObject().AddValue("url", content.GetDataUrl()));
        }

        /// <summary>
        /// 创建文件片段
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static JsonObject CreateFilePart(FileContent content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return new JsonObject()
                .AddValue("type", TYPE_FILE)
                .Add("file", new JsonObject()
                                  .AddValue("filename", content.FileName)
                                  .AddValue("file_data", content.GetDataUrl()));
        }

        /// <summary>
        /// 创建文件内容对应的片段（图片走图片片段，其余走文件片段）
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static JsonObject CreatePart(FileContent content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return content.IsImage ? CreateImagePart(content) : CreateFilePart(content);
        }

        /// <summary>
        /// 创建用户消息的内容：无文件时为纯文本，有文件时为片段数组
        /// </summary>
        /// <param name="text">用户文本</param>
        /// <param name="files">用户文件</param>
        /// <returns>没有任何内容时返回空引用</returns>
        public static JsonNode CreateUserContent(string text, IReadOnlyList<FileContent> files)
        {
            bool hasText = !String.IsNullOrEmpty(text);
            if (files == null || files.Count == 0)
            {
                return hasText ? new JsonValue(text) : null;
            }

            JsonArray parts = new JsonArray();
            if (hasText)
            {
                parts.Add(CreateTextPart(text));
            }
            foreach (FileContent file in files)
            {
                if (file != null)
                {
                    parts.Add(CreatePart(file));
                }
            }

            if (parts.Count == 0)
            {
                return null;
            }
            return parts;
        }
    }
}
