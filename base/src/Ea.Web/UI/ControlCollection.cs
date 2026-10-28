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

using System.Collections;
using System.Collections.Generic;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (Control), true)]
    public sealed class ControlCollection : IEnumerable<Control>, IXmlEnumerable
    {
        private readonly Control owner;
        private readonly List<Control> list = new List<Control>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ControlCollection(Control owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Control this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public bool Contains(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            return list.Contains(control);
        }

        /// <summary>
        /// 集合中是否有任何控件可见
        /// </summary>
        /// <returns></returns>
        public bool IsAnyVisible()
        {
            foreach(Control control in list)
            {
                if (control.Visible)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        internal int IndexOf(Control control)
        {
            return list.IndexOf(control);
        }

        /// <summary>
        /// 获取当前控件的下一个控件，没有下一个则返回null
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public Control GetNext(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            int index = list.IndexOf(control);
            if (index >= 0 && index < Count - 1)
            {
                return list[index + 1];
            }
            return null;
        }

        /// <summary>
        /// 将旧控件替换为新控件
        /// </summary>
        /// <param name="oldControl"></param>
        /// <param name="newControl"></param>
        /// <returns></returns>
        public bool Replace(Control oldControl, Control newControl)
        {
            if (list.Contains(oldControl))
            {
                // 先校验（新控件是自身/上级时会形成循环引用），保证校验失败时集合不被改脏
                Control.EnsureNoCircularInsert(owner, newControl);
                int index = IndexOf(oldControl);
                Remove(oldControl);
                list.Insert(index, newControl);
                owner.AddedControl(newControl);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        void IXmlEnumerable.Add(object control)
        {
            Add((Control) control);
        }

        /// <summary>
        /// 加入子控件（特别提醒：加入子控件前，请确保属性已设置完毕，否则有些事件或属性可能会错过声明而导致运行异常）
        /// </summary>
        /// <param name="control"></param>
        public void Add(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            // 先校验（自身/下级插入会形成循环引用），保证校验失败时集合不被改脏
            Control.EnsureNoCircularInsert(owner, control);
            list.Add(control);
            owner.AddedControl(control);
        }

        /// <summary>
        /// 批量加入子控件（特别提醒：加入子控件前，请确保属性已设置完毕，否则有些事件或属性可能会错过声明而导致运行异常）
        /// </summary>
        /// <param name="controls"></param>
        public void Add(params Control[] controls)
        {
            foreach (Control control in controls)
            {
                Add(control);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="control"></param>
        public void Insert(int index, Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            // 先校验（自身/下级插入会形成循环引用），保证校验失败时集合不被改脏
            Control.EnsureNoCircularInsert(owner, control);
            list.Insert(index, control);
            owner.AddedControl(control);
        }

        /// <summary>
        /// 批量加入子控件（特别提醒：加入子控件前，请确保属性已设置完毕，否则有些事件或属性可能会错过声明而导致运行异常）
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public ControlCollection Append(params Control[] controls)
        {
            foreach (Control control in controls)
            {
                Add(control);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        public bool Move(int start, int count, int target)
        {
            if (start < 0 || start >= list.Count || (start + count) > list.Count)
            {
                return false;
            }

            return target >= 0 && CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        public void Remove(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);

            list.Remove(control);
            Control.RemovedControl(control);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Control control = list[i];
                list.RemoveAt(i);
                Control.RemovedControl(control);
            }

            if (owner.IsNamingContainer)
            {
                owner.ClearNamingContainer();
            }
        }

        #region IEnumerator

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Control> IEnumerable<Control>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion
    }
}