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

using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HmacSm3: IDisposable
    {
        private const int BlockSize = 64; // SM3 块大小（字节）
        private readonly SM3Digest _innerDigest;
        private readonly SM3Digest _outerDigest;
        private readonly byte[] _keyBuffer;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public HmacSm3(byte[] key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));

            // 处理过长的密钥
            if (key.Length > BlockSize)
            {
                var sm3 = new SM3Digest();
                sm3.BlockUpdate(key, 0, key.Length);
                _keyBuffer = new byte[sm3.GetDigestSize()];
                sm3.DoFinal(_keyBuffer, 0);
            }
            else
            {
                _keyBuffer = (byte[])key.Clone();
            }

            // 填充密钥到块大小
            if (_keyBuffer.Length < BlockSize)
            {
                Array.Resize(ref _keyBuffer, BlockSize);
            }

            _innerDigest = new SM3Digest();
            _outerDigest = new SM3Digest();

            Initialize();
        }

        /// <summary>
        /// 
        /// </summary>
        private void Initialize()
        {
            // 创建内填充缓冲区
            byte[] innerPad = new byte[BlockSize];
            for (int i = 0; i < BlockSize; i++)
            {
                innerPad[i] = (byte)(_keyBuffer[i] ^ 0x36);
            }

            _innerDigest.BlockUpdate(innerPad, 0, innerPad.Length);

            // 创建外填充缓冲区
            byte[] outerPad = new byte[BlockSize];
            for (int i = 0; i < BlockSize; i++)
            {
                outerPad[i] = (byte)(_keyBuffer[i] ^ 0x5C);
            }

            _outerDigest.BlockUpdate(outerPad, 0, outerPad.Length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void Update(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            _innerDigest.BlockUpdate(data, 0, data.Length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="offset"></param>
        /// <param name="length"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void Update(byte[] data, int offset, int length)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            _innerDigest.BlockUpdate(data, offset, length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] FinalizeHash()
        {
            // 完成内部哈希
            byte[] innerHash = new byte[_innerDigest.GetDigestSize()];
            _innerDigest.DoFinal(innerHash, 0);

            // 计算外部哈希
            _outerDigest.BlockUpdate(innerHash, 0, innerHash.Length);
            byte[] result = new byte[_outerDigest.GetDigestSize()];
            _outerDigest.DoFinal(result, 0);

            // 重置状态
            Reset();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Reset()
        {
            _innerDigest.Reset();
            _outerDigest.Reset();
            Initialize();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            // 清除敏感数据
            Array.Clear(_keyBuffer, 0, _keyBuffer.Length);
        }

        /// <summary>
        /// 计算 HMAC-SM3 值
        /// </summary>
        public static byte[] ComputeHash(byte[] key, byte[] data)
        {
            using var hmac = new HmacSm3(key);
            hmac.Update(data);
            return hmac.FinalizeHash();
        }

        /// <summary>
        /// 流式计算 HMAC-SM3
        /// </summary>
        public static byte[] ComputeHash(byte[] key, Stream stream)
        {
            using var hmac = new HmacSm3(key);
            byte[] buffer = new byte[4096];
            int bytesRead;

            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                hmac.Update(buffer, 0, bytesRead);
            }

            return hmac.FinalizeHash();
        }
    }
}
