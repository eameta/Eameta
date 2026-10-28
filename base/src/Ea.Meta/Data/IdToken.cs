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

using Ea.Json;
using Ea.Net;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("975d9103-4258-4471-a818-a7056a432108")] //03915d9758427144a818a7056a432108
    public sealed class IdToken
    {
        /// <summary>
        /// 
        /// </summary>
        public IdToken()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        public IdToken(Comb id, string token)
        {
            Id = id;
            Token = token;
        }

        /// <summary>
        /// 主键
        /// </summary>
        public Comb Id { get; set; }

        /// <summary>
        /// 标志
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// HTML格式标志
        /// </summary>
        public string TokenHtml { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonObject ToJson()
        {
            JsonObject json = new JsonObject()
                .AddValue(nameof(Id), Id)
                .AddValue(nameof(Token), Token ?? string.Empty);
            if (TokenHtml != null)
            {
                json.AddValue(nameof(TokenHtml), TokenHtml);
            }
            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="forest"></param>
        /// <returns></returns>
        public static List<IdToken> ToIdTokens(IRunningContext runningContext, EdataForest forest)
        {
            ArgumentValidation.CheckNull(nameof(forest), forest);
            List<IdToken> idTokens = new List<IdToken>();
            foreach(EdataTree tree in forest.Trees)
            {
                RecursiveTree(runningContext, tree, idTokens);
            }
            return idTokens;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="idTokens"></param>
        private static void RecursiveTree(IRunningContext runningContext, EdataTree root, List<IdToken> idTokens)
        {
            idTokens.Add(new IdToken(root.Value.Id, root.Value.GetToken(runningContext.Kernel)) { TokenHtml = BuildTokenHtml(runningContext, root) });
            foreach(EdataTree child in root.Children)
            {
                RecursiveTree(runningContext, child, idTokens);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="tree"></param>
        /// <returns></returns>
        private static string BuildTokenHtml(IRunningContext runningContext, EdataTree tree)
        {
            Edata data = tree.Value;
            EntityTree entityTree = data.Entity.Tree;
            string token = data.GetToken(runningContext.Kernel);
            return $@"<span class=""level{data.GetInt32(entityTree.LevelFieldName)}""></span>{HttpUtil.HtmlEncode(token)}";
        }
    }
}
