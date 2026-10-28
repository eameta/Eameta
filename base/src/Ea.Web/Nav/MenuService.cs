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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Ea.Meta;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IMenuService))]
    sealed class MenuService : AbstractPrimaryMetaModelService, IMenuService
    {
        private Dictionary<Comb, MenuTree> dictionary;
        private IList<MenuTree> trees;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<MenuTree> Trees
        {
            get { return trees; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MenuTree Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="menuTree"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out MenuTree menuTree)
        {
            return dictionary.TryGetValue(id, out menuTree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            dictionary = new Dictionary<Comb, MenuTree>();
            foreach (MenuTree tree in MetaUtil.GetAllEvery<MenuTree>(runningContext, MenuTree.META_PATH_ROOT, MetaSearchDepth.Children, true))
            {
                dictionary.Add(tree.Id, tree);
            }

            trees = new List<MenuTree>(dictionary.Values);
            ((List<MenuTree>) trees).Sort(delegate(MenuTree tree1, MenuTree tree2)
                                                        {
                                                            return String.Compare(tree1.DisplayName.Get(runningContext),
                                                                                         tree2.DisplayName.Get(runningContext),
                                                                                         true,
                                                                                         CultureInfo.CurrentCulture);
                                                        });
            trees = ((List<MenuTree>) trees).AsReadOnly();
        }
    }
}
