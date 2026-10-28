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
using System.Text;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(OperationInterface), true)]
    public sealed class OperationInterfaceCollection: IEnumerable<OperationInterface>, IXmlEnumerable
    {
        private readonly Dictionary<Type, OperationInterface> dictionary = new Dictionary<Type, OperationInterface>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationInterface"></param>
        public void Add(OperationInterface operationInterface)
        {
            ArgumentValidation.CheckNull(nameof(operationInterface), operationInterface);
            dictionary.Add(operationInterface.Type, operationInterface);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationInterface"></param>
        public void Set(OperationInterface operationInterface)
        {
            ArgumentValidation.CheckNull(nameof(operationInterface), operationInterface);
            dictionary[operationInterface.Type] = operationInterface;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationType"></param>
        /// <param name="operationInterface"></param>
        /// <returns></returns>
        public bool TryGet(Type operationType, out OperationInterface operationInterface)
        {
            ArgumentValidation.CheckNull(nameof(operationType), operationType);
            return dictionary.TryGetValue(operationType, out operationInterface);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        internal void RegisterOperation(BentityOperation operation)
        {
            Type operationType = operation.GetType();

            OperationInterface operationInterface;
            if (!dictionary.TryGetValue(operationType, out operationInterface))
            {
                dictionary.Add(operationType, operationInterface = new OperationInterface(operationType));
            }
            operationInterface.RegisterOperation(operation);
        }

        /// <summary>
        /// 
        /// </summary>
        internal void InternalInitialize()
        {
            foreach(OperationInterface operationInterface in this)
            {
                operationInterface.InternalInitialize();
            }
        }

        #region IEnumerable 成员

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<OperationInterface> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region IXmlEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((OperationInterface) item);
        }

        #endregion
    }
}
