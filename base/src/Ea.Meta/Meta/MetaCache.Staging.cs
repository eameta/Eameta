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
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据缓存（暂存部分：把未提交的修订内容叠加到缓存，使读取优先返回暂存版本）
    /// </summary>
    internal sealed partial class MetaCache
    {
        /// <summary>
        /// 应用一个暂存（修订中）元数据项
        /// </summary>
        /// <param name="item"></param>
        internal void ApplyStaging(MetaItem item)
        {
            if (item == null || String.IsNullOrEmpty(item.Path))
            {
                return;
            }

            string[] keys = MetaUtil.Split(item.Path);
            KeyTree<string, MetaCacheNode> target;
            if (!root.TryGet(keys, out target))
            {
                // 正式区中不存在该路径（暂存新增场景），需要先建立节点（含中间目录节点）
                root.Add(null, keys);
                if (!root.TryGet(keys, out target))
                {
                    return;
                }
            }

            if (item.Lcid != 0)
            {
                // 资源项的暂存内容不能叠加到数据项节点：MetaCache 的节点按路径唯一，
                // 资源内容（<root>）会覆盖同路径的数据项内容，导致按数据项类型反序列化失败。
                // 资源项暂存由提交/资源读取路径处理，这里只登记文化区域。
                if (target.Value != null && !target.Value.Cultures.Contains(item.Lcid))
                {
                    target.Value.Cultures.Add(item.Lcid);
                }
                return;
            }

            if (target.Value == null)
            {
                // 纯目录节点转为元数据项节点（正式版本信息为空）
                target.Value = new MetaCacheNode(item.Id, item.Path, item.Lcid, null, false, 0, 0);
            }

            target.Value.ApplyStaging(item.Lcid, item.TransactionId, item.BaseVersion, item.Version, item.Content, item.ContentType, item.StagingOperation == MetaStagingOperation.Delete);
        }

        /// <summary>
        /// 清除指定路径的暂存内容
        /// </summary>
        /// <param name="path"></param>
        internal void ClearStaging(string path)
        {
            if (String.IsNullOrEmpty(path))
            {
                return;
            }

            KeyTree<string, MetaCacheNode> target;
            if (root.TryGet(MetaUtil.Split(path), out target) && target.Value != null)
            {
                target.Value.ClearStaging();
            }
        }
    }
}
