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
using Ea.Data.FileStoring;
using Ea.Web.Data.File;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 文件字段的格式化器：让打印数据里输出「文件获取地址」而不是文件 Id。
    /// <para>
    /// 平台的字段格式化器（<see cref="IBfieldFormatter"/>）按字段类型注册，由
    /// <see cref="Ea.Data.Printing.PrintDataBuilder"/> 组装打印数据时套用（找到就用它的返回值，
    /// 找不到再回退字段自身格式化与原始值）。文件字段若不做这一步，打印数据里带出的是文件 Id，
    /// 模板里的图片元素与「图片列」就渲染不出图片。
    /// </para>
    /// <para>
    /// 取地址的做法与平台既有的 <c>GetFileUrl</c> 表达式（见 <c>Ea.Web.Data.File.GetFileUrlExpression</c>）一致：
    /// 先从数据行取出文件 Id，再查出文件数据行，最后交给 <see cref="FileGet.CreateUrl"/> 生成平台内地址。
    /// 这里只处理单文件字段（<see cref="AbstractFileBfield"/>）；多文件列表字段
    /// （<see cref="AbstractFileListBfield"/>）保持原值，需要时另做。
    /// </para>
    /// <para>
    /// 之所以放在 Ea.Web 而不是 Ea.Meta：<see cref="FileGet"/> 属于 Web 层，而 Ea.Meta 不能反向引用它；
    /// 格式化器是内核扩展点按类型收集的，实现放哪一层都可以（与 <see cref="Int64BfieldFormatter"/> 同理）。
    /// </para>
    /// </summary>
    public sealed class FileBfieldFormatter : AbstractBfieldFormatter<AbstractFileBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override string Format(IRunningContext runningContext, AbstractFileBfield bfield, Edata data)
        {
            // 文件 Id 存在字段对应的数据列里（与 Int64BfieldFormatter 同一取值口径）
            Comb fileId = data.GetComb(bfield.EntityFieldName);
            if (fileId.IsEmpty)
            {
                return string.Empty;
            }

            // 文件数据行 → 获取地址（与平台的 GetFileUrl 表达式同一做法）
            if (!Inquiry.TryGet(runningContext,
                    BentitySpec.Get<BentityFileBentitySpec>(runningContext).EntityName, fileId, out Edata fileData))
            {
                return string.Empty;
            }

            return FileGet.CreateUrl(runningContext, fileData).ToUrl(runningContext);
        }
    }
}
