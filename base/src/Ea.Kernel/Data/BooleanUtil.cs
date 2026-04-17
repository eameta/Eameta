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
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 布尔值工具
    /// </summary>
    public static class BooleanUtil
    {
        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="meaning"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetDisplayName(Kernel kernel, BooleanMeaning meaning, bool value)
        {
            return kernel.Resource.GetEnumRes(meaning, value ? Plain.TRUE_LITERAL : Plain.FALSE_LITERAL);
        }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="propertyName"></param>
        /// <param name="value"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string GetDisplayName<T>(Kernel kernel, string propertyName, bool value)
        {
            return kernel.Resource.GetPropertyRes(typeof(T), propertyName, value ? Plain.TRUE_LITERAL : Plain.FALSE_LITERAL);
        }
    }
}
