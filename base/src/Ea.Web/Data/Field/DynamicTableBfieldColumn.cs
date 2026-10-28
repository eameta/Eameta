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
using Ea.Data;
using Ea.Json;
using Ea.Net;
using Ea.UI;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DynamicTableBfieldColumn<T> : DynamicTableBfieldColumn
        where T : Bfield
    {
        private T bfieldCache;

        /// <summary>
        /// 
        /// </summary>
        protected T Bfield
        {
            get { return bfieldCache ??= (T) GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            SetAlign();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();
            SetAlign();
        }

        /// <summary>
        /// 
        /// </summary>
        private void SetAlign()
        {
            switch(Bfield.GetTextAlign())
            {
                case TextAlign.Center:
                    CssName.Add(TextCssName.TextCenter);
                    break;

                case TextAlign.Right:
                    CssName.Add(TextCssName.TextEnd);
                    break;

                default:
                    CssName.Add(TextCssName.TextStart);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderHeadContent(HtmlWriter writer)
        {
            try
            {
                HttpUtil.HtmlEncode(Bfield.DisplayName.Get(RunningContext) ?? BfieldName, writer);
            }
            catch (Exception ex)
            {
                if (IsDesigningControl)
                {
                    HttpUtil.HtmlEncode($"{BfieldName}", writer);
                }
                Register(ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnOptions"></param>
        /// <param name="bentityRuntimeAccess"></param>
        protected override void BuildColumnOptions(JsonObject columnOptions, BentityRuntimeAccess bentityRuntimeAccess)
        {
            base.BuildColumnOptions(columnOptions, bentityRuntimeAccess);

            JsonArray fields = new JsonArray();
            foreach(EntityField entityField in Bfield.EntityFields)
            {
                fields.Add(entityField.Name);
            }
            columnOptions.Add("fields", fields)
                .AddValue("bfield", Bfield.Name)
                .AddValue("align", Bfield.GetTextAlign().ToString());

            BfieldRuntimeAccess bfieldRuntimeAccess = bentityRuntimeAccess.EnsureGet(Bfield.Name);
            columnOptions.AddValue("readable", bfieldRuntimeAccess.IsReadable());

            if (Bfield.GetIsInputable(RunningContext))
            {
                columnOptions.AddValue("writable", bfieldRuntimeAccess.IsWritable())
                    .AddValue("dynamicEditable", bfieldRuntimeAccess.IsDynamic);
            }
            else
            {
                columnOptions.AddValue("writable", false)
                    .AddValue("dynamicEditable", false);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class DynamicTableBfieldColumn : DynamicTableColumn, IBfieldControl
    {
        /// <summary>
        /// 实体表名
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 表字段名
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }
    }
}