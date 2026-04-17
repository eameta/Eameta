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
using Ea.PlainSerialization;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionResourcePlainSerializer : AbstractPlainSerializer<ExpressionResource>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, ExpressionResource value)
        {
            return Util.ZipBase64Url(SerializeRaw(kernel, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string SerializeRaw(Kernel kernel, ExpressionResource value)
        {
            string[] array = new string[3];
            array[0] = value.Queriables.PlainSerialize(kernel);
            array[1] = value.Providers.PlainSerialize(kernel);
            array[2] = value.Parent == null ? null : SerializeRaw(kernel, value.Parent);
            return Plain.Serialize(array);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override ExpressionResource Deserialize(Kernel kernel, string text)
        {
            return DeserializeRaw(kernel, Util.UnzipBase64Url(text));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        private static ExpressionResource DeserializeRaw(Kernel kernel, string text)
        {
            string[] arguments = kernel.Plain.Deserialize<string[]>(text);
            ExpressionResource resource = new();
            resource.IsDeserializing = true;

            string arg0 = arguments[0];
            if (arg0 != null)
            {
                foreach (string segment in kernel.Plain.Deserialize<string[]>(arg0))
                {
                    resource.Queriables.Set(kernel.Plain.Deserialize<QueriableSourceResource>(segment));
                }
            }

            string arg1 = arguments[1];
            if (arg1 != null)
            {
                foreach (string segment in kernel.Plain.Deserialize<string[]>(arg1))
                {
                    resource.Providers.Add(kernel.Plain.Deserialize<AbstractExpressionResourceProvider>(segment));
                }
            }

            string arg2 = arguments[2];
            if (!string.IsNullOrEmpty(arg2))
            {
                resource.Parent = DeserializeRaw(kernel, arg2);
            }

            resource.IsDeserializing = false;
            return resource;
        }
    }
}
