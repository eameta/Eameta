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
using System.Reflection;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DaoTaskManager : IDaoTaskManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly DaoImpl daoImpl;
        private readonly Dictionary<string, int> globalKeyDictionary = new Dictionary<string, int>();
        private readonly List<IDaoTask> taskList = new List<IDaoTask>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        internal DaoTaskManager(DaoImpl daoImpl)
        {
            this.daoImpl = daoImpl;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return taskList.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="creator"></param>
        /// <param name="handler"></param>
        public void Ensure<T>(string key, Func<T> creator, Action<T> handler) where T: IDaoTask
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(creator), creator);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            if (daoImpl.Transaction == null)
            {
                // 无事务时，立即执行
                T instantTask = creator();
                handler(instantTask);
                instantTask.Execute(daoImpl);
                return;
            }

            // 有事务时，加入待执行任务列表
            string globalKey = BuildGlobalKey(typeof (T), key);
            IDaoTask task;
            if (!TryGet(globalKey, out task))
            {
                task = creator();
                Add(globalKey, task);
            }
            handler((T) task);
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Execute()
        {
            if (taskList.Count == 0)
            {
                return;
            }

            Logger.Debug("Executing Dao Tasks.");

            int maxCycleLimit = taskList.Count;
            int cycleCount = 0;
            int counter = 0;
            while(cycleCount < maxCycleLimit)
            {
                List<IDaoTask> currentTasks = new List<IDaoTask>(taskList);
                taskList.Clear();
                foreach(IDaoTask task in currentTasks)
                {
                    task.Execute(daoImpl);
                    counter++;
                }
                cycleCount++;
            }
            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat("Executed {0} Dao Tasks.", counter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalKey"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool TryGet(string globalKey, out IDaoTask task)
        {
            int index;
            if (globalKeyDictionary.TryGetValue(globalKey, out index) && index >=0 && index < taskList.Count)
            {
                task = taskList[index];
                return true;
            }

            task = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalKey"></param>
        /// <param name="task"></param>
        private void Add(string globalKey, IDaoTask task)
        {
            int index = taskList.Count;
            globalKeyDictionary.Add(globalKey, index);
            taskList.Add(task);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string BuildGlobalKey(Type type, string key)
        {
            return string.Concat(TypeAbbreviation.GetAbbreviation(type), "_", key);
        }
    }
}
