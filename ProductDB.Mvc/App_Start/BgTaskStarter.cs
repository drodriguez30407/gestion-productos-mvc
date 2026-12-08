using ProductDB.Business;
using System.Web.Hosting;

namespace ProductDB.Mvc
{
   
    public class BackgroundTaskStarter : IRegisteredObject
    {
        private static BackgroundTaskStarter _instance;
        private static readonly object _lock = new object();

        private readonly BackgroundTaskProcessor _processor;

        private BackgroundTaskStarter()
        {
          
            _processor = new BackgroundTaskProcessor(() => new PendingProductFactory(), 10);
        }

        public static void Start()
        {
            lock (_lock)
            {
                if (_instance != null)
                {
                    return;
                }

                _instance = new BackgroundTaskStarter();
                HostingEnvironment.RegisterObject(_instance);
                _instance._processor.Start();
            }
        }

        public void Stop(bool immediate)
        {
            _processor.Stop();
            HostingEnvironment.UnregisterObject(this);
        }
    }
}