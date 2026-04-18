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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 毫秒时长业务元素，精确到毫秒，时间跨度大约24.8天
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("a8288203-b05d-4028-8b2a-f79e0a8e0c23")] //038228a85db028408b2af79e0a8e0c23
    public sealed class MillisecondSpanBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            TimeSpan timeSpan = new TimeSpan(0, 0, (int)value);
            if (timeSpan.Days > 0)
            {
                return Formatter.TimeSpan(timeSpan, TimeUnit.Day, 0);
            }
            else if (timeSpan.Hours > 0)
            {
                return Formatter.TimeSpan(timeSpan, TimeUnit.Hour, 0);
            }
            else if (timeSpan.Minutes > 0)
            {
                return Formatter.TimeSpan(timeSpan, TimeUnit.Minute, 0);
            }
            else if (timeSpan.Seconds > 0)
            {
                return Formatter.TimeSpan(timeSpan, TimeUnit.Second, 0);
            }
            else
            {
                return Formatter.TimeSpan(timeSpan, TimeUnit.Millisecond, 0);
            }
        }
    }
}
