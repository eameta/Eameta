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
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class StringTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (StringType); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <returns></returns>
        public override bool IsBlob(DataType dataType, AbstractDriver driver)
        {
            // 默认大于999个字符为长文本，这样可以提高列表加载速度
            return dataType.Length > StringType.UNDER_LOB_MAX;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="parameter"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        protected override void SetParameter(DataType dataType, AbstractDriver driver, IDataParameter parameter, int index, object value)
        {
            base.SetParameter(dataType, driver, parameter, index, value);
            // 避免为不定长文本（Blob）设置零长度造成错误
            ((IDbDataParameter) parameter).Size = dataType.Length;
        }

        /// <summary>
        /// 转换对象为数据库字符串
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string ObjectToSql(DataType dataType, AbstractDriver driver, object value)
        {
            return driver.GetStringSql((string) value);
        }
    }
}