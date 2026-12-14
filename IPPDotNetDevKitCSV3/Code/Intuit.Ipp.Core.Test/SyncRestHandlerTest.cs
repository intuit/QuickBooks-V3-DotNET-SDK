using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Intuit.Ipp.Core.Rest;
using Intuit.Ipp.Data;
using Intuit.Ipp.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Intuit.Ipp.Core.Test;
using Intuit.Ipp.Exception;
//using Intuit.Ipp.Retry;
using Intuit.Ipp.Core.Test.Common;
using Intuit.Ipp.Utility;

namespace Intuit.Ipp.Core.Test
{
    /// <summary>
    ///This is a test class for SyncRestHandlerTest and is intended
    ///to contain all SyncRestHandlerTest Unit Tests
    ///</summary>
    [TestClass()]
    public class SyncRestHandlerTest
    {
        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        [ClassInitialize]
        public static void SyncRestHandlerInitialize(TestContext testContext)
        {
        }

        ///// <summary>
        ///// Private constructor test
        ///// </summary>
        //[TestMethod]
        //public void SyncRestHandlerEmptyConstructorTest()
        //{
        //    SyncRestHandler_Accessor actual = new SyncRestHandler_Accessor();
        //}

        

        /// <summary>
        /// Prepare request with updated QBO BaseURL.
        /// </summary>
        [TestMethod]
        public void SyncRestHandlerPrepareRequestUpdateBaseURLQBOTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            SyncRestHandler handler = new SyncRestHandler(serviceContext);
            string resourceUri = string.Format("v3/company/{0}/customer", serviceContext.RealmId);
            serviceContext.IppConfiguration.BaseUrl.Qbo = "http://www.intuit.com/";
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.POST, CoreConstants.CONTENTTYPE_APPLICATIONJSON);
            HttpWebRequest request = handler.PrepareRequest(parameters, new Intuit.Ipp.Data.Customer());
            string endpointUri = string.Format("{0}{1}", "http://www.intuit.com/", resourceUri);

