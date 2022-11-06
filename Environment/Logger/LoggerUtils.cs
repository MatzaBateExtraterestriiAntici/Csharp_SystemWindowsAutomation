using NLog;
using NLog.Config;
using NLog.Targets;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace PowerShellScriptsAppAutomation.Environment.Logger
{
    public static class LoggerUtils
    {
        public static NLog.Logger ReturnLoggerSession(bool isHeader)
        {
            //Trace.Listeners.Add(new ConsoleTraceListener()); // Create the console Diagnostics trace listener 

            LoggingConfiguration config = new LoggingConfiguration(); // Create configuration object

            FileTarget fileTarget = new FileTarget();
            config.AddTarget("file", fileTarget);
            ConsoleTarget consoleTarget = new ConsoleTarget();
            config.AddTarget("console", consoleTarget);


            //Set target properties
            //string filePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"/TestResults/";   // Relative file path - pointing to the executing location
            string filePath = "C:/TestResults/";   // Relative file path - pointing to the executing location
            string fileName = @"TestResult - ${date:format=dd-MM-yyyy}.txt";    // Name of file

            fileTarget.CreateDirs = true;   // Create directory if not already existing
            fileTarget.FileName = filePath + fileName;  // File name
            fileTarget.Header = TestContext.CurrentContext.Test.FullName;   // Full name of the test 

            string layout = "";
            string textBody = String.Format("{0} --- {1} --- {2}", TestContext.CurrentContext.Test.ID, "${date:format=dd\\/MM\\/yyyy \\- HH\\:mm\\:ss}", "'${message}'"); // format message
            if (isHeader)
            {
                layout = "\n";
                fileTarget.Footer = null;
            }
            else
                layout = textBody;

            fileTarget.Layout = layout;
            consoleTarget.Layout = layout;

            //Define rules
            LoggingRule rule1 = new LoggingRule("*", LogLevel.Debug, fileTarget);
            config.LoggingRules.Add(rule1);
            LoggingRule rule2 = new LoggingRule("*", LogLevel.Debug, consoleTarget);
            config.LoggingRules.Add(rule2);

            //Activate the configuration
            LogManager.Configuration = config;

            // Log to the test console
            //TestContext.Out.WriteLine(message);

            //Trace.Flush();

            return LogManager.GetLogger("LoggerUtils");
        }
    }
}
