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
    /// “字符串/对象”键值对的字典集合。
    /// </summary>
    [Serializable]
    public class NameObjectCollection : NameObjectCollectionBase
    {
        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public NameObjectCollection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected NameObjectCollection( SerializationInfo info, StreamingContext context ) : base( info, context )
        {
        }

        #endregion

        #region 集合基本操作

        /// <summary>
        /// 通过索引数获取指定键值对
        /// </summary>
        public DictionaryEntry this[ int index ]
        {
            get
            {
                DictionaryEntry de = new DictionaryEntry();
                de.Key = BaseGetKey( index );
                de.Value = BaseGet( index );
                return (de);
            }
        }

        /// <summary>
        /// 获取或设置指定键对应的值
        /// </summary>
        public Object this[ String key ]
        {
            get { return BaseGet( key ); }
            set { BaseSet( key, value ); }
        }

        /// <summary>
        /// 获取包含全部键的数组
        /// </summary>
        public String[] AllKeys
        {
            get { return BaseGetAllKeys(); }
        }

        /// <summary>
        /// 获取包含全部值的对象数组
        /// </summary>
        public Array AllValues
        {
            get { return BaseGetAllValues(); }
        }

        /// <summary>
        /// 判断集合包含的键是否为空
        /// </summary>
        public Boolean HasKeys
        {
            get { return BaseHasKeys(); }
        }

        /// <summary>
        /// 加入项
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add( String key, Object value )
        {
            BaseAdd( key, value );
        }

        /// <summary>
        /// 移除项
        /// </summary>
        /// <param name="key">项的键值</param>
        public void Remove( String key )
        {
            BaseRemove( key );
        }

        /// <summary>
        /// 移除项
        /// </summary>
        /// <param name="index">项索引数</param>
        public void Remove( int index )
        {
            BaseRemoveAt( index );
        }

        /// <summary>
        /// 清除全部项
        /// </summary>
        public void Clear()
        {
            BaseClear();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        public void CopyTo( NameObjectCollection target )
        {
            ArgumentValidation.CheckNull( nameof(target), target );
            for ( int i = 0; i < Count; i++ )
            {
                target.Add( BaseGetKey( i ), BaseGet( i ) );
            }
        }
    }
}