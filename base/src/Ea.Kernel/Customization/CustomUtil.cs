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
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    public static class CustomUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        public static bool TryGet<T>(IRunningContext runningContext, out T custom) where T: Custom, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICustomService>().TryGet(runningContext, null, out custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="relativePath"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        public static bool TryGet<T>(IRunningContext runningContext, string relativePath, out T custom) where T : Custom, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICustomService>().TryGet(runningContext, relativePath, out custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public static string Combine(string basePath, string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                return basePath;
            }
            return MetaUtil.Combine(basePath, relativePath);
        }
    }
}
