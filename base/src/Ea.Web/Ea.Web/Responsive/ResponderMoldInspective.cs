using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ResponderMoldInspective: IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            List<ResponderMold> list = new List<ResponderMold>(ResponderMold.GetManager(runningContext.Kernel).GetAll());
            list.Sort(delegate(ResponderMold mold1, ResponderMold mold2)
                             {
                                 return String.Compare(mold1.Type.FullName, mold2.Type.FullName);
                             });
            builder.AppendFormat("Total {0}", list.Count).AppendLine();
            builder.AppendLine("------------ LIST ------------");
            foreach (ResponderMold mold in list)
            {
                builder.AppendFormat("{0} ({1}) @{2}", mold.Type.FullName, mold.Path, mold.Type.Module.Name).AppendLine();
            }
            return builder.ToString();
        }
    }
}
