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
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据项规格封装，用于将众多派生类封装为基类，便于统一获取的情况
    /// </summary>
    public sealed class DataItemSpec
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        public DataItemSpec(Type type, object spec)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(spec), spec);
            Type = type;
            Spec = spec;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Spec
        {
            get;
            private set;
        }
    }
}
