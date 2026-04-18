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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    sealed class NamingControlCollection: IEnumerable<Control>
    {
        private readonly List<Control> list = new List<Control>();
        private readonly Dictionary<string, Control> dictionary = new Dictionary<string, Control>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="control"></param>
        internal void Add( string name, Control control )
        {
            Debug.Assert( name != null );
            Debug.Assert( control != null );
            dictionary.Add( name, control );
            list.Add( control );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Control Get( string name )
        {
            Debug.Assert(name != null);
            try
            {
                return dictionary[name];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(String.Format("找不到名称为{0}的控件。", name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        public bool TryGet(string name, out Control control)
        {
            Debug.Assert(name != null);
            return dictionary.TryGetValue(name, out control);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        internal Control this[int index]
        {
            get { return list[index]; }
        }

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
    }
}
