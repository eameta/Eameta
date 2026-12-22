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

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public static class DynamicPresenceUtil
    {
        /// <summary>
        /// 递归处理下级控件的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="control"></param>
        internal static void InternalRecursiveLoad(IRunningContext runningContext, bool designing, Control control)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(control);
#endif
            RecursiveLoad(runningContext, DynamicPresenceManager.GetInstance(runningContext.Kernel), designing, new Stack<Control>(), control);
        }

        /// <summary>
        /// 递归处理下级控件的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="controls"></param>
        internal static void InternalRecursiveLoad(IRunningContext runningContext, bool designing, IEnumerable<Control> controls)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(controls);
#endif
            RecursiveLoad(runningContext, DynamicPresenceManager.GetInstance(runningContext.Kernel), designing, new Stack<Control>(), controls);
        }

        /// <summary>
        /// 递归去掉指定控件及其下级的动态布局标记
        /// </summary>
        /// <param name="control"></param>
        internal static void ClearRecursive(Control control)
        {
            if (control.HasDynamicPresence)
            {
                // 动态下面可能还有动态，所以需要继续递归
                control.SetDynamicPresence(Comb.Empty);
            }

            foreach (Control child in control.Controls)
            {
                ClearRecursive(child);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="manager"></param>
        /// <param name="designing"></param>
        /// <param name="parents"></param>
        /// <param name="controls"></param>
        private static void RecursiveLoad(IRunningContext runningContext, DynamicPresenceManager manager, bool designing, Stack<Control> parents, IEnumerable<Control> controls)
        {
            foreach (Control control in controls)
            {
                RecursiveLoad(runningContext, manager, designing, parents, control);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="manager"></param>
        /// <param name="designing"></param>
        /// <param name="parents"></param>
        /// <param name="control"></param>
        private static void RecursiveLoad(IRunningContext runningContext, DynamicPresenceManager manager, bool designing, Stack<Control> parents, Control control)
        {
            Kernel kernel = runningContext.Kernel;
            if (!control.DynamicPresence.IsEmpty)
            {
                DynamicPresenceManager.GetInstance(kernel).InternalLoad(runningContext, designing, GetParent(parents), control);
            }

            parents.Push(control);
            RecursiveLoad(runningContext, manager, designing, parents, control.Controls);
            parents.Pop();
        }

        /// <summary>
        /// 根据反序列化栈向上查找父控件
        /// </summary>
        /// <param name="deserializeStack"></param>
        /// <returns></returns>
        private static Control GetParent(IEnumerable<Control> deserializeStack)
        {
            foreach (object item in deserializeStack)
            {
                Control parent = item as Control;
                if (parent != null)
                {
                    return parent;
                }
            }
            return null;
        }
    }
}
