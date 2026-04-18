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
