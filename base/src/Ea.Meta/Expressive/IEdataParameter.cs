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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 与实体相关的数据参数接口
    /// </summary>
    public interface IEdataParameter: IParameter
    {
        /// <summary>
        /// 获取参数可能涉及的所有实体名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <returns></returns>
        IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator);

        /// <summary>
        /// 是否匹配
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName);
    }
}
