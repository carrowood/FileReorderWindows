using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Reflection;

namespace FileReorderWindows
{
	public enum LogLevel
	{
		Debug,
		Info,
		Warn,
		Error,
		Fatal
	};
	public enum FileDate
	{
		Created,
		Modified
	};

	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void btnChooseDir_Click(object sender, EventArgs e)
		{
			txtOutput.Clear();
			DialogResult result = openFileDialog1.ShowDialog();
			if (result == DialogResult.OK)
			{
				txtFileList.Text = ConcatFileNames(openFileDialog1.FileNames);
				//txtFileList.Tag = openFileDialog1.FileNames;
			}
			Log(LogLevel.Info, "Total number of files to process: " + openFileDialog1.FileNames.Length);
		}

		private string ConcatFileNames(string[] files)
		{
			StringBuilder returnString = new StringBuilder();
			foreach (string file in files)
			{
				returnString.Append(file);
				returnString.Append("; ");
			}
			return returnString.ToString();
		}


		private void btnGo_Click(object sender, EventArgs e)
		{
			Cursor origCursor = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;
			btnGo.Enabled = false;
			this.Enabled = false;

			try
			{
				if (openFileDialog1.FileNames.Length > 0)
				{					
					if (rbRenameByModifiedTime.Checked)
					{
						AppendDateToFileName(openFileDialog1.FileNames, FileDate.Modified);
					}
					else if (rbRenameByCreatedTime.Checked)
					{
						AppendDateToFileName(openFileDialog1.FileNames, FileDate.Created);
					}
					else if (rbStripLeadingChars.Checked)
					{
						StripCharsFromBeginningOfFileName(openFileDialog1.FileNames);
					}
					else
					{
						Log(LogLevel.Warn, "There was nothing specified to do!");
					}
				}
				else
				{
					Log(LogLevel.Error, "There are no files specified");
				}
				openFileDialog1.FileName=string.Empty;
			}
			finally
			{
				Cursor.Current = origCursor;
				btnGo.Enabled = true;
				this.Enabled = true;
			}
		}

		private void StripCharsFromBeginningOfFileName(String[] fileNames)
		{
			string currentExecutingAssemblyName = Assembly.GetExecutingAssembly().GetName().Name + ".exe";
			Log(LogLevel.Info, "Total number of files to process: " + fileNames.Length);
			foreach (string fileName in fileNames)
			{
				FileInfo f = new FileInfo(fileName);
				//				Console.WriteLine("Name is : {0}", f.Name);
				//				Console.WriteLine("Length of the file is : {0}", f.Length);
				//				Console.WriteLine("Creation time is : {0}", f.CreationTime);
				//				Console.WriteLine("Attributes of the file are : {0}",
				//				f.Attributes.ToString());

				string s = Directory.GetCurrentDirectory();
				if (f.Name.ToLower() != currentExecutingAssemblyName.ToLower())
				{
					

					string newFileName = f.Name.Substring((int) numericUpDownCharsToStrip.Value);
					try
					{
						f.MoveTo(f.DirectoryName + "\\" + newFileName);
						Log(LogLevel.Info, "File moved: " + f.Name);
					}
					catch (Exception ex)
					{
						Log(LogLevel.Warn, "Could not move file: " + ex.Message);
					}
				}
			}
		}

		private void AppendDateToFileName(String[] fileNames, FileDate date)
		{
			string currentExecutingAssemblyName = Assembly.GetExecutingAssembly().GetName().Name + ".exe";


			Log(LogLevel.Info, "Total number of files to process: " + fileNames.Length);
			foreach (string fileName in fileNames)
			{
				FileInfo f = new FileInfo(fileName);
				//				Console.WriteLine("Name is : {0}", f.Name);
				//				Console.WriteLine("Length of the file is : {0}", f.Length);
				//				Console.WriteLine("Creation time is : {0}", f.CreationTime);
				//				Console.WriteLine("Attributes of the file are : {0}",
				//				f.Attributes.ToString());

				string s = Directory.GetCurrentDirectory();
				if (f.Name.ToLower() != currentExecutingAssemblyName.ToLower())
				{
					DateTime time;
					if(date==FileDate.Modified){
						time = f.LastWriteTime;
					}
					else if (date == FileDate.Modified)
					{
						time = f.CreationTime;
					}else{
						time = DateTime.Now;  //should never happen
					}

					string filePrefix = time.ToString("yyyyMMddhhmmss-");
					try
					{
						f.MoveTo(f.DirectoryName + "\\" + filePrefix + f.Name);
						Log(LogLevel.Info, "File moved: " + f.Name);
					}
					catch (Exception ex)
					{
						Log(LogLevel.Warn,"Could not move file: " + ex.Message);
					}
				}
			}
		}

		private void Log(LogLevel level, string text)
		{
			string levelText = Enum.GetName(typeof(LogLevel), level) + ": ";

			txtOutput.AppendText(levelText + text + System.Environment.NewLine);
		}
	}
}