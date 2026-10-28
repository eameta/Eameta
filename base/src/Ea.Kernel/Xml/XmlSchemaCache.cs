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
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// XSD 生成结果的缓存：以「生成参数 + 环境指纹」为键，存放于 <see cref="Kernel.EraConfigCache"/>。
    /// </summary>
    /// <remarks>
    /// <para>键 = XSD_{格式版本}_{模式}_{是否含说明}_{界面语言}_{环境指纹}_{根类型指纹}。环境指纹取「内核版本 + 全部可 Xml 序列化类型
    /// （全名 + 类型标识）」的短哈希：插件增删类型、类型标识或平台版本变化都会自动换键，旧键由缓存自身的过期清理回收。</para>
    /// <para>说明（annotation）文案取自内核资源、随界面语言变化，因此界面语言也是键的一部分：同一内核下不同语言各存一份结果。
    /// 否则先按某一种语言生成的结果会被另一种语言的请求命中，表现为语言切换后说明文案不跟随（不含说明时语言不参与键）。</para>
    /// <para>缓存只是优化：读写异常（如底层文件被锁）与超出单条容量的结果都按「未命中 / 不缓存」处理，不影响生成本身。</para>
    /// <para>注意：资源变更（改文案）不会改变指纹；改文案、改语言相关口径或改生成逻辑（含说明提供者）后需要
    /// 调用 <see cref="Clear"/>（或提升格式版本）才能立即生效。</para>
    /// </remarks>
    internal static class XmlSchemaCache
    {
        /// <summary>
        /// 键前缀（清理用）
        /// </summary>
        internal const string KEY_PREFIX = "XSD_";

        /// <summary>
        /// 生成口径版本：生成逻辑或说明提供者变更后必须提升，否则会继续命中旧结果
        /// </summary>
        private const string FORMAT_VERSION = "2";

        /// <summary>
        /// 单条缓存上限（字节）：超过则放弃缓存，避免大体积的全量 XSD 冲击缓存库
        /// </summary>
        private const int MAX_VALUE_BYTES = 1024 * 1024;

        /// <summary>
        /// 短哈希的 16 进制字符数
        /// </summary>
        private const int HASH_CHARS = 16;

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 尝试取缓存
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否包含说明。</param>
        /// <param name="rootTypes">根类型集合。</param>
        /// <param name="xsd">缓存内容。</param>
        /// <returns>是否命中。</returns>
        internal static bool TryGet(Kernel kernel, XmlSchemaMode mode, bool includeAnnotation, IEnumerable<Type> rootTypes, out string xsd)
        {
            xsd = null;

            byte[] data;
            try
            {
                if (!kernel.EraConfigCache.TryGet(BuildKey(kernel, mode, includeAnnotation, rootTypes), out data) || data == null)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Debug("读取 XSD 缓存失败，按未命中处理。", ex);
                return false;
            }

            xsd = Encoding.UTF8.GetString(data);
            return true;
        }

        /// <summary>
        /// 写缓存
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否包含说明。</param>
        /// <param name="rootTypes">根类型集合。</param>
        /// <param name="xsd">生成结果。</param>
        internal static void Save(Kernel kernel, XmlSchemaMode mode, bool includeAnnotation, IEnumerable<Type> rootTypes, string xsd)
        {
            if (String.IsNullOrEmpty(xsd))
            {
                return;
            }

            byte[] data = Encoding.UTF8.GetBytes(xsd);
            if (data.Length > MAX_VALUE_BYTES)
            {
                Logger.DebugFormat("XSD 结果 {0} 字节，超过缓存上限 {1} 字节，跳过缓存。", data.Length, MAX_VALUE_BYTES);
                return;
            }

            try
            {
                kernel.EraConfigCache.Save(BuildKey(kernel, mode, includeAnnotation, rootTypes), data);
            }
            catch (Exception ex)
            {
                Logger.Debug("写入 XSD 缓存失败，跳过缓存。", ex);
            }
        }

        /// <summary>
        /// 清理本内核的全部 XSD 缓存（说明文案或生成口径变更后强制重算）
        /// </summary>
        /// <param name="kernel">内核。</param>
        internal static void Clear(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            try
            {
                kernel.EraConfigCache.DeleteByPrefix(KEY_PREFIX);
            }
            catch (Exception ex)
            {
                Logger.Debug("清理 XSD 缓存失败。", ex);
            }
        }

        /// <summary>
        /// 构造缓存键
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否包含说明。</param>
        /// <param name="rootTypes">根类型集合。</param>
        /// <returns>缓存键。</returns>
        internal static string BuildKey(Kernel kernel, XmlSchemaMode mode, bool includeAnnotation, IEnumerable<Type> rootTypes)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            return String.Concat(KEY_PREFIX,
                                 FORMAT_VERSION,
                                 "_",
                                 ((int)mode).ToString(CultureInfo.InvariantCulture),
                                 "_",
                                 includeAnnotation ? "1" : "0",
                                 "_",
                                 BuildCultureTag(includeAnnotation),
                                 "_",
                                 BuildEnvironmentFingerprint(kernel),
                                 "_",
                                 BuildRootsFingerprint(rootTypes));
        }

        /// <summary>
        /// 说明语言标签：注解文案取自内核资源、随界面语言变化，必须参与缓存键，
        /// 否则先按某一种语言生成的结果会被另一种语言的请求命中。
        /// 不含说明时语言不影响结果，统一记 <c>-</c>。
        /// </summary>
        /// <param name="includeAnnotation">是否包含说明。</param>
        /// <returns>语言标签。</returns>
        private static string BuildCultureTag(bool includeAnnotation)
        {
            if (!includeAnnotation)
            {
                return "-";
            }

            string name = CultureInfo.CurrentUICulture.Name;
            return String.IsNullOrEmpty(name) ? "-" : name;
        }

        /// <summary>
        /// 环境指纹：内核版本 + 全部可 Xml 序列化类型（全名 + 类型标识）的短哈希
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <returns>指纹。</returns>
        internal static string BuildEnvironmentFingerprint(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            StringBuilder builder = new StringBuilder();
            builder.Append("version=").Append(Kernel.Version).Append('\n');

            List<string> entries = new List<string>();
            foreach (XmlClass xmlClass in XmlClass.GetPool(kernel).GetAll())
            {
                entries.Add(String.Concat(xmlClass.Type.FullName, "|", xmlClass.Id.ToString()));
            }

            // 类型集合的枚举顺序不保证稳定，排序后再哈希
            entries.Sort(StringComparer.Ordinal);
            foreach (string entry in entries)
            {
                builder.Append(entry).Append('\n');
            }

            return ShortHash(builder.ToString());
        }

        /// <summary>
        /// 根类型指纹（与传入顺序无关）
        /// </summary>
        /// <param name="rootTypes">根类型集合。</param>
        /// <returns>指纹。</returns>
        private static string BuildRootsFingerprint(IEnumerable<Type> rootTypes)
        {
            List<string> names = new List<string>();
            if (rootTypes != null)
            {
                foreach (Type type in rootTypes)
                {
                    if (type != null)
                    {
                        names.Add(type.FullName);
                    }
                }
            }

            names.Sort(StringComparer.Ordinal);
            return ShortHash(String.Join("\n", names.ToArray()));
        }

        /// <summary>
        /// 取文本的短哈希（SHA-256 的前若干 16 进制字符）
        /// </summary>
        /// <param name="text">待哈希文本。</param>
        /// <returns>短哈希。</returns>
        private static string ShortHash(string text)
        {
            byte[] hash;
            using (SHA256 sha = SHA256.Create())
            {
                hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text ?? String.Empty));
            }

            StringBuilder builder = new StringBuilder(HASH_CHARS);
            for (int index = 0; index < hash.Length && builder.Length < HASH_CHARS; index++)
            {
                builder.Append(hash[index].ToString("x2", CultureInfo.InvariantCulture));
            }

            return builder.ToString();
        }
    }
}
