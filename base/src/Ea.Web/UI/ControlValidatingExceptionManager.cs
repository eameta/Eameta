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

using Ea.Data.Validating;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件验证异常管理器
    /// </summary>
    public sealed class ControlValidatingExceptionManager
    {
        private readonly Dictionary<string, List<ValidatingException>> keyExceptions = new Dictionary<string, List<ValidatingException>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="validatingException"></param>
        public void Register(ValidatingException validatingException)
        {
            ArgumentValidation.CheckNull(nameof(validatingException), validatingException);
            if (String.IsNullOrEmpty(validatingException.Key))
            {
                return;
            }
            CUtil.EnsureList<string, ValidatingException>(keyExceptions, validatingException.Key).Add(validatingException);
        }

        /// <summary>
        /// 尝试获取指定类型的验证异常，有多个时只取第一个
        /// </summary>
        /// <param name="key"></param>
        /// <param name="validatingException"></param>
        /// <returns></returns>
        public bool TryGet<T>(string key, out T validatingException) where T: ValidatingException
        {
            List<ValidatingException> excpetions;
            if (keyExceptions.TryGetValue(key, out excpetions))
            {
                validatingException = (T)excpetions[0];
                return true;
            }

            validatingException = null;
            return false;
        }
    }
}
