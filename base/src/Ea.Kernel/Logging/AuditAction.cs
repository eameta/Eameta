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
    /// 审核日志的操作类型
    /// </summary>
    public enum AuditAction
    {
        /// <summary>
        /// 新增
        /// </summary>
        Create = 0,
        /// <summary>
        /// 修改
        /// </summary>
        Update = 1,
        /// <summary>
        /// 删除
        /// </summary>
        Delete = 2,
        /// <summary>
        /// 导入
        /// </summary>
        Import = 3,
        /// <summary>
        /// 导出
        /// </summary>
        Export = 4,
        /// <summary>
        /// 打印
        /// </summary>
        Print = 5,
        /// <summary>
        /// 登录
        /// </summary>
        Login = 6,
        /// <summary>
        /// 登出
        /// </summary>
        Logout = 7,
        /// <summary>
        /// AI/MCP 工具调用
        /// </summary>
        AiCall = 8,
        /// <summary>
        /// 通用数据接口调用
        /// </summary>
        ApiCall = 9,
        /// <summary>
        /// 查询
        /// </summary>
        Query = 10,
        /// <summary>
        /// 权限变更
        /// </summary>
        PermissionChange = 11,
        /// <summary>
        /// 其它
        /// </summary>
        Other = 12,
        /// <summary>
        /// 发布
        /// </summary>
        Publish = 13
    }
}
