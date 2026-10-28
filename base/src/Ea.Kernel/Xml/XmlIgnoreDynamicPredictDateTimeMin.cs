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

using Ea.Data.Primitive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 动态是根据实例值做出判断
    /// </summary>
    public sealed class XmlIgnoreDynamicPredictDateTimeMin : IXmlIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="instance"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        bool IXmlIgnoreDynamicPredict.Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue)
        {
            return (DateTime) propertyValue <= DateTimeType.Default.MinValue;
        }
    }
}
