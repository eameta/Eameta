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
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DebounceInvoking
    {
        private Timer timer;
        private ISynchronizeInvoke invoker;
        private readonly System.Action action;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="delay"></param>
        public DebounceInvoking(TimeSpan delay)
        {
            Delay = delay;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="action"></param>
        /// <param name="delay"></param>
        public DebounceInvoking(System.Action action, TimeSpan delay) : this(delay)
        {
            this.action = action;
        }

        /// <summary>
        /// 
        /// </summary>
        public TimeSpan Delay
        {
            get;
            private set;
        }

        /// <summary>
        /// 间隔固定时长不调用时执行一次
        /// </summary>
        public void Execute(ISynchronizeInvoke invoker = null)
        {
            Monitor.Enter(this);
            bool needExit = true;
            try
            {
                this.invoker = invoker;
                Cancel();
                timer = new Timer(OnTimeTicked, null, (int)Delay.TotalMilliseconds, Timeout.Infinite);
                Monitor.Exit(this);
                needExit = false;
            }
            finally
            {
                if (needExit)
                    Monitor.Exit(this);
            }
        }

        /// <summary>
        /// 取消防抖操作
        /// </summary>
        public void Cancel()
        {
            if (timer != null)
            {
                timer.Dispose();
                timer = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="state"></param>
        private void OnTimeTicked(object state)
        {
            Cancel();
            if (action != null)
            {
                if (invoker != null && invoker.InvokeRequired)
                {
                    invoker.Invoke(action, null);
                }
                else
                {
                    action.Invoke();
                }
            }
        }
    }
}
