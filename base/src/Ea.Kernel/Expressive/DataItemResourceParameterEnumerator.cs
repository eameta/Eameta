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
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceParameterEnumerator<T> : IEnumerator<IParameter> where T: class
    {
        private readonly IEnumerator<T> enumerator;
        private readonly Func<T, DataItemResource> converter;
        private IParameter current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerator"></param>
        /// <param name="converter"></param>
        public DataItemResourceParameterEnumerator(IEnumerator<T> enumerator, Func<T, DataItemResource> converter)
        {
            ArgumentValidation.CheckNull("enumerator", enumerator);
            ArgumentValidation.CheckNull("converter", converter);
            this.enumerator = enumerator;
            this.converter = converter;
        }

        /// <summary>
        /// 
        /// </summary>
        IParameter IEnumerator<IParameter>.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        object IEnumerator.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        bool IEnumerator.MoveNext()
        {
            while (enumerator.MoveNext())
            {
#if DEBUG
                Debug.AssertIsNotNull(enumerator.Current);
#endif
                T value = enumerator.Current;
                if (value != null)
                {
                    current = new DataItemResourceParameterWrapper(converter(value));
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        void IEnumerator.Reset()
        {
            enumerator.Reset();
        }

        /// <summary>
        /// 
        /// </summary>
        void IDisposable.Dispose()
        {
            enumerator.Dispose();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceParameterEnumerator : IEnumerator<IParameter>
    {
        private readonly IEnumerator<DataItemResource> enumerator;
        private IParameter current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerator"></param>
        public DataItemResourceParameterEnumerator(IEnumerator<DataItemResource> enumerator)
        {
            ArgumentValidation.CheckNull("enumerator", enumerator);
            this.enumerator = enumerator;
        }

        /// <summary>
        /// 
        /// </summary>
        object IEnumerator.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        IParameter IEnumerator<IParameter>.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        bool IEnumerator.MoveNext()
        {
            while (enumerator.MoveNext())
            {
#if DEBUG
                Debug.AssertIsNotNull(enumerator.Current);
#endif
                DataItemResource dataItemResource = enumerator.Current;
                if (dataItemResource != null)
                {
                    current = new DataItemResourceParameterWrapper(dataItemResource);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        void IEnumerator.Reset()
        {
            enumerator.Reset();
        }

        /// <summary>
        /// 
        /// </summary>
        void IDisposable.Dispose()
        {
            enumerator.Dispose();
        }
    }
}
