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
    /// 数据全局修正者，修正数据存在的全局性错误，比如：树形数据根节点丢失，或登录账号表缺少默认登录账号
    /// </summary>
    public interface IDataGlobalCorrector
    {
        /// <summary>
        /// 对应的实体表名集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, string entityName);

        /// <summary>
        /// 执行修正
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        void Correct(IRunningContext runningContext, string entityName);
    }
}
