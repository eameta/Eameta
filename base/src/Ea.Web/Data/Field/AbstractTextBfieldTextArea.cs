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

            InitialValue = GetEdata(DataContext).GetString(Bfield.EntityFieldName);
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