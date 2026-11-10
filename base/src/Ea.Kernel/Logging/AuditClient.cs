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
    /// 审核日志的客户端类型
    /// </summary>
    public enum AuditClient
    {
        /// <summary>
        /// 网页
        /// </summary>
        Web = 0,
        /// <summary>
        /// OAuth
        /// </summary>
        OAuth = 1,
        /// <summary>
        /// MCP
        /// </summary>
        Mcp = 2,
        /// <summary>
        /// 后台任务
        /// </summary>
        Job = 3,
        /// <summary>
        /// 通用 API
        /// </summary>
        Api = 4,
        /// <summary>
        /// 其它
        /// </summary>
        Other = 5
    }
}
