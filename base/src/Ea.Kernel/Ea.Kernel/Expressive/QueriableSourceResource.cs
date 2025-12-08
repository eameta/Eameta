using System;
using System.Collections.Generic;
using System.Text;
using Ea.PlainSerialization;

namespace Ea.Expressive
{
    /// <summary>
    /// 查询量资源
    /// </summary>
    public sealed class QueriableSourceResource
    {
        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public QueriableSourceResource(string name)
        {
            this.name = name;
        }

        /// <summary>
        /// 变量源名称
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return name;
        }

        #region 序列化器

        /// <summary>
        /// 序列化器
        /// </summary>
        internal sealed class PlainSerializer: AbstractPlainSerializer<QueriableSourceResource>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, QueriableSourceResource value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override QueriableSourceResource Deserialize(Kernel kernel, string text)
            {
                return new QueriableSourceResource(text);
            }
        }

        #endregion
    }
}
