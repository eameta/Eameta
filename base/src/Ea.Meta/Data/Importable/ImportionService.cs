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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Data.Importable
{
   /// <summary>
   /// 
   /// </summary>
   [Service(typeof(ImportionService), typeof(ImportPlanService))]
   public class ImportionService: AbstractService
   {
      private ConcurrentDictionary<Comb, Importion> cache;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="id"></param>
      /// <returns></returns>
      public Importion Get(IRunningContext runningContext, Comb id)
      {
         return cache.GetOrAdd(id, new Creator(runningContext).Get);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="importion"></param>
      public void Register(Importion importion)
      {
         cache.TryAdd(importion.Id, importion);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="runningContext"></param>
      protected override void OnStart(IRunningContext runningContext)
      {
         cache = new ConcurrentDictionary<Comb, Importion>();
      }

      /// <summary>
      /// 
      /// </summary>
      private sealed class Creator
      {
         private readonly IRunningContext runningContext;

         public Creator(IRunningContext runningContext)
         {
            this.runningContext = runningContext;
         }

         public Importion Get(Comb id)
         {
            string temporaryDirectoryPath = runningContext.Kernel.TempDir.GetDirectoryPath(id);
            string xml = File.ReadAllText(Path.Combine(temporaryDirectoryPath, Importion.XML));
            Importion importion = XmlUtil.Deserialize<Importion>(runningContext.Kernel, xml);
            importion.Initialize(runningContext);
            return importion;
         }
      }
   }
}
