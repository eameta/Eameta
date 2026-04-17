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
using System.Diagnostics;
using System.Reflection;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractService : IService
    {
        /// <summary>
        /// 
        /// </summary>
        protected static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private DateTime startAt;
        private TimeSpan startingTimeConsuming;
        private string startingErrMsg;

        /// <summary>
        /// 
        /// </summary>
        public DateTime StartAt
        {
            get { return startAt; }
        }

        /// <summary>
        /// 
        /// </summary>
        public TimeSpan StartingTimeConsuming
        {
            get { return startingTimeConsuming; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string StartingErrMsg
        {
            get { return startingErrMsg; }
        }

        /// <summary>
        /// 是否启动完成
        /// </summary>
        public bool IsStarted
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IService.Start(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            startAt = DateTime.Now;
            Logger.Start(GetType().Name, "Service Start");
            try
            {
                startingErrMsg = OnStartWithResult(runningContext);
            }
            finally
            {
                startingTimeConsuming = new TimeSpan(Logger.Stop());
                IsStarted = true;
            }
        }

        /// <summary>
        /// 带返回结果的启动（两个启动方式任选其一）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns>错误信息，无错则为空</returns>
        protected virtual string OnStartWithResult(IRunningContext runningContext)
        {
            OnStart(runningContext);
            return null;
        }

        /// <summary>
        /// 不带返回结果的启动（两个启动方式任选其一）
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnStart(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IService.Stop(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            OnStop(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnStop(IRunningContext runningContext)
        {
        }
    }
}