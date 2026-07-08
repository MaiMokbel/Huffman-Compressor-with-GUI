
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lilly_mai_gui
{
    public partial class Form1 : Form
    {
        private Process runningProcess;
        private bool isCompression=false;
        private bool isOperationRunning = false;
        private string appPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Final_HCProject.exe");
        //private string appPath = @"C:\Users\User\source\repos\bagarabhagagdeeda\x64\Release\bagarabhagagdeeda.exe";
        private ListViewItem currentProcessingItem;
        private Dictionary<ListViewItem, Process> runningProcesses = new Dictionary<ListViewItem, Process>();
        public Form1()
        {
            if (!File.Exists(appPath))
            {
                MessageBox.Show("Critical error: Compression engine not found!\n" +
                              $"Expected at: {appPath}",
                              "Missing Component",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                this.Close();
            }

            InitializeComponent();
            this.MaximizeBox = false;


        }

        private async void StartProcessing(bool isCompression)
        {

            isOperationRunning = true;

            try
            {
                int bufferSize = (int)numericUpDown1.Value;
                runningProcesses.Clear();
                List<Task> processingTasks = new List<Task>(); //task is a class within the threading namespace

                foreach (ListViewItem item in listView1.Items)
                {

                    string inputPath = item.Tag.ToString();
                    string outputPath = GenerateOutputPath(inputPath, isCompression); //ill come back to it later

                    this.Invoke((Action)(() =>
                    {
                        //invoke is used to update the ui from a non-ui thread, since it is a windows form limitation UI controls can only be accessed from the thread that created them.
                        //this took me a while to understand, but ill do my best to explain in my own words
                        //invoking is the base way of communication between the c++ program (the non ui thread) with the c#, it is the link that allows updates to be sent back and forth.
                        item.SubItems[1].Text = "Processing..."; // this allows the display of processing in the subitem num 2, in our case its the  "status" column
                        listView1.Update();
                    }));

                    string operation = "-c";
                    if (isCompression == true)
                        operation = "-c";
                    else if (isCompression == false)
                        operation = "-d";

                    string arguments = "-b " + bufferSize + " " + operation +
                   " \"" + inputPath + "\" \"" + outputPath + "\"";
                    //this is where the argument is put together to be passed for execution

                    var task = Task.Run(() => //the run is used the main reason why the program doesnt freeze, it is the base of of the multithreading happening
                    //this is where the task is created, it runs the code in a separate thread than the UI thread
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo
                        //this is where the process is started, it is a class in the System.Diagnostics namespace that contains all the information needed to start the process.
                        {
                            FileName = appPath, // the path to out bytesquoosher :)
                            Arguments = arguments, //passes the arguments from above to the process
                            // the next 4 properties are set to their values to we can ensure all the errors and outputs are displayed on our ui.
                            UseShellExecute = false,
                            //https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.processstartinfo.useshellexecute?view=net-9.0
                            CreateNoWindow = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true
                        };

                        using (Process proc = new Process { StartInfo = startInfo, EnableRaisingEvents = true }) //this code is 
                        {
                            ////NOTE: i tried my best to understand in deep detail what this nxt specific line syntax means, but i failed ill be honest.
                            ////i even tried to rewrite this code in my own way, but delegates kept coming up and i believe dr sherif has brought up how they
                            ///use it in masters and so... so with all due honesty.. "lambda operator, event subscription operator" i found really challenging to understand and code myself.
                            proc.OutputDataReceived += (sender, outputEventArgs) =>
                            {
                                if (!string.IsNullOrEmpty(outputEventArgs.Data)) //if the output data is not empty.
                                {//we marshal (a new term i learned) the call to the ui thread, so we can update the status of 
                                    // the item to be visible in the list :)
                                    this.Invoke((Action)(() =>
                                    {
                                        item.SubItems[1].Text = outputEventArgs.Data;
                                        listView1.Update();
                                    }));
                                }//this took me a while to understand, multithreading is a complex topic
                            };

                            proc.ErrorDataReceived += (sender, errorEventArgs) => //same concept repeated to display errors
                            {
                                if (!string.IsNullOrEmpty(errorEventArgs.Data))
                                {
                                    this.Invoke((Action)(() =>
                                    {
                                        item.SubItems[1].Text = "Error: " + errorEventArgs.Data;
                                        listView1.Update();
                                    }));
                                }
                            };

                            try
                            {
                                proc.Start();
                                this.Invoke((Action)(() => runningProcesses[item] = proc));//this line adds the current item and its process to the runningProcesses dictionary

                                proc.BeginOutputReadLine();
                                proc.BeginErrorReadLine();
                                proc.WaitForExit();

                                this.Invoke((Action)(() =>
                                {
                                    if (proc.ExitCode == 0 && File.Exists(outputPath))
                                    {
                                        if (isCompression)
                                        {
                                            item.SubItems[1].Text = "Compressed ✓";
                                        }
                                        else
                                        {
                                            item.SubItems[1].Text = "Decompressed ✓";
                                        }
                                        ;
                                    }
                                    else
                                    {
                                        item.SubItems[1].Text = "Failed";
                                    }
                                    runningProcesses.Remove(item);
                                    listView1.Update();
                                }));
                            }
                            catch (Exception ex)
                            {
                                this.Invoke((Action)(() =>
                                {
                                    item.SubItems[1].Text = "Error: " + ex.Message;
                                    runningProcesses.Remove(item);
                                    listView1.Update();
                                }));
                            }
                        }
                    });

                    processingTasks.Add(task);
                }

                await Task.WhenAll(processingTasks);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                currentProcessingItem = null;
                isOperationRunning = false;
            }
        }

        private string GenerateOutputPath(string inputPath, bool isCompression)
        {
            if (isCompression)
            {
                return inputPath + ".ece2103";
            }
            else
            {
                if (inputPath.EndsWith(".ece2103"))
                {
                    return inputPath.Substring(0, inputPath.Length - 8);
                }
                return inputPath;
            }
        }

        private void AddFileToList(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            ListViewItem item = new ListViewItem(fileInfo.Name);
            item.SubItems.Add("Pending");
            item.Tag = filePath;
            listView1.Items.Add(item);
        }
        private void btnAddFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Title = "Please select the files you would like to process";


                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        AddFileToList(filePath);
                    }
                }
            }
        }

        private void btnRemoveFile_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                if (isOperationRunning && runningProcesses.ContainsKey(item))
                {
                    MessageBox.Show("whoops, cannot remove file while procesing, please be patient", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                listView1.Items.Remove(item);
            }
        }

        private void btnCompress_Click(object sender, EventArgs e)
        {
            StartProcessing(true);//iscompression= true meaning yes compress
        }

        private void btnDecompress_Click(object sender, EventArgs e)
        {
            StartProcessing(false); //iscompression=false so decompress
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
