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
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// <see cref="NameValueCollection"/> 的封装
    /// </summary>
    public sealed class NameValueCollectionWrapper : NameValueCollection
    {
        private readonly NameValueCollection nvs;

        /// <summary>
        /// 
        /// </summary>
        public NameValueCollectionWrapper( NameValueCollection nvs )
        {
            ArgumentValidation.CheckNull( "nvs", nvs );
            this.nvs = nvs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public override void Add( string name, string value )
        {
            nvs.Add( name, value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        public new void Add(NameValueCollection c)
        {
            nvs.Add( c );
        }

        /// <summary>
        /// 
        /// </summary>
        public override string[] AllKeys
        {
            get { return nvs.AllKeys; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Clear()
        {
            nvs.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dest"></param>
        /// <param name="index"></param>
        public new void CopyTo(Array dest, int index)
        {
            nvs.CopyTo( dest, index );
        }

        public override int Count
        {
            get { return nvs.Count; }
        }

        public override string Get( int index )
        {
            return nvs.Get( index );
        }

        public override string Get( string name )
        {
            return nvs.Get( name );
        }

        public override IEnumerator GetEnumerator()
        {
            return nvs.GetEnumerator();
        }

        public override void GetObjectData( SerializationInfo info, StreamingContext context )
        {
            nvs.GetObjectData( info, context );
        }

        public override string GetKey( int index )
        {
            return nvs.GetKey( index );
        }

        public override string[] GetValues( int index )
        {
            return nvs.GetValues( index );
        }

        public override string[] GetValues( string name )
        {
            return nvs.GetValues( name );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public new bool HasKeys()
        {
            return nvs.HasKeys();
        }

        public override KeysCollection Keys
        {
            get
            {
                return nvs.Keys;
            }
        }

        public override void OnDeserialization( object sender )
        {
            nvs.OnDeserialization( sender );
        }

        public override void Remove( string name )
        {
            nvs.Remove( name );
        }

        public override void Set( string name, string value )
        {
            nvs.Set( name, value );
        }
    }
}