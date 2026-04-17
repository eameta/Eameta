using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Web.Api
{
    /// <summary>
    /// 响应者文档查询
    /// </summary>
    [GuidAttribute("b8a79f03-fcf4-4174-b22d-bf966544cbfa")] //039fa7b8f4fc7441b22dbf966544cbfa
    public sealed class ApiDocs: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<ResponderExtension> responderExtensions = new List<ResponderExtension>();
            foreach (ResponderMold apiMold in ResponderMold.GetManager(Kernel).Apis)
            {
                foreach(Responder responder in apiMold.GetResponders(RunningContext))
                {
                    responderExtensions.Add(responder.GetExtension(RunningContext));
                }
            }

            // 按插件和名称排序
            responderExtensions.Sort((re1, re2) =>
            {
                int result = string.Compare(re1.Responder.Mold.GetAddin(Kernel).Title, re2.Responder.Mold.GetAddin(Kernel).Title);
                if (result != 0)
                {
                    return result;
                }
                return string.Compare(re1.GetDesigningDisplayName(RunningContext), re2.GetDesigningDisplayName(RunningContext));
            });

            List<Responder> responders = CUtil.Convert(responderExtensions, re => re.Responder);
            List<ResponderMold> responderMolds = CUtil.Convert(responderExtensions, re => re.Responder.Mold);

            current.SetMulti(responderMolds);
            current.SetMulti(responders);
            current.SetMulti(responderExtensions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<ResponderExtension>().AddMulti<Responder>().AddMulti<ResponderMold>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default);

            HtmlDiv body = CreateBody(Controls);

            Table grid = Table.CreateFirst();
            body.Controls.Add(grid);

            grid.ColumnWith<HtmlText, ResponderExtension>(GetString(UsualText.Name), delegate (HtmlText htmlText, ResponderExtension extension) { htmlText.Value = extension.GetDesigningDisplayName(htmlText.RunningContext); });
            grid.ColumnWith<HtmlText, Responder>(GetString(UsualText.Addin),
                                                                  delegate (HtmlText htmlText, Responder responder)
                                                                  {
                                                                      htmlText.Value = responder.Mold.GetAddin(htmlText.Kernel).Title;
                                                                  });
            grid.ColumnEval<ResponderMold>(GetPropertyString<ResponderMold>(nameof(ResponderMold.ApiMethod)), nameof(ResponderMold.ApiMethod)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnDisplayName<ResponderExtension>(GetString(UsualMetaModel.Module), nameof(ResponderExtension.Module));
            grid.ColumnWith<HtmlText, Responder>(GetString(UsualText.Path),
                                                                  delegate (HtmlText htmlText, Responder responder)
                                                                  {
                                                                      htmlText.Value = responder.Path;
                                                                  });
            grid.ColumnHtmlA<Responder>(GetString(UsualText.Detail), delegate (HtmlA htmlA, Responder responder)
                {
                    Type docType;
                    if (!AbstractApiDoc.GetDocFactory(htmlA.Kernel).TryFind(responder.Mold.Type, out docType))
                    {
                        docType = typeof(ApiDoc);
                    }

                    htmlA.SetResponder(docType)
                        .AddParameter(AbstractApiDoc.PARAM_KEY, responder.Key);
                }).AddAllCss(TextCssName.TextCenter);
        }
    }
}
