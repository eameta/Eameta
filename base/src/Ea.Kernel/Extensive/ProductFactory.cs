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
using System.Diagnostics;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ProductFactory
    {
        private readonly Extension extension;
        private readonly Dictionary<object, Type> keyProducts = new Dictionary<object, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="extension"></param>
        private ProductFactory(Extension extension)
        {
            Debug.Assert(extension != null);
            this.extension = extension;

            foreach (Type product in extension.Types)
            {
                object[] attrs = product.GetCustomAttributes(typeof (ProductAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }

                foreach (ProductAttribute attr in attrs)
                {
                    try
                    {
                        keyProducts.Add(attr.Key, product);
                    }
                    catch(ArgumentException ex)
                    {
                        throw new CodeException(String.Format("Fail to register type \"{0}\" with key \"{1}\", because type \"{2}\" has same key.", product, attr.Key, keyProducts[attr.Key]), ex);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Extension Extension
        {
            get { return extension; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<object> Keys
        {
            get { return keyProducts.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Type> ProductTypes
        {
            get { return keyProducts.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Type Find(object key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            try
            {
                return keyProducts[key];
            }
            catch (KeyNotFoundException ex)
            {
                throw new ProductException(Formatter.String(Resources.Ex_Ea_Extensive_ProductFactory_ProductNotFound, key, extension.ExpressionText), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="productType"></param>
        /// <returns></returns>
        public bool TryFind(object key, out Type productType)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return keyProducts.TryGetValue(key, out productType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeKey"></param>
        /// <param name="productType"></param>
        /// <returns></returns>
        public bool TryInheritedFind(Type typeKey, out Type productType)
        {
            ArgumentValidation.CheckNull(nameof(typeKey), typeKey);

            if (keyProducts.TryGetValue(typeKey, out productType))
            {
                return true;
            }

            Type baseType = typeKey.BaseType;
            return baseType != null && TryInheritedFind(baseType, out productType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Contains(object key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return keyProducts.ContainsKey(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T">基类</typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ProductFactory Create<T>(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            Expression expression = ExtensionExpression.AttributeSimpleClass(typeof (T), typeof (ProductAttribute), false);
            return new ProductFactory(kernel.Extension.Get(expression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T">基类</typeparam>
        /// <param name="kernel"></param>
        /// <param name="addinTypes"></param>
        /// <returns></returns>
        public static ProductFactory Create<T>(Kernel kernel, AddinTypes addinTypes)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            Expression expression = ExtensionExpression.AttributeSimpleClass(typeof (T), typeof (ProductAttribute), false);
            return new ProductFactory(kernel.Extension.Get(addinTypes, expression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="addinTypes"></param>
        /// <param name="implementTypes"></param>
        /// <returns></returns>
        public static ProductFactory Create<T>(Kernel kernel, AddinTypes addinTypes, params Type[] implementTypes)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            Expression expression = ExtensionExpression.AttributeSimpleClass(typeof(T), typeof(ProductAttribute), false, implementTypes);
            return new ProductFactory(kernel.Extension.Get(addinTypes, expression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ProductFactory GetCached<T>(Kernel kernel)
        {
            string key = string.Concat("Product factory of ", typeof(T), " in all");
            return (ProductFactory)kernel.ObjectPool.EnsureGet(key, delegate { return Create<T>(kernel); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="addinTypes"></param>
        /// <returns></returns>
        public static ProductFactory GetCached<T>(Kernel kernel, AddinTypes addinTypes)
        {
            string key = string.Concat("Product factory of ", typeof (T), " in ", addinTypes);
            return (ProductFactory) kernel.ObjectPool.EnsureGet(key, delegate { return Create<T>(kernel, addinTypes); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="addinTypes"></param>
        /// <param name="implementTypes"></param>
        /// <returns></returns>
        public static ProductFactory GetCached<T>(Kernel kernel, AddinTypes addinTypes, params Type[] implementTypes)
        {
            string key = string.Concat("Product factory of ", typeof(T), " in ", addinTypes);
            return (ProductFactory)kernel.ObjectPool.EnsureGet(key, delegate { return Create<T>(kernel, addinTypes, implementTypes); });
        }
    }
}