using System.Text;

namespace bin_diff
{
    public partial class Form1 : Form
    {
        private string file1Path = "";
        private string file2Path = "";
        private ComparisonResult? lastResult = null; // 保存最近一次比较结果

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowseFile1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "所有文件 (*.*)|*.*";
                ofd.Title = "选择第一个文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    file1Path = ofd.FileName;
                    txtFile1.Text = file1Path;
                    UpdateCompareButtonState();
                }
            }
        }

        private void btnBrowseFile2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "所有文件 (*.*)|*.*";
                ofd.Title = "选择第二个文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    file2Path = ofd.FileName;
                    txtFile2.Text = file2Path;
                    UpdateCompareButtonState();
                }
            }
        }

        private void UpdateCompareButtonState()
        {
            btnCompare.Enabled = !string.IsNullOrEmpty(file1Path) &&
                                !string.IsNullOrEmpty(file2Path) &&
                                File.Exists(file1Path) &&
                                File.Exists(file2Path);
        }

        private async void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                btnCompare.Enabled = false;
                progressBar.Visible = true;
                lblStatus.Text = "正在比较文件...";
                txtResult.Clear();

                var result = await Task.Run(() => CompareFiles(file1Path, file2Path));
                lastResult = result; // 保存结果
                btnFileSave.Enabled = true; // 比较后可导出

                DisplayResult(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"比较过程中发生错误：{ex.Message}", "错误",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "比较失败";
            }
            finally
            {
                btnCompare.Enabled = true;
                progressBar.Visible = false;
            }
        }

        private ComparisonResult CompareFiles(string file1, string file2, IProgress<int>? progress = null)
        {
            var result = new ComparisonResult();
            var info1 = new FileInfo(file1);
            var info2 = new FileInfo(file2);

            result.File1Name = Path.GetFileName(file1);
            result.File2Name = Path.GetFileName(file2);
            result.File1Size = info1.Length;
            result.File2Size = info2.Length;

            if (info1.Length != info2.Length)
            {
                result.IsIdentical = false;
                result.Summary = "文件大小不同";
                progress?.Report(100);
                return result;
            }

            using (var fs1 = new FileStream(file1, FileMode.Open, FileAccess.Read))
            using (var fs2 = new FileStream(file2, FileMode.Open, FileAccess.Read))
            {
                long totalBytes = info1.Length;
                long currentByte = 0;
                const int bufferSize = 8192;
                byte[] buffer1 = new byte[bufferSize];
                byte[] buffer2 = new byte[bufferSize];

                while (currentByte < totalBytes)
                {
                    int bytesToRead = (int)Math.Min(bufferSize, totalBytes - currentByte);
                    int read1 = fs1.Read(buffer1, 0, bytesToRead);
                    int read2 = fs2.Read(buffer2, 0, bytesToRead);

                    for (int i = 0; i < Math.Min(read1, read2); i++)
                    {
                        if (buffer1[i] != buffer2[i])
                        {
                            var diff = new ByteDifference
                            {
                                Offset = currentByte + i,
                                Byte1 = buffer1[i],
                                Byte2 = buffer2[i]
                            };
                            result.Differences.Add(diff);

                            if (result.Differences.Count >= 1000)
                            {
                                result.TooManyDifferences = true;
                                break;
                            }
                        }
                    }

                    currentByte += bytesToRead;
                    int percent = (int)((currentByte * 100) / totalBytes);
                    progress?.Report(percent);

                    if (result.TooManyDifferences)
                        break;
                }
            }

            result.IsIdentical = result.Differences.Count == 0;
            result.Summary = result.IsIdentical ? "文件完全相同" :
                           $"发现 {result.Differences.Count}{(result.TooManyDifferences ? "+" : "")} 处差异";
            progress?.Report(100);
            return result;
        }

        private void DisplayResult(ComparisonResult result)
        {
            var sb = new StringBuilder();

            // 基本信息
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("              文件比较结果");
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine($"文件1: {result.File1Name}");
            sb.AppendLine($"大小:  {FormatFileSize(result.File1Size)}");
            sb.AppendLine();
            sb.AppendLine($"文件2: {result.File2Name}");
            sb.AppendLine($"大小:  {FormatFileSize(result.File2Size)}");
            sb.AppendLine();
            sb.AppendLine($"结果:  {result.Summary}");
            sb.AppendLine("═══════════════════════════════════════");

            if (!result.IsIdentical && result.Differences.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("差异详情:");
                sb.AppendLine("偏移量        文件1    文件2    ASCII");
                sb.AppendLine("─────────────────────────────────────");

                int maxDisplay = Math.Min(100, result.Differences.Count);
                for (int i = 0; i < maxDisplay; i++)
                {
                    var diff = result.Differences[i];
                    sb.AppendLine($"0x{diff.Offset:X8}    0x{diff.Byte1:X2}     0x{diff.Byte2:X2}     " +
                                 $"'{GetPrintableChar(diff.Byte1)}' vs '{GetPrintableChar(diff.Byte2)}'");
                }

                if (result.TooManyDifferences)
                {
                    sb.AppendLine("...");
                    sb.AppendLine("(差异过多，只显示前1000个)");
                }
                else if (result.Differences.Count > maxDisplay)
                {
                    sb.AppendLine("...");
                    sb.AppendLine($"(只显示前{maxDisplay}个差异)");
                }
            }

            txtResult.Text = sb.ToString();
            lblStatus.Text = result.IsIdentical ? "文件相同" : $"发现差异: {result.Differences.Count}处";
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} 字节";
            else if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:F2} KB";
            else if (bytes < 1024 * 1024 * 1024)
                return $"{bytes / (1024.0 * 1024):F2} MB";
            else
                return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
        }

        private char GetPrintableChar(byte b)
        {
            return (b >= 32 && b <= 126) ? (char)b : '.';
        }

        private void btnFileSave_Click_1(object sender, EventArgs e)
        {
            if (lastResult == null)
            {
                MessageBox.Show("请先进行文件比较。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                sfd.Title = "导出比较结果";
                sfd.FileName = "比较结果.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, BuildExportText(lastResult), Encoding.UTF8);
                        MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string BuildExportText(ComparisonResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("文件比较结果");
            sb.AppendLine($"文件1: {result.File1Name} 大小: {FormatFileSize(result.File1Size)}");
            sb.AppendLine($"文件2: {result.File2Name} 大小: {FormatFileSize(result.File2Size)}");
            sb.AppendLine($"结果: {result.Summary}");
            sb.AppendLine();

            if (!result.IsIdentical && result.Differences.Count > 0)
            {
                sb.AppendLine("差异详情:");
                sb.AppendLine("偏移量\t文件1\t文件2\tASCII");
                int maxDisplay = Math.Min(1000, result.Differences.Count);
                for (int i = 0; i < maxDisplay; i++)
                {
                    var diff = result.Differences[i];
                    sb.AppendLine($"{diff.Offset}\t0x{diff.Byte1:X2}\t0x{diff.Byte2:X2}\t'{GetPrintableChar(diff.Byte1)}' vs '{GetPrintableChar(diff.Byte2)}'");
                }
                if (result.TooManyDifferences)
                {
                    sb.AppendLine("...(差异过多，只显示前1000个)");
                }
            }
            return sb.ToString();
        }


        public class ComparisonResult
        {
            public string File1Name { get; set; } = "";
            public string File2Name { get; set; } = "";
            public long File1Size { get; set; }
            public long File2Size { get; set; }
            public bool IsIdentical { get; set; }
            public string Summary { get; set; } = "";
            public List<ByteDifference> Differences { get; set; } = new List<ByteDifference>();
            public bool TooManyDifferences { get; set; }
        }

        public class ByteDifference
        {
            public long Offset { get; set; }
            public byte Byte1 { get; set; }
            public byte Byte2 { get; set; }
        }
    }
}
