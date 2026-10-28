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

using Ea.Data.Command;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class BentityTreeUtil
    {
        /// <summary>
        /// 重算树形码（适用于无筛选项的树形表）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        public static void RecalculateTreecode(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            EntityTree entityTree = bentity.Entity.Tree;
            if (entityTree == null || entityTree.FilterSicite != null)
            {
                throw new NotSupportedException("仅支持无筛选项的树形表重算树形码。");
            }

            EdataForest forest = runningContext.Actuator<IDao>().CreateTree(entityName).Forest();
            if (forest.Tree == null)
            {
                // 无任何数据
                return;
            }

            string firstTreecodeSection = new string(TextSequence.Char36.TemplateZero, entityTree.TreecodeSectionSize);
            forest.Tree.Value[entityTree.TreecodeFieldName] = firstTreecodeSection;
            CalculateNode(entityTree, firstTreecodeSection, forest.Tree);

            runningContext.Transact($"修正树形数据：{entityName}。", trc =>
            {
                foreach (Tree<Edata> treeNode in forest.Tree)
                {
                    EdataModifyCommand.Execute(trc, treeNode.Value);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityTree"></param>
        /// <param name="firstTreecodeSection"></param>
        /// <param name="treeNode"></param>
        private static void CalculateNode(EntityTree entityTree, string firstTreecodeSection, Tree<Edata> treeNode)
        {
            Edata data = treeNode.Value;
            data[entityTree.ChildCountFieldName] = treeNode.Children.Count;

            string childTreecode = data.GetString(entityTree.TreecodeFieldName) + firstTreecodeSection;
            foreach (Tree<Edata> childNode in treeNode.Children)
            {
                Edata child = childNode.Value;
                child[entityTree.TreecodeFieldName] = childTreecode;
                child[entityTree.LevelFieldName] = childTreecode.Length / entityTree.TreecodeSectionSize;
                CalculateNode(entityTree, firstTreecodeSection, childNode);
                childTreecode = TextSequence.Char36.Next(childTreecode);
            }
        }

        #region 重算有筛选项的树形码

        /// <summary>
        /// 重算有筛选项的树形码
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        public static void RecalculateTreecode(IRunningContext runningContext, Edata root)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(root), root);

            Bentity bentity = runningContext.Service<IBentityService>().Get(root.EntityName);
            EntityTree entityTree = bentity.Entity.Tree;
            if (entityTree == null || entityTree.FilterSicite == null || !root.GetComb(entityTree.ParentSicite.LocalIdFieldName).IsEmpty)
            {
                throw new NotSupportedException("仅支持有筛选项的树形根数据重算树形码。");
            }

            EdataTree tree = LoadTree(runningContext.Actuator<IDao>(), entityTree, root);
            // 根节点为新数据时，这是一个虚拟根节点
            string rootTreecode = tree.Value.Status == DataStatus.New ? string.Empty : entityTree.BuildTreecodeFirstSection();
            tree.Value[entityTree.TreecodeFieldName] = rootTreecode;
            tree.Value[entityTree.LevelFieldName] = rootTreecode.Length / entityTree.TreecodeSectionSize;
            CalculateChildrenNode(entityTree, tree);
            runningContext.Transact($"修正树形数据：{bentity.EntityName}。", trc =>
            {
                foreach (Tree<Edata> treeNode in tree)
                {
                    Edata data = treeNode.Value;
                    if (data.Status != DataStatus.Existing || !data.IsUpdated())
                    {
                        continue;
                    }
                    EdataModifyCommand.Execute(trc, data);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityTree"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private static EdataTree LoadTree(IDao dao, EntityTree entityTree, Edata root)
        {
            List<Edata> all = dao.CreateCriteria(entityTree.Parent.Name)
                .Add(entityTree.FilterSicite.LocalIdField.BuildEq(root))
                .AddOrder(Order.Asc(entityTree.TreecodeFieldName))
                .List();
            return new EdataForest(entityTree.Parent, all).Tree;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityTree"></param>
        /// <param name="treeNode"></param>
        private static void CalculateChildrenNode(EntityTree entityTree, Tree<Edata> treeNode)
        {
            Edata data = treeNode.Value;
            data[entityTree.ChildCountFieldName] = treeNode.Children.Count;
            if (treeNode.Children.Count == 0)
            {
                return;
            }

            string parentTreecode = treeNode.Value.GetString(entityTree.TreecodeFieldName);
            string childTreecode = parentTreecode + entityTree.BuildTreecodeFirstSection();
            foreach (Tree<Edata> childNode in treeNode.Children)
            {
                Edata child = childNode.Value;
                child[entityTree.TreecodeFieldName] = childTreecode;
                child[entityTree.LevelFieldName] = childTreecode.Length / entityTree.TreecodeSectionSize;
                CalculateChildrenNode(entityTree, childNode);
                childTreecode = TextSequence.Char36.Next(childTreecode);
            }
        }

        #endregion
    }
}
