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

using Ea.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 客制化提供器
    /// </summary>
    public abstract class CustomProvider<T>: CustomProvider where T : Custom
    {
        /// <summary>
        /// 客制化提供器
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="itemRange"></param>
        protected CustomProvider(string basePath, CustomItemRange itemRange)
        {
            BasePath = basePath;
            ItemRange = itemRange;
        }

        /// <summary>
        /// 客制化类型
        /// </summary>
        public override Type Type
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 基础路径
        /// </summary>
        public override string BasePath
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override CustomItemRange ItemRange
        {
            get;
        }
    }

    /// <summary>
    /// 客制化提供器
    /// </summary>
    public abstract class CustomProvider
    {
        /// <summary>
        /// 客制化类型
        /// </summary>
        public abstract Type Type { get; }

        /// <summary>
        /// 基础路径
        /// </summary>
        public abstract string BasePath { get; }

        /// <summary>
        /// 客制化项范围
        /// </summary>
        public abstract CustomItemRange ItemRange { get; }
    }
}
