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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ActivityExecutorCollection: AbstractActivityWorkItemCollection<ActivityExecutor>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        /// <param name="propertyName"></param>
        public ActivityExecutorCollection(ActivityInstance activityInstance, string propertyName) : base(activityInstance, propertyName)
        {
        }

        /// <summary>
        /// 是否存在同意
        /// </summary>
        /// <returns></returns>
        public bool HasAgree()
        {
            foreach (ActivityExecutor executor in this)
            {
                if (!executor.IsEnd())
                {
                    continue;
                }

                if (executor.Result == ActivityWorkItemResult.Agree)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 是否存在拒绝
        /// </summary>
        /// <returns></returns>
        public bool HasRefuse()
        {
            foreach (ActivityExecutor executor in this)
            {
                if (!executor.IsEnd())
                {
                    continue;
                }

                if (executor.Result == ActivityWorkItemResult.Refuse)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 是否存在办理完成
        /// </summary>
        /// <returns></returns>
        public bool HasDone()
        {
            foreach (ActivityExecutor executor in this)
            {
                if (!executor.IsEnd())
                {
                    continue;
                }

                if (executor.Result == ActivityWorkItemResult.None)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 同意数是否达到或超过结束限
        /// </summary>
        /// <param name="endBoundRatio">结束限率</param>
        /// <param name="endBound">结束限数</param>
        public bool IsAgree(decimal endBoundRatio, int endBound)
        {
            int num = this.Count(item => item.IsEnd() && item.Result == ActivityWorkItemResult.Agree);
            if (endBound > 0)
            {
                return num >= endBound;
            }
            else if (endBoundRatio > 0)
            {
                return ((decimal)num / Count) >= endBound;
            }
            else
            {
                // 全部同意
                return num >= Count;
            }
        }

        /// <summary>
        /// 办理数是否达到或超过结束限
        /// </summary>
        /// <param name="endBoundRatio">结束限率</param>
        /// <param name="endBound">结束限数</param>
        public bool IsDone(decimal endBoundRatio, int endBound)
        {
            int num = this.Count(item => item.IsCompleted);
            if (endBound > 0)
            {
                return num >= endBound;
            }
            else if (endBoundRatio > 0)
            {
                return ((decimal)num / Count) >= endBound;
            }
            else
            {
                // 全部同意
                return num >= Count;
            }
        }

        /// <summary>
        /// 设置所有未完成的审批人为失效
        /// </summary>
        /// <param name="message"></param>
        public void InvalidAllUncompleted(string message)
        {
            foreach (ActivityExecutor executor in this)
            {
                if (!executor.IsCompleted)
                {
                    executor.Invalid(message);
                }
            }
        }
    }
}
