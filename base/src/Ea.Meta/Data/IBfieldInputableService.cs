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
    /// 字段可输入属性服务，收集影响字段可输入的属性的各种因素，快速判断。
    /// 注意区别可输入和可编辑，可编辑时指是否允许用户进行对字段内容进行编辑，受用户权限、表单内容等影响
    /// </summary>
    public interface IBfieldInputableService: IService
    {
        /// <summary>
        /// 字段是否可输入
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        bool GetIsInputable(Bfield bfield);
    }
}
