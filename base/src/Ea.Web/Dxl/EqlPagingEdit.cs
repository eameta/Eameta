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

using Ea.Json;
using Ea.Dxl;
using Ea.Expressive.SystemParameters;
using Ea.Web.UI;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EqlPagingEdit: Control
    {
        private const string Js = @"(function(options){
    $('#' + options.select).on('change', function(){
        var type = $(this).val();
        $('#' + options.number).hide();
        $('#' + options.size).hide();
        $('#' + options.offset).hide();
        $('#' + options.next).hide();
        $('#' + options.limit).hide();
        if (type === 'EqlNumberPaging'){
            $('#' + options.number).show();
            $('#' + options.size).show();
        }else if (type === 'EqlOffsetPaging'){
            $('#' + options.offset).show();
            $('#' + options.limit).show();
        }else if (type === 'EqlKeyPaging'){
            $('#' + options.next).show();
            $('#' + options.limit).show();
        }
    });
})";

        private readonly HtmlSelect<string> typeSelect;

        private readonly HtmlDiv numberContainer;
        private readonly HtmlInputInt32 numberInput;

        private readonly HtmlDiv sizeContainer;
        private readonly HtmlInputInt32 sizeInput;

        private readonly HtmlDiv offsetContainer;
        private readonly HtmlInputInt32 offsetInput;

        private readonly HtmlDiv nextContainer;
        private readonly HtmlInputString nextInput;

        private readonly HtmlDiv limitContainer;
        private readonly HtmlInputInt32 limitInput;

        /// <summary>
        /// 
        /// </summary>
        public EqlPagingEdit()
        {
            HtmlDiv formRow = new HtmlDiv();
            Controls.Add(formRow.AddCss(LayoutCssName.Row));

            typeSelect = new HtmlSelect<string>();
            Create<HtmlDiv>().AddCss(LayoutCssName.Col4)
                .Append(new HtmlLabel() { ForControl = typeSelect }.SetContent("分页方式"))
                .Append(typeSelect.AddCss(FormCssName.FormControl).SetIsShowClientId(true))
                .AppendTo(formRow.Controls);
            typeSelect.SortEnable = false;

            numberInput = new HtmlInputInt32();
            numberContainer = Create<HtmlDiv>().AddCss(LayoutCssName.Col4).SetIsShowClientId(true)
                .Append(new HtmlLabel() { ForControl = numberInput }.SetContent("页码"))
                .Append(numberInput.AddCss(FormCssName.FormControl))
                .AppendTo<HtmlDiv>(formRow.Controls);

            sizeInput = new HtmlInputInt32();
            sizeContainer = Create<HtmlDiv>().AddCss(LayoutCssName.Col4).SetIsShowClientId(true)
                .Append(new HtmlLabel() { ForControl = sizeInput }.SetContent("每页记录数"))
                .Append(sizeInput.AddCss(FormCssName.FormControl))
                .AppendTo<HtmlDiv>(formRow.Controls);

            offsetInput = new HtmlInputInt32();
            offsetContainer = Create<HtmlDiv>().AddCss(LayoutCssName.Col4).SetIsShowClientId(true)
                .Append(new HtmlLabel() { ForControl = offsetInput }.SetContent("偏移数"))
                .Append(offsetInput.AddCss(FormCssName.FormControl))
                .AppendTo<HtmlDiv>(formRow.Controls);

            nextInput = new HtmlInputString();
            nextContainer = Create<HtmlDiv>().AddCss(LayoutCssName.Col4).SetIsShowClientId(true)
                .Append(new HtmlLabel() { ForControl = nextInput }.SetContent("下一记录键值"))
                .Append(nextInput.AddCss(FormCssName.FormControl))
                .AppendTo<HtmlDiv>(formRow.Controls);

            limitInput = new HtmlInputInt32();
            limitContainer = Create<HtmlDiv>().AddCss(LayoutCssName.Col4).SetIsShowClientId(true)
                .Append(new HtmlLabel() { ForControl = limitInput }.SetContent("最大记录限制"))
                .Append(limitInput.AddCss(FormCssName.FormControl))
                .AppendTo<HtmlDiv>(formRow.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            numberInput.InitialValue = 1;
            sizeInput.InitialValue = 20;
            offsetInput.InitialValue = 0;
            limitInput.InitialValue = 20;
            nextInput.InitialValue = String.Empty;

            Eql eql = DataContext.Get<Eql>();

            typeSelect.AddOption(GetString<EqlNumberPaging>(), typeof(EqlNumberPaging).Name);
            typeSelect.AddOption(GetString<EqlOffsetPaging>(), typeof(EqlOffsetPaging).Name);
            typeSelect.AddOption(GetString<EqlKeyPaging>(), typeof(EqlKeyPaging).Name);

            if (eql.Paging != null)
            {
                if (eql.Paging is EqlNumberPaging)
                {
                    EqlNumberPaging numberPaging = (EqlNumberPaging)eql.Paging;
                    numberInput.InitialValue = numberPaging.Number;
                    sizeInput.InitialValue = numberPaging.Size;
                    typeSelect.InitialValue = typeof(EqlNumberPaging).Name;

                    offsetContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    limitContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    nextContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                }
                else if (eql.Paging is EqlOffsetPaging)
                {
                    EqlOffsetPaging offsetPaging = (EqlOffsetPaging)eql.Paging;
                    offsetInput.InitialValue = offsetPaging.Offset;
                    limitInput.InitialValue = offsetPaging.Limit;
                    typeSelect.InitialValue = typeof(EqlOffsetPaging).Name;

                    numberContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    sizeContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    nextContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                }
                else if (eql.Paging is EqlKeyPaging)
                {
                    EqlKeyPaging keyPaging = (EqlKeyPaging)eql.Paging;
                    nextInput.InitialValue = keyPaging.Next;
                    limitInput.InitialValue = keyPaging.Limit;
                    typeSelect.InitialValue = typeof(EqlKeyPaging).Name;

                    numberContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    sizeContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                    offsetContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                }
            }
            else
            {
                typeSelect.InitialValue = typeof(EqlNumberPaging).Name;

                offsetContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                limitContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                nextContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            JsonObject jsOptions = new JsonObject()
                .AddValue("select", typeSelect.ClientId)
                .AddValue("number", numberContainer.ClientId)
                .AddValue("size", sizeContainer.ClientId)
                .AddValue("offset", offsetContainer.ClientId)
                .AddValue("limit", limitContainer.ClientId)
                .AddValue("next", nextContainer.ClientId);

            Script.RegisterAfterJs(new JavascriptBuilder().Append(Js).LeftBracket().Append(jsOptions).RightBracketSemicolon());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Eql eql = DataContext.Get<Eql>();
            string typeName = typeSelect.GetPostBackValue();
            switch (typeName)
            {
                case nameof(EqlNumberPaging):
                    eql.Paging = new EqlNumberPaging() { Number = numberInput.GetPostBackValue(), Size = sizeInput.GetPostBackValue() };
                    break;

                case nameof(EqlOffsetPaging):
                    eql.Paging = new EqlOffsetPaging() { Offset = offsetInput.GetPostBackValue(), Limit = limitInput.GetPostBackValue() };
                    break;

                case nameof(EqlKeyPaging):
                    eql.Paging = new EqlKeyPaging() { Next = nextInput.GetPostBackValue(), Limit = limitInput.GetPostBackValue() };
                    break;

                default:
                    throw new NotSupportedException();
            }
        }
    }
}
