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
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 枚举型Svg图标
    /// </summary>
    public sealed class EnumIcon: Icon
    {
        private readonly EnumIconKey key;
        private readonly string content;

        /// <summary>
        /// 内嵌Svg图标
        /// </summary>
        /// <param name="enumValue"></param>
        public EnumIcon(object enumValue)
        {
            key = new EnumIconKey(enumValue);
            Type enumType = enumValue.GetType();
            string resourceName = string.Concat(enumType.FullName, ".", enumValue, ".svg");
            using (Stream stream = enumType.Assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    content = new StreamReader(stream).ReadToEnd();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IconKey Key
        {
            get { return key; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Content
        {
            get { return content; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetHtml()
        {
            return Content;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(key.Value) ?? key.Value.ToString();
        }
    }
}
