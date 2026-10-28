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
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Text;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ee8e9a03-f463-4ef3-a153-d58751a07b52")] //039a8eee63f4f34ea153d58751a07b52
    public sealed class Global : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = "Global";

        /// <summary>
        /// 表字符输入过滤器
        /// </summary>
        public Type EdataCharInputFilterType
        {
            get;
            set;
        } = typeof(VisibleClearlyCharFilter);

        /// <summary>
        /// 小数舍入方式（实体字段未单独设置舍入方式时采用本设置）
        /// </summary>
        public DecimalRounding DecimalRounding
        {
            get;
            set;
        }

        /// <summary>
        /// 支持的区域文化
        /// </summary>
        public string[] CultureNames
        {
            get;
            set;
        }

        /// <summary>
        /// 支持的区域文化
        /// </summary>
        [XmlIgnore]
        public IEnumerable<CultureInfo> Cultures
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            // 全局模型尽量不依赖任何模型
            if (CultureNames == null)
            {
                CultureNames = new string[] { CultureInfo.CurrentCulture.Name };
            }

            List<CultureInfo> cultureList = new List<CultureInfo>(CultureNames.Length);
            foreach(string cultureName in CultureNames)
            {
                CultureInfo cultureInfo = CultureInfo.GetCultureInfo(cultureName);
                cultureList.Add(cultureInfo);
            }
            Cultures = cultureList.Distinct();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }
    }
}
