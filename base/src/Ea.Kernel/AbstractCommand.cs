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
using Ea.Expressive;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCommand: ICommand
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private IRunningContext runningContext;
        private readonly List<ICommand> subsequences = new();
        private readonly HashSet<string> subsequenceIdentities = new();

        /// <summary>
        /// 
        /// </summary>
        IRunningContext ICommand.RunningContext
        {
            set { runningContext = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected IRunningContext RunningContext
        {
            get { return runningContext; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected Kernel Kernel
        {
            get { return RunningContext.Kernel; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T Service<T>()
        {
            return RunningContext.Service<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        public void AddSubsequence(ICommand command)
        {
            ArgumentValidation.CheckNull(nameof(command), command);
            subsequences.Add(command);
            if (command.Identity != null)
            {
                subsequenceIdentities.Add(command.Identity);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool ContainsSubsequence(string identity)
        {
            if (identity == null)
            {
                return false;
            }
            return subsequenceIdentities.Contains(identity);
        }

        /// <summary>
        /// 唯一标识（可用于实现限制功能，如：唯一、防抖、限流等）
        /// </summary>
        public string Identity
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual string CommandKey
        {
            get => $"{Identity}";
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual string GetBrief()
        {
            return GetType().FullName;
        }

        /// <summary>
        /// 
        /// </summary>
        void ICommand.Execute()
        {
            Logger.Start($"Command Execute {GetType().Name} {CommandKey}", "Command Execute");
            try
            {
                // 执行前通知
                RunningContext.OnExecutingCommand(this);
                try
                {
                    Execute();
                }
                finally
                {
                    // 执行后通知
                    RunningContext.OnExecutedCommand(this);
                }

                // 执行后继命令
                if (subsequences.Count > 0)
                {
                    foreach(ICommand command in subsequences)
                    {
                        RunningContext.Execute(command);
                    }
                }
            }
            catch (ValidatingException)
            {
                // 验证异常
                throw;
            }
            catch(Exception ex)
            {
                throw new EaException($"Fail to execute command: \"{GetBrief()}\".", ex);
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract void Execute();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        protected void Execute(ICommand command)
        {
            RunningContext.Execute(command);
        }
    }
}