            Assert.AreEqual(endpointUri.Trim(), request.RequestUri.ToString().Replace(request.RequestUri.Query, "").Trim());
            Assert.AreEqual(parameters.Verb.ToString(), request.Method.ToString());
            Assert.AreEqual(parameters.ContentType, request.ContentType);
        }

        /// <summary>
        /// Test case for get response
        /// </summary>
        [TestMethod]
        public void GetResponseSuccessTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            IRestHandler handler = new SyncRestHandler(serviceContext);
            string AccountId = "1";
            string resourceUri = string.Format("v3/company/{0}/account/{1}", serviceContext.RealmId, AccountId);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_TEXTXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null);
            string response = handler.GetResponse(request);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response));
        }

        /// <summary>
        /// Test case for Get response with Retry policy
        /// </summary>
        [TestMethod]
        public void GetResponseWithRetrySuccessTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            serviceContext.IppConfiguration.RetryPolicy = new IntuitRetryPolicy(3, TimeSpan.FromSeconds(2));
            IRestHandler handler = new SyncRestHandler(serviceContext);
            string AccountId = "1";
            string resourceUri = string.Format("v3/company/{0}/account/{1}", serviceContext.RealmId, AccountId);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null);
            string response = handler.GetResponse(request);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response));
        }

       
        /// <summary>
        /// Generates status code 401
        /// </summary>
        [TestMethod][Ignore]//no exception for oauth2 as we try to refresh token everytime
        [ExpectedException(typeof(InvalidTokenException))]
        public void GetResponseInvalidTokenExceptionTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            IRestHandler handler = new SyncRestHandler(serviceContext);
            string resourceUri = string.Format("v3/company/{0}/customer", AuthorizationKeysQBO.realmIdIAQBO);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.POST, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            Intuit.Ipp.Data.Customer customer = new Data.Customer();
            HttpWebRequest request = handler.PrepareRequest(parameters, customer);
            string response = handler.GetResponse(request);
        }

        

        /// <summary>
        /// Test case for SyncRestHandler Timeout=10 expected Timeout 
        /// </summary>
        [TestMethod]
        public void GetResponseTimeoutTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            //Set timeout 10 milliseconds
            serviceContext.Timeout = 10;
            IRestHandler handler = new SyncRestHandler(serviceContext);
            string AccountId = "1";
            string resourceUri = string.Format("v3/company/{0}/account/{1}", serviceContext.RealmId, AccountId);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_TEXTXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null);
            IdsException exception = Assert.ThrowsException<IdsException>(() => handler.GetResponse(request));
            Assert.IsInstanceOfType(exception.InnerException, typeof(CommunicationException));
            Assert.IsInstanceOfType(exception.InnerException.InnerException, typeof(WebException));
        }

        /// <summary>
        /// Test case for SyncRestHandler Timeout=200 seconds. No timeout
        /// </summary>
        [TestMethod]
        public void GetResponseTimeoutNoTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            //Set timeout 200 seconds
            serviceContext.Timeout = 200000; 
            IRestHandler handler = new SyncRestHandler(serviceContext);
            string AccountId = "1";
            string resourceUri = string.Format("v3/company/{0}/account/{1}", serviceContext.RealmId, AccountId);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_TEXTXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null);
            string response = handler.GetResponse(request);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response));
        }

        [TestMethod]
        public void GetResponseStreamSuccessTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            IRestHandler handler = new SyncRestHandler(serviceContext);
            List<SalesReceipt> salesReceipts = Helper.FindAll<SalesReceipt>(serviceContext, new SalesReceipt());
            Assert.IsTrue(salesReceipts.Count > 0);
            string resourceUri = string.Format("v3/company/{0}/salesreceipt/{1}/pdf", serviceContext.RealmId, salesReceipts[0].Id);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null,includeRequestId: false);
            request.Accept = CoreConstants.CONTENTTYPE_APPLICATIONPDF;
            byte[] response = handler.GetResponseStream(request);
            Assert.IsTrue(response.Length > 0);
        }

        [TestMethod]
        public void GetResponseStreamCompressedSuccessTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            serviceContext.IppConfiguration.Message.Response.CompressionFormat = Intuit.Ipp.Core.Configuration.CompressionFormat.GZip;
            IRestHandler handler = new SyncRestHandler(serviceContext);
            List<SalesReceipt> salesReceipts = Helper.FindAll<SalesReceipt>(serviceContext, new SalesReceipt());
            Assert.IsTrue(salesReceipts.Count > 0);
            string resourceUri = string.Format("v3/company/{0}/salesreceipt/{1}/pdf", serviceContext.RealmId, salesReceipts[0].Id);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null, includeRequestId: false);
            request.Accept = CoreConstants.CONTENTTYPE_APPLICATIONPDF;
            byte[] response = handler.GetResponseStream(request);
            Assert.IsTrue(response.Length > 0);
        }

        [TestMethod]
        public void GetResponseStreamRetrySuccessTest()
        {
            ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
            serviceContext.IppConfiguration.RetryPolicy = new IntuitRetryPolicy(3, new TimeSpan(0, 0, 5));
            IRestHandler handler = new SyncRestHandler(serviceContext);
            List<SalesReceipt> salesReceipts = Helper.FindAll<SalesReceipt>(serviceContext, new SalesReceipt());
            Assert.IsTrue(salesReceipts.Count > 0);
            string resourceUri = string.Format("v3/company/{0}/salesreceipt/{1}/pdf", serviceContext.RealmId, salesReceipts[0].Id);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null, includeRequestId: false);
            request.Accept = CoreConstants.CONTENTTYPE_APPLICATIONPDF;
            byte[] response = handler.GetResponseStream(request);
            Assert.IsTrue(response.Length > 0);
        }

        [TestMethod]
        public void GetResponseStreamFailureTest()
        {
            try
            {
                ServiceContext serviceContext = Initializer.InitializeServiceContextQbo();
                IRestHandler handler = new SyncRestHandler(serviceContext);
                string AccountId = "1";
                string resourceUri = string.Format("v3/company/{0}/salesreceipt/3/", serviceContext.RealmId);
                RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
                HttpWebRequest request = handler.PrepareRequest(parameters, null, includeRequestId: false);
                request.Accept = CoreConstants.CONTENTTYPE_APPLICATIONPDF;
                byte[] response = handler.GetResponseStream(request);
                Assert.IsTrue(response.Length > 0);
            }
            catch (IdsException idsEx)
            {
                Assert.IsNotNull(idsEx);
                
            }
            
        }

        /// <summary>
        /// A fault in the body of an HTTP 200 response throws an exception carrying the intuit_tid response header.
        /// </summary>
        [TestMethod]
        public void GetResponseFaultIntuitTidTest()
        {
            string intuitTid = "1-5f3c9a2b-0e1d4c8a9b7f6e5d";
            string faultResponse = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><IntuitResponse xmlns=\"http://schema.intuit.com/finance/v3\" time=\"2016-06-01T10:03:08+00:00\"><Fault type=\"ValidationFault\"><Error code=\"2050\" element=\"firstname\"><Message>Length exceeds limit</Message><Detail>Length of the field exceeds 21 chars</Detail></Error></Fault></IntuitResponse>";
            string baseUrl = string.Format("http://localhost:{0}/", GetFreePort());

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add(baseUrl);
            listener.Start();
            try
            {
                // The first call is answered with the intuit_tid header, the second one without it.
                System.Threading.Tasks.Task.Run(() =>
                {
                    RespondWithOk(listener, faultResponse, intuitTid);
                    RespondWithOk(listener, faultResponse, null);
                });

                ServiceContext serviceContext = new ServiceContext("1234567890", IntuitServicesType.QBO, new OAuth2RequestValidator("bearertoken"));
                serviceContext.IppConfiguration.BaseUrl.Qbo = baseUrl;
                serviceContext.IppConfiguration.Message.Response.SerializationFormat = Intuit.Ipp.Core.Configuration.SerializationFormat.Xml;
                SyncRestHandler handler = new SyncRestHandler(serviceContext);

                IdsException firstException = GetResponseExpectingException(handler, serviceContext);
                Assert.AreEqual(intuitTid, firstException.Intuit_Tid);

                // The tid of the first call must not leak into the second one.
                IdsException secondException = GetResponseExpectingException(handler, serviceContext);
                Assert.AreNotEqual(intuitTid, secondException.Intuit_Tid);
            }
            finally
            {
                listener.Stop();
                ((IDisposable)listener).Dispose();
            }
        }

        /// <summary>
        /// A call that times out throws an exception carrying the WebException and the caller's TrackingID,
        /// instead of returning an empty response.
        /// </summary>
        [TestMethod]
        public void GetResponseTimeoutCarriesWebExceptionAndTrackingIdTest()
        {
            string baseUrl = string.Format("http://localhost:{0}/", GetFreePort());
            ManualResetEventSlim releaseRequest = new ManualResetEventSlim(false);

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add(baseUrl);
            listener.Start();
            try
            {
                System.Threading.Tasks.Task.Run(() =>
                {
                    HttpListenerContext context = listener.GetContext();
                    releaseRequest.Wait(TimeSpan.FromSeconds(30));
                    context.Response.Abort();
                });

                ServiceContext serviceContext = new ServiceContext("1234567890", IntuitServicesType.QBO, new OAuth2RequestValidator("bearertoken"));
                serviceContext.IppConfiguration.BaseUrl.Qbo = baseUrl;
                serviceContext.Timeout = 500;
                serviceContext.TrackingID = Guid.NewGuid();
                SyncRestHandler handler = new SyncRestHandler(serviceContext);
                string resourceUri = string.Format("v3/company/{0}/customer/1", serviceContext.RealmId);
                RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
                HttpWebRequest request = handler.PrepareRequest(parameters, null);

                IdsException exception = Assert.ThrowsException<IdsException>(() => handler.GetResponse(request));

                CommunicationException communicationException = exception.InnerException as CommunicationException;
                Assert.IsNotNull(communicationException, "Expected a CommunicationException, got: " + exception);
                WebException webException = communicationException.InnerException as WebException;
                Assert.IsNotNull(webException);
                Assert.IsNull(webException.Response);
                Assert.AreEqual(webException.Status.ToString(), communicationException.ErrorCode);
                Assert.AreEqual(serviceContext.TrackingID.Value.ToString(), exception.Intuit_Tid);
            }
            finally
            {
                releaseRequest.Set();
                listener.Stop();
                ((IDisposable)listener).Dispose();
            }
        }

        /// <summary>
        /// A batch whose connection is dropped after the server has read the request throws an exception carrying
        /// the WebException, not "The Response Stream was null or empty".
        /// </summary>
        [TestMethod]
        public void BatchExecuteConnectionDroppedCarriesWebExceptionTest()
        {
            TcpListener server = new TcpListener(IPAddress.Loopback, 0);
            server.Start();
            try
            {
                System.Threading.Tasks.Task.Run(() => ReadRequestAndDropConnection(server));

                ServiceContext serviceContext = new ServiceContext("1234567890", IntuitServicesType.QBO, new OAuth2RequestValidator("bearertoken"));
                serviceContext.IppConfiguration.BaseUrl.Qbo = string.Format("http://127.0.0.1:{0}/", ((IPEndPoint)server.LocalEndpoint).Port);
                Intuit.Ipp.DataService.Batch batch = new Intuit.Ipp.DataService.DataService(serviceContext).CreateNewBatch();
                batch.Add(new Customer { DisplayName = "Batch Customer" }, "bId1", OperationEnum.create);

                IdsException exception = Assert.ThrowsException<IdsException>(() => batch.Execute());

                CommunicationException communicationException = exception.InnerException as CommunicationException;
                Assert.IsNotNull(communicationException, "Expected a CommunicationException, got: " + exception);
                WebException webException = communicationException.InnerException as WebException;
                Assert.IsNotNull(webException, "Expected the WebException, got: " + exception);
                Assert.IsNull(webException.Response);
                Assert.AreEqual(webException.Status.ToString(), communicationException.ErrorCode);
            }
            finally
            {
                server.Stop();
            }
        }

        /// <summary>
        /// A batch answered with an HTTP 200 and an empty body throws "The Response Stream was null or empty"
        /// carrying the intuit_tid response header.
        /// </summary>
        [TestMethod]
        public void BatchExecuteEmptyResponseCarriesIntuitTidTest()
        {
            string intuitTid = "1-5f3c9a2b-0e1d4c8a9b7f6e5d";
            string baseUrl = string.Format("http://localhost:{0}/", GetFreePort());

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add(baseUrl);
            listener.Start();
            try
            {
                System.Threading.Tasks.Task.Run(() => RespondWithOk(listener, string.Empty, intuitTid));

                ServiceContext serviceContext = new ServiceContext("1234567890", IntuitServicesType.QBO, new OAuth2RequestValidator("bearertoken"));
                serviceContext.IppConfiguration.BaseUrl.Qbo = baseUrl;
                Intuit.Ipp.DataService.Batch batch = new Intuit.Ipp.DataService.DataService(serviceContext).CreateNewBatch();
                batch.Add(new Customer { DisplayName = "Batch Customer" }, "bId1", OperationEnum.create);

                IdsException exception = Assert.ThrowsException<IdsException>(() => batch.Execute());

                Assert.IsInstanceOfType(exception.InnerException, typeof(CommunicationException));
                Assert.AreEqual(intuitTid, exception.Intuit_Tid);
            }
            finally
            {
                listener.Stop();
                ((IDisposable)listener).Dispose();
            }
        }

        /// <summary>
        /// Reads one full HTTP request and closes the connection without sending a response.
        /// </summary>
        private static void ReadRequestAndDropConnection(TcpListener server)
        {
            using (TcpClient client = server.AcceptTcpClient())
            using (StreamReader reader = new StreamReader(client.GetStream(), Encoding.ASCII))
            {
                int contentLength = 0;
                string line;
                while (!string.IsNullOrEmpty(line = reader.ReadLine()))
                {
                    if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                    {
                        contentLength = int.Parse(line.Substring("Content-Length:".Length).Trim());
                    }
                }

                reader.ReadBlock(new char[contentLength], 0, contentLength);
            }
        }

        /// <summary>
        /// Gets a free port on the loopback interface.
        /// </summary>
        private static int GetFreePort()
        {
            TcpListener portProbe = new TcpListener(IPAddress.Loopback, 0);
            portProbe.Start();
            int port = ((IPEndPoint)portProbe.LocalEndpoint).Port;
            portProbe.Stop();
            return port;
        }

        /// <summary>
        /// Answers one request with an HTTP 200 carrying the given body.
        /// </summary>
        private static void RespondWithOk(HttpListener listener, string responseBody, string intuitTid)
        {
            HttpListenerContext context = listener.GetContext();
            if (intuitTid != null)
            {
                context.Response.Headers.Add("intuit_tid", intuitTid);
            }

            byte[] body = Encoding.UTF8.GetBytes(responseBody);
            context.Response.StatusCode = 200;
            context.Response.ContentType = CoreConstants.CONTENTTYPE_APPLICATIONXML;
            context.Response.ContentLength64 = body.Length;
            context.Response.OutputStream.Write(body, 0, body.Length);
            context.Response.OutputStream.Close();
        }

        /// <summary>
        /// Calls the handler and returns the exception thrown for the fault in the response body.
        /// </summary>
        private static IdsException GetResponseExpectingException(SyncRestHandler handler, ServiceContext serviceContext)
        {
            string resourceUri = string.Format("v3/company/{0}/customer/1", serviceContext.RealmId);
            RequestParameters parameters = new RequestParameters(resourceUri, HttpVerbType.GET, CoreConstants.CONTENTTYPE_APPLICATIONXML);
            HttpWebRequest request = handler.PrepareRequest(parameters, null);
            try
            {
                handler.GetResponse(request);
            }
            catch (IdsException idsException)
            {
                return idsException;
            }

            Assert.Fail("Expected an IdsException for the fault in the response body.");
            return null;
        }
    }
}
