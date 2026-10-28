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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class TreeUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static int Count(ITree treeNode)
        {
            ArgumentValidation.CheckNull(nameof(treeNode), treeNode);
            int counter = 0;
            RecursiveCountImpl(treeNode, ref counter);
            return counter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <param name="counter"></param>
        /// <returns></returns>
        private static void RecursiveCountImpl(ITree treeNode, ref int counter)
        {
            counter++;
            foreach(ITree child in treeNode.Children)
            {
                RecursiveCountImpl(child, ref counter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static ITree GetNextSibling(ITree treeNode)
        {
            if (treeNode == null)
            {
                return null;
            }

            int index = treeNode.GetIndex();
            if (index < 0)
            {
                return null;
            }

            index++;
            ITreeCollection siblings = treeNode.Parent.Children;
            return index < siblings.Count ? siblings.Get(index) : null;
        }

        /// <summary>
        /// 获取当前节点所在的层级（从0开始计数）
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static int GetLevel(ITree treeNode)
        {
            if (treeNode == null || treeNode.Parent == null)
            {
                return 0;
            }
            return GetLevel(treeNode.Parent) + 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static int[] GetCoordinates(ITree treeNode)
        {
            if (treeNode == null)
            {
                return null;
            }

            List<int> coordinates = new List<int>();
            RecursiveCoordinates(coordinates, treeNode);
            return coordinates.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coordinates"></param>
        /// <param name="treeNode"></param>
        private static void RecursiveCoordinates(ICollection<int> coordinates, ITree treeNode)
        {
            if (treeNode.Parent != null)
            {
                RecursiveCoordinates(coordinates, treeNode.Parent);
            }

            int index = treeNode.GetIndex();
            if (index >= 0)
            {
                coordinates.Add(index);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <param name="coordinates"></param>
        /// <returns></returns>
        public static ITree Find(ITree treeNode, params int[] coordinates)
        {
            if (treeNode == null)
            {
                return null;
            }

            return coordinates.Length == 0 ? treeNode : InternalFind(treeNode, coordinates, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <param name="coordinates"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        internal static ITree InternalFind(ITree treeNode, int[] coordinates, int index)
        {
            if (index >= coordinates.Length)
            {
                return null;
            }

            int local = coordinates[index];
            ITreeCollection children = treeNode.Children;
            if (local >= children.Count || local < 0)
            {
                return null;
            }

            ITree localResult = children.Get(local);
            return index == coordinates.Length - 1 ? localResult : InternalFind(localResult, coordinates, index + 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static bool IsFirst(ITree treeNode)
        {
            ArgumentValidation.CheckNull(nameof(treeNode), treeNode);
            return treeNode.GetIndex() == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <returns></returns>
        public static bool IsLast(ITree treeNode)
        {
            ArgumentValidation.CheckNull(nameof(treeNode), treeNode);
            return treeNode.Parent != null && treeNode.Parent.Children.Count == treeNode.GetIndex() + 1;
        }
    }
}
