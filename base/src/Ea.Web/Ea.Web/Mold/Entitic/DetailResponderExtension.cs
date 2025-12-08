using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(QueryOperation))]
    [EntityResponderExtension(HasId = NullableBoolean.True)]
    [XmlSerializable]
    [GuidAttribute("3dd77403-a9ea-4bfb-82be-2a5e5910d009")] //0374d73deaa9fb4b82be2a5e5910d009
    public sealed class DetailResponderExtension : AbstractDetailResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public DetailResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public DetailResponderExtension(IRunningContext runningContext, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext, typeof(Detail), bentity, operation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static DetailResponderExtension FindFirst(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            foreach (Responder responder in ResponderMold.GetManager(runningContext.Kernel).Get(typeof (Detail)).GetResponders(runningContext))
            {
                DetailResponderExtension detailResponderExtension = (DetailResponderExtension) responder.GetExtension(runningContext);
                if (detailResponderExtension.EntityName == entityName)
                {
                    return detailResponderExtension;
                }
            }
            return null;
        }
    }
}