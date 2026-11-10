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

namespace Ea.Logging
{
    /// <summary>
    /// 审核日志的类别
    /// </summary>
    public enum AuditCategory
    {
        /// <summary>
        /// 数据变更（增删改、导入、导出、打印）
        /// </summary>
        Data = 0,
        /// <summary>
        /// 登录
        /// </summary>
        Login = 1,
        /// <summary>
        /// 登出
        /// </summary>
        Logout = 2,
        /// <summary>
        /// AI/MCP 工具调用
        /// </summary>
        AiCall = 3,
        /// <summary>
        /// 通用数据接口调用
        /// </summary>
        ApiCall = 4,
        /// <summary>
        /// 权限变更
        /// </summary>
        Permission = 5,
        /// <summary>
        /// 其它
        /// </summary>
        Other = 6
    }
}
