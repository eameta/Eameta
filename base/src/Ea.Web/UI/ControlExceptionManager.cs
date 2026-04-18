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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件异常管理器
    /// </summary>
    public sealed class ControlExceptionManager
    {
        private readonly Dictionary<string, List<ControlExceptionWrapper>> clientIdDictionary = new Dictionary<string, List<ControlExceptionWrapper>>();
        private readonly List<ControlExceptionWrapper> list = new List<ControlExceptionWrapper>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <param name="exception"></param>
        internal void Register(Control control, Exception exception)
        {
#if DEBUG
            Debug.AssertIsNotNull(control);
            Debug.AssertIsNotNull(exception);
#endif

            string controlId = control.ClientId;
            List<ControlExceptionWrapper> exceptions;
            if (!clientIdDictionary.TryGetValue(controlId, out exceptions))
            {
                clientIdDictionary.Add(controlId, exceptions = new List<ControlExceptionWrapper>());
            }

            ControlExceptionWrapper controlExceptionWrapper = new ControlExceptionWrapper(control, exception);
            exceptions.Add(controlExceptionWrapper);
            list.Add(controlExceptionWrapper);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<ControlExceptionWrapper> GetAll()
        {
            return list.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> ClientIds
        {
            get { return clientIdDictionary.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public IList<ControlExceptionWrapper> GetExceptions(string clientId)
        {
            ArgumentValidation.CheckNull(nameof(clientId), clientId);
            List<ControlExceptionWrapper> exceptions;
            return clientIdDictionary.TryGetValue(clientId, out exceptions) ? exceptions.AsReadOnly() : new List<ControlExceptionWrapper>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void Render(HtmlWriter writer)
        {
            if (Count == 0)
            {
                return;
            }

            // 异常角标
            writer.AddAttribute(HtmlAttribute.Class, "subscript");
            writer.AddStyleAttribute(HtmlStyle.Cursor, "pointer");
            writer.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder("Ea.alert(").String(GetPlain()).Append(")").ToString());
            writer.RenderBeginTag(HtmlTag.Div);
            writer.Write("异常");
            // div
            writer.RenderEndTag();
        }

        /// <summary>
        /// 获取纯文本形式的异常信息
        /// </summary>
        /// <returns></returns>
        public string GetPlain()
        {
            StringBuilder builder = new StringBuilder();
            foreach (KeyValuePair<string, List<ControlExceptionWrapper>> pair in clientIdDictionary)
            {
                int exceptionCount = pair.Value.Count;
                if (exceptionCount == 0)
                {
                    continue;
                }
                Type controlType = pair.Value[0].Control.GetType();

                builder.AppendLine();
                builder.AppendLine(String.Format("Control has {0} {1} (ClientId = {2}, Type = {3}).", exceptionCount, (exceptionCount > 1 ? "errors" : "error"), pair.Key, controlType.FullName));
                builder.AppendLine("----------------------------------------");
                int counter = 0;
                foreach (ControlExceptionWrapper exception in pair.Value)
                {
                    builder.AppendLine(String.Format("# {0}", ++counter)).AppendLine();
                    builder.AppendLine(EaException.MessageAndStack(exception.Exception));
                }
            }
            return builder.ToString();
        }
    }
}
