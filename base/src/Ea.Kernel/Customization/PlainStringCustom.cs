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

namespace Ea.Customization
{
    /// <summary>
    /// 简单文本型客制化基类
    /// </summary>
    public abstract class PlainStringCustom : Custom, ISerializationCustom
    {
        /// <summary>
        /// 
        /// </summary>
        protected PlainStringCustom()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relativePath"></param>
        protected PlainStringCustom(string relativePath): base(relativePath)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        void ISerializationCustom.Deserialize(Kernel kernel, CustomItem customItem)
        {
            Value = customItem.Content;
            Deserialize(kernel, customItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        protected virtual void Deserialize(Kernel kernel, CustomItem customItem)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string ISerializationCustom.Serialize(Kernel kernel)
        {
            return Serialize(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        protected virtual string Serialize(Kernel kernel)
        {
            return Value;
        }
    }
}
