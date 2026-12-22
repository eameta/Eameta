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

using System.Collections.Generic;

namespace Ea.Data.Checking
{
    /// <summary>
    /// 数据检查要求提供器（联动模型或扩展模型实现本接口后，向数据命令提供检查要求）
    /// </summary>
    public interface IDataCheckRequirementProvider
    {
        /// <summary>
        /// 获取全部实体的数据检查要求
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<DataCheckRequirement> GetAll(IRunningContext runningContext);
    }
}
