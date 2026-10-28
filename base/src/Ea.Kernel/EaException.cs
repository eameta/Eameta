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
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 异常基类
    /// </summary>
    [Serializable]
    public class EaException : ApplicationException
    {
        private readonly ExceptionLevel level = ExceptionLevel.Error;
        private readonly string detail;

        private readonly EaException highestException;

        #region 构造函数

        /// <summary>
        /// 异常基类
        /// </summary>
        public EaException() : this(ExceptionLevel.Error, null, null, null)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="innerException"></param>
        public EaException(Exception innerException)
            : this(ExceptionLevel.Error, null, null, innerException)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="message"></param>
        public EaException(string message) : this(ExceptionLevel.Error, message, null, null)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public EaException(string message, Exception innerException)
            : this(ExceptionLevel.Error, message, null, innerException)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="level"></param>
        public EaException(ExceptionLevel level) : this(level, null, null, null)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="level"></param>
        /// <param name="innerException"></param>
        public EaException(ExceptionLevel level, Exception innerException)
            : this(level, null, null, innerException)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        public EaException(ExceptionLevel level, string message) : this(level, message, null, null)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public EaException(ExceptionLevel level, string message, Exception innerException)
            : this(level, message, null, innerException)
        {
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        /// <param name="detail"></param>
        /// <param name="innerException"></param>
        public EaException(ExceptionLevel level, string message, string detail, Exception innerException)
            : base(message, innerException)
        {
            this.level = level;
            this.detail = detail;

            if (innerException == null)
            {
                return;
            }

            EaException innerEaException = innerException as EaException;
            if (innerEaException == null)
            {
                return;
            }

            if (innerEaException.Level > level)
            {
                highestException = innerEaException;
            }
        }

        /// <summary>
        /// 异常基类
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected EaException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public ExceptionLevel Level
        {
            get { return level; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Detail
        {
            get { return detail; }
        }

        /// <summary>
        /// 到当前异常为止的整个异常链中的最高异常级别
        /// </summary>
        public ExceptionLevel HighestLevel
        {
            get { return HighestException.Level; }
        }

        /// <summary>
        /// 到当前异常为止的整个异常链中的最高级别异常（同等级的取最近一个）
        /// </summary>
        public EaException HighestException
        {
            get { return highestException ?? this; }
        }

        #region 工具方法

        /// <summary>
        /// 获取异常的消息信息
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string Brief(Exception ex)
        {
            if (ex == null)
            {
                throw new ArgumentNullException(nameof(ex));
            }

            Exception innerException = ex;
            List<string> messages = new List<string>();
            while (innerException != null)
            {
                messages.Add(innerException.Message);
                innerException = innerException.InnerException;
            }
            messages.Reverse();
            return CUtil.Join(messages, Environment.NewLine);
        }

        /// <summary>
        /// 获取异常的消息和堆栈
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string MessageAndStack(Exception ex)
        {
            StringBuilder builder = new StringBuilder();

            Exception innerException = ex;
            Stack<Exception> stack = new Stack<Exception>();
            while (innerException != null)
            {
                stack.Push(innerException);
                innerException = innerException.InnerException;
            }

            while (stack.Count > 0)
            {
                innerException = stack.Pop();
                builder.AppendLine(String.Format("[{0}: {1}]", innerException.GetType().Name, innerException.Message));
                builder.AppendLine(innerException.StackTrace);
                builder.AppendLine();
            }
            if (builder.Length > 0)
            {
                builder.Length -= Environment.NewLine.Length;
            }

            return builder.ToString();
        }

        #endregion
    }
}