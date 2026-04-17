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
using System.Threading;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class ParallelCommand
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 加入并行执行的命令（事务方式执行）
        /// </summary>
        /// <param name="command"></param>
        public static void Transact(ICommand command)
        {
            Transact(command, 0);
        }

        /// <summary>
        /// 加入并行执行的命令（事务方式执行）
        /// </summary>
        /// <param name="command"></param>
        /// <param name="delayMilliseconds"></param>
        public static void Transact(ICommand command, int delayMilliseconds)
        {
            ArgumentValidation.CheckNull(nameof(command), command);

            Thread thread = new Thread(new ThreadStart(new TransactCommandExecutor(command, delayMilliseconds).Execute));
            thread.Start();
        }

        /// <summary>
        /// 加入并行执行的命令（非事务方式执行）
        /// </summary>
        /// <param name="command"></param>
        public static void Normal(ICommand command)
        {
            Normal(command, 0);
        }

        /// <summary>
        /// 加入并行执行的命令（非事务方式执行）
        /// </summary>
        /// <param name="command"></param>
        /// <param name="delayMilliseconds"></param>
        public static void Normal(ICommand command, int delayMilliseconds)
        {
            ArgumentValidation.CheckNull(nameof(command), command);
            Thread thread = new Thread(new ThreadStart(new NormalCommandExecutor(command, delayMilliseconds).Execute));
            thread.Start();
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class TransactCommandExecutor
        {
            private readonly ICommand command;
            private readonly int delayMilliseconds;

            public TransactCommandExecutor(ICommand command, int delayMilliseconds)
            {
                this.command = command;
                this.delayMilliseconds = delayMilliseconds;
            }

            public void Execute()
            {
                try
                {
                    if (delayMilliseconds > 0)
                    {
                        Thread.Sleep(delayMilliseconds);
                    }

                    using (IRunningContext runningContext = Kernel.CreateRunningContext($"{nameof(ParallelCommand)}.{nameof(TransactCommandExecutor)}"))
                    {
                        runningContext.Transact(command);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error(String.Format("异步执行命令{0}时发生异常。", command.GetType()), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class NormalCommandExecutor
        {
            private readonly ICommand command;
            private readonly int delayMilliseconds;

            public NormalCommandExecutor(ICommand command, int delayMilliseconds)
            {
                this.command = command;
                this.delayMilliseconds = delayMilliseconds;
            }

            public void Execute()
            {
                try
                {
                    if (delayMilliseconds > 0)
                    {
                        Thread.Sleep(delayMilliseconds);
                    }

                    using (IRunningContext runningContext = Kernel.CreateRunningContext($"{nameof(ParallelCommand)}.{nameof(NormalCommandExecutor)}"))
                    {
                        runningContext.Execute(command);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error(String.Format("异步执行命令{0}时发生异常。", command.GetType()), ex);
                }
            }
        }
    }
}
