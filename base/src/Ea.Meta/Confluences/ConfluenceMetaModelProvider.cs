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
using Ea.Meta;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合定义的主元模型提供器。
    /// 没有它，MetaModelManager 无法按路径（Data\Confluence\{目标表}）解析汇合定义，
    /// 设计期打开数据源页面会报"找不到主元模型对应的提供器"。
    /// 无需注册：内核通过 Extension 扫描 <see cref="IPrimaryMetaModelProvider"/> 的实现。
    /// </summary>
    internal sealed class ConfluenceMetaModelProvider : AbstractPrimaryMetaModelProvider<Confluence>
    {
        /// <summary>
        /// 
        /// </summary>
        public ConfluenceMetaModelProvider()
            // 路径形如 Data\Confluence\{目标表}：根 Data\Confluence 之后还有 1 段
            : base(Confluence.DEFINITION_ROOT, true, MetaSearchDepth.Children, 3)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IConfluenceService); }
        }
    }
}
