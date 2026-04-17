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
using System.IO;
using System.Text;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LicenseProperties
    {
        /// <summary>
        /// 授权文件名
        /// </summary>
        public const string LICENSE_FILE_NAME = "License.license";

        private readonly string publicKey;
        private readonly string originalFilePath;

        private readonly License original;
        private readonly License current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernelProperties"></param>
        internal LicenseProperties(KernelProperties kernelProperties)
        {
            Debug.Assert(kernelProperties != null);

            publicKey = "<RSAKeyValue><Modulus>kL+y6H7moNeRXiza7ukS9S65tIKbBNmauBVjGEo4a1w7l05c2ri0yprVkb7vlG9JW4ilWsNlS3s63gCFqb5g9depYSwUITwYpJ7BF7JM+Ze9F17h9f8V9vqgjaMyGwb9yDfuBrYoXXII9X5kYd1gq0qfo7Aq9dXHrtqByKQF610=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
            originalFilePath = Path.Combine(kernelProperties.EraConfigAddinsDirectory, LICENSE_FILE_NAME);

            // 获取原始许可文件，注意这里仅获取已安装到硬盘上的许可文件
            if (File.Exists(originalFilePath))
            {
                string xml = File.ReadAllText(originalFilePath);
                original = License.ReadLicense(xml, publicKey, true);
            }
            else
            {
                original = CreateDefault();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static License CreateDefault()
        {
            License license = new License();
            license.DateOfExpiry = DateTimeUtil.Previous(DateTimeUtil.Now());
            license.DefiningLevel = MetaModelSource.Basic | MetaModelSource.Special | MetaModelSource.Implement;
            return license;
        }

        /// <summary>
        /// 许可证签名公钥
        /// </summary>
        public string PublicKey
        {
            get { return publicKey; }
        }

        /// <summary>
        /// 授权文件路径
        /// </summary>
        public string OriginalFilePath
        {
            get { return originalFilePath; }
        }

        /// <summary>
        /// 当前许可证（可能是原始许可证与二次许可证的结合）
        /// </summary>
        public License Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        public License Original
        {
            get { return original; }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaStoreType CurrentStoreType
        {
            get { return MetaStoreType.Basic; }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelSource CurrentModelSource
        {
            get { return MetaModelSource.Basic; }
        }
    }
}
