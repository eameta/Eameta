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

using Ea.Web.Data.File;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Web.Appearance
{
    /// <summary>
    /// 应用外观
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("70369d03-f111-4b7f-9dab-fb4bdde703b6")] //039d367011f17f4b9dabfb4bdde703b6
    public sealed class ApplicationAppearance : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = $"{WebUtil.META_PATH_SEGMENT_WEB}{MetaUtil.PATH_SEPARATOR}Appearance";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = $"{META_PATH_ROOT}{MetaUtil.PATH_SEPARATOR}{nameof(ApplicationAppearance)}";

        /// <summary>
        /// 通用分页导航布局
        /// </summary>
        public SnippetPresenceKey PaginationNavPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取分页导航区
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsurePaginationNavPresenceKey(IRunningContext runningContext)
        {
            if (PaginationNavPresenceKey != null)
            {
                return PaginationNavPresenceKey;
            }

            SnippetPresence paginationNav = PaginationNav.CreateSnippetPresence(runningContext, "通用分页导航区");
            PaginationNavPresenceKey = paginationNav.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, paginationNav),
                MetaUtil.CreateSetCommand(paginationNav),
                MetaUtil.CreateSetCommand(this));

            return PaginationNavPresenceKey;
        }

        /// <summary>
        /// 表文件查看布局
        /// </summary>
        public SnippetPresenceKey BentityFileViewPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取表文件查看
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureBentityFileViewPresenceKey(IRunningContext runningContext)
        {
            EnsureBentityFileViewPresenceKeys(runningContext);
            return BentityFileViewPresenceKey;
        }

        /// <summary>
        /// 表文件查看布局
        /// </summary>
        public SnippetPresenceKey BentityFileThumbPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取表文件查看
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureBentityFileThumbPresenceKey(IRunningContext runningContext)
        {
            EnsureBentityFileViewPresenceKeys(runningContext);
            return BentityFileThumbPresenceKey;
        }

        /// <summary>
        /// 表文件视频查看布局
        /// </summary>
        public SnippetPresenceKey BentityFileVideoPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取表文件视频查看
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureBentityFileVideoPresenceKey(IRunningContext runningContext)
        {
            EnsureBentityFileViewPresenceKeys(runningContext);
            return BentityFileVideoPresenceKey;
        }

        /// <summary>
        /// 表文件列表查看布局
        /// </summary>
        public SnippetPresenceKey BentityFileListViewPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取表文件列表查看
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureBentityFileListViewPresenceKey(IRunningContext runningContext)
        {
            EnsureBentityFileListViewPresenceKeys(runningContext);
            return BentityFileListViewPresenceKey;
        }

        /// <summary>
        /// 表文件列表缩略图查看布局
        /// </summary>
        public SnippetPresenceKey BentityFileListThumbPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 确保获取表文件列表缩略图查看
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureBentityFileListThumbPresenceKey(IRunningContext runningContext)
        {
            EnsureBentityFileListViewPresenceKeys(runningContext);
            return BentityFileListThumbPresenceKey;
        }

        /// <summary>
        /// 确保获取表文件查看的内置自定义控件（普通、缩略图与视频）
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureBentityFileViewPresenceKeys(IRunningContext runningContext)
        {
            List<ICommand> commands = null;
            SnippetPresence snippetPresence;

            if (!IsPresenceExists(runningContext, BentityFileViewPresenceKey))
            {
                snippetPresence = BentityFileView.CreateSnippetPresence(runningContext, false, "通用表文件查看",
                    BentityFileViewPresenceKey == null ? default : BentityFileViewPresenceKey.Id);
                BentityFileViewPresenceKey = snippetPresence.SnippetPresenceKey;
                if (commands == null)
                {
                    commands = new List<ICommand>();
                }
                commands.Add(MetaUtil.CreateSetCommand(snippetPresence));
            }

            if (!IsPresenceExists(runningContext, BentityFileThumbPresenceKey))
            {
                snippetPresence = BentityFileView.CreateSnippetPresence(runningContext, true, "通用表文件缩略图",
                    BentityFileThumbPresenceKey == null ? default : BentityFileThumbPresenceKey.Id);
                BentityFileThumbPresenceKey = snippetPresence.SnippetPresenceKey;
                if (commands == null)
                {
                    commands = new List<ICommand>();
                }
                commands.Add(MetaUtil.CreateSetCommand(snippetPresence));
            }

            if (!IsPresenceExists(runningContext, BentityFileVideoPresenceKey))
            {
                snippetPresence = BentityFileView.CreateVideoSnippetPresence(runningContext, "通用表文件视频查看",
                    BentityFileVideoPresenceKey == null ? default : BentityFileVideoPresenceKey.Id);
                BentityFileVideoPresenceKey = snippetPresence.SnippetPresenceKey;
                if (commands == null)
                {
                    commands = new List<ICommand>();
                }
                commands.Add(MetaUtil.CreateSetCommand(snippetPresence));
            }

            if (commands == null)
            {
                return;
            }

            commands.Add(MetaUtil.CreateSetCommand(this));
            runningContext.Transact("补齐通用表文件查看的内置自定义控件（普通、缩略图与视频）。", commands.ToArray());
        }

        /// <summary>
        /// 确保获取表文件列表查看的内置自定义控件（普通与缩略图）
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureBentityFileListViewPresenceKeys(IRunningContext runningContext)
        {
            List<ICommand> commands = null;
            SnippetPresence snippetPresence;

            if (!IsPresenceExists(runningContext, BentityFileListViewPresenceKey))
            {
                snippetPresence = BentityFileListView.CreateSnippetPresence(runningContext, false, "通用表文件列表查看",
                    BentityFileListViewPresenceKey == null ? default : BentityFileListViewPresenceKey.Id);
                BentityFileListViewPresenceKey = snippetPresence.SnippetPresenceKey;
                if (commands == null)
                {
                    commands = new List<ICommand>();
                }
                commands.Add(MetaUtil.CreateSetCommand(snippetPresence));
            }

            if (!IsPresenceExists(runningContext, BentityFileListThumbPresenceKey))
            {
                snippetPresence = BentityFileListView.CreateSnippetPresence(runningContext, true, "通用表文件列表缩略图查看",
                    BentityFileListThumbPresenceKey == null ? default : BentityFileListThumbPresenceKey.Id);
                BentityFileListThumbPresenceKey = snippetPresence.SnippetPresenceKey;
                if (commands == null)
                {
                    commands = new List<ICommand>();
                }
                commands.Add(MetaUtil.CreateSetCommand(snippetPresence));
            }

            if (commands == null)
            {
                return;
            }

            commands.Add(MetaUtil.CreateSetCommand(this));
            runningContext.Transact("补齐通用表文件列表查看的内置自定义控件（普通与缩略图）。", commands.ToArray());
        }

        /// <summary>
        /// 判断指定的自定义控件指针是否存在且可解析
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static bool IsPresenceExists(IRunningContext runningContext, SnippetPresenceKey key)
        {
            return key != null && key.TryGet(runningContext, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ApplicationAppearance GetInstance([DisallowNull] IRunningContext runningContext)
        {
            return runningContext.Service<IApplicationAppearanceService>().Model;
        }
    }
}
