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
using System.Globalization;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EdataForest
    {
        private readonly string entityName;
        private readonly int entitySn;
        private readonly EdataTree tree;
        private readonly IList<EdataTree> trees;
        private readonly Dictionary<Comb, EdataTree> dictionary;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="list"></param>
        public EdataForest(Entity entity, ICollection<Edata> list)
        {
            ArgumentValidation.CheckNull(nameof(entity), entity);
            ArgumentValidation.CheckNull(nameof(list), list);

            entityName = entity.Name;
            entitySn = entity.Sn;

            dictionary = new Dictionary<Comb, EdataTree>();
            Dictionary<Comb, EdataTree> builds = new ();
            EdataTree[] buffer = new EdataTree[list.Count];
            int index = 0;
            foreach (Edata data in list)
            {
                EdataTree node = new (data);
                dictionary.Add(data.Id, node);
                builds.Add(data.Id, node);
                buffer[index++] = node;
            }

            int bufferSize = buffer.Length;
            for (int i = 0; i < buffer.Length; i++)
            {
                bufferSize = Merge(builds, buffer, bufferSize);
                if (bufferSize <= 1)
                {
                    break;
                }
            }

            if (bufferSize == 1)
            {
                tree = buffer[0];
                trees = new List<EdataTree>(1) { buffer[0] }.AsReadOnly();
            }
            else if (bufferSize > 1)
            {
                List<EdataTree> bufferList = new (bufferSize);
                for (int i = 0; i < bufferSize; i++)
                {
                    bufferList.Add(buffer[i]);
                }
                bufferList.Sort(delegate(EdataTree tree1, EdataTree tree2)
                                         {
                                             return string.Compare(tree1.Value.GetString(entity.Tree.TreecodeFieldName),
                                                                          tree2.Value.GetString(entity.Tree.TreecodeFieldName),
                                                                          false,
                                                                          CultureInfo.CurrentCulture);
                                         });
                trees = bufferList.AsReadOnly();

                // 增加一个空白节点作为根节点
                tree = new (new Edata(buffer[0].Value.Entity));
                foreach(EdataTree node in bufferList)
                {
                    tree.Children.Add(node);
                }
            }
            else
            {
                tree = null;
                trees = new List<EdataTree>().AsReadOnly();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builds"></param>
        /// <param name="buffer"></param>
        /// <param name="bufferSize"></param>
        private static int Merge(IDictionary<Comb, EdataTree> builds, EdataTree[] buffer, int bufferSize)
        {
            int currentBufferSize = bufferSize;
            for (int i = 0; i < bufferSize; i++)
            {
                EdataTree node = buffer[i];
                Edata data = node.Value;
                Comb parentId = data.GetComb(data.Entity.Tree.ParentSicite.LocalIdField);
                if (parentId == Comb.Empty)
                {
                    continue;
                }

                EdataTree parentNode;
                if (builds.TryGetValue(parentId, out parentNode))
                {
                    parentNode.Children.Add(node);
                    buffer[i] = null;
                    currentBufferSize--;
                }
            }

            // 收缩Buffer，去掉空成员
            int position = 0;
            for (int i = 0; i < bufferSize; i++)
            {
                EdataTree current = buffer[i];
                if (current == null)
                {
                    continue;
                }

                if (i != position)
                {
                    buffer[position] = current;
                }
                position++;
            }

            return currentBufferSize;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
        }

        /// <summary>
        /// 单独的树节点
        /// </summary>
        public EdataTree Tree
        {
            get { return tree; }
        }

        /// <summary>
        /// 多树节点
        /// </summary>
        public IList<EdataTree> Trees
        {
            get { return trees; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public EdataTree Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out EdataTree treeNode)
        {
            return dictionary.TryGetValue(id, out treeNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Edata> ToAllEdata()
        {
            List<Edata> list = new List<Edata>(dictionary.Count);
            foreach(EdataTree tree in dictionary.Values)
            {
                list.Add(tree.Value);
            }
            return list;
        }
    }
}