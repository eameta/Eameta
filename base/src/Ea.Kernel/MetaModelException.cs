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
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 元模型异常
    /// </summary>
    [Serializable]
    public class MetaModelException : EaException
    {
        private MetaModelSource metaModelSource;
        private MetaModelKey metaModelKey;

        /// <summary>
        /// 
        /// </summary>
        private MetaModelException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <param name="message"></param>
        public MetaModelException(IMetaModel metaModel, string message) : base(message)
        {
            SetMetaModel(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaModelException(IMetaModel metaModel, string message, Exception innerException) : base(message, innerException)
        {
            SetMetaModel(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaModelException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        private void SetMetaModel(IMetaModel model)
        {
            metaModelKey = MetaUtil.BuildKey(model);
            metaModelSource = MetaUtil.GetPrimary(model).MetaModelSource;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelSource MetaModelSource
        {
            get { return metaModelSource; }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelKey MetaModelKey
        {
            get { return metaModelKey; }
        }
    }
}
