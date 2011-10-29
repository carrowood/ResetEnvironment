using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ResetEnvironment
{
    public partial class Form1 : Form
    {
        const string action1 = "Restart IIS";
        const string action2 = "Kill IIS Express";
        const string action3 = "Kill Cassini";
        const string action4 = "Clean Temp Files in User directories";
        const string action5 = "Clean ASP.net Temp Files";
        const string action6 = "Clean Windows Temp Files";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PerformActions();
        }

        private void PerformActions()
        {
            textBoxOutput.Clear();
            if (!IsWin7())
            {
                Log("Cowardly refusing to run any commands on " + EnvironmentCustomInfo.GetOSInfo() + "since this isn't an OS I have been tested on...  Try Windows 7.\n");
                return;
            }

            Cursor origcursor = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            checkedListBoxActions.Enabled = false;
            try
            {
                Application.DoEvents();
                if (!EnvironmentCustomInfo.IsCurrentUserAnAdministrator())
                {
                    Log("WARNING: You are not logged in with an Administrator account.  Some actions may fail.\n");
                }

                CheckedListBox.CheckedItemCollection actions = checkedListBoxActions.CheckedItems;
                if (checkedListBoxActions.CheckedItems.Contains(action1))
                {
                    StopIIS();
                }
                if (checkedListBoxActions.CheckedItems.Contains(action2))
                {
                    KillIisExpress();
                }
                if (checkedListBoxActions.CheckedItems.Contains(action3))
                {
                    KillCassini();
                }
                if (checkedListBoxActions.CheckedItems.Contains(action4))
                {
                    CleanUserTempFiles();
                }
                if (checkedListBoxActions.CheckedItems.Contains(action5))
                {
                    CleanASPTempFiles();
                }
                if (checkedListBoxActions.CheckedItems.Contains(action6))
                {
                    CleanWindowsTempFiles();
                }

                if (checkedListBoxActions.CheckedItems.Contains(action1))
                {
                    StartIIS();
                }
            }
            finally
            {
                Cursor.Current = origcursor;
                Log("\n\nFINISHED!");
                checkedListBoxActions.Enabled = true;
            }
        }

        private void CleanWindowsTempFiles()
        {
            Log("Cleaning Windows temp Files", true);
            DeleteFiles(@"C:\Windows\Temp", true);
        }

        private bool IsWin7()
        {
            //http://www.codeproject.com/KB/system/osversion.aspx
            if (EnvironmentCustomInfo.GetOSInfo().Contains("Windows 7"))
            {
                return true;
            }
            return false;
        }

        private void CleanUserTempFiles()
        {
            Log("Cleaning Users temp Files", true);
            DirectoryInfo users = new DirectoryInfo(@"C:\Users");

            foreach (DirectoryInfo dir in users.GetDirectories())
            {
                DeleteFiles(dir.FullName + @"\AppData\Local\Temp", true);
                DeleteFiles(dir.FullName + @"\AppData\LocalLow\Temp", true);
                Log(string.Empty);
            }
        }

        private void CleanASPTempFiles()
        {
            Log("Cleaning ASP.Net temp Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework\v2.0.50727\Temporary ASP.NET Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework\v1.1.4322\Temporary ASP.NET Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework\v4.0.30319\Temporary ASP.NET Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework64\v2.0.50727\Temporary ASP.NET Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework64\v1.1.4322\Temporary ASP.NET Files", true);
            DeleteFiles(@"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Temporary ASP.NET Files", true);
            Log(string.Empty);
        }

        private void DeleteFiles(string dirPath, bool recursive)
        {
            if (Directory.Exists(dirPath))
            {
                try
                {
                    if (Directory.GetFiles(dirPath).Count() > 0)
                    {
                        Log("Deleting temp files from " + dirPath);
                    }

                    DirectoryInfo tempDir = new DirectoryInfo(dirPath);
                    foreach (FileInfo file in tempDir.GetFiles())
                    {
                        try
                        {
                            file.Delete();
                            //Log(file.FullName);
                        }
                        catch (Exception ex)
                        {
                            Log("Could not delete " + file.FullName + "; " + ex.Message);
                        }
                    }
                    if (recursive)
                    {
                        foreach (DirectoryInfo dir in tempDir.GetDirectories())
                        {
                            DeleteFiles(dir.FullName, recursive);
                            if (dir.GetFiles().Count() == 0)
                            {
                                try
                                {
                                    dir.Delete(true);
                                    //Log(dir.FullName);
                                }
                                catch (Exception ex)
                                {
                                    Log("Could not delete " + dir.FullName + "; " + ex.Message);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log("Could not delete files from " + dirPath + "; " + ex.Message);
                }
            }
        }

        private void KillCassini()
        {
            Log("Killing Cassini", true);
            ExecuteCommandSync("taskkill /IM WebDev.WebServer* /F /T");
        }

        private void KillIisExpress()
        {
            Log("Killing IIS Express", true);
            ExecuteCommandSync("taskkill /IM iisexpress* /F /T");
        }

        private void StartIIS()
        {
            Log("Starting IIS", true);
            ExecuteCommandSync("iisreset /start");
        }

        private void StopIIS()
        {
            Log("Stopping IIS", true);
            ExecuteCommandSync("iisreset /stop");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkedListBoxActions.Items.Add(action1, true);
            checkedListBoxActions.Items.Add(action2, true);
            checkedListBoxActions.Items.Add(action3, true);
            checkedListBoxActions.Items.Add(action4, true);
            checkedListBoxActions.Items.Add(action5, true);
            checkedListBoxActions.Items.Add(action6, true);
        }

        private void Log(string text)
        {
            Log(text, false);
        }

        private void Log(string text, bool isHeader)
        {
            if (isHeader)
            {
                textBoxOutput.AppendText(text + " " + new string('=', 20));
            }
            else
            {
                textBoxOutput.AppendText(text);
            }
            textBoxOutput.AppendText(Environment.NewLine);
        }

        public void ExecuteCommandSync(string command)
        {
            try
            {
                Log(command);

                // create the ProcessStartInfo using "cmd" as the program to be run,
                // and "/c " as the parameters.
                // Incidentally, /c tells cmd that we want it to execute the command that follows,
                // and then exit.
                System.Diagnostics.ProcessStartInfo procStartInfo =
                    new System.Diagnostics.ProcessStartInfo("cmd", "/c " + command);

                // The following commands are needed to redirect the standard output.
                // This means that it will be redirected to the Process.StandardOutput StreamReader.
                procStartInfo.RedirectStandardOutput = true;
                procStartInfo.UseShellExecute = false;
                // Do not create the black window.
                procStartInfo.CreateNoWindow = true;
                // Now we create a process, assign its ProcessStartInfo and start it
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo = procStartInfo;
                proc.Start();
                // Get the output into a string
                string result = proc.StandardOutput.ReadToEnd();
                // Display the command output.
                Log(result);
            }
            catch (Exception objException)
            {
                Log(objException.ToString());
            }
        }
    }
}