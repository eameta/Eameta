using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable
{
   /// <summary>
   /// 导入后保存接口
   /// </summary>
   public interface IImportSaving
   {
      /// <summary>
      /// 新增数据
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="data"></param>
      void Add(IRunningContext runningContext, Edata data);

      /// <summary>
      /// 修改数据
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="data"></param>
      void Modify(IRunningContext runningContext, Edata data);
   }
}
