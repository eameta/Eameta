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
using System.IO;
using System.Text;
using System.Xml;
using Ea.Json;
using Ea.Web.Responsive;
using System.Reflection;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBaseHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string CONTENT_TYPE_JSON = "application/json";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ExpressionContext expressionContext;
        private ExpressionResource expressionResource;
        
        /// <summary>
        /// 
        /// </summary>
        public Responder Responder
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected IRunningContext RunningContext
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Kernel Kernel
        {
            get { return RunningContext.Kernel; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T Service<T>()
        {
            return RunningContext.Service<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        protected void Transact(ICommand command)
        {
            RunningContext.Transact(command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="command"></param>
        protected void Transact(string comment, ICommand command)
        {
            RunningContext.Transact(comment, command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="commands"></param>
        protected void Transact(string comment, params ICommand[] commands)
        {
            RunningContext.Transact(comment, commands);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="handler"></param>
        protected void Transact(string comment, Action<ITransactionalRunningContext> handler)
        {
            RunningContext.Transact(comment, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Bentity GetBentity(string entityName)
        {
            return Service<IBentityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        protected Bentity GetBentity(int sn)
        {
            return Service<IBentityService>().Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Entity GetEntity(string entityName)
        {
            return Service<IEntityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        protected Entity GetEntity(int sn)
        {
            return Service<IEntityService>().Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpContext HttpContext
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpRequest Request
        {
            get { return HttpContext.Request; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected RequestNameValueAccessObject QueryString
        {
            get { return HttpContext.Request.Query; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected RequestNameValueAccessObject Form
        {
            get { return HttpContext.Request.Form; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpResponse Response
        {
            get { return HttpContext.Response; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionContext ExpressionContext
        {
            get { return expressionContext ??= CreateExpressionContext(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionContext CreateExpressionContext()
        {
            return Responder.GetExtension(RunningContext).CreateExpressionContext(RunningContext, HttpContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionResource ExpressionResource
        {
            get { return expressionResource ??= CreateExpressionResource(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionResource CreateExpressionResource()
        {
            return Responder.GetExtension(RunningContext).ExpressionResource;
        }

        #region 读取输入

        /// <summary>
        /// 读取Post提交的Json格式的内容，并反序列化为指定对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T DeserializeInput<T>()
        {
            Stream stream = Request.Body;
            stream.Seek(0, SeekOrigin.Begin);
            return JsonUtil.Deserialize<T>(Kernel, JsonObject.Deserialize(stream).As<JsonDictionary>());
        }

        /// <summary>
        /// 读取Post提交的Json格式的内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T ReadPostJsonInput<T>() where T : JsonObject
        {
            Stream stream = Request.Body;
            stream.Seek(0, SeekOrigin.Begin);
            return (T) JsonObject.Deserialize(stream);
        }

        /// <summary>
        /// 读取Post提交的XML格式的内容
        /// </summary>
        /// <returns></returns>
        protected XmlDocument ReadPostXmlInput()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            Stream stream = Request.Body;
            stream.Seek(0, SeekOrigin.Begin);
            xmlDoc.Load(stream);
            return xmlDoc;
        }

        /// <summary>
        /// 读取Post提交的内容
        /// </summary>
        /// <returns></returns>
        protected string ReadPostInput()
        {
            Stream stream = Request.Body;
            stream.Seek(0, SeekOrigin.Begin);
            using StreamReader reader = new StreamReader(stream, encoding: Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
            return reader.ReadToEnd();
        }

        #endregion

        /// <summary>
        /// 启用ETag，并比较当前etag和请求的etag，如果相等，则返回304
        /// </summary>
        /// <param name="etag"></param>
        /// <returns></returns>
        protected bool EnableETag(string etag)
        {
            HttpResponse response = Response;

            // 启用缓存
            response.EnableCache(true);
            response.SetETag(etag);
            if (Request.GetETag() == etag)
            {
                Return304();
                return true;
            }

            return false;
        }

        /// <summary>
        /// 启用ETag，并比较当前etag和请求的etag，如果相等，则返回304
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="etag"></param>
        /// <returns></returns>
        protected static bool EnableETag(HttpContext httpContext, string etag)
        {
            HttpResponse response = httpContext.Response;

            // 启用缓存
            response.EnableCache(true);
            response.SetETag(etag);
            if (httpContext.Request.GetETag() == etag)
            {
                Return304(httpContext);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 返回304（内容没有修改）
        /// </summary>
        protected void Return304()
        {
            HttpResponse response = Response;
            response.StatusCode = 304;
            response.StatusDescription = "Not Modified";
            End();
        }

        /// <summary>
        /// 返回304（内容没有修改）
        /// </summary>
        /// <param name="httpContext"></param>
        protected static void Return304(HttpContext httpContext)
        {
            HttpResponse response = httpContext.Response;
            response.StatusCode = 304;
            response.StatusDescription = "Not Modified";
            End(httpContext);
        }

        /// <summary>
        /// 返回404错误（找不到资源）
        /// </summary>
        /// <param name="description"></param>
        protected void Return404(string description)
        {
            HttpResponse response = Response;
            response.StatusCode = 404;
            response.StatusDescription = description ?? String.Empty;
            End();
        }

        /// <summary>
        /// 返回404错误（找不到资源）
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="description"></param>
        protected static void Return404(HttpContext httpContext, string description)
        {
            HttpResponse response = httpContext.Response;
            response.StatusCode = 404;
            response.StatusDescription = description ?? String.Empty;
            End(httpContext);
        }

        /// <summary>
        /// 停止
        /// </summary>
        protected void End()
        {
            Logger.Start("Response end", "Response");
            try
            {
                //HttpContext.CompleteRequest();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="httpContext"></param>
        protected static void End(HttpContext httpContext)
        {
            Logger.Start("Response end", "Response");
            try
            {
                //httpContext.CompleteRequest();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 准备输出纯文本类型的数据
        /// </summary>
        /// <param name="contentType"></param>
        /// <returns></returns>
        protected HttpResponse PrepareResponse(string contentType)
        {
            HttpResponse response = Response;
            response.ContentType = $"{contentType}; charset=utf-8";
            return response;
        }
    }
}
