

using Microsoft.Extensions.Configuration;
using NLog;
using System;
using System.IO;

namespace LoggerService
{
    public class LoggerManager : ILoggerManager
    {
        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        private IConfiguration _Configuration;
        public LoggerManager(IConfiguration configuration)
        {            
            _Configuration = configuration;
        }
        public void LogDebug(string message)
        {
            Logger.Debug(message);
        }

        public void LogError(string message)
        {            
            Logger.Error(message);
        }

        public void ErrorLog(string Path,string Error)
        {
            // Delete old error logs
            string ErrSavePath = _Configuration["ErrLogsPath"].ToString();
            if (Directory.Exists(ErrSavePath))
            {
                string[] files = Directory.GetFiles(ErrSavePath);
                foreach (string file in files)
                {
                    FileInfo fi = new FileInfo(file);
                    if (fi.LastAccessTime < DateTime.Now.AddDays(-30))
                        fi.Delete();
                }
            }
            ErrSavePath= ErrSavePath + "\\Error_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

            using (StreamWriter sw = new StreamWriter(ErrSavePath, true))
            { // If file exists, text will be appended ; otherwise a new file will be created
                sw.Write(string.Format("Controller: {0}<br />{1}StackTrace :{2}{1}Date :{3}{1}-----------------------------------------------------------------------------{1}", Path, Environment.NewLine, Error, DateTime.Now.ToString()));
            }
        }

        public void LogInfo(string message)
        {
            Logger.Info(message);
        }

        public void LogWarn(string message)
        {
            Logger.Warn(message);
        }
    }
}
