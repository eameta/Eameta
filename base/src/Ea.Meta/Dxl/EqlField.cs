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

using Ea.Data;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// Api查询字段
    /// </summary>
    public sealed class EqlField
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Format
        {
            get;
            set;
        }

        /// <summary>
        /// 是否呈现为简单形式
        /// </summary>
        internal bool IsPlain
        {
            get { return String.IsNullOrEmpty(Format); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal object GetValue(IRunningContext runningContext, Edata data)
        {
            object value = data[Name];
            if (String.IsNullOrEmpty(Format) || value == null)
            {
                return value;
            }

            if (value is IFormattable)
            {
                return ((IFormattable)value).ToString(Format, CultureInfo.CurrentUICulture);
            }
            
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="rootJson"></param>
        /// <returns></returns>
        public static EqlField Parse(Kernel kernel, JsonDictionary rootJson)
        {
            EqlField eqlField = new EqlField();
            eqlField.Name = rootJson.GetValue<string>("Name");

            string format;
            if (rootJson.TryGetValue("Format", out format))
            {
                eqlField.Format = format;
            }

            return eqlField;
        }
    }
}
