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

using Ea.Data.Graphic;
using Ea.Net;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public static class WebUtil
    {
        /// <summary>
        /// 常用参数 - 查询条件
        /// </summary>
        public const string QUERY_PARAM_Q = "_q_";

        /// <summary>
        /// 常用参数 - 局部刷新面板(PartialPanel)的ClientId
        /// </summary>
        public const string QUERY_PARAM_PPCI = "_ppci_";

        /// <summary>
        /// 常用参数 - 页面级局部刷新标记（值为1时表示本次局部刷新按页面级处理，即更新浏览器地址和标题）
        /// </summary>
        public const string QUERY_PARAM_PAGE_LEVEL = "_ppl_";

        /// <summary>
        /// 页面级局部刷新响应中标题区的标记前缀
        /// </summary>
        public const string PARTIAL_TITLE_PREFIX = "EA-TITLE:";

        /// <summary>
        /// 常用参数 - 用于内嵌script和style的nonce值
        /// </summary>
        public const string QUERY_PARAM_NONCE = "_noncea_";

        /// <summary>
        /// 常用参数 - 历史页，允许多个（为当前页增加历史，当返回时会转到历史页）
        /// </summary>
        public const string QUERY_PARAM_HISTORIES = "_hs_";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_SEGMENT_WEB = "Web";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT_CSS = META_PATH_SEGMENT_WEB + MetaUtil.PATH_SEPARATOR + "Css";

        /// <summary>
        /// 用于未选择选项的特殊值（一个经过zBase32的特殊GUID值）
        /// 01640514-8b0c-48eb-99b8-dd4f8bfe607a
        /// </summary>
        public const string SELECT_NONSELECT_OPTION_VALUE = "nonselectxiwtgpa5i8az9uyxe";

        /// <summary>
        /// 
        /// </summary>
        public const string ATTRIBUTE_EA_FOCUS = "ea-focus";

        /// <summary>
        /// 目标为页面级（局部刷新后同步更新浏览器地址和标题）
        /// </summary>
        public const string ATTRIBUTE_EA_PAGE_LEVEL = "ea-page-level";

        /// <summary>
        /// 空白透明图片
        /// </summary>
        public const string SPACE_GIF = "data:image/gif;base64,R0lGODlhCgAKAIAAAP///////yH5BAUUAAEALAAAAAAKAAoAAAIIjI+py+0PYysAOw==";

        /// <summary>
        /// 组装Svg的内联格式（可用于图片地址或背景地址）
        /// </summary>
        /// <param name="svgXml"></param>
        /// <returns></returns>
        public static string BuildSvgInline(string svgXml)
        {
            ArgumentValidation.CheckEmpty(nameof(svgXml), svgXml);
            return "data:image/svg+xml;utf8," + svgXml.Replace('"', '\'').Replace("%", "%25").Replace("#", "%23")
                    .Replace("{", "%7B").Replace("}", "%7D").Replace("<", "%3C").Replace(">", "%3E");
        }

        /// <summary>
        /// 是否为简单文件（简单文件由IIS直接处理）
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static bool IsSimpleFile(string extension)
        {
            if (string.IsNullOrEmpty(extension))
            {
                return false;
            }

            extension = extension.ToLowerInvariant();
            switch (extension)
            {
                case ".gif":
                case ".jpg":
                case ".png":
                case ".jpeg":
                case ".swf":
                case ".ico":
                case ".txt":
                case ".xml":
                    return true;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string WrapCode(string text)
        {
            return $"<code class=\"pre-wrapable\">{text}</code>";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string ToHtml(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            char previous = '\0';
            List<List<char>> paragraphs = new List<List<char>>();
            List<char> buffer = new List<char>();
            paragraphs.Add(buffer);
            foreach(char chr in text)
            {
                switch(chr)
                {
                    case Formatter.CR_CHAR:
                        paragraphs.Add( buffer = new List<char>());
                        break;

                    case Formatter.LF_CHAR:
                        // Unix采用\n为换行
                        // Windows采用\r\n为换行
                        // Macintosh采用\r为换行
                        if(previous != Formatter.CR_CHAR)
                        {
                            paragraphs.Add(buffer = new List<char>());
                        }
                        break;

                    default:
                        buffer.Add(chr);
                        break;
                }
                previous = chr;
            }

            StringBuilder builder = new StringBuilder();
            foreach (List<char> paragraph in paragraphs)
            {
                if(paragraph.Count == 0)
                {
                    continue;
                }
                builder.Append("<p>").Append(HttpUtil.HtmlEncode(new string(paragraph.ToArray())).Replace(Formatter.SPACE, "&nbsp;")).Append("</p>");
            }
            return builder.ToString();
        }

        /// <summary>
        /// 组装完整的统一资源定位符
        /// </summary>
        /// <param name="site"></param>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public static string BuildFullUrl(string site, string relativePath)
        {
            ArgumentValidation.CheckEmpty(nameof(site), site);
            ArgumentValidation.CheckEmpty(nameof(relativePath), relativePath);
            if (relativePath.StartsWith("./"))
            {
                return site + relativePath.Substring(1);
            }
            else
            {
                return site + relativePath;
            }
        }

        /// <summary>
        /// 加入历史
        /// </summary>
        /// <param name="existed"></param>
        /// <param name="history"></param>
        /// <returns>返回加入后的历史</returns>
        public static string AddHistory(string existed, (string Src, string Title) history)
        {
            ArgumentValidation.CheckNull(nameof(history), history);
            if (string.IsNullOrEmpty(existed))
            {
                return EncodeHistories(new (string Src, string Title)[] { history });
            }
            else
            {
                (string Src, string Title)[] existedArray = DecodeHistories(existed);
                (string Src, string Title)[] newArray = new (string Src, string Title)[existedArray.Length + 1];
                existedArray.CopyTo(newArray, 0);
                newArray[existedArray.Length] = history;
                return EncodeHistories(newArray);
            }
        }

        /// <summary>
        /// 编码历史页面
        /// </summary>
        /// <param name="histories"></param>
        /// <returns></returns>
        public static string EncodeHistories((string Src, string Title)[] histories)
        {
            ArgumentValidation.CheckNull(nameof(histories), histories);
            string[] array = new string[histories.Length];
            for(int i = 0; i < histories.Length; i++)
            {
                (string Src, string Title) history = histories[i];
                array[i] = Plain.Serialize(new string[] { history.Src, history.Title });
            }
            return Util.ZipBase64Url(Plain.Serialize(array));
        }

        /// <summary>
        /// 解码历史页面
        /// </summary>
        /// <param name="decoded"></param>
        /// <returns></returns>
        public static (string Src, string Title)[] DecodeHistories(string decoded)
        {
            ArgumentValidation.CheckEmpty(nameof(decoded), decoded);
            string[] array = Plain.DeserializeStringArray(Util.UnzipBase64Url(decoded));
            (string Src, string Title)[] results = new (string Src, string Title)[array.Length];
            for(int i = 0; i < array.Length; i++)
            {
                string[] srcTitle = Plain.DeserializeStringArray(array[i]);
                results[i] = (srcTitle[0], srcTitle[1]);
            }
            return results;
        }

        /// <summary>
        /// 组装页面级局部刷新响应首部的标题区（标题行 + 空行 + 正文，类似HTTP协议的头与正文分隔），返回null表示无需输出
        /// </summary>
        /// <param name="title">页面标题</param>
        /// <returns>标题区文本，无标题时为null</returns>
        public static string BuildPartialTitleLine(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return null;
            }

            // 标题区必须以单行呈现，所以把标题中可能存在的换行替换为空格
            string line = title.Replace(Formatter.CR_CHAR, ' ').Replace(Formatter.LF_CHAR, ' ').Trim();
            if (line.Length == 0)
            {
                return null;
            }

            return string.Concat(PARTIAL_TITLE_PREFIX, line, "\n\n");
        }
    }
}
