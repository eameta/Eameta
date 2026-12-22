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
using System.IO;
using System.Text;
using Ea.Data;
using Ea.Security;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed partial class MetaCache
    {
        private readonly MetaStoreType storeType;
        private readonly KeyTree<string, MetaCacheNode> root = new KeyTree<string, MetaCacheNode>(String.Empty);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="storeType"></param>
        /// <param name="ContentCache"></param>
        public MetaCache(Kernel kernel, MetaStoreType storeType, MetaItemContentCache contentCache)
        {
            this.storeType = storeType;
            ContentCache = contentCache;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaItemContentCache ContentCache
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        public MetaCache Initialize(IEnumerable<MetaItem> items)
        {
#if DEBUG
            Debug.AssertIsNotNull(items);
#endif

            foreach (MetaItem item in items)
            {
                string[] keys = MetaUtil.Split(item.Path);
                if (item.Lcid == 0)
                {
                    root.Add(new MetaCacheNode(item.Id, item.Path, item.Lcid, item.Hash, false, item.Length, item.Version), keys);
                }
                else
                {
                    KeyTree<string, MetaCacheNode> treeNode;
                    if (root.TryGet(keys, out treeNode))
                    {
                        treeNode.Value.Cultures.Add(item.Lcid);
                    }
                }
            }

            // 深度优先递归计算出节点Hash值（即包括了自身Hash和下级节点Hash值的节点Hash）
            RecursiveCalculateFullHash(root);

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        private static string GetPath(KeyTree<string, MetaCacheNode> current)
        {
            if (current.Parent == null)
            {
                return current.Key;
            }

            string parentPath = GetPath(current.Parent);
            return String.IsNullOrEmpty(parentPath) ? current.Key : MetaUtil.Combine(parentPath, current.Key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        private static string RecursiveCalculateFullHash(KeyTree<string, MetaCacheNode> current)
        {
            MetaCacheNode node = current.Value;

            // 确保缓存节点已生成
            if (node == null)
            {
                node = new MetaCacheNode(Comb.Empty, GetPath(current), 0, String.Empty, true, 0, 0);
                current.Value = node;
            }

            if (node.NodeHash != null)
            {
                // 已经计算了完全Hash值时，直接返回该值
                return node.NodeHash;
            }

            if (current.Children.Count == 0)
            {
                // 没有下级节点时，Hash就是节点Hash值
                node.NodeHash = node.Hash;
                return node.NodeHash;
            }

            // 获取所有下级节点的节点Hash，与自身的Hash一起计算出节点Hash
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(node.Hash);
            int childItemCount = 0;
            foreach (KeyTree<string, MetaCacheNode> child in current.Children)
            {
                builder.AppendLine(RecursiveCalculateFullHash(child));
                if (child.Value == null || !child.Value.IsDirectory)
                {
                    childItemCount++;
                }
            }
            node.NodeHash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
            node.ChildItemCount = childItemCount;
            return node.NodeHash;
        }

        /// <summary>
        /// 获取所有元数据节点（排除没有内容的纯目录节点）
        /// </summary>
        /// <returns></returns>
        public int GetTotal()
        {
            return root.Children.GetTotal(delegate(KeyTree<string, MetaCacheNode> treeNode) { return treeNode.Value != null && !treeNode.Value.IsDirectory; });
        }

        #region 获取符合条件的所有元数据项，并支持分页

        /// <summary>
        /// 获取符合条件的所有元数据项，并支持分页
        /// </summary>
        /// <param name="path"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="searchDepth"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="batchLoader"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAll(string path, bool excludeSelf, MetaSearchDepth searchDepth, ref PagingInfo pagingInfo, Action<IEnumerable<MetaItem>> batchLoader)
        {
            List<MetaItem> results = new List<MetaItem>();

            KeyTree<string, MetaCacheNode> currentRoot;
            if (String.IsNullOrEmpty(path))
            {
                // 路径为空时表示查询全部元数据，所以直接从根开始加载
                currentRoot = root;
                excludeSelf = true;
            }
            else
            {
                if (!root.TryGet(MetaUtil.Split(path), out currentRoot))
                {
                    // 找不到指定路径的节点时，直接返回空集合
                    return results;
                }
            }

            // 从元数据缓存中获取

            // 处理仅搜索自身的情况
            if (searchDepth == MetaSearchDepth.Self)
            {
                if (excludeSelf)
                {
                    // 排除自身且搜索深度仅为自身时，直接返回空集合
                    return results;
                }

                // 加入当前节点
                if (IsMetaItem(currentRoot))
                {
                    MetaItem metaItem = currentRoot.Value.CreateItem(storeType);
                    results.Add(TryWithContent(metaItem));
                    if (pagingInfo != null)
                    {
                        pagingInfo = pagingInfo.SetItemCount(results.Count);
                    }
                }
            }
            else
            {
                // 计算起始和结束记录的索引数
                int start, end;
                if (pagingInfo != null)
                {
                    start = pagingInfo.FirstItemIndex;
                    end = start + pagingInfo.Size - 1;
                }
                else
                {
                    start = 0;
                    end = Int32.MaxValue;
                }

                if (searchDepth == MetaSearchDepth.Children)
                {
                    int index = -1;
                    bool isRequireItemCount = (pagingInfo != null) && pagingInfo.IsInquiringItemCount;

                    // 特别处理当前根节点
                    if (!excludeSelf && IsMetaItem(currentRoot))
                    {
                        index++;
                        if (index >= start && index <= end)
                        {
                            MetaItem metaItem = currentRoot.Value.CreateItem(storeType);
                            results.Add(TryWithContent(metaItem));
                        }
                    }

                    foreach (KeyTree<string, MetaCacheNode> node in currentRoot.Children)
                    {
                        if (IsDirectory(node))
                        {
                            // 跳过目录节点，或处理排除自身的情况
                            continue;
                        }

                        index++;
                        if (index < start)
                        {
                            // 未达到起始位置
                            continue;
                        }

                        if (index > end)
                        {
                            // 超过结束位置
                            if (isRequireItemCount)
                            {
                                continue;
                            }

                            break;
                        }

                        MetaItem metaItem = node.Value.CreateItem(storeType);
                        results.Add(TryWithContent(metaItem));
                    }

                    if (isRequireItemCount)
                    {
                        pagingInfo = pagingInfo.SetItemCount(index);
                    }
                }
                else
                {
                    // 处理自身及下级的情况
                    int index = -1;
                    bool isRequireItemCount = (pagingInfo != null) && pagingInfo.IsInquiringItemCount;

                    foreach (KeyTree<string, MetaCacheNode> node in currentRoot)
                    {
                        if (IsDirectory(node) || (excludeSelf && node == currentRoot))
                        {
                            // 跳过纯目录节点，或处理排除自身的情况
                            continue;
                        }

                        index++;
                        if (index < start)
                        {
                            // 未达到起始位置
                            continue;
                        }

                        if (index > end)
                        {
                            // 超过结束位置
                            if (isRequireItemCount)
                            {
                                continue;
                            }

                            break;
                        }

                        results.Add(TryWithContent(node.Value.CreateItem(storeType)));
                    }

                    if (isRequireItemCount)
                    {
                        pagingInfo = pagingInfo.SetItemCount(index + 1);
                    }
                }
            }

            // 无需加载内容
            if (batchLoader != null && results.Count > 0)
            {
                batchLoader(results);
                return results;
            }

            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public MetaItem Get(string path)
        {
            KeyTree<string, MetaCacheNode> target;
            if (root.TryGet(MetaUtil.Split(path), out target))
            {
                if (IsMetaItem(target))
                {
                    return TryWithContent(target.Value.CreateItem(storeType));
                }
            }
            return null;
        }

        /// <summary>
        /// 尝试加载内容
        /// </summary>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        private MetaItem TryWithContent(MetaItem metaItem)
        {
            if (metaItem.IsStaging)
            {
                // 暂存（修订中）内容不进入正式区的内容缓存（.db），直接使用暂存内容
                return metaItem;
            }

            if (ContentCache != null && ContentCache.TryGet(metaItem.Path, metaItem.Lcid, metaItem.Version, out string content))
            {
                metaItem.SetContent(content, false);
            }
            return metaItem;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <returns></returns>
        public bool Contains(string path, MetaSearchDepth searchDepth, bool excludeSelf)
        {
            KeyTree<string, MetaCacheNode> target;
            if (!root.TryGet(MetaUtil.Split(path), out target))
            {
                return false;
            }

            if (!excludeSelf && !target.Value.IsDirectory)
            {
                return true;
            }

            switch (searchDepth)
            {
                case MetaSearchDepth.Children:
                    return target.Value.ChildItemCount > 0;

                case MetaSearchDepth.Descendant:
                    return target.Children.Count > 0;

                default:
                    throw new NotSupportedException(searchDepth.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string GetFullHash(string path)
        {
            KeyTree<string, MetaCacheNode> target;
            if (root.TryGet(MetaUtil.Split(path), out target))
            {
                return target.Value.NodeHash;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="version"></param>
        public void Refresh(MetaItem metaItem, long version)
        {
            KeyTree<string, MetaCacheNode> target;
            if (!root.TryGet(MetaUtil.Split(metaItem.Path), out target))
            {
                return;
            }

            ContentCache?.Save(metaItem.Path, metaItem.Lcid, metaItem.Content, metaItem.Version);

            if (metaItem.Lcid == 0)
            {
                target.Value.Hash = metaItem.Hash;
                target.Value.Length = metaItem.Length;
                target.Value.Version = version;
                RecursiveRecalculateFullHash(target);
            }
            else
            {
                if (!target.Value.Cultures.Contains(metaItem.Lcid))
                {
                    target.Value.Cultures.Add(metaItem.Lcid);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        private static void RecursiveRecalculateFullHash(KeyTree<string, MetaCacheNode> current)
        {
            if (current.Children.Count > 0)
            {
                // 获取所有下级节点的节点Hash，与自身的Hash一起计算出节点Hash
                StringBuilder builder = new StringBuilder();
                builder.AppendLine(current.Value.Hash);
                foreach (KeyTree<string, MetaCacheNode> child in current.Children)
                {
                    builder.AppendLine(child.Value.NodeHash);
                }
                current.Value.NodeHash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
            }
            else
            {
                current.Value.NodeHash = current.Value.Hash;
            }

            if (current.Parent != null)
            {
                RecursiveRecalculateFullHash(current.Parent);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        public List<string> GetNextLevels(string current)
        {
            string[] names = String.IsNullOrEmpty(current) ? CUtil.EmptyStrings : MetaUtil.Split(current);
            List<string> results = new List<string>();
            KeyTree<string, MetaCacheNode> target;
            if (!root.TryGet(names, out target))
            {
                return results;
            }
            foreach (KeyTree<string, MetaCacheNode> child in target.Children)
            {
                results.Add(child.Value.Path);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetMaxVersion()
        {
            long version = 0L;
            foreach (KeyTree<string, MetaCacheNode> treeNode in root)
            {
                if (treeNode.Value != null && version < treeNode.Value.Version)
                {
                    version = treeNode.Value.Version;
                }
            }
            return version;
        }

        /// <summary>
        /// 是否是目录节点
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private static bool IsDirectory(KeyTree<string, MetaCacheNode> node)
        {
            return node.Value == null || node.Value.IsDirectory;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private static bool IsMetaItem(KeyTree<string, MetaCacheNode> node)
        {
            return node.Value != null && !node.Value.IsDirectory;
        }
    }
}