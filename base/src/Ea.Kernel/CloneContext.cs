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
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CloneContext
    {
        private readonly Hashtable dictionary = new Hashtable();

        /// <summary>
        /// 注册已克隆对象
        /// </summary>
        /// <param name="original"></param>
        public void Register( object original )
        {
            ArgumentValidation.CheckNull( "original", original );
            dictionary[original] = original;
        }

        /// <summary>
        /// 尝试获取已注册的克隆对象，避免重复克隆
        /// </summary>
        /// <param name="original"></param>
        /// <param name="clone"></param>
        /// <returns></returns>
        public bool TryGet( object original, out object clone )
        {
            ArgumentValidation.CheckNull( "original", original );
            clone = dictionary[original];
            return clone != null;
        }
    }
}
