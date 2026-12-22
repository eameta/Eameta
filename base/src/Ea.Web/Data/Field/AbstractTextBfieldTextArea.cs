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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractTextBfieldTextArea<TField> : AbstractBfieldTextArea<TField> where TField : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override int GetRows()
        {
            if (Rows > 0)
            {
                return Rows;
            }
            else if (Bfield != null)
            {
                return Bfield.DefaultRowCount > 0 ? Bfield.DefaultRowCount : base.GetRows();
            }
            return base.GetRows();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);
            IsShowClientId = true;
            // 输出数据岛联动所需的属性
            Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
            Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
            Attributes.Add(HtmlAttribute.DataBfield, Bfield.Name);
            Attributes.Add(HtmlAttribute.DataField, Bfield.EntityFieldName);

            InitialValue = data.GetString(Bfield.EntityFieldName);

            // 复用文本输入控件的客户端数据岛联动
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".TextBfieldInput();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            string value;
            if (TryGetPostBackValue(out value))
            {
                data[Bfield.EntityFieldName] = value;
            }
        }
    }
}