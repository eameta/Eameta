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
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataTypeSqlAdapterManager
    {
        private readonly AbstractDriver driver;
        private readonly Kernel kernel;
        private readonly Dictionary<Type, IDataTypeSqlAdapter> dictionary = new Dictionary<Type, IDataTypeSqlAdapter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="driver"></param>
        internal DataTypeSqlAdapterManager(Kernel kernel, AbstractDriver driver)
        {
            this.driver = driver;
            this.kernel = kernel;
            foreach(IDataTypeSqlAdapter adapter in kernel.Extension.CreateInstances<IDataTypeSqlAdapter>())
            {
                dictionary.Add(adapter.Type, adapter);
            }
        }

        /// <summary>
        /// 按数据类型把纯文本解析为值（如 EntityField.InitialValue，用于字段尚未 Initialize 的场景）
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public object ParseText(DataType dataType, string text)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            return kernel.Plain.Deserialize(dataType.NetType, text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public IDataTypeSqlAdapter Get(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            try
            {
                return dictionary[type];
            }
            catch(KeyNotFoundException ex)
            {
                throw new QueryException(Formatter.String("找不到数据类型{0}对应的Sql适配器。", type), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="reader"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public object NullSafeGet(DataType dataType, IDataReader reader, string name)
        {
            return Get(dataType.GetType()).NullSafeGet(dataType, driver, reader, name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public object NullSafeGet(DataType dataType, IDataReader reader, int index)
        {
            return Get(dataType.GetType()).NullSafeGet(dataType, driver, reader, index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="command"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void NullSafeSetParameter(DataType dataType, IDbCommand command, int index, object value)
        {
            Get(dataType.GetType()).NullSafeSetParameter(dataType, driver, command, index, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public bool IsBlob(DataType dataType)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            return Get(dataType.GetType()).IsBlob(dataType, driver);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string ObjectToSql(DataType dataType, object value)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            return Get(dataType.GetType()).ObjectToSql(dataType, driver, value);
        }
    }
}
