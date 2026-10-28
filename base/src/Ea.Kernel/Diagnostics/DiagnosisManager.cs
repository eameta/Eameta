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
using System.Globalization;
using System.Text;

namespace Ea.Diagnostics
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DiagnosisManager
    {
        private readonly Dictionary<Type, IInspective> dictionary = new Dictionary<Type, IInspective>();
        private readonly List<IInspective> list = new List<IInspective>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private DiagnosisManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            foreach(IInspective diagnosis in kernel.Extension.CreateInstances<IInspective>())
            {
                dictionary.Add(diagnosis.GetType(), diagnosis);
                list.Add(diagnosis);
            }
            list.Sort(delegate(IInspective diagnosis1, IInspective diagnosis2)
                             {
                                 return String.Compare(diagnosis1.GetType().FullName, diagnosis2.GetType().FullName, true, CultureInfo.InvariantCulture);
                             });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IInspective> GetAll()
        {
            return list.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public IInspective Get(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return dictionary[type];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static DiagnosisManager GetManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<DiagnosisManager>(delegate { return new DiagnosisManager(kernel); });
        }
    }
}
