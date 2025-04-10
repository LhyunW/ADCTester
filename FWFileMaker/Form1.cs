using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Reflection;
using Ionic.Zip;
using System.Runtime.InteropServices;

namespace FileUpdateTest
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            foreach (FileType currentRange in Enum.GetValues(typeof(FileType)))
            {
                cbFileType.Items.Add(GetEnumDescription(currentRange));
            }
            cbFileType.SelectedIndex = 0;
        }

        string _sourceFilePath;
        string _addDestFilePath;
        string _addBootLoaderPath;
        string fileSha256Hash;
        string insFileSha256Hash;
        long fileSize;

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.CheckFileExists = true;
            //dlg.Filter = "CSV 파일|*.csv";
            dlg.Multiselect = false;

            DialogResult result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                _sourceFilePath = dlg.FileNames[0];

                //fileInfo.Length;
                //_loadedReference = Util.ParseData(fileName);
                //if (_loadedReference == null)
                //{
                //    MessageBox.Show(@"파일에 문제가있어 불러오지 못했습니다.");
                //    return;
                //}

                FileInfo fileInfo = new FileInfo(_sourceFilePath);

                //LbFilePath.Content = _sourceFilePath;
                //LbFileSize.Content = (fileInfo.Length / 1000) + "kb";
                uint res = GetFileCRC32(_sourceFilePath);
                uint resbyBytes = GetFileCRC32ByBytes(_sourceFilePath);
                lbFolderPath.Text = _sourceFilePath;
                lbCRCbyStream.Text = "" + res;
                lbCRCbyBytes.Text = "" + resbyBytes;
                lbFileSize.Text = "" + fileInfo.Length;
                btnMake.Enabled = true;
            }
        }

        static string GetFileSHA256(string filePath)
        {
            using (FileStream stream = File.OpenRead(filePath))
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                }
            }
        }

        static uint GetFileCRC32(string filePath)
        {
            using (FileStream stream = File.OpenRead(filePath))
            {
                uint crc = CalculateCRC32(stream, 100);
                return crc;
            }
        }

        static uint GetFileCRC32ByBytes(string filePath)
        {
            using (FileStream stream = File.OpenRead(filePath))
            {
                var buff = new byte[stream.Length];
                stream.Read(buff, 0, (int)stream.Length);

                uint crc = CalculateCRC32(buff);
                return crc;
            }
        }

        static long GetFileSize(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            return fileInfo.Length;
        }

        private void btnMake_Click(object sender, EventArgs e)
        {
            if(!(cbFileType.SelectedIndex >= 0))
            {
                MessageBox.Show("FileType 선택 필요.");
                return;
            }
            FileInfo fileInfo = new FileInfo(_sourceFilePath);
            var crc = GetFileCRC32(_sourceFilePath);
            var header = new MxZImageStruct(0);
            header.FileType = (uint)(cbFileType.SelectedIndex + 1);
            var charName = fileInfo.Name.ToCharArray();
            Array.Copy(charName, header.FileName, charName.Length);
            header.FileLength = (uint)fileInfo.Length;
            header.FileCheckSum = crc;

            var headerBytes = header.ToByteArray();
            var crcBytes = new byte[headerBytes.Length - 4];
            Array.Copy(headerBytes, 0, crcBytes, 0, crcBytes.Length);
            var headerCrc = CalculateCRC32(crcBytes);
            header.HeaderCheckSum = headerCrc;

            headerBytes = header.ToByteArray();
            for (int i = 0; i < headerBytes.Length; i++)
            {
                headerBytes[i] ^= 0xFF;
            }

            var path = AddHeader(_sourceFilePath, headerBytes);
            lbMakeResult.Text = "Making file is complated. path:" + path;
        }

        static string AddHeader(string filePath, MxZImageStruct header)
        {
            return AddHeader(filePath, header.ToByteArray());
        }

        static string AddHeader(string filePath, byte[] header)
        {
            string destFilePath = filePath + ".mzb";
            byte[] originalBytes;
            using (FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                originalBytes = new byte[fileStream.Length];
                fileStream.Read(originalBytes, 0, originalBytes.Length);
            }

            using (FileStream newFileStream = new FileStream(filePath + ".mzb", FileMode.OpenOrCreate))
            {
                newFileStream.Write(header, 0, header.Length);
                newFileStream.Write(originalBytes, 0, originalBytes.Length);
                newFileStream.Flush();
            }
            return destFilePath;
        }

        static void ZipFolder(string sourceFolderPath, string zipFilePath)
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(sourceFolderPath); // 폴더를 압축에 추가
                zip.Save(zipFilePath);
            }
        }

        string insFilePath;
        private void btnOpenInsFile_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();

            //openFileDialog.RestoreDirectory = true;
            //openFileDialog.Multiselect = false;

            //if (openFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    insFilePath = openFileDialog.FileNames[0];
            //    bool isMDZInsFile = CheckMDZInsFile(insFilePath, out insFileSha256Hash);
            //    if (!isMDZInsFile)
            //    {
            //        lbFilePath.Text = "MDZ인스톨파일이 아니거나 파일에 문제가 있습니다. FilePath: " + insFilePath;
            //        return;
            //    }

            //    lbFilePath.Text = insFilePath;
            //    lbFileSize.Text = "" + GetFileSize(insFilePath) + " bytes";
            //    tbInsFileHash.Text = insFileSha256Hash;
            //}
        }
        private bool CheckMDZInsFile(string filePath, out string fileSha256Hash)
        {
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string firstLine = reader.ReadLine();
                    string[] headerSplit = firstLine.Split(',');
                    Console.WriteLine("파일의 첫 줄 내용: " + firstLine);
                    if (headerSplit[0] == "MDZ")
                    {
                        if (headerSplit[1].Length == 64)
                        {
                            fileSha256Hash = headerSplit[1];
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("에러 발생: " + ex.Message);
            }
            fileSha256Hash = null;
            return false;
        }

        string insTmpFilePath;
        private void btnInstall_Click(object sender, EventArgs e)
        {
            insTmpFilePath = insFilePath + ".tmp";
            DeleteFirstLine(insFilePath, insTmpFilePath);
        }

        public static void DeleteFirstLine(string sourceFilePath, string destFilePath)
        {
            using (FileStream sourceFileStream = new FileStream(sourceFilePath, FileMode.Open))
            {
                using (FileStream destFileStream = new FileStream(destFilePath, FileMode.Create))
                {

                    byte[] buffer = new byte[1024];
                    int bytesRead;
                    bool isFirstLine = true;
                    while ((bytesRead = sourceFileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (isFirstLine)
                        {
                            int newLineIndex = Array.IndexOf(buffer, (byte)'\n');
                            if (newLineIndex >= 0)
                            {
                                var offset = newLineIndex + 1;
                                isFirstLine = false;
                                destFileStream.Write(buffer, offset, bytesRead - offset);
                            }
                        }
                        else
                        {
                            destFileStream.Write(buffer, 0, bytesRead);
                        }
                    }
                }
            }

            var destFolder = Path.GetDirectoryName(destFilePath) + "\\HOHO";
            ExtractZipFile(destFilePath, destFolder);
        }

        public static void ExtractZipFile(string zipFilePath, string extractFolderPath)
        {
            //insTmpFilePath = insFilePath.Substring(0, insFilePath.Length - 4) + ".zip";
            //zipFilePath = Path.GetDirectoryName(zipFilePath) + "\\MDZEXE.zip";
            using (ZipFile zipFile = ZipFile.Read(zipFilePath))
            {
                zipFile.ExtractAll(extractFolderPath, ExtractExistingFileAction.OverwriteSilently);
            }
        }
        private const uint Polynomial = 0xEDB88320U;
        private static uint[] _table;
        public static uint CalculateCRC32(byte[] data)
        {
            if (_table == null)
            {
                _table = GenerateCRCTable();
            }

            uint crc = 0xFFFFFFFFU;

            for (int i = 0; i < data.Length; i++)
            {
                crc = (crc >> 8) ^ _table[(crc ^ data[i]) & 0xFF];
            }

            return crc ^ 0xFFFFFFFFU;
        }

        public static uint CalculateCRC32(Stream stream, int readBufferSize)
        {
            if (_table == null)
            {
                _table = GenerateCRCTable();
            }

            uint crc = 0xFFFFFFFFU;
            byte[] buffer = new byte[readBufferSize];
            int bytesRead;

            while ((bytesRead = stream.Read(buffer, 0, readBufferSize)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                {
                    crc = (crc >> 8) ^ _table[(crc ^ buffer[i]) & 0xFF];
                }
            }

            return crc ^ 0xFFFFFFFFU;
        }

        private static uint[] GenerateCRCTable()
        {
            var table = new uint[256];

            for (uint i = 0; i < 256; i++)
            {
                uint crc = i;
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 1) != 0)
                    {
                        crc = (crc >> 1) ^ Polynomial;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
                table[i] = crc;
            }

            return table;
        }

        // Enum 멤버의 Description 어트리뷰트 값을 가져오는 함수
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
            return attribute == null ? value.ToString() : attribute.Description;
        }

        private void btnOpenImgFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.CheckFileExists = true;
            dlg.Multiselect = false;

            DialogResult result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                var filePath = "";
                filePath = dlg.FileNames[0];
                FileInfo fileInfo = new FileInfo(filePath);
                _addDestFilePath = filePath;
                lbAddDestFilePath.Text = filePath;
            }

            if (_addDestFilePath != null && _addDestFilePath != ""
                && _addBootLoaderPath != null && _addBootLoaderPath != "")
            {
                btnAddBootLoader.Enabled = true;
            }
        }

        private void btnOpenBootLoader_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.CheckFileExists = true;
            dlg.Multiselect = false;

            DialogResult result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                var filePath = "";
                filePath = dlg.FileNames[0];
                FileInfo fileInfo = new FileInfo(filePath);
                _addBootLoaderPath = filePath;
                lbBootLoaderPath.Text = filePath;
            }

            if (_addDestFilePath != null && _addDestFilePath != ""
                && _addBootLoaderPath != null && _addBootLoaderPath != "")
            {
                btnAddBootLoader.Enabled = true;
            }
        }

        private void btnAddBootLoader_Click(object sender, EventArgs e)
        {
            int jumperAddr;
            try
            {
                jumperAddr = Convert.ToInt32(tbPadSize.Text, 16);
            }
            catch
            {
                MessageBox.Show("올바른 Jumper Address 입력 필요");
                return;
            }

            var destFilePath = _addDestFilePath + "_BLAdded";
            using (FileStream destFileFS = new FileStream(destFilePath, FileMode.Create))
            {
                int padSize;
                using (FileStream bootLoaderFS = new FileStream(_addBootLoaderPath, FileMode.Open))
                {
                    if(bootLoaderFS.Length > jumperAddr)
                    {
                        MessageBox.Show("Jumper Address가 Boot Loader크기보다 작을 수 없습니다. Boot Loader Size: " + bootLoaderFS.Length);
                        return;
                    }

                    padSize = jumperAddr - (int)bootLoaderFS.Length;

                    byte[] buffer = new byte[1024];
                    int bytesRead;
                    while ((bytesRead = bootLoaderFS.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        destFileFS.Write(buffer, 0, bytesRead);
                    }
                }

                byte[] pad = { 0xFF };
                for (int i = 0; i < padSize; i++)
                {
                    destFileFS.Write(pad, 0, 1);
                }

                using (FileStream originFS = new FileStream(_addDestFilePath, FileMode.Open))
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead;
                    while ((bytesRead = originFS.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        destFileFS.Write(buffer, 0, bytesRead);
                    }
                }
            }

            lbAddBootLoaderRes.Text = "Adding boot loader is complated. path:" + destFilePath;
        }
    }
}
