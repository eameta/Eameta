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

namespace Ea.Web.Data
{
    /// <summary>
    /// 引用表下拉选项的分页参数（集中配置，便于统一调整）
    /// </summary>
    internal static class IdTokenPaging
    {
        /// <summary>
        /// 每页返回的数据条数
        /// </summary>
        public const int PageSize = 10;

        /// <summary>
        /// 查询时多取一条，用于判断是否存在下一页
        /// </summary>
        public const int PageProbe = PageSize + 1;

        /// <summary>
        /// 选项模版解压后的最大字节数（防止压缩炸弹）
        /// </summary>
        public const int ItemTemplateMaxSize = 64 * 1024;
    }
}
