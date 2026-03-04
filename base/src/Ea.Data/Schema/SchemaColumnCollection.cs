using Ea.Collections;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchemaColumnCollection : ListValue<string, SchemaColumn>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="column"></param>
        public void Add(SchemaColumn column)
        {
            ArgumentValidation.CheckNull("column", column);
            AddImpl(column.Name, column);
            column.UniqueInteger = Count;
        }
    }
}