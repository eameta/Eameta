// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable.Source
{
   /// <summary>
   /// 导入模版数据源处理器
   /// </summary>
   public abstract class ImportPlanSourceHandler
   {
      /// <summary>
      /// 是否支持参数
      /// </summary>
      public virtual bool IsSupportParameter
      {
         get { return false; }
      }

      /// <summary>
      /// 支持的数据文件扩展名
      /// </summary>
      public abstract string[] Extensions { get; }

      /// <summary>
      /// 侦测来源数据的数据项
      /// </summary>
      /// <param name="importion"></param>
      /// <returns></returns>
      public abstract List<ImportPlanSourceItem> DetectSourceItems(Importion importion);

      /// <summary>
      /// 侦测来源数据数量
      /// </summary>
      /// <param name="importion"></param>
      /// <returns></returns>
      public abstract int DetectCount(Importion importion);

      /// <summary>
      /// 
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="importion"></param>
      public abstract void GenerateIntermediateData(IRunningContext runningContext, Importion importion);

      /// <summary>
      /// 检测来源数据文件是否能正常打开（不验证内容格式细节）
      /// </summary>
      /// <param name="importion"></param>
      /// <returns></returns>
      public abstract bool TestOpen(Importion importion);

      /// <summary>
      /// 是否存在目标工作簿
      /// </summary>
      /// <param name="importion"></param>
      /// <returns></returns>
      public virtual bool HasTargetSheet(Importion importion)
      {
         return true;
      }

      /// <summary>
      /// 获取工作簿名称集合
      /// </summary>
      /// <param name="importion"></param>
      /// <returns></returns>
      public virtual string[] GetSheetNames(Importion importion)
      {
         return new string[] {String.Empty};
      }
   }
}
