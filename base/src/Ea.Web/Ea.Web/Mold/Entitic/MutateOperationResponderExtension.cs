using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [EntityResponderExtension(HasId = NullableBoolean.True, IsTable = NullableBoolean.True)]
    [OperationResponderExtension(typeof(MutateOperation))]
    public abstract class MutateOperationResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        protected MutateOperationResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="bentity"></param>
        /// <param name="mutateOperation"></param>
        /// <param name="responderId"></param>
        protected MutateOperationResponderExtension(Kernel kernel, Type moldType, Bentity bentity, MutateOperation mutateOperation, Comb responderId)
            : base(kernel, moldType, bentity.Entity, mutateOperation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public MutateOperation MutateOperation
        {
            get { return (MutateOperation)BentityOperation; }
        }
    }
}