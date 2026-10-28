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

using Ea.Json;
using Ea.Net;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Api
{
    /// <summary>
    /// API返回值基类
    /// </summary>
    public abstract class ApiReturn<T>: ApiReturn
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual T Data
        {
            get;
            set;
        }
    }

    /// <summary>
    /// API返回值基类
    /// </summary>
    public abstract class ApiReturn
    {
        /// <summary>
        /// 错误主键
        /// </summary>
        public Comb ErrId
        {
            get;
            set;
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        [XmlIgnoreValue("")]
        public string ErrMsg
        {
            get;
            set;
        }

        /// <summary>
        /// 错误详情
        /// </summary>
        [XmlIgnoreValue("")]
        public string ErrDetail
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TR"></typeparam>
        /// <typeparam name="TD"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static TR Create<TR, TD>(TD data) where TR: ApiReturn<TD>, new()
        {
            TR apiReturn = new TR();
            apiReturn.Data = data;
            return apiReturn;
        }

        /// <summary>
        /// 在不依赖Kernel情况下构建一个异常信息返回
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string BuildJsonErrorWithoutKenerl(Exception ex)
        {
            JsonObject root = new JsonObject();
            root.AddValue(nameof(ErrMsg), ex.Message);
            Comb exceptionId;
            if (Util.TryGetTypeFixedId(ex.GetType(), out exceptionId))
            {
                root.AddValue(nameof(ErrId), exceptionId.ToString());
            }
            return root.ToJsonString();
        }

        /// <summary>
        /// 构建一个异常信息返回
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static JsonObject BuildJsonError(string msg)
        {
            JsonObject root = new JsonObject();
            root.AddValue(nameof(ErrMsg), msg);
            return root;
        }

        /// <summary>
        /// 在不依赖Kernel情况下构建一个异常信息返回
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string BuildHtmlErrorWithoutKenerl(Exception ex)
        {
            StringBuilder builder = new StringBuilder().AppendLine("<!DOCTYPE html>");
            builder.Append("<html><head><title>")
                .Append(HttpUtil.HtmlEncode(ex.Message))
                .Append("</title></head><body>");

            // ErrMsg
            builder.Append("<p>").Append("异常描述：").Append(HttpUtil.HtmlEncode(ex.Message)).AppendLine("</p>");

            // ErrId
            Comb exceptionId;
            if (Util.TryGetTypeFixedId(ex.GetType(), out exceptionId))
            {
                builder.Append("<p>").Append("异常标识：").Append(exceptionId).AppendLine("</p>");
            }

            builder.Append("</body></html>");

            return builder.ToString();
        }

        /// <summary>
        /// 构建一个异常信息返回
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static string BuildHtmlError(string msg)
        {
            StringBuilder builder = new StringBuilder().AppendLine("<!DOCTYPE html>");
            builder.Append("<html><head><title>")
                .Append(HttpUtil.HtmlEncode(msg))
                .Append("</title></head><body>");

            // ErrMsg
            builder.Append("<p>").Append("异常描述：").Append(HttpUtil.HtmlEncode(msg)).AppendLine("</p>");

            builder.Append("</body></html>");

            return builder.ToString();
        }
    }
}
