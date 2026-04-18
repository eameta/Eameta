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

using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2d9d7603-3a71-4d1b-9255-480085d6522c")] //03769d2d713a1b4d9255480085d6522c
    public class EqrData
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EqrDataTable Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EqrFields Fields
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Eqrs Children
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IVariableSource VariableSource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="eqlFields"></param>
        /// <param name="data"></param>
        internal void SetEdata(IRunningContext runningContext, IEnumerable<EqlField> eqlFields, Edata data)
        {
            VariableSource = data;
            Fields = new EqrFields();
            foreach(EqlField eqlField in eqlFields)
            {
                Fields.Add(eqlField.Name, eqlField.GetValue(runningContext, data));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public DataItemResource CreateDataItemResource(string key)
        {
            if (VariableSource is Edata)
            {
                return CreateDataItemResource(key, (Edata)VariableSource);
            }
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="edata"></param>
        /// <returns></returns>
        private DataItemResource CreateDataItemResource(string key, Edata edata)
        {
            return DataItemResource.Create<Edata>(false, Comb.Empty, key).AddSpecs(edata.Entity);
        }
    }
}
