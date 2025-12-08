using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Acting;
using Ea.Data;
using Ea.Expressive;
using Ea.Expressive.VariableParameters;
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d2567803-e592-4883-a2c9-32f5868efd8c")] //037856d292e58348a2c932f5868efd8c
    public sealed class AnyApiResponderExtension : ResponderExtension
    {
        private const string NAME_OUTPUT = "Output";

        private ActionSet actionSet;

        private DataItemResource outputJsonObject;
        private DataItemResource outputXmlDoc;

        /// <summary>
        /// 请求内容类型
        /// </summary>
        [XmlIgnoreValue(WebRequestContentType.FormUrlEncode)]
        public WebRequestContentType RequestContentType
        {
            get;
            set;
        } = WebRequestContentType.FormUrlEncode;

        /// <summary>
        /// 响应内容模式
        /// </summary>
        [XmlIgnoreValue(ResponseContentMode.Json)]
        public ResponseContentMode ResponseContentMode
        {
            get;
            set;
        } = ResponseContentMode.Json;

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get => actionSet ?? SetActionSet(new ActionSet());
            set => SetActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            actionSet = value;
            return actionSet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            ActionSet.Initialize(runningContext);

            switch (ResponseContentMode)
            {
                case ResponseContentMode.Json:
                    // 待写入JSON
                    outputJsonObject = DataItemResource.Create(typeof(JsonObject), false, ResponderId, NAME_OUTPUT, NAME_OUTPUT)
                        .AddDisplayName(new PlainMultilingualText("待写入Json"));
                    DataResource.Items.Add(outputJsonObject);
                    break;

                case ResponseContentMode.Xml:
                    // 待写入Xml
                    outputXmlDoc = DataItemResource.Create(typeof(XmlDocument), false, ResponderId, NAME_OUTPUT, NAME_OUTPUT)
                        .AddDisplayName(new PlainMultilingualText("待写入Xml"));
                    DataResource.Items.Add(outputXmlDoc);

                    break;

                case ResponseContentMode.Html:
                    break;

                case ResponseContentMode.Binary:
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public object Execute(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            switch (ResponseContentMode)
            {
                case ResponseContentMode.Json:
                    ActionSet.Execute(runningContext, expressionContext);
                    return expressionContext.Parameters.Get(runningContext, outputJsonObject.GlobalName);

                case ResponseContentMode.Xml:
                    ActionSet.Execute(runningContext, expressionContext);
                    return expressionContext.Parameters.Get(runningContext, outputXmlDoc.GlobalName);

                case ResponseContentMode.Html:
                    throw new NotImplementedException();

                case ResponseContentMode.Binary:
                    throw new NotImplementedException();
            }
            throw new NotImplementedException();
        }
    }
}
