using System;
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CombTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (CombType); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object ReadValue(DataType dataType, AbstractDriver driver, IDataReader reader, int index)
        {
            return driver.FromDbValue(base.ReadValue(dataType, driver, reader, index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="parameter"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        protected override void SetParameter(DataType dataType, AbstractDriver driver, IDataParameter parameter, int index, object value)
        {
            base.SetParameter(dataType, driver, parameter, index, driver.ToDbValue((Comb)value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string ObjectToSql(DataType dataType, AbstractDriver driver, object value)
        {
            return driver.GetValueSql(dataType, value);
        }
    }
}