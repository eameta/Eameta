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

using System.Reflection;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class GeneralInterceptor : AbstractInterceptor
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public override bool OnInserting(IDao dao, InterceptorEventArgs args)
        {
            Edata data = args.Data;
            CalculateTreecode(dao, data);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public override void OnInserted(IDao dao, InterceptorEventArgs args)
        {
            Edata data = args.Data;
            OnTreeNodeChanged(dao, data, DataStatus.New);

            // 重算树形数据展开
            if (data.Entity.Tree != null && data.Entity.Tree.Spread)
            {
                data.Entity.Tree.ProcessSpreadsWhenAdded(dao, data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public override bool OnUpdating(IDao dao, InterceptorEventArgs args)
        {
            Edata data = args.Data;
            CalculateTreecode(dao, data);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public override void OnUpdated(IDao dao, InterceptorEventArgs args)
        {
            Edata data = args.Data;
            OnTreeNodeChanged(dao, data, DataStatus.Existing);

            // 重算树形数据展开
            if (data.Entity.Tree != null && data.Entity.Tree.Spread && data.IsUpdated(data.Entity.Tree.ParentSicite.LocalIdFieldName))
            {
                data.Entity.Tree.ProcessSpreadsWhenMoved(dao, data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public override bool OnDeleting(IDao dao, InterceptorEventArgs args)
        {
            // 删除数据前检查引用
            Edata data = args.Data;

            // 从提高效率的角度来说，之前检查过有引用的数据，更有可能继续引用
            dao.RunningContext.Service<IBentityService>().Configurator.CiteDependants.OnDeleting(dao, data);

            // 重算树形数据展开
            if (data.Entity.Tree != null && data.Entity.Tree.Spread)
            {
                data.Entity.Tree.ProcessSpreadsWhenDeleting(dao, data);
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public override void OnDeleted(IDao dao, InterceptorEventArgs args)
        {
            Edata data = args.Data;
            OnTreeNodeChanged(dao, data, DataStatus.Deleting);
        }

        #region 计算树形数据的Treecode，数据保存前调用，对数据进行预处理

        /// <summary>
        /// 计算树形数据的Treecode，数据保存前调用，对数据进行预处理
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        private static void CalculateTreecode(IDao dao, Edata data)
        {
            EntityTree tree = data.Entity.Tree;
            if (tree == null)
            {
                return;
            }

            tree.ValidateParent(dao, data);

            switch (data.Status)
            {
                case DataStatus.Existing:
                    if (data.IsUpdated(tree.ParentSicite.LocalIdFieldName)
                         || string.IsNullOrEmpty(data.GetString(tree.TreecodeFieldName)))
                    {
                        RecalculateTreecode(dao, tree, data);
                    }
                    break;

                case DataStatus.New:
                    if (string.IsNullOrEmpty(data.GetString(tree.TreecodeFieldName)))
                    {
                        RecalculateTreecode(dao, tree, data);
                    }
                    break;
            }
        }

        /// <summary>
        /// 重算树形数据的Treecode
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="tree"></param>
        /// <param name="data"></param>
        private static void RecalculateTreecode(IDao dao, EntityTree tree, Edata data)
        {
            string treecode = tree.GetNewTreecode(dao, data);
            if (Logger.IsDebugEnabled)
            {
                if (treecode != data.GetString(tree.TreecodeFieldName))
                {
                    Logger.DebugFormat("Tree data recalculate treecode, {0} -> {1}.", data.GetString(tree.TreecodeFieldName), treecode);
                }
            }
            data[tree.TreecodeFieldName] = treecode;
            data[tree.LevelFieldName] = treecode.Length/tree.TreecodeSectionSize;
        }

        #endregion

        #region 树形数据节点变化处理，数据保存后调用

        /// <summary>
        /// 树形数据节点变化处理，数据保存后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        /// <param name="dataStatus"></param>
        private static void OnTreeNodeChanged(IDao dao, Edata data, DataStatus dataStatus)
        {
            EntityTree tree = data.Entity.Tree;
            if (tree == null)
            {
                return;
            }

            switch(dataStatus)
            {
                case DataStatus.New:
                    OffsetChildCount(dao, data.GetDataKey(tree.ParentSicite), 1);
                    break;

                case DataStatus.Deleting:
                    OffsetChildCount(dao, data.GetDataKey(tree.ParentSicite), -1);
                    break;

                case DataStatus.Existing:
                    if (data.IsUpdated(tree.ParentSicite.LocalIdFieldName))
                    {
                        Edata original = data.GetOriginal();
                        OffsetChildCount(dao, data.GetDataKey(tree.ParentSicite), 1);
                        OffsetChildCount(dao, original.GetDataKey(tree.ParentSicite), -1);
                        if (Logger.IsDebugEnabled)
                        {
                            Logger.DebugFormat("Tree data change children treecode, {0} -> {1}.",
                                             original.GetString(tree.TreecodeFieldName),
                                             data.GetString(tree.TreecodeFieldName));
                        }
                        ChangeChildrenTreecode(dao, data, data.GetString(tree.TreecodeFieldName));
                    }
                    else if (data.IsUpdated(tree.TreecodeFieldName))
                    {
                        // 这里取消，因为会导致重新计算Treecode时重复加入任务报错
                        /*
                        if (Logger.IsDebugEnabled)
                        {
                            Logger.DebugFormat("Tree data change children treecode, {0} -> {1}.",
                                             data.GetOriginal().GetString(tree.TreecodeFieldName),
                                             data.GetString(tree.TreecodeFieldName));
                        }
                        ChangeChildrenTreecode(dao, data, data.GetString(tree.TreecodeFieldName));
                        */
                    }
                    break;
            }
        }

        /// <summary>
        /// 偏移子节点数
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dataKey"></param>
        /// <param name="offset"></param>
        private static void OffsetChildCount(IDao dao, DataKey dataKey, int offset)
        {
            if (dataKey.IsEmpty)
            {
                return;
            }

            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat("Tree data offset {0} child count({1}).", offset, dataKey);
            }
            dao.Tasks.Ensure<TreeChildCountOffsetDaoTask>(dataKey.ToString(),
                                                                         delegate { return new TreeChildCountOffsetDaoTask(dataKey); },
                                                                         delegate(TreeChildCountOffsetDaoTask task) { task.Offset(offset); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        /// <param name="currentTreecode"></param>
        private static void ChangeChildrenTreecode(IDao dao, Edata data, string currentTreecode)
        {
            dao.Tasks.Ensure<TreecodeChangeDaoTask>(data.DataKey.ToString(),
                                                                         delegate { return new TreecodeChangeDaoTask(data); },
                                                                         delegate(TreecodeChangeDaoTask task)
                                                                             {
                                                                                 task.CurrentTreecode = currentTreecode;
                                                                             });

        }

        #endregion
    }
}