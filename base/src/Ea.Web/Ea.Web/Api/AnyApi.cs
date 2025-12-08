using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ea.Data.Validating;
using Ea.Web.Responsive;
using Ea.Api;
using System.Runtime.InteropServices;
using Ea.Xml;
using Ea.Expressive;
using Ea.Json;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [MultipleResponder]
    [ResponderExtension(typeof(AnyApiResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("bf567803-8738-47e8-b3cf-090689c59f51")] //037856bf3887e847b3cf090689c59f51
    public sealed class AnyApi: AbstractHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        protected override sealed void ProcessRequest()
        {
            try
            {
                Process();
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("AnyApi error: {0}.", GetType()), ex);
                ApiStringReturn apiReturn = new ApiStringReturn();
                if (ex is ValidatingException validatingException)
                {
                    apiReturn.ErrMsg = validatingException.Message;
                }
                else
                {
                    apiReturn.ErrMsg = ex.Message;
                }
                Comb exceptionTypeId;
                if (Kernel.TryGetTypeId(ex.GetType(), out exceptionTypeId))
                {
                    apiReturn.ErrId = exceptionTypeId;
                }
                ReturnJson(JsonUtil.Serialize(Kernel, true, apiReturn));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void Process()
        {
            AnyApiResponderExtension extension = Responder.GetExtension<AnyApiResponderExtension>(RunningContext);
            object result = extension.Execute(RunningContext, ExpressionContext);
            if (result == null)
            {
                return;
            }

            switch (extension.ResponseContentMode)
            {
                case ResponseContentMode.Json:
                    ReturnJson((JsonObject)result);
                    return;

                case ResponseContentMode.ApiJson:
                    ReturnJson(JsonUtil.Serialize(Kernel, true, new ApiRawStringReturn() { Data = ((JsonObject)result).ToString() }));
                    return;

                default:
                    throw new NotImplementedException();
            }
        }
    }
}
